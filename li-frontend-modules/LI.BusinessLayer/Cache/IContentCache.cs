namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the i content cache.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IContentCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the content by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        string GetContentByName(string name, int? subSiteId);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
