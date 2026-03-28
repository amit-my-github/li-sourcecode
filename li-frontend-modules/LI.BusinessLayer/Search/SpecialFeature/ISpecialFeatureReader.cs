using LI.BusinessLayer.Search.Data;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature reader interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISpecialFeatureReader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Downloads the data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="postContent">Content of the post.</param>
        /// <returns>Returns JSON string</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        string DownloadData(string requestUrl, SpecialFeatureLookupContent postContent);

        #endregion
    }
}