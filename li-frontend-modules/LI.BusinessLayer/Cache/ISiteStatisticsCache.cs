namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the site statistics cache.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISiteStatisticsCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the site statistics by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns site statistics script</returns>
        string GetSiteStatisticsByName(string name);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
