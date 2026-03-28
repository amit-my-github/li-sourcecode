namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for checkout logger class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ICheckoutLogger : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Logs the checkout details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void LogCheckoutDetails(int userId);

        #endregion
    }
}