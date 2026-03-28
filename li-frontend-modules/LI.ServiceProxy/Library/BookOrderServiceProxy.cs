using LI.Model.BusinessModel.Library;

namespace LI.ServiceProxy.Library
{
    /// <summary>
    /// Book order service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IBookOrderServiceProxy" />
    public class BookOrderServiceProxy : ServiceProxyBase, IBookOrderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookOrderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public BookOrderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Library/BookOrder/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sends the book order.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendBookOrder(BookOrderRequest request)
        {
            MakeRequest<object, BookOrderRequest>("SendBookOrder", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
