using System;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Build information parser class
    /// </summary>
    public class BuildInfoParser : IBuildInfoParser
    {
        #region Member variables

        /// <summary>
        /// The build information reader interface
        /// </summary>
        private readonly IBuildInfoReader _buildInfoReader;
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildInfoParser"/> class.
        /// </summary>
        /// <param name="buildInfoReader">The build information reader.</param>
        public BuildInfoParser(IBuildInfoReader buildInfoReader)
        {
            _buildInfoReader = buildInfoReader;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the build number.
        /// </summary>
        /// <returns>
        /// Return build number
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public string GetBuildNumber()
        {
            string buildNumber;
            try
            {
                var fileContent = _buildInfoReader.GetFileContent();
                buildNumber = !string.IsNullOrWhiteSpace(fileContent) ? fileContent : Core.Common.Constants.HealthCheck.UnableToRead;
            }
            catch (Exception ex)
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                buildNumber = Core.Common.Constants.HealthCheck.UnableToRead;
            }
            return buildNumber;
        }

        #endregion
    }
}
