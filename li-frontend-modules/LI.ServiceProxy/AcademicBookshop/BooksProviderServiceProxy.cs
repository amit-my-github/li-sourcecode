using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Academic Bookshop Service Proxy Class
    /// </summary>
    public class BooksProviderServiceProxy : ServiceProxyBase, IBooksProviderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public BooksProviderServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/BooksProvider/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the academic books for sale.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns academic books for university users.
        /// </returns>
        public BooksResponse GetAcademicBooks(BooksRequest request)
        {
            return MakeRequest<BooksResponse, BooksRequest>("GetAcademicBooks", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the academic book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns academic book for university users.
        /// </returns>
        public Book GetAcademicBook(string isbn)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"isbn", isbn}
            };
            return GetRequest<Book>("GetAcademicBook", queryParam);
        }

        #endregion
    }
}