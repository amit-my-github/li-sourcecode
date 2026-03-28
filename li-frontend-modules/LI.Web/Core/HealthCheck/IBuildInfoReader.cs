namespace LI.Web.Core.HealthCheck
{
    /// <summary>
    /// Interface for build information reader
    /// </summary>
    public interface IBuildInfoReader
    {
        /// <summary>
        /// Gets the content of the file.
        /// </summary>
        /// <returns>
        /// Return content of the file.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetFileContent();
    }
}
