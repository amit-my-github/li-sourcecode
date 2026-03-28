using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.AccessRights
{

    /// <summary>
    /// Library Book Collection Access Provider Class
    /// </summary>
    public class LibraryBookCollectionAccessProvider : BusinessBase, ILibraryBookCollectionAccessProvider
    {
        #region Member variables

        /// <summary>
        /// The library book collection unit of work
        /// </summary>
        private readonly ILibraryBookCollectionUnitOfWork _libraryBookCollectionUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the CompanyAccessRightsProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryBookCollectionUnitOfWork">The library book collection unit of work.</param>
        public LibraryBookCollectionAccessProvider(string subSiteCode, ILibraryBookCollectionUnitOfWork libraryBookCollectionUnitOfWork)
        {
            _libraryBookCollectionUnitOfWork = libraryBookCollectionUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book collection access details for specified company.
        /// </returns>
        public ICollection<LibraryBookCollectionAccessDetail> GetLibraryBookCollectionAccess(int companyId, string publisher)
        {
            var libraryBookCollectionAccessList = new List<LibraryBookCollectionAccessDetail>();
            var libraryCollectionPublicationTitles = _libraryBookCollectionUnitOfWork.PublicationTitlesRepository.GetLibraryCollectionPublicationTitles(publisher);
            var companySubSiteAccess = _libraryBookCollectionUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyId);
            var libraryBookCollectionAccess = _libraryBookCollectionUnitOfWork.LibraryCollectionAccessRepository.GetLibraryBookCollectionAccess(companyId, publisher);
            foreach (var libraryCollectionPublicationTitle in libraryCollectionPublicationTitles)
            {
                var bookCollectionAccess = new LibraryBookCollectionAccessDetail
                {
                    PublicationTitleId = libraryCollectionPublicationTitle.ID,
                    IsPublicationTitleActive = string.Equals(libraryCollectionPublicationTitle.Status, ActiveStatus.Yes, System.StringComparison.Ordinal)
                };
                var collectionAccess = libraryBookCollectionAccess.Where(x => x.PublicationTitleId == libraryCollectionPublicationTitle.ID).Select(x => x).ToList();
                if (collectionAccess.Count > 0)
                {

                    bookCollectionAccess.IsAccess = true;
                    bookCollectionAccess.License = collectionAccess[0].License;
                }
                foreach (var subSiteAccess in companySubSiteAccess)
                {
                    var subSite = new SubSiteAccess { SubSiteCode = subSiteAccess.SiteCode, SubSiteId = subSiteAccess.SiteID, HasAccess = collectionAccess.Count > 0 && collectionAccess.Exists(x => x.SiteId == subSiteAccess.SiteID) };
                    bookCollectionAccess.SubSiteAccesses.Add(subSite);
                }
                bookCollectionAccess.Name = libraryCollectionPublicationTitle.Name.TrimStart(PublicationTitleName.LibraryCollectionNamePrefix);
                bookCollectionAccess.AccessCode = libraryCollectionPublicationTitle.AccessCode;
                libraryBookCollectionAccessList.Add(bookCollectionAccess);
            }
            return libraryBookCollectionAccessList;
        }

        #endregion
    }
}
