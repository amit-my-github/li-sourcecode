using LI.Model.BusinessModel.Library;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the book order manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBookOrderManager : IBusinessBase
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
