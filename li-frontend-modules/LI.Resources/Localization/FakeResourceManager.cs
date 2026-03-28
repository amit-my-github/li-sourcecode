using LI.Resources.Localization.Core;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace LI.Resources.Localization
{
    /// <summary>
    /// Fake resource manager class
    /// </summary>
    /// <seealso cref="IResourceManager" />
    [ExcludeFromCodeCoverage]
    public class FakeResourceManager : IResourceManager
    {
        #region Member variables

        /// <summary>
        /// The resources
        /// </summary>
        private static Dictionary<string, Dictionary<string, string>> _resources;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the file name suffix.
        /// </summary>
        /// <value>
        /// The file name suffix.
        /// </value>
        public string FileNameSuffix { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the resource.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="cultureInfo">The culture information.</param>
        /// <returns>
        /// Returns resource
        /// </returns>
        public string GetResource(string key, CultureInfo cultureInfo)
        {
            return FileNameSuffix != null && _resources != null && _resources.ContainsKey(FileNameSuffix) && _resources[FileNameSuffix].ContainsKey(key) ? _resources[FileNameSuffix][key] : key;
        }

        /// <summary>
        /// Clears this instance.
        /// </summary>
        public void Clear()
        {
            //do nothing
        }

        /// <summary>
        /// Initializes the resources.
        /// </summary>
        /// <returns>Returns resources</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static void InitializeResources(Dictionary<string, Dictionary<string, string>> resources)
        {
            _resources = resources;
        }

        #endregion
    }
}
