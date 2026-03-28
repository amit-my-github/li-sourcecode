using LI.Core.IO;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace LI.LibraryCatalogImporter.Mapping
{
    /// <summary>
    /// Custom Mapping Reader Class.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class CustomMappingReader
    {
        #region Properties

        /// <summary>
        /// The file wrapper
        /// </summary>
        private static readonly IFileWrapper FileWrapper = new FileWrapper();

        #endregion
        
        #region Methods

        /// <summary>
        /// Reads from json.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns>
        /// Returns in-memory readonly json objects.
        /// </returns>
        public static T ReadFromJson<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"{Path.GetFileName(filePath)} file does not exist!");
            }
            var json = FileWrapper.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<T>(json);
        }

        #endregion
    }
}
