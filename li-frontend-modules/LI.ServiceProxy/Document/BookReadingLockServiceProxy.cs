using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Book reading lock service proxy class
    /// </summary>
    public class BookReadingLockServiceProxy : ServiceProxyBase, IBookReadingLockServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackSettingServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public BookReadingLockServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/BookReadingLock";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the specified book reading lock data.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        /// <returns>
        /// Returns update operation status.
        /// </returns>
        public string Update(BookReadingLock bookReadingLock)
        {
            return MakeRequest<string, BookReadingLock>("Update", ServiceRequestType.Post, bookReadingLock);
        }

        /// <summary>
        /// Gets the book lock status.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the book lock status.
        /// </returns>
        public string GetBookLockStatus(string source, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"source", source},
                {"userId",userId.ToString(CultureInfo.InvariantCulture) }
            };
            return GetRequest<string>("GetBookLockStatus", queryParam);
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the users.
        /// </returns>
        public ICollection<AppUser> GetUsers(string source, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"source", source},
                {"userId",userId.ToString(CultureInfo.InvariantCulture) }
            };
            return GetRequest<ICollection<AppUser>>("GetUsers", queryParam);
        }

        /// <summary>
        /// Deletes the specified document identifier.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        /// <returns>
        /// Returns delete operation status.
        /// </returns>
        public bool Delete(BookReadingLock bookReadingLock)
        {
            return MakeRequest<bool, BookReadingLock>("Delete", ServiceRequestType.Post, bookReadingLock);
        }

        #endregion
    }
}
