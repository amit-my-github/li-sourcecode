namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the document URL fallback cache.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentUrlFallbackCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether the URL prefix exist or not.
        /// </summary>
        /// <param name="urlPrefix">The URL prefix.</param>
        /// <returns>
        ///   <c>true</c> if the URL prefix exist; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        bool IsUrlPrefixExist(string urlPrefix);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
