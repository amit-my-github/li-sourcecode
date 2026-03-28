namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Interface for the meta match processor.
    /// </summary>
    public interface IMetaMatchProcessor
    {
        #region Methods

        /// <summary>
        /// Removed the specified search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns filter search text
        /// </returns>
        string Remove(string searchText);
        
        #endregion

    }
}