using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.AccessRights;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Digibieb book license extender class
    /// </summary>
    public class DigibiebBookLicenseExtender : BusinessBase, IDigibiebBookLicenseExtender
    {
        #region Member variables

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The library access rights management
        /// </summary>
        private readonly ILibraryAccessRightsManager _libraryAccessRightsManager;

        /// <summary>
        /// The _authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The mail sender
        /// </summary>
        private readonly IDigibiebMailSender _mailSender;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookshopProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="digibiebUnitOfWork">The digibieb unit of work.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="mailSender">The mail manager.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="libraryAccessRightsManager">The library access rights manager.</param>
        public DigibiebBookLicenseExtender(string subSiteCode, IDigibiebUnitOfWork digibiebUnitOfWork, IAuthorizer authorizer, IDigibiebMailSender mailSender, ISolrSearcher solrSearcher, ILibraryAccessRightsManager libraryAccessRightsManager)
        {
            _digibiebUnitOfWork = digibiebUnitOfWork;
            _authorizer = authorizer;
            _mailSender = mailSender;
            _solrSearcher = solrSearcher;
            _libraryAccessRightsManager = libraryAccessRightsManager;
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
            _libraryAccessRightsManager.SubSiteCode = subSiteCode;
            _mailSender.SubSiteCode = subSiteCode;
            _authorizer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _libraryAccessRightsManager.UiCultureCode = uiCultureCode;
            _mailSender.UiCultureCode = uiCultureCode;
            _authorizer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the order.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string Extend(SaveCompanyAccessRightRequest requestData)
        {
            string status = AccessRightResponseStatus.NoAccess;
            if (requestData != null && requestData.BookLicenses.HasItem())
            {

                var subSiteIds = new List<int> { 0 };
                _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                if (!_authorizer.AuthorizeShopOwnerAccess(requestData.CompanyAdminId, requestData.CompanyId))
                {
                    return AccessRightResponseStatus.NoAccess;
                }
                var subSites = _digibiebUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(requestData.CompanyId);
                if (subSites.HasData())
                {
                    subSiteIds = subSites.Tables[0].AsEnumerable().Select(x => x.Field<int>("SiteID")).ToList();
                }
                if (requestData.AccessCodes.HasItem())
                {
                    if (requestData.AccessCodes.Select(x => x.SubSiteId).Except(subSiteIds).Any())
                    {
                        return status;
                    }
                    if (!ValidatePrice(requestData.BookLicenses.ElementAt(0).SourceId, requestData.BookAccess.ElementAt(0).Price))
                    {
                        return status;
                    }
                    var filterAccessCodes = requestData.AccessCodes.Where(x => subSiteIds.Contains(x.SubSiteId)).ToList();
                    requestData.AccessCodes.AddRange(filterAccessCodes);
                    status = _libraryAccessRightsManager.SaveAccessCodes(requestData);
                    if (requestData.IsSendMail)
                    {
                        SendMailToCustomers(requestData);
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Validates the price.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="bookPrice">The book price.</param>
        /// <returns>
        /// Returns false when book price altered by user
        /// </returns>
        private bool ValidatePrice(int? sourceId, decimal bookPrice)
        {
            var isValidPrice = true;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.BookPrice },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new ISolrQuery[] {new SolrFieldQuery(SearchIndex.SourceId, sourceId.HasValue ? sourceId.Value.ToString(CultureInfo.InvariantCulture) : string.Empty), new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrRangeQuery<float?>(SearchIndex.BookPrice, 0, null)}, QueryOperator.And)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.Documents.HasItem())
            {
                var solrBookPrice = Convert.ToDecimal(result.Documents[0].GetValue<float?>(SearchIndex.BookPrice), CultureInfo.InvariantCulture);
                if (solrBookPrice != bookPrice)
                {
                    isValidPrice = false;
                }
            }
            return isValidPrice;
        }

        /// <summary>
        /// Sends the mail to customer and publisher.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        private void SendMailToCustomers(SaveCompanyAccessRightRequest requestData)
        {
            var adminEmail = string.Empty;
            var publisherName = string.Empty;
            var bookEmail = new DigibiebBookEmail();
            if (requestData.BookLicenses.HasItem() && requestData.BookAccess.HasItem())
            {
                publisherName = requestData.BookAccess.ElementAt(0).Publisher;
                GetBookInformationFromSolr(requestData.BookAccess.ElementAt(0).SourceId, requestData.BookLicenses.ElementAt(0).License, requestData.CompanyId, bookEmail, requestData.CreditUsed);
            }
            if (requestData.EmailTemplateData != null && requestData.EmailTemplateData.GlobalPlaceholders.HasItem() && requestData.EmailTemplateData.GlobalPlaceholders.ContainsKey(Placeholder.GlobalLoggedInUserEmail))
            {
                adminEmail = requestData.EmailTemplateData.GlobalPlaceholders[Placeholder.GlobalLoggedInUserEmail];
            }
            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                adminEmail = _digibiebUnitOfWork.AppUserRepository.GetEmailByUserId(requestData.CompanyAdminId);
            }
            _mailSender.SendMailtoCustomer(adminEmail, bookEmail, requestData.EmailTemplateData, publisherName);
            var publisherInfo = _digibiebUnitOfWork.KnowhowCustomerIntegrationRepository.GetPublisherInfo(requestData.BookAccess.ElementAt(0).Publisher);
            if (publisherInfo.HasData() && string.Equals(publisherInfo.Tables[0].Rows[0].Field<string>("BillingMethod"), KnowhowBillingMethodType.Direct) && !string.IsNullOrWhiteSpace(publisherInfo.Tables[0].Rows[0].Field<string>("BillingEmailAddress")))
            {
                GetPrimaryContactInformation(requestData.CompanyId, bookEmail);
                bookEmail.Email = adminEmail;
                _mailSender.SendMailtoPublisher(publisherInfo.Tables[0].Rows[0].Field<string>("BillingEmailAddress"), bookEmail, requestData.EmailTemplateData);
            }
        }

        /// <summary>
        /// Gets the book information from solr.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="license">The license.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="bookEmail">The book email.</param>
        /// <param name="creditUsed">The credit used.</param>
        private void GetBookInformationFromSolr(int? sourceId, int license, int companyId, DigibiebBookEmail bookEmail, decimal? creditUsed)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.IsbnIssn, SearchIndex.Publisher, SearchIndex.Source, SearchIndex.Authors, SearchIndex.BookPrice },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new ISolrQuery[] {new SolrFieldQuery(SearchIndex.SourceId, sourceId.HasValue ? sourceId.Value.ToString(CultureInfo.InvariantCulture) : string.Empty), new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrRangeQuery<float?>(SearchIndex.BookPrice, 0.01f, null)}, QueryOperator.And)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.Documents.HasItem())
            {
                bookEmail.Source = result.Documents[0].GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                bookEmail.Publisher = result.Documents[0].GetValue<string>(SearchIndex.Publisher);
                bookEmail.Isbn = result.Documents[0].GetValue<string>(SearchIndex.IsbnIssn);
                var authors = result.Documents[0].GetValue<string[]>(SearchIndex.Authors);
                if (authors.HasItem())
                {
                    bookEmail.Author = string.Join(", ", authors);
                }
                bookEmail.License = license;
                bookEmail.Reference = GetOrderReference(sourceId, companyId);
                bookEmail.BookPrice = Convert.ToDecimal(result.Documents[0].GetValue<float?>(SearchIndex.BookPrice), CultureInfo.InvariantCulture);
                bookEmail.CreditUsed = creditUsed;
            }
        }


        /// <summary>
        /// Gets the primary contact information of company user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="bookEmail">The book email.</param>
        private void GetPrimaryContactInformation(int companyId, DigibiebBookEmail bookEmail)
        {
            var companyInfo = _digibiebUnitOfWork.CompanyRepository.GetPrimaryContactInformation(companyId);
            if (companyInfo != null)
            {
                bookEmail.CompanyName = companyInfo.Name;
                bookEmail.Postcode = companyInfo.Postcode;
                bookEmail.City = companyInfo.City;
                bookEmail.UserName = companyInfo.ConPerName;
            }
        }

        /// <summary>
        /// Gets the order reference.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns order reference
        /// </returns>
        private string GetOrderReference(int? sourceId, int companyId)
        {
            return _digibiebUnitOfWork.BookPurchaseRepository.GetOrderReference(sourceId, companyId);
        }

        #endregion
    }
}


