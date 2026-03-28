using LI.Model.BusinessModel.Library;

namespace LI.ServiceProxy.Library
{
    /// <summary>
    /// Interface for the book order service proxy.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IBookOrderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Sends the book order.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendBookOrder(BookOrderRequest request);

        #endregion
    }
}
