using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Open access book management class
    /// </summary>
    public class OpenAccessBookManagement : BusinessBase, IOpenAccessBookManagement
    {
        #region Member variables

        /// <summary>
        /// The open access book repository
        /// </summary>
        private readonly IOpenAccessBookRepository _openAccessBookRepository;

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAccessBookManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="openAccessBookRepository">The open access book repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="log">The log.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        public OpenAccessBookManagement(string subSiteCode, IOpenAccessBookRepository openAccessBookRepository, ISubSiteInformation subSiteInformation, ILogger log, ISolrSearcher solrSearcher, IPublisherRepository publisherRepository)
        {
            _openAccessBookRepository = openAccessBookRepository;
            _subSiteInformation = subSiteInformation;
            _log = log;
            _solrSearcher = solrSearcher;
            _publisherRepository = publisherRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status as success if open access book deleted otherwise not found.
        /// </returns>
        public string Delete(OpenAccessBookDeleteRequest request)
        {
            var status = ResponseStatus.NotFound;
            if (request != null && request.Id > 0)
            {
                var openAccessBook = _openAccessBookRepository.GetOpenAccessBookById(request.Id);
                if (openAccessBook != null)
                {
                    if (request.IsPublisherAdmin)
                    {
                        var publisher = _publisherRepository.GetPublisherByUserId(request.UserId)?.Name;
                        status = IsValidRequest(openAccessBook.Isbn, publisher)
                            ? DeleteOpenAccessBook(request.Id, openAccessBook.Isbn, request.UserId, openAccessBook.AccessType)
                            : ResponseStatus.Invalid;
                    }
                    else
                    {
                        status = DeleteOpenAccessBook(request.Id, openAccessBook.Isbn, request.UserId, openAccessBook.AccessType);
                    }
                }

            }
            return status;
        }

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        public string Save(SaveOpenAccessBookRequest request)
        {
            var status = ResponseStatus.Invalid;
            if (request != null)
            {
                if (request.IsPublisherAdmin)
                {
                    var publisher = _publisherRepository.GetPublisherByUserId(request.UserId)?.Name;
                    if (IsValidRequest(request.Isbn, publisher))
                    {
                        status = SaveOpenAccessBook(request.Isbn, request.AccessType, request.UserId);
                    }
                }
                else
                {
                    status = SaveOpenAccessBook(request.Isbn, request.AccessType, request.UserId);
                }
            }
            return status;
        }

        /// <summary>
        /// Generates the log.
        /// </summary>
        /// <param name="eventType">Type of the event.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessType">Type of the access.</param>
        private void GenerateLog(int eventType, string isbn, int userId, string accessType)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = eventType,
                IsbnIssn = { isbn },
                UserId = userId,
                ChangesMade = "[Access type]: " + accessType,
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(logRequestData);
        }
        
        /// <summary>
        /// Determines whether the request is valid.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns true if request is valid; otherwise false.
        /// </returns>
        private bool IsValidRequest(string isbn, string publisher)
        {
            var isValidRequest = false;
            if (!string.IsNullOrWhiteSpace(publisher))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = 0,
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(SearchIndex.IsbnIssn, isbn),
                        new SolrFieldQuery(SearchIndex.Publisher, publisher),
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                        new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb)
                    }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.NumberFound > 0)
                {
                    isValidRequest = true;
                }
            }
            return isValidRequest;
        }

        /// <summary>
        /// Saves the open access book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="accessType">Type of the access.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string SaveOpenAccessBook(string isbn, string accessType, int userId)
        {
            var openAccessBook = new LI.Data.Entity.OpenAccessBook
            {
                Isbn = isbn.Trim(),
                AccessType = accessType,
                DateAdded = DateTime.Now
            };
            var status = _openAccessBookRepository.Save(openAccessBook);
            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                GenerateLog(EventType.OpenAccessBookAdded, isbn, userId, accessType);
            }

            return status;
        }

        /// <summary>
        /// Deletes the open access book.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessType">Type of the access.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string DeleteOpenAccessBook(long id, string isbn, int userId, string accessType)
        {
            _openAccessBookRepository.Delete(id);
            GenerateLog(EventType.OpenAccessBookDeleted, isbn, userId, accessType);
            return ResponseStatus.Success;
        }

        #endregion
    }
}
