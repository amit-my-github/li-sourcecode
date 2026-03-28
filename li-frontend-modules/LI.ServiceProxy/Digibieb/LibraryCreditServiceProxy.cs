using LI.Model.BusinessModel.Publisher;
using LI.ServiceProxy.Settings;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Digibieb
{
    /// <summary>
    /// Library credit service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="ILibraryCreditServiceProxy" />
    public class LibraryCreditServiceProxy : ServiceProxyBase, ILibraryCreditServiceProxy
    {
        #region Constructors & Finalizers        
        /// <summary>
        /// Initializes a new instance of the <see cref="BatchJobServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LibraryCreditServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Digibieb/LibraryCredit/";
            SubSiteCode = siteCode;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns the library credits.
        /// </returns>
        public ICollection<LibraryCredit> GetLibraryCredits(int companyId, string publisher)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"publisher", publisher}
            };
            return GetRequest<ICollection<LibraryCredit>>("GetLibraryCredits", queryParam);
        }

        /// <summary>
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        public void ChangeStatus(LibraryCredit libraryCredit)
        {
            MakeRequest<object, LibraryCredit>("ChangeStatus", ServiceRequestType.Post, libraryCredit);
        }

        /// <summary>
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        public string Add(LibraryCredit libraryCredit)
        {
            return MakeRequest<string, LibraryCredit>("Add", ServiceRequestType.Post, libraryCredit);
        }

        #endregion
    }
}
