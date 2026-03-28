namespace LI.WebApi.Core.HealthCheck
{
    /// <summary>
    /// Interface for the build information reader.
    /// </summary>
    public interface IBuildInfoReader
    {
        #region Methods

        /// <summary>
        /// Gets the content of the file.
        /// </summary>
        /// <returns>
        /// Return content of the file.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetFileContent();

        #endregion
    }
}