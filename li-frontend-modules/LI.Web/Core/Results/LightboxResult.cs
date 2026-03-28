
namespace LI.Web.Core.Results
{
    /// <summary>
    /// Class, providing helper methods for JSON responses/results
    /// </summary>
    public static class LightBoxResult
    {
        /// <summary>
        /// Returns anonymous object, that can be used for returning results (usually, json result)
        /// </summary>
        /// <param name="isSuccess">if set to <c>true</c> [is success].</param>
        /// <param name="isSelfRedirect">if set to <c>true</c> [is self redirect].</param>
        /// <param name="isPageRefresh">if set to <c>true</c> [is page refresh].</param>
        /// <returns>
        /// Returns wrapped anonymous object representing result (usually, json result)
        /// </returns>
        public static object GetResult(bool isSuccess, bool isSelfRedirect, bool isPageRefresh)
        {
            return new
            {
                success = isSuccess,
                selfRedirect = isSelfRedirect,
                pageRefresh = isPageRefresh
            };
        }
        
        /// <summary>
        /// Returns anonymous object, that can be used for returning results (usually, json result)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="isSuccess">if set to <c>true</c> [is success].</param>
        /// <param name="isSelfRedirect">if set to <c>true</c> [is self redirect].</param>
        /// <param name="isPageRefresh">if set to <c>true</c> [is page refresh].</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns wrapped anonymous object representing result (usually, json result)
        /// </returns>
        public static object GetResult<T>(bool isSuccess, bool isSelfRedirect, bool isPageRefresh, T response)
        {
            return new
                {
                    success = isSuccess,
                    selfRedirect = isSelfRedirect,
                    pageRefresh = isPageRefresh,
                    response
                };
        }
    }
}