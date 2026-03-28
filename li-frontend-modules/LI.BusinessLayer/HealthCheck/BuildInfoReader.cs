using System;
using System.Diagnostics.CodeAnalysis;
using LI.Core.IO;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Build information reader class
    /// </summary>
    public class BuildInfoReader : BusinessBase, IBuildInfoReader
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
        /// Return content of file
        /// </returns>
        [ExcludeFromCodeCoverage]
        public string GetFileContent()
        {
            var buildInfoFilePath = AppDomain.CurrentDomain.BaseDirectory.TrimEnd("\\".ToCharArray()) + "\\" + "build.txt";
            return _fileWrapper.Exists(buildInfoFilePath) ? _fileWrapper.ReadAllText(buildInfoFilePath) : string.Empty;
        }

        #endregion
    }
}
