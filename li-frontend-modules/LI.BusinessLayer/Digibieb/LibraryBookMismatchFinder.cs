using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Digibieb;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static System.FormattableString;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Library book  mismatch finder class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryBookMismatchFinder" />
    public class LibraryBookMismatchFinder : BusinessBase, ILibraryBookMismatchFinder
    {
        #region Member variables

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;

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
        /// <param name="solrSearcher">The solr searcher.</param>
        public LibraryBookMismatchFinder(string subSiteCode, IDigibiebUnitOfWork digibiebUnitOfWork, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            _digibiebUnitOfWork = digibiebUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Finds mismatch library books.
        /// </summary>
        /// <returns>
        /// Mismatch books collection
        /// </returns>
        public ICollection<LibraryBookDataMismatch> Find()
        {
            return GetLibraryBookMismatchData();
        }

        /// <summary>
        /// Gets the invalid book access codes.
        /// </summary>
        /// <param name="sourceIds">The sources ids.</param>
        /// <param name="count">The count.</param>
        /// <returns>
        /// Returns library books title and access code.
        /// </returns>
        private SolrResult LibraryBooksSourceAndAccessCode(ICollection<string> sourceIds, int count)
        {
            ApplicationLogManager.Logger.Info("LibraryBooksSourceAndAccessCode process is started");
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = count,
                Fields = new[] { SearchIndex.AccessCode, SearchIndex.Source, SearchIndex.Publisher, SearchIndex.IsbnIssn, SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>()
            };
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb));
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            if (sourceIds != null && sourceIds.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourceIds) { Operator = QueryOperator.Or });
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            ApplicationLogManager.Logger.Info("LibraryBooksSourceAndAccessCode process is completed");
            return result;
        }


        /// <summary>
        /// Gets the library book source ids.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>Returns sourceId of book titles.</returns>
        private ICollection<int> GetLibraryBookSourceIds(ICollection<string> accessCodes)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.SourceId)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>()
            };
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb));
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            if (accessCodes != null && accessCodes.Count > 0)
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes) { Operator = QueryOperator.Or });
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.SourceId) ? result.FacetFields[SearchIndex.SourceId].Select(item => Convert.ToInt32(item.Key, CultureInfo.InvariantCulture)).ToList() : new List<int>();
        }

        /// <summary>
        /// Gets library book count.
        /// </summary>
        /// <returns>
        /// Return book count from solr.
        /// </returns>
        private int GetLibraryBooksCount()
        {
            ApplicationLogManager.Logger.Info("GetLibraryBooksCount process is started.");
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                FilterQueries = new List<ISolrQuery>()
            };
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb));
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            var count = result?.NumberFound ?? 0;
            ApplicationLogManager.Logger.Info(Invariant($"GetLibraryBooksCount process is completed. Count={count}"));
            return count;
        }


        /// <summary>
        /// Gets the library book mismatch data.
        /// </summary>
        /// <returns>
        /// Return missing library books.
        /// </returns>
        private List<LibraryBookDataMismatch> GetLibraryBookMismatchData()
        {
            var mergeResult = new List<LibraryBookDataMismatch>();
            var count = GetLibraryBooksCount();
            var libraryBooks = LibraryBooksSourceAndAccessCode(null, count);
            var accessCodeDictionary = libraryBooks?.Documents.ConvertToDictionaryMultivalued<string>(SearchIndex.AccessCode);
            SetMissingBooksFromSolr(mergeResult, accessCodeDictionary);
            SetMissingCodeFromDataBase(mergeResult, accessCodeDictionary);
            SetInvalidLicense(mergeResult);
            SetMissingBookLicenseEntry(mergeResult);
            return mergeResult;
        }

        /// <summary>
        /// set the missing from solr.
        /// </summary>
        /// <param name="mergeResult">The merge result.</param>
        /// <param name="accessCodeDictionary">The access code dictionary.</param>
        /// <returns>
        /// Return missing books which is not in solr.
        /// </returns>
        private void SetMissingBooksFromSolr(ICollection<LibraryBookDataMismatch> mergeResult, IDictionary<string, IList<SolrDocument>> accessCodeDictionary)
        {
            ApplicationLogManager.Logger.Info("The process of finding the missing books from solr is started");
            var accessCodes = _digibiebUnitOfWork.CompanyAccessRepository.GetAllAssignedLibraryBookAccessCodes();
            if (accessCodes.HasItem() && accessCodeDictionary != null && accessCodeDictionary.Count > 0)
            {
                ApplicationLogManager.Logger.Info("SetMissingBooksFromSolr > for loop is started");
                foreach (var item in accessCodes)
                {
                    if (!accessCodeDictionary.ContainsKey(item.AccessCode1))
                    {
                        mergeResult.Add(new LibraryBookDataMismatch { BookTitle = string.Empty, AccessCode = item.AccessCode1, Company = item.CompanyName, Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMissingFromSolrStatus, UiCultureCode) });
                    }
                }
                ApplicationLogManager.Logger.Info("SetMissingBooksFromSolr > for loop is completed");
            }
            ApplicationLogManager.Logger.Info("The process of finding the missing books from solr is completed");
        }

        /// <summary>
        /// set the missing from data base.
        /// </summary>
        /// <param name="mergeResult">The merge result.</param>
        /// <param name="accessCodeDictionary">The access code dictionary.</param>
        /// <returns>
        /// Return missing books which is not in database.
        /// </returns>
        private void SetMissingCodeFromDataBase(ICollection<LibraryBookDataMismatch> mergeResult, IDictionary<string, IList<SolrDocument>> accessCodeDictionary)
        {
            ApplicationLogManager.Logger.Info("The process of finding the missing books db is started");
            if (accessCodeDictionary != null && accessCodeDictionary.Count > 0)
            {
                var solrAccessCodes = accessCodeDictionary.Where(x => x.Key.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase)).Select(x => x.Key).ToList();
                if (solrAccessCodes.Count > 0)
                {
                    var dbAccessCodes = _digibiebUnitOfWork.AccessCodeRepository.GetAllLibraryAccessCodes();
                    if (dbAccessCodes.HasItem())
                    {
                        var missingAccess = solrAccessCodes.Except(dbAccessCodes).ToList();
                        if (missingAccess.HasItem())
                        {
                            SetMissingAccess(mergeResult, missingAccess, accessCodeDictionary);
                        }
                    }
                }
            }
            ApplicationLogManager.Logger.Info("The process of finding the missing books db is completed");
        }

        /// <summary>
        /// Sets the missing access.
        /// </summary>
        /// <param name="mergeResult">The merge result.</param>
        /// <param name="missingAccess">The missing access.</param>
        /// <param name="accessCodeDictionary">The access code dictionary.</param>
        private void SetMissingAccess(ICollection<LibraryBookDataMismatch> mergeResult, IEnumerable<string> missingAccess, IDictionary<string, IList<SolrDocument>> accessCodeDictionary)
        {
            foreach (var item in missingAccess)
            {
                var missing = new LibraryBookDataMismatch();
                var source = string.Empty;
                var publisher = string.Empty;
                var isbn = string.Empty;
                var document = accessCodeDictionary.ContainsKey(item) ? accessCodeDictionary[item].FirstOrDefault() : null;
                if (document != null)
                {
                    source = document.GetValue<string[]>(SearchIndex.Source)[0];
                    publisher = document.GetValue<string>(SearchIndex.Publisher);
                    isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                }
                if (!string.IsNullOrWhiteSpace(source))
                {
                    missing.Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMissingFromDatabaseStatus, UiCultureCode);
                    missing.AccessCode = item;
                    missing.BookTitle = source;
                    missing.Company = string.Empty;
                    missing.Publisher = publisher;
                    missing.Isbn = isbn;
                }
                mergeResult.Add(missing);
            }
        }

        /// <summary>
        /// set the invalid license.
        /// </summary>
        /// <returns>
        /// return invalid books license
        /// </returns>
        private void SetInvalidLicense(ICollection<LibraryBookDataMismatch> mergeResult)
        {
            ApplicationLogManager.Logger.Info("The process of finding invalid license is started");
            var invalidBooks = _digibiebUnitOfWork.BookLicenseRepository.GetInvalidBookLicense();
            if (invalidBooks.HasItem())
            {
                var sourcesIds = invalidBooks.Where(x => x.SourceId.HasValue).Select(x => x.SourceId.Value.ToString(CultureInfo.InvariantCulture)).ToList();
                if (sourcesIds.HasItem())
                {
                    var results = LibraryBooksSourceAndAccessCode(sourcesIds, sourcesIds.Count);
                    if (results != null && results.NumberFound > 0)
                    {
                        foreach (var book in invalidBooks)
                        {
                            var invalidLicense = new LibraryBookDataMismatch
                            {
                                Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookInvalidLicenseStatus, UiCultureCode),
                                Company = book.CompanyName
                            };
                            var document = results.Documents.FirstOrDefault(x => x.GetValue<int?>(SearchIndex.SourceId) == book.SourceId);
                            if (document != null)
                            {
                                var accessCode = Array.Find(document.GetValue<string[]>(SearchIndex.AccessCode), y => y.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase));
                                if (!string.IsNullOrWhiteSpace(accessCode))
                                {
                                    invalidLicense.AccessCode = accessCode;
                                    invalidLicense.Publisher = document.GetValue<string>(SearchIndex.Publisher);
                                    invalidLicense.Isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                                    invalidLicense.BookTitle = document.GetValue<string[]>(SearchIndex.Source)[0];
                                }
                            }
                            mergeResult.Add(invalidLicense);
                        }
                    }
                }
            }
            ApplicationLogManager.Logger.Info("The process of finding invalid license is completed");
        }


        /// <summary>
        /// Sets the missing book license entry.
        /// </summary>
        /// <param name="mergeResult">The merge result.</param>
        private void SetMissingBookLicenseEntry(ICollection<LibraryBookDataMismatch> mergeResult)
        {
            ApplicationLogManager.Logger.Info("The process of finding missing entry of book license is started");
            var companyIds = _digibiebUnitOfWork.CompanyAccessRepository.GetLibraryBookAllottedCompanyIds();
            if (companyIds.HasItem())
            {
                foreach (var companyId in companyIds)
                {
                    var libraryBookAccesses = _digibiebUnitOfWork.CompanyAccessRepository.GetLibraryBookAccesses(companyId);
                    if (libraryBookAccesses.HasItem())
                    {
                        var accessCodes = libraryBookAccesses.Select(x => x.AccessCode1).ToList();
                        if (accessCodes.HasItem())
                        {
                            var sourcesIds = GetLibraryBookSourceIds(accessCodes);
                            if (sourcesIds.HasItem())
                            {
                                var allottedSources = _digibiebUnitOfWork.BookLicenseRepository.GetBookLicensesSourceIds(companyId);
                                var missingBookTitles = sourcesIds.Except(allottedSources).ToList();
                                if (missingBookTitles.HasItem())
                                {
                                    SetMissingBookLicenseData(mergeResult, missingBookTitles, libraryBookAccesses.First().CompanyName);
                                }
                            }
                        }
                    }
                }
            }
            ApplicationLogManager.Logger.Info("The process of finding missing entry of book license is completed");
        }

        /// <summary>
        /// Sets the missing book license data.
        /// </summary>
        /// <param name="mergeResult">The merge result.</param>
        /// <param name="missingBookTitles">The missing book titles.</param>
        /// <param name="companyName">Name of the company.</param>
        private void SetMissingBookLicenseData(ICollection<LibraryBookDataMismatch> mergeResult, IList<int> missingBookTitles, string companyName)
        {
            var sourceIds = missingBookTitles.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList();
            var results = LibraryBooksSourceAndAccessCode(sourceIds, missingBookTitles.Count);
            foreach (var item in missingBookTitles)
            {
                var missingBookLicense = new LibraryBookDataMismatch
                {
                    Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMissingFromBookLicenseTableStatus, UiCultureCode),
                    Company = companyName
                };
                if (results != null && results.NumberFound > 0)
                {
                    var document = results.Documents.FirstOrDefault(x => x.GetValue<int?>(SearchIndex.SourceId) == item);
                    if (document != null)
                    {
                        var accessCode = Array.Find(document.GetValue<string[]>(SearchIndex.AccessCode), y => y.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase));
                        if (!string.IsNullOrWhiteSpace(accessCode))
                        {
                            missingBookLicense.Publisher = document.GetValue<string>(SearchIndex.Publisher);
                            missingBookLicense.Isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                            missingBookLicense.BookTitle = document.GetValue<string[]>(SearchIndex.Source)[0];
                        }
                    }
                }
                mergeResult.Add(missingBookLicense);
            }
        }

        #endregion
    }
}


