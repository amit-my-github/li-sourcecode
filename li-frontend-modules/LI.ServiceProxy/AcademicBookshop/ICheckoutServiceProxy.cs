namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Interface for the checkout service proxy.
    /// </summary>
    public interface ICheckoutServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Logs the checkout details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void LogCheckoutDetails(int userId);

        #endregion
    }
}