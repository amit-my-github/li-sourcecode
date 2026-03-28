namespace LI.Web.Core.General
{
    /// <summary>
    /// Interface for website tour count.
    /// </summary>
    public interface ITourCount
    {

        #region Methods

        /// <summary>
        /// Gets the count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns count.
        /// </returns>
        int GetCount(int userId);

        #endregion
    }
}
