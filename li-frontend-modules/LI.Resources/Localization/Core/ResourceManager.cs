using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using static System.FormattableString;

namespace LI.Resources.Localization.Core
{
    /// <summary>
    /// Resource manager class
    /// </summary>
    /// <seealso cref="IResourceManager" />
    public class ResourceManager : IResourceManager
    {
        #region Member variables

        /// <summary>
        /// The lock slim
        /// </summary>
        private static readonly ReaderWriterLockSlim LockSlim = new ReaderWriterLockSlim();

        /// <summary>
        /// The data
        /// </summary>
        private static readonly Dictionary<string, Dictionary<string, string>> Data = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// The resource reader
        /// </summary>
        private readonly IResourceReader _resourceReader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceManager"/> class.
        /// </summary>
        /// <param name="resourceReader">The resource reader.</param>
        public ResourceManager(IResourceReader resourceReader)
        {
            _resourceReader = resourceReader;
        }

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
            LockSlim.EnterUpgradeableReadLock();
            try
            {
                var cultureCode = cultureInfo?.Name ?? LocalizationConfiguration.DefaultCulture.Name;
                var filePath = GetFilePath(cultureCode);
                var fileKey = GetFileKey(filePath);
                if (!Data.ContainsKey(fileKey))
                {
                    LoadResources(filePath, fileKey);
                }
                if (Data.ContainsKey(fileKey) && Data[fileKey].Count > 0 && Data[fileKey].ContainsKey(key))
                {
                    return Data[fileKey][key];
                }
                else
                {
                    var defaultFilePath = GetFilePath(null);
                    var defaultFileKey = GetFileKey(defaultFilePath);
                    if (!Data.ContainsKey(defaultFileKey))
                    {
                        LoadResources(defaultFilePath, defaultFileKey);
                    }
                    if (Data.ContainsKey(defaultFileKey) && Data[defaultFileKey].Count > 0 && Data[defaultFileKey].ContainsKey(key))
                    {
                        return Data[defaultFileKey][key];
                    }
                    throw new ResourceNotFoundException(Invariant($"Missing resource key: {key}"));
                }
            }
            finally
            {
                LockSlim.ExitUpgradeableReadLock();
            }
        }

        /// <summary>
        /// Clears this instance.
        /// </summary>
        public void Clear()
        {
            Data.Clear();
        }

        /// <summary>
        /// Loads the resources.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="fileKey">The file key.</param>
        private void LoadResources(string filePath, string fileKey)
        {
            LockSlim.EnterWriteLock();
            try
            {
                if (!Data.ContainsKey(fileKey))
                {
                    var resources = _resourceReader.Read(filePath);
                    Data.Add(fileKey, resources as Dictionary<string, string>);
                }
            }
            finally
            {
                LockSlim.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the file path.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>Returns file path</returns>
        private string GetFilePath(string cultureCode)
        {
            var baseDirectory = string.IsNullOrWhiteSpace(LocalizationConfiguration.BaseDirectory) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AppResources") : LocalizationConfiguration.BaseDirectory;
            var file = GetFileName(cultureCode);
            return Path.Combine(baseDirectory, file);
        }

        /// <summary>
        /// Gets the name of the file.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>Returns name of the file</returns>
        private string GetFileName(string cultureCode)
        {
            return string.IsNullOrWhiteSpace(cultureCode) ? Invariant($"{FileNameSuffix ?? "Resources"}.resx") : Invariant($"{FileNameSuffix ?? "Resources"}.{cultureCode}.resx");
        }

        /// <summary>
        /// Gets the file key.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <returns>Returns file key</returns>
        private static string GetFileKey(string filePath)
        {
            using (var md5 = new MD5CryptoServiceProvider())
            {
                return BitConverter.ToString(md5.ComputeHash(new UnicodeEncoding().GetBytes(filePath)));
            }
        }

        #endregion
    }
}
