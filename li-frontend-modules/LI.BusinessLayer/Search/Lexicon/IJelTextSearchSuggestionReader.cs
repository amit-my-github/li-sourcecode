namespace LI.BusinessLayer.Search.Lexicon
{
    /// <summary>
    /// Interface for the jel text search suggestion reader.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public interface IJelTextSearchSuggestionReader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the jel text search suggestion data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <returns>
        /// Returns the data.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        string GetJelTextSearchSuggestionData(string requestUrl);

        #endregion
    }
}
