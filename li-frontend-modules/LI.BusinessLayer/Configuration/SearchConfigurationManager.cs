using LI.BusinessLayer.Search.Configuration;
using StructureMap;

namespace LI.BusinessLayer.Configuration
{
    /// <summary>
    /// Search configuration manager class
    /// </summary>
    public static class SearchConfigurationManager
    {
        #region Member variables

        /// <summary>
        /// The search parameter provider
        /// </summary>
        private static ISearchParameterProvider _provider = ObjectFactory.Container.GetInstance<ISearchParameterProvider>();

        #endregion

        #region Methods

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>Returns value</returns>
        public static T GetKey<T>(string key, string subSiteCode, T defaultValue)
        {
            return _provider.GetKey(key, subSiteCode, defaultValue);
        }

        /// <summary>
        /// Gets the query constructor.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns query constructor
        /// </returns>
        public static QueryConstructor GetQueryConstructor(ApplicationParameter applicationParameter, string subSiteCode)
        {
            return _provider.GetQueryConstructor(applicationParameter, subSiteCode);
        }

        /// <summary>
        /// Gets the personal filter query.
        /// </summary>
        /// <param name="applicationParameter">The application parameter.</param>
        /// <param name="parameterSuffix">The parameter suffix.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>Returns query constructor</returns>
        public static QueryConstructor GetPersonalFilterQuery(ApplicationParameter applicationParameter, string parameterSuffix, string subSiteCode)
        {
            return _provider.GetPersonalFilterQuery(applicationParameter, parameterSuffix, subSiteCode);
        }

        /// <summary>
        /// Gets the more like this query.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="language">The language.</param>
        /// <returns>
        /// Returns more like this parameters.
        /// </returns>
        public static QueryConstructor GetMoreLikeThisQueryConstructor(string subSiteCode, string language)
        {
            return _provider.GetMoreLikeThisQueryConstructor(subSiteCode, language);
        }
        
        /// <summary>
        /// Sets the provider.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public static void SetProvider(ISearchParameterProvider provider)
        {
            _provider = provider;
        }

        #endregion
    }
}
