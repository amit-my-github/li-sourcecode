using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Library alert replay provider class
    /// </summary>
    public class LibraryAlertReplayProvider : BusinessBase, ILibraryAlertReplayProvider
    {
        #region Member variables

        /// <summary>
        /// The search executor
        /// </summary>
        private readonly ISearchExecutor _searchExecutor;

        /// <summary>
        /// The bookshop provider
        /// </summary>
        private readonly IDigibiebBookshopProvider _bookshopProvider;

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;
        
        /// <summary>
        /// The library book parser
        /// </summary>
        private readonly ILibraryBookParser _libraryBookParser;

        #endregion

        #region Constructors & Finalizers


        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryAlertReplayProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="digibiebBookshopProvider">The digibieb bookshop provider.</param>
        /// <param name="searchExecutor">The search executor.</param>
        /// <param name="digibiebUnitOfWork">The digibieb unit of work.</param>
        /// <param name="libraryBookParser">The library book parser.</param>
        public LibraryAlertReplayProvider(string subSiteCode, IDigibiebBookshopProvider digibiebBookshopProvider, ISearchExecutor searchExecutor, IDigibiebUnitOfWork digibiebUnitOfWork, ILibraryBookParser libraryBookParser)
        {
            _bookshopProvider = digibiebBookshopProvider;
            _searchExecutor = searchExecutor;
            _digibiebUnitOfWork = digibiebUnitOfWork;
            _libraryBookParser = libraryBookParser;
            SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _bookshopProvider.SubSiteCode = subSiteCode;
            _libraryBookParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _bookshopProvider.UiCultureCode = uiCultureCode;
            _libraryBookParser.UiCultureCode = uiCultureCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns replay result
        /// </returns>
        public DigibiebBookshopResponse Execute(SearchRequest request)
        {
            var response = new DigibiebBookshopResponse();

            if (request != null)
            {
                var searchResponse = _searchExecutor.Execute(request);
                if (searchResponse != null && searchResponse.Count > 0)
                {
                    _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                    response.TotalCount = searchResponse.Count;
                    if (searchResponse.Documents.HasItem())
                    {
                        var companyId = _digibiebUnitOfWork.AppUserRepository.GetCompanyId(request.UserId);
                        if (companyId.HasValue)
                        {
                            var subSites = GetCompanySubSitesAccess(companyId.Value);
                            if (subSites.HasItem())
                            {
                                response.SubSites.AddRange(subSites);
                            }
                        }
                        _libraryBookParser.Reset();
                        _libraryBookParser.GetBooks(companyId ?? 0, null);
                        var companyAccessCode = _digibiebUnitOfWork.CompanyAccessRepository.GetAssignedDigibiebAccessCodesByCompany(companyId ?? 0);
                        var digibiebAccessCodes = _digibiebUnitOfWork.AccessCodeRepository.GetDigibiebAccessCodes();
                        _libraryBookParser.Parse(companyId ?? 0, null, response, digibiebAccessCodes, companyAccessCode, searchResponse.Documents);
                        if (searchResponse.AlertDetail != null)
                        {
                            response.AlertDetail = searchResponse.AlertDetail;
                        }
                        if (searchResponse.NavigationGroups.HasItem())
                        {
                            response.NavigationGroup.AddRange(Mapper.Map<ICollection<NavigationGroup>, ICollection<DigibiebNavigationGroup>>(searchResponse.NavigationGroups));
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the company sub sites access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns assigned subSite access
        /// </returns>
        private ICollection<int> GetCompanySubSitesAccess(int companyId)
        {
            var subSites = _digibiebUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId);
            return subSites.HasData() ? subSites.Tables[0].AsEnumerable().Select(x => x.Field<int>("SiteID")).ToList() : new List<int>();
        }
        
        #endregion
    }
}
