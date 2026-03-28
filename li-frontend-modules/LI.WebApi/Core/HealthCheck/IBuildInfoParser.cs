namespace LI.WebApi.Core.HealthCheck
{
    /// <summary>
    /// Interface for the build information parser.
    /// </summary>
    public interface IBuildInfoParser
    {
        #region Methods

        /// <summary>
        /// Gets the build number.
        /// </summary>
        /// <returns>
        /// Return build number
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetBuildNumber();

        #endregion
    }
}