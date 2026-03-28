using LI.Core.IO;
using System;

namespace LI.WebApi.Core.HealthCheck
{
    /// <summary>
    /// Build information reader class
    /// </summary>
    /// <seealso cref="IBuildInfoReader" />
    public class BuildInfoReader : IBuildInfoReader
    {
        #region Member variables

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildInfoReader"/> class.
        /// </summary>
        public BuildInfoReader(IFileWrapper fileWrapper)
        {
            _fileWrapper = fileWrapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content of the file.
        /// </summary>
        /// <returns>
        /// Return content of the file.
        /// </returns>
        public string GetFileContent()
        {
            var buildInfoFilePath = AppDomain.CurrentDomain.BaseDirectory.TrimEnd("\\".ToCharArray()) + "\\" + "build.txt";
            if (_fileWrapper.Exists(buildInfoFilePath))
            {
                return _fileWrapper.ReadAllText(buildInfoFilePath);
            }
            return string.Empty;
        }

        #endregion
    }
}