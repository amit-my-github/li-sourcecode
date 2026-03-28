using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Report;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Application = LI.Model.BusinessModel.Reports.Application;
using CustomerSegment = LI.Model.BusinessModel.Reports.CustomerSegment;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Default criteria provider class.
    /// </summary>
    public class DefaultCriteriaProvider : BusinessBase, IDefaultCriteriaProvider
    {
        #region Member variables

        /// <summary>
        /// The report unit of work
        /// </summary>
        private readonly IReportUnitOfWork _reportUnitOfWork;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The publisher and publication list provider
        /// </summary>
        private readonly IPublisherAndPublicationListProvider _publisherAndPublicationListProvider;

        /// <summary>
        /// The law area provider
        /// </summary>
        private readonly ILawAreaProvider _lawAreaProvider;

        #endregion

        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultCriteriaProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="publisherAndPublicationListProvider">The publisher and publication list provider.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        /// <param name="lawAreaProvider">The law area provider.</param>
        public DefaultCriteriaProvider(string subSiteCode, ISubSiteInformation subSiteInformation, IPublisherAndPublicationListProvider publisherAndPublicationListProvider, IReportUnitOfWork reportUnitOfWork, ILawAreaProvider lawAreaProvider)
        {
            _subSiteInformation = subSiteInformation;
            _publisherAndPublicationListProvider = publisherAndPublicationListProvider;
            _reportUnitOfWork = reportUnitOfWork;
            _lawAreaProvider = lawAreaProvider;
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
            _publisherAndPublicationListProvider.SubSiteCode = subSiteCode;
            _lawAreaProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _publisherAndPublicationListProvider.UiCultureCode = uiCultureCode;
            _lawAreaProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the source usage report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the source usage report data.
        /// </returns>
        public SourceUsageReportCriteria GetSourceUsageReportData(int? companyId)
        {
            var publisher = string.Empty;
            if (companyId.HasValue)
            {
                var publisherData = _reportUnitOfWork.PublisherRepository.GetPublisherByCompanyId(companyId.Value);
                if (publisherData != null)
                {
                    publisher = publisherData.Name;
                }
            }
            var sourceUsageReportCriteria = new SourceUsageReportCriteria
            {
                Publisher = publisher
            };
            sourceUsageReportCriteria.SubSites.AddRange(_subSiteInformation.GetAllSubSites());
            sourceUsageReportCriteria.Applications.AddRange(GetApplicationTypes(false));
            sourceUsageReportCriteria.SourceTypes.AddRange(_publisherAndPublicationListProvider.GetSourceTypes());
            return sourceUsageReportCriteria;
        }

        /// <summary>
        /// Gets the application report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the application report data.
        /// </returns>
        public ApplicationUsageReportData GetApplicationReportData(int? companyId)
        {
            var applicationUsageReportData = new ApplicationUsageReportData();
            applicationUsageReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            applicationUsageReportData.Applications.AddRange(GetApplicationTypes(false));
            return applicationUsageReportData;
        }

        /// <summary>
        /// Gets the visit report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        public VisitUsageReportData GetVisitReportData(int? companyId)
        {
            var visitReportData = new VisitUsageReportData();
            visitReportData.SubSiteInformation.AddRange(companyId.HasValue ? Mapper.Map<ICollection<CompanySiteAccessDTO>, ICollection<Model.BusinessModel.SubSite.SubSiteInformation>>(_reportUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyId.Value)) : _subSiteInformation.GetAllSubSites());
            visitReportData.Applications.AddRange(GetApplicationTypes(false));
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                visitReportData.CustomerSegmentName.AddRange(segments);
            }
            return visitReportData;
        }

        /// <summary>
        /// Gets the search report general filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData GetSearchReportGeneralFilters(int? companyId)
        {
            var searchReportData = new SearchReportData();
            searchReportData.SubSiteInformation.AddRange(companyId.HasValue ? Mapper.Map<ICollection<CompanySiteAccessDTO>, ICollection<Model.BusinessModel.SubSite.SubSiteInformation>>(_reportUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyId.Value)) : _subSiteInformation.GetAllSubSites());
            var applications = GetApplicationTypes(true);
            searchReportData.Applications.AddRange(applications);
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                searchReportData.CustomerSegmentItems.AddRange(segments);
            }
            var customerSegmentUnits = GetCustomerSegmentUnits();
            if (customerSegmentUnits.HasItem())
            {
                searchReportData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
            }
            return searchReportData;
        }

        /// <summary>
        /// Gets the automatic complete report general filters.
        /// </summary>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetAutoCompleteReportGeneralFilters()
        {
            var autoCompleteReportData = new AutoCompleteReportData();
            autoCompleteReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                autoCompleteReportData.CustomerSegmentItems.AddRange(segments);
            }
            var customerSegmentUnits = GetCustomerSegmentUnits();
            if (customerSegmentUnits.HasItem())
            {
                autoCompleteReportData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
            }
            return autoCompleteReportData;
        }

        /// <summary>
        /// Gets the source usage general filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        public Model.BusinessModel.Reports.SourceUsage.SourceUsageReportData GetSourceUsageGeneralFilters(int? companyId, bool? fromSalesReportPage)
        {
            var sourceUsageReportData = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportData();
            sourceUsageReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            var applications = GetApplicationTypes(true);
            sourceUsageReportData.Applications.AddRange(applications);
            if (!companyId.HasValue || (fromSalesReportPage.HasValue && fromSalesReportPage.Value))
            {
                var segments = GetCustomerSegments();
                if (segments.HasItem())
                {
                    sourceUsageReportData.CustomerSegmentItems.AddRange(segments);
                }
                var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
                if (companies.HasItem())
                {
                    sourceUsageReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
                }
                var customerSegmentUnits = GetCustomerSegmentUnits();
                if (customerSegmentUnits.HasItem())
                {
                    sourceUsageReportData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
                }
            }
            var publishers = companyId.HasValue ? _publisherAndPublicationListProvider.GetPublishersOfCompanies(new List<int> { companyId.Value }) : _publisherAndPublicationListProvider.GetPublishers();
            if (publishers.HasItem())
            {
                sourceUsageReportData.Publishers.AddRange(publishers);
            }
            sourceUsageReportData.SourceTypes.AddRange(_publisherAndPublicationListProvider.GetSourceTypes());
            return sourceUsageReportData;
        }

        /// <summary>
        /// Gets the general report filters.
        /// </summary>
        /// <returns>
        /// Returns basic filters data for general report.
        /// </returns>
        public Model.BusinessModel.Reports.GeneralReport.GeneralReportData GetGeneralReportFilters()
        {
            var generalReportData = new Model.BusinessModel.Reports.GeneralReport.GeneralReportData();
            generalReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            var applications = GetApplicationTypes(true);
            generalReportData.Applications.AddRange(applications);
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                generalReportData.CustomerSegmentItems.AddRange(segments);
            }
            var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
            if (companies.HasItem())
            {
                generalReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
            }
            var customerSegmentUnits = GetCustomerSegmentUnits();
            if (customerSegmentUnits.HasItem())
            {
                generalReportData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
            }
            return generalReportData;
        }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <returns>
        /// Returns account managers list.
        /// </returns>
        public ICollection<string> GetAccountManagers()
        {
            return _reportUnitOfWork.CompanyRepository.GetAccountManagers();
        }

        /// <summary>
        /// Gets the library report general filters.
        /// </summary>
        /// <returns>
        /// Returns library report data
        /// </returns>
        public Model.BusinessModel.Reports.Library.LibraryReportData GetLibraryReportGeneralFilters()
        {
            var libraryReportData = new Model.BusinessModel.Reports.Library.LibraryReportData();
            libraryReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            var applications = GetApplicationTypes(true);
            libraryReportData.Applications.AddRange(applications);
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                libraryReportData.CustomerSegmentItems.AddRange(segments);
            }
            var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
            if (companies.HasItem())
            {
                libraryReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
            }
            var customerSegmentUnits = GetCustomerSegmentUnits();
            if (customerSegmentUnits.HasItem())
            {
                libraryReportData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
            }
            var publishers = _publisherAndPublicationListProvider.GetPublishers();
            if (publishers.HasItem())
            {
                libraryReportData.Publishers.AddRange(publishers);
            }
            return libraryReportData;
        }

        /// <summary>
        /// Gets the catalog usage report general filters.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report data
        /// </returns>
        public Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportData GetCatalogUsageReportGeneralFilters()
        {
            var catalogUsageReportData = new Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportData();
            catalogUsageReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            var applications = GetApplicationTypes(true);
            catalogUsageReportData.Applications.AddRange(applications);
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                catalogUsageReportData.CustomerSegmentItems.AddRange(segments);
            }
            var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
            if (companies.HasItem())
            {
                catalogUsageReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
            }
            var customerSegmentUnits = GetCustomerSegmentUnits();
            if (customerSegmentUnits.HasItem())
            {
                catalogUsageReportData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
            }
            var publishers = _publisherAndPublicationListProvider.GetPublishers();
            if (publishers.HasItem())
            {
                catalogUsageReportData.Publishers.AddRange(publishers);
            }
            return catalogUsageReportData;
        }

        /// <summary>
        /// Gets the bookshop report general filters.
        /// </summary>
        /// <returns>
        /// Returns bookshop report general filters
        /// </returns>
        public Model.BusinessModel.Reports.AcademicBookshop.BookshopReportData GetBookshopReportGeneralFilters()
        {
            var bookshopReportData = new Model.BusinessModel.Reports.AcademicBookshop.BookshopReportData();
            var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
            if (companies.HasItem())
            {
                bookshopReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
            }
            var publishers = _publisherAndPublicationListProvider.GetPublishers();
            if (publishers.HasItem())
            {
                bookshopReportData.Publishers.AddRange(publishers);
            }
            return bookshopReportData;
        }

        /// <summary>
        /// Gets the product overview report filters.
        /// </summary>
        /// <returns>
        /// Returns product overview report filters.
        /// </returns>
        public ProductOverviewReportFilterData GetProductOverviewReportFilters(int? companyId, bool? fromSalesReportPage)
        {
            var productOverviewReportData = new ProductOverviewReportFilterData();
            productOverviewReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            productOverviewReportData.SourceTypes.AddRange(_publisherAndPublicationListProvider.GetSourceTypes());
            productOverviewReportData.LawAreas.AddRange(_lawAreaProvider.GetLawAreas());
            if (!companyId.HasValue || (fromSalesReportPage.HasValue && fromSalesReportPage.Value))
            {
                var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
                if (companies.HasItem())
                {
                    productOverviewReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
                }
            }
            else
            {
                _reportUnitOfWork.SourceAccessRightsChangeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var sourceAccessRightsChangeData = _reportUnitOfWork.SourceAccessRightsChangeRepository.GetReportPeriods(companyId.Value, SourceAccessRightsChangeReport.NoOfReport - 1);
                if (sourceAccessRightsChangeData != null && sourceAccessRightsChangeData.Tables.Count > 0 && sourceAccessRightsChangeData.Tables[0].Rows.Count > 0)
                {
                    productOverviewReportData.SourceAccessRightsChangeData.AddRange(sourceAccessRightsChangeData.Tables[0].AsEnumerable().Select(dr => new SourceAccessRightsChangeData { DateAdded = dr.Field<DateTime>("DateAdded"), RunId = dr.Field<long>("RunId") }).ToList());
                }
                productOverviewReportData.CompanyName = _reportUnitOfWork.CompanyRepository.GetCompanyNameById(companyId.Value);
            }
            return productOverviewReportData;
        }

        /// <summary>
        /// Gets the users report general filters.
        /// </summary>
        /// <returns>
        /// Returns Users report data
        /// </returns>
        public Model.BusinessModel.Reports.Users.UsersReportData GetUsersReportGeneralFilters()
        {
            var usersReportData = new Model.BusinessModel.Reports.Users.UsersReportData();
            usersReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                usersReportData.CustomerSegmentItems.AddRange(segments);
            }
            var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
            if (companies.HasItem())
            {
                usersReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
            }
            var customerSegmentUnits = GetCustomerSegmentUnits();
            if (customerSegmentUnits.HasItem())
            {
                usersReportData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
            }
            return usersReportData;
        }

        /// <summary>
        /// Gets the NPS report general filters.
        /// </summary>
        /// <returns>
        /// Returns NPS report data
        /// </returns>
        public Model.BusinessModel.Reports.Nps.NpsReportData GetNpsReportGeneralFilters()
        {
            var npsReportData = new Model.BusinessModel.Reports.Nps.NpsReportData();
            npsReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                npsReportData.CustomerSegmentItems.AddRange(segments);
            }
            var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
            if (companies.HasItem())
            {
                npsReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
            }
            var customerSegmentUnits = GetCustomerSegmentUnits();
            if (customerSegmentUnits.HasItem())
            {
                npsReportData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
            }
            return npsReportData;
        }

        /// <summary>
        /// Gets the wolters kluwer collections report filters.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportFilterRequest">The wolters kluwer collections report filter request.</param>
        /// <returns>
        /// Returns Wolters kluwer collections report data
        /// </returns>
        public WoltersKluwerCollectionsReportFilterData GetWoltersKluwerCollectionsReportFilters(WoltersKluwerCollectionsReportFilterRequest woltersKluwerCollectionsReportFilterRequest)
        {
            var woltersKluwerCollectionsReportData = new WoltersKluwerCollectionsReportFilterData();
            woltersKluwerCollectionsReportData.SubSiteInformation.AddRange(_subSiteInformation.GetAllSubSites());
            woltersKluwerCollectionsReportData.SourceTypes.AddRange(_publisherAndPublicationListProvider.GetSourceTypes().OrderBy(x => x.Text).ToList());
            woltersKluwerCollectionsReportData.LawAreas.AddRange(_lawAreaProvider.GetLawAreas().OrderBy(x => x).ToList());
            var kluwerPublisherIds = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.KluwerPublisherIds, SubSiteCode);
            var publisherIds = new List<int>();
            if (!string.IsNullOrWhiteSpace(kluwerPublisherIds))
            {
                publisherIds = kluwerPublisherIds.Split(',').Select(int.Parse).ToList();
            }
            SetFilters(woltersKluwerCollectionsReportFilterRequest, woltersKluwerCollectionsReportData, publisherIds);
            return woltersKluwerCollectionsReportData;
        }

        /// <summary>
        /// Gets the user satisfaction score report general filters.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        public Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData GetUserSatisfactionScoreReportGeneralFilters()
        {
            var userSatisfactionScoreData = new Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData();
            var segments = GetCustomerSegments();
            if (segments.HasItem())
            {
                userSatisfactionScoreData.CustomerSegmentItems.AddRange(segments);
            }
            var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
            if (companies.HasItem())
            {
                userSatisfactionScoreData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
            }
            var customerSegmentUnits = GetCustomerSegmentUnits();
            if (customerSegmentUnits.HasItem())
            {
                userSatisfactionScoreData.CustomerSegmentUnitItems.AddRange(customerSegmentUnits);
            }
            return userSatisfactionScoreData;
        }

        /// <summary>
        /// Sets the filters.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportFilterRequest">The wolters kluwer collections report filter request.</param>
        /// <param name="woltersKluwerCollectionsReportData">The wolters kluwer collections report data.</param>
        /// <param name="publisherIds">The publisher ids.</param>
        private void SetFilters(WoltersKluwerCollectionsReportFilterRequest woltersKluwerCollectionsReportFilterRequest, WoltersKluwerCollectionsReportFilterData woltersKluwerCollectionsReportData, List<int> publisherIds)
        {
            var publicationTitlesData = new List<PublicationTitlesData>();
            _reportUnitOfWork.PublicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var details = _reportUnitOfWork.PublicationTitlesRepository.GetPublicationTitlesData(publisherIds, woltersKluwerCollectionsReportFilterRequest.CompanyId, 0, 0);
            if (details.HasData())
            {
                foreach (DataRow dataRow in details.Tables[0].Rows)
                {
                    var publicationDetails = new PublicationTitlesData
                    {
                        PublicationId = dataRow.Field<int>("ID"),
                        PublicationName = dataRow.Field<string>("Name")
                    };
                    publicationTitlesData.Add(publicationDetails);
                }
            }
            woltersKluwerCollectionsReportData.Collections.AddRange(publicationTitlesData.OrderBy(x => x.PublicationName).ToList());
            if (woltersKluwerCollectionsReportFilterRequest.IsLIAdministrator || woltersKluwerCollectionsReportFilterRequest.IsFromSalesReportPage)
            {
                var companies = _reportUnitOfWork.CompanyRepository.GetCompaniesByName(null, 0, true).ToList();
                if (companies.HasItem())
                {
                    woltersKluwerCollectionsReportData.Companies.AddRange(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companies));
                }
            }
        }

        /// <summary>
        /// Gets the application types.
        /// </summary>
        /// <param name="removeIpadApp">if set to true then remove ipad application.</param>
        /// <returns>
        /// Returns the application types.
        /// </returns>
        private ICollection<Application> GetApplicationTypes(bool removeIpadApp)
        {
            var applicationType = _reportUnitOfWork.ApplicationRepository.GetApplicationTypes();
            if (removeIpadApp)
            {
                var application = applicationType.FirstOrDefault(x => string.Equals(x.AppName, "IPAD", StringComparison.OrdinalIgnoreCase));
                applicationType.Remove(application);
            }
            return Mapper.Map<ICollection<Data.Entity.Application>, ICollection<Application>>(applicationType);
        }

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <returns>Returns customer segments</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        private ICollection<CustomerSegment> GetCustomerSegments()
        {
            var segments = _reportUnitOfWork.CustomerSegmentRepository.GetCustomerSegment();
            return segments.HasItem()
                ? segments.Select(x => new CustomerSegment
                {
                    Id = x.Id,
                    Name = x.Name,
                    CustomerSegmentUnitName = x.CustomerSegmentUnitName
                }).ToList()
                : new List<CustomerSegment>();
        }

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <returns>
        /// Returns the customer segment units.
        /// </returns>
        private ICollection<CustomerSegmentUnit> GetCustomerSegmentUnits()
        {
            var segments = _reportUnitOfWork.CustomerSegmentUnitRepository.GetCustomerSegmentUnits();
            return segments.HasItem() ? segments.Select(x => new CustomerSegmentUnit { Id = x.Id, Name = x.Name }).ToList() : new List<CustomerSegmentUnit>();
        }

        #endregion
    }
}
