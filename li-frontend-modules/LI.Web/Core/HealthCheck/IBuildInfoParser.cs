namespace LI.Web.Core.HealthCheck
{
    /// <summary>
    /// Interface for build information parser
    /// </summary>
    public interface IBuildInfoParser
    {
        /// <summary>
        /// Gets the build number.
        /// </summary>
        /// <returns>
        /// Return build number
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetBuildNumber();
    }
}
