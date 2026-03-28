namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Interface for the search parameter provider.
    /// </summary>
    public interface ISearchParameterProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the query constructor.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns query parameters
        /// </returns>
        QueryConstructor GetQueryConstructor(ApplicationParameter applicationParameter, string subSiteCode);

        /// <summary>
        /// Gets the personal filter query.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="parameterSuffix">The parameter suffix.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns query parameters
        /// </returns>
        QueryConstructor GetPersonalFilterQuery(ApplicationParameter applicationParameter, string parameterSuffix, string subSiteCode);

        /// <summary>
        /// Gets the more like this query constructor.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="language">The language.</param>
        /// <returns>
        /// Returns more like this query constructor.
        /// </returns>
        QueryConstructor GetMoreLikeThisQueryConstructor(string subSiteCode, string language);

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>Returns value of key</returns>
        T GetKey<T>(string key, string subSiteCode, T defaultValue);

        #endregion
    }
}
