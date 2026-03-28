using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Open access book service proxy class
    /// </summary>
    public class OpenAccessBookServiceProxy : ServiceProxyBase, IOpenAccessBookServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAccessBookServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public OpenAccessBookServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/OpenAccessBook/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns open access book list response
        /// </returns>
        public OpenAccessBookListResponse GetOpenAccessBooks(OpenAccessBookRequest request)
        {
            return MakeRequest<OpenAccessBookListResponse, OpenAccessBookRequest>("GetOpenAccessBooks", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Deletes the open access book.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string DeleteOpenAccessBook(OpenAccessBookDeleteRequest request)
        {
            return MakeRequest<string, OpenAccessBookDeleteRequest>("DeleteOpenAccessBook", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Saves the open access book.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveOpenAccessBook(SaveOpenAccessBookRequest request)
        {
            return MakeRequest<string, SaveOpenAccessBookRequest>("SaveOpenAccessBook", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
