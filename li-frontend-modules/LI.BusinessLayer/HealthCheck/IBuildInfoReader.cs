namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Interface for build information reader
    /// </summary>
    public interface IBuildInfoReader : IBusinessBase
    {
        /// <summary>
        /// Gets the content of the file.
        /// </summary>
        /// <returns>
        /// Return content of the file.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This should be function")]
        string GetFileContent();
    }
}
