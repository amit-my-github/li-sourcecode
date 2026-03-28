using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.AccessRights;
using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Book contract management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBookContractManagement" />
    public class BookCollectionAccessManager : BusinessBase, IBookCollectionAccessManager
    {
        #region Member variables

        /// <summary>
        /// The book contract unit of work
        /// </summary>
        private readonly IBookContractUnitOfWork _bookContractUnitOfWork;

        /// <summary>
        /// The book collection access manager
        /// </summary>
        private readonly ILibraryBookCollectionAccessManager _libraryBookCollectionAccessManager;

        /// <summary>
        /// The library access rights manager
        /// </summary>
        private readonly ILibraryAccessRightsManager _libraryAccessRightsManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookContractManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookContractUnitOfWork">The book contract unit of work.</param>
        /// <param name="libraryBookCollectionAccessManager">The library book collection access manager.</param>
        /// <param name="libraryAccessRightsManager">The library access rights manager.</param>
        public BookCollectionAccessManager(string subSiteCode, IBookContractUnitOfWork bookContractUnitOfWork, ILibraryBookCollectionAccessManager libraryBookCollectionAccessManager, ILibraryAccessRightsManager libraryAccessRightsManager)
        {
            _bookContractUnitOfWork = bookContractUnitOfWork;
            _libraryBookCollectionAccessManager = libraryBookCollectionAccessManager;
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
            _libraryBookCollectionAccessManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _libraryAccessRightsManager.UiCultureCode = UiCultureCode;
            _libraryBookCollectionAccessManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Applies the book contract.
        /// </summary>
        /// <returns>
        /// Returns status.
        /// </returns>
        public string ApplyLibraryBookCollectionAccess()
        {
            return ApplyLibraryBookCollectionAccessOperation();
        }

        /// <summary>
        /// Apply library books collection access.
        /// </summary>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private string ApplyLibraryBookCollectionAccessOperation()
        {
            string status;
            ApplicationLogManager.Logger.Info("Apply access based on library book collection is started");
            var collectionAccessDetails = _bookContractUnitOfWork.LibraryCollectionAccessRepository.GetActiveLibraryCollection();
            if (collectionAccessDetails != null && collectionAccessDetails.Count > 0)
            {
                var companyIds = collectionAccessDetails.Select(x => x.CompanyId).Distinct().ToList();
                var liAdminUserId = _bookContractUnitOfWork.AppUserRepository.GetLiAdmin().UserID;
                foreach (var companyId in companyIds)
                {
                    try
                    {
                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Total number of companies:{0}", companyIds.Count));
                        var companyCollectionsAccess = collectionAccessDetails.Where(x => x.CompanyId == companyId).Select(x => x).ToList();
                        var accessiblePublicationTitleIds = companyCollectionsAccess.Where(x => x.CompanyId == companyId).Select(x => x.PublicationTitleId).Distinct().ToList();
                        foreach (var accessiblePublicationTitleId in accessiblePublicationTitleIds)
                        {
                            var constructCompanyAccessSaveRequest = new SaveCompanyAccessRightRequest
                            {
                                CompanyId = companyId,
                                CompanyAdminId = liAdminUserId,
                                AddedFrom = DigibiebAddedFromType.CollectionAccess,
                                IsPreventAccessRemove = true,
                                IsServiceCall = true
                            };
                            var subSites = companyCollectionsAccess.Where(x => x.CompanyId == companyId && x.PublicationTitleId == accessiblePublicationTitleId).Select(x => x.SiteId).ToList();
                            foreach (var subSite in subSites)
                            {
                                var collectionAccessData = collectionAccessDetails.FirstOrDefault(x => x.CompanyId == companyId && x.SiteId == subSite && x.PublicationTitleId == accessiblePublicationTitleId);
                                if (collectionAccessData != null)
                                {
                                    _libraryBookCollectionAccessManager.SaveCollectionWiseBooks(companyId, liAdminUserId, subSite, collectionAccessData.Publisher, new LibraryCollectionAccess { License = collectionAccessData.License, PublicationTitleId = accessiblePublicationTitleId, SiteId = subSite }, DigibiebAccessCodeActionType.Assign, constructCompanyAccessSaveRequest);
                                }
                            }
                            _libraryAccessRightsManager.SaveDigibiebAccessCodes(constructCompanyAccessSaveRequest);
                        }

                    }
                    catch (Exception ex)
                    {
                        ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Error occured for companyId:{0} Error Message:{1}", companyId, ex.Message));
                    }
                }
                status = ResponseStatus.Success;
            }
            else
            {
                status = ResponseStatus.NoDataFound;
            }
            ApplicationLogManager.Logger.Info("Apply access based on library book collection is completed");
            return status;
        }



        #endregion
    }
}