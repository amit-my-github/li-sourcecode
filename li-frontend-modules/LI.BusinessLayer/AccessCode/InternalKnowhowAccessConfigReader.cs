using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.Core.Extensions;
using LI.Core.IO;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Internal knowhow access configuration reader class
    /// </summary>
    public class InternalKnowhowAccessConfigReader : BusinessBase, IInternalKnowhowAccessConfigReader
    {
        #region Member variables

        /// <summary>
        /// The configuration base directory
        /// </summary>
        private const string ConfigBaseDirectory = "CompanyConfig";

        /// <summary>
        /// The configuration file name
        /// </summary>
        private const string ConfigFileName = "{0}_InternalAccess.xml";

        /// <summary>
        /// The lock
        /// </summary>
        private static readonly ReaderWriterLockSlim Lock = new ReaderWriterLockSlim();

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The internal knowhow access configuration cache
        /// </summary>
        private readonly IInternalKnowhowAccessConfigCache _internalKnowhowAccessConfigCache;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalKnowhowAccessConfigReader"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="directoryWrapper">The directory wrapper.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        /// <param name="internalKnowhowAccessConfigCache">The internal knowhow access configuration cache.</param>
        public InternalKnowhowAccessConfigReader(string subSiteCode, IDirectoryWrapper directoryWrapper, IFileWrapper fileWrapper, IInternalKnowhowAccessConfigCache internalKnowhowAccessConfigCache)
        {
            _directoryWrapper = directoryWrapper;
            _fileWrapper = fileWrapper;
            _internalKnowhowAccessConfigCache = internalKnowhowAccessConfigCache;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Internal knowhow access data
        /// </returns>
        public InternalKnowhowAccessCache GetConfiguration(int companyId)
        {
            Lock.EnterUpgradeableReadLock();
            try
            {
                var internalKnowhowAccessData = _internalKnowhowAccessConfigCache.GetCache(companyId);
                if (internalKnowhowAccessData == null)
                {
                    Lock.EnterWriteLock();
                    try
                    {
                        internalKnowhowAccessData = ParseConfiguration(companyId);
                        if (internalKnowhowAccessData != null)
                        {
                            _internalKnowhowAccessConfigCache.PutCache(internalKnowhowAccessData, companyId);
                        }
                    }
                    finally
                    {
                        Lock.ExitWriteLock();
                    }
                }
                return internalKnowhowAccessData;
            }
            finally
            {
                Lock.ExitUpgradeableReadLock();
            }
        }

        /// <summary>
        /// Parses the configuration.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Internal knowhow access data
        /// </returns>
        private InternalKnowhowAccessCache ParseConfiguration(int companyId)
        {
            InternalKnowhowAccessCache internalKnowhowAccessData = null;
            var configBasePath = GetConfigBasePath();
            if (_directoryWrapper.Exists(configBasePath))
            {
                var configFile = configBasePath + string.Format(CultureInfo.InvariantCulture, ConfigFileName, companyId);
                var xmlDoc = _fileWrapper.ReadXml(configFile);
                if (xmlDoc != null && xmlDoc.Root != null)
                {
                    var companyIdFromXml = 0;
                    var companyName = string.Empty;
                    if (xmlDoc.Root.HasAttributes && xmlDoc.Root.Attribute(InternalKnowhowAccessConfigXmlAttribute.CompanyId) != null && !string.IsNullOrWhiteSpace(xmlDoc.Root.Attribute(InternalKnowhowAccessConfigXmlAttribute.CompanyId).Value) && int.TryParse(xmlDoc.Root.Attribute(InternalKnowhowAccessConfigXmlAttribute.CompanyId).Value.Trim(), out companyIdFromXml) && xmlDoc.Root.Attribute(InternalKnowhowAccessConfigXmlAttribute.CompanyName) != null && !string.IsNullOrWhiteSpace(xmlDoc.Root.Attribute(InternalKnowhowAccessConfigXmlAttribute.CompanyName).Value))
                    {
                        companyName = xmlDoc.Root.Attribute(InternalKnowhowAccessConfigXmlAttribute.CompanyName).Value.Trim();
                    }
                    if (companyId == companyIdFromXml)
                    {
                        internalKnowhowAccessData = new InternalKnowhowAccessCache
                            {
                                CompanyId = companyIdFromXml,
                                CompanyName = companyName,
                                AccessCodes = new List<InternalKnowhowAccessCode>()
                            };
                        var accessCodes = GetInternalKnowhowAccessCodes(xmlDoc);
                        internalKnowhowAccessData.AccessCodes.AddRange(accessCodes);
                    }
                }
            }
            return internalKnowhowAccessData;
        }

        /// <summary>
        /// Gets the internal knowhow access codes.
        /// </summary>
        /// <param name="configXml">The configuration XML.</param>
        /// <returns>
        /// Returns internal knowhow access codes
        /// </returns>
        private static ICollection<InternalKnowhowAccessCode> GetInternalKnowhowAccessCodes(XDocument configXml)
        {
            var accessCodes = new List<InternalKnowhowAccessCode>();
            var accessCodeTags = configXml.Descendants(InternalKnowhowAccessConfigXmlTag.AccessCode).ToList();
            if (accessCodeTags.Count > 0)
            {
                foreach (var accessCodeTag in accessCodeTags)
                {
                    if (accessCodeTag.HasAttributes && accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Code) != null && !string.IsNullOrWhiteSpace(accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Code).Value))
                    {
                        var accessCodeItem = new InternalKnowhowAccessCode
                            {
                                AccessCode = accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Code).Value.Trim(),
                                AllowFilters = new List<InternalKnowhowAccessFilter>()
                            };
                        if (accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Allow) != null && !string.IsNullOrWhiteSpace(accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Allow).Value))
                        {
                            accessCodeItem.AllowType = accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Allow).Value.Trim();
                        }
                        if (accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Site) != null && !string.IsNullOrWhiteSpace(accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Site).Value))
                        {
                            accessCodeItem.SubSiteCodes = accessCodeTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Site).Value.Trim().ToUniqueList(",") as List<string>;
                        }
                        var allowTags = accessCodeTag.Descendants(InternalKnowhowAccessConfigXmlTag.Allow).ToList();
                        if (allowTags.Count > 0)
                        {
                            foreach (var allowTag in allowTags)
                            {
                                if (allowTag.HasAttributes && allowTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Attribute) != null && !string.IsNullOrWhiteSpace(allowTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Attribute).Value) && allowTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Value) != null)
                                {
                                    accessCodeItem.AllowFilters.Add(new InternalKnowhowAccessFilter
                                        {
                                            Attribute = allowTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Attribute).Value.Trim(),
                                            Value = allowTag.Attribute(InternalKnowhowAccessConfigXmlAttribute.Value).Value
                                        });
                                }
                            }
                        }
                        accessCodes.Add(accessCodeItem);
                    }
                }
            }
            return accessCodes;
        }

        /// <summary>
        /// Gets the configuration base path.
        /// </summary>
        /// <returns>
        /// Returns configuration base path
        /// </returns>
        private static string GetConfigBasePath()
        {
            return AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\') + "\\Config\\" + ConfigBaseDirectory + "\\";
        }

        #endregion

    }
}
