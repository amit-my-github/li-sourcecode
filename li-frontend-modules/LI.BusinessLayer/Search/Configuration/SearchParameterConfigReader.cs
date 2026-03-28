using LI.Core.Extensions;
using LI.Core.IO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Search parameter configuration reader class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISearchParameterConfigReader" />
    public class SearchParameterConfigReader : BusinessBase, ISearchParameterConfigReader
    {
        #region Member variables

        /// <summary>
        /// The default configuration
        /// </summary>
        public const string DefaultConfig = "_DEFAULT_";

        /// <summary>
        /// The file name
        /// </summary>
        private const string FileName = "SearchParameters.xml";

        /// <summary>
        /// The placeholders XML tag
        /// </summary>
        private const string PlaceholdersXmlTag = "placeholders";

        /// <summary>
        /// The include XML tag
        /// </summary>
        private const string IncludeXmlTag = "include";

        /// <summary>
        /// The parameter XML tag
        /// </summary>
        private const string ParameterXmlTag = "parameter";

        /// <summary>
        /// The search placeholders XML tag
        /// </summary>
        private const string SearchPlaceholdersXmlTag = "searchPlaceholders";

        /// <summary>
        /// The placeholder XML tag
        /// </summary>
        private const string PlaceholderXmlTag = "placeholder";

        /// <summary>
        /// The query constructor XML tag
        /// </summary>
        private const string QueryConstructorXmlTag = "queryConstructor";

        /// <summary>
        /// The query parameter XML tag
        /// </summary>
        private const string QueryParameterXmlTag = "queryParameter";

        /// <summary>
        /// The highlight parameter tag
        /// </summary>
        private const string HighlightParameterTag = "highlightParameter";

        /// <summary>
        /// The name attribute
        /// </summary>
        private const string NameAttribute = "name";

        /// <summary>
        /// The value attribute
        /// </summary>
        private const string ValueAttribute = "value";

        /// <summary>
        /// The function attribute
        /// </summary>
        private const string FunctionAttribute = "function";

        /// <summary>
        /// The escape attribute
        /// </summary>
        private const string EscapeAttribute = "escape";

        /// <summary>
        /// The language attribute
        /// </summary>
        private const string LanguageAttribute = "lang";

        /// <summary>
        /// The multiple space regex
        /// </summary>
        private const string MultipleSpaceRegex = @"\s+";

        /// <summary>
        /// The spellcheck parameter tag
        /// </summary>
        private const string SpellcheckParameterTag = "spellcheckParameter";

        /// <summary>
        /// The more like this paramter tag
        /// </summary>
        private const string MoreLikeThisParamterTag = "moreLikeThisParameter";

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The directory information wrapper
        /// </summary>
        private readonly IDirectoryInfoWrapper _directoryInfoWrapper;

        /// <summary>
        /// The placeholder provider
        /// </summary>
        private readonly IPlaceholderProvider _placeholderProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchParameterConfigReader" /> class.
        /// </summary>
        /// <param name="fileWrapper">The file wrapper.</param>
        /// <param name="directoryWrapper">The directory wrapper.</param>
        /// <param name="directoryInfoWrapper">The directory information wrapper.</param>
        /// <param name="placeholderProvider">The placeholder provider.</param>
        public SearchParameterConfigReader(IFileWrapper fileWrapper, IDirectoryWrapper directoryWrapper, IDirectoryInfoWrapper directoryInfoWrapper, IPlaceholderProvider placeholderProvider)
        {
            _fileWrapper = fileWrapper;
            _directoryWrapper = directoryWrapper;
            _directoryInfoWrapper = directoryInfoWrapper;
            _placeholderProvider = placeholderProvider;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Reads this instance.
        /// </summary>
        /// <returns>
        /// Returns list of config data
        /// </returns>
        public IDictionary<string, SearchParameterData> Read()
        {
            var configs = new Dictionary<string, SearchParameterData>(StringComparer.OrdinalIgnoreCase);
            var basePath = string.Format(CultureInfo.InvariantCulture, "{0}\\Config\\", AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'));
            if (_directoryWrapper.Exists(basePath))
            {
                var data = ReadConfigFile(basePath);
                if (data != null)
                {
                    configs.Add(DefaultConfig, data);
                }
                _directoryInfoWrapper.SetDirectoryInfo(basePath);
                var dirs = _directoryInfoWrapper.GetDirectories().Where(d => d.DirectoryInfo.Name.StartsWith(LI.Configuration.ApplicationServer.CommonFunctions.WebsiteFolderPrefix, StringComparison.OrdinalIgnoreCase)).Select(d => Regex.Replace(d.Name, LI.Configuration.ApplicationServer.CommonFunctions.WebsiteFolderPrefix, string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60))).ToList();
                if (dirs.Count > 0)
                {
                    foreach (var dir in dirs)
                    {
                        data = ReadConfigFile(basePath + LI.Configuration.ApplicationServer.CommonFunctions.GetWebsiteDirectoryName(dir) + "\\");
                        if (data != null)
                        {
                            configs.Add(dir, data);
                        }
                    }
                }
            }
            return configs;
        }

        /// <summary>
        /// Reads the configuration file.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>Returns configuration file</returns>
        private SearchParameterData ReadConfigFile(string path)
        {
            SearchParameterData data = null;
            var configFile = path + FileName;
            var xmlDocument = _fileWrapper.ReadXml(configFile);
            if (xmlDocument != null)
            {
                var externalPlaceholders = GetExternalPlaceholders(path, xmlDocument);
                var parameters = GetParameters(xmlDocument, externalPlaceholders);
                var searchPlaceholders = GetSearchPlaceholders(xmlDocument);
                var queryParameters = GetQueryParameters(xmlDocument, searchPlaceholders, QueryParameterXmlTag);
                var highlightParameters = GetQueryParameters(xmlDocument, searchPlaceholders, HighlightParameterTag);
                var spellcheckParameters = GetQueryParameters(xmlDocument, searchPlaceholders, SpellcheckParameterTag);
                var moreLikeThisParamters = GetQueryParameters(xmlDocument, searchPlaceholders, MoreLikeThisParamterTag);

                data = new SearchParameterData();
                data.Parameters.AddRange(parameters);
                data.QueryParameters.AddRange(queryParameters);
                data.HighlightParameters.AddRange(highlightParameters);
                data.SpellcheckParameters.AddRange(spellcheckParameters);
                data.MoreLikeThisParameters.AddRange(moreLikeThisParamters);
            }
            return data;
        }

        /// <summary>
        /// Gets the external placeholders.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <param name="xmlDocument">The XML document.</param>
        /// <returns>Returns placeholders</returns>
        private IDictionary<string, string> GetExternalPlaceholders(string path, XContainer xmlDocument)
        {
            List<string> placeholderFiles = null;
            var placeholdersTag = xmlDocument.Descendants(PlaceholdersXmlTag).Select(t => t).FirstOrDefault();
            if (placeholdersTag != null)
            {
                placeholderFiles = placeholdersTag.Descendants(IncludeXmlTag).Where(t => !string.IsNullOrWhiteSpace(t.Value)).Select(t =>
                {
                    var value = t.Value.Trim();
                    return Path.IsPathRooted(value) ? value : Path.GetFullPath(path + value);
                }).ToList();
            }
            return _placeholderProvider.GetPlaceholder(placeholderFiles);
        }

        /// <summary>
        /// Gets the parameters.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="externalPlaceholders">The external placeholders.</param>
        /// <returns>
        /// Returns parameters
        /// </returns>
        private static IDictionary<string, string> GetParameters(XContainer xmlDocument, IDictionary<string, string> externalPlaceholders)
        {
            var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var parameterTags = xmlDocument.Descendants(ParameterXmlTag).Where(p => p.HasAttributes).Select(p =>
            {
                var nameAttribute = p.Attribute(NameAttribute);
                var valueAttribute = p.Attribute(ValueAttribute);
                return nameAttribute != null ? new { Key = nameAttribute.Value.Trim(), Value = valueAttribute?.Value ?? p.Value } : null;
            }).ToList();
            if (parameterTags.Count > 0)
            {
                foreach (var tag in parameterTags.Where(tag => tag != null))
                {
                    parameters.Add(tag.Key, LI.Configuration.ApplicationServer.CommonFunctions.ReplacePlaceholder(tag.Value, externalPlaceholders as Dictionary<string, string>, null));
                }
            }
            return parameters;
        }

        /// <summary>
        /// Gets the query parameters.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="placeholders">The placeholders.</param>
        /// <param name="xmlTag">The XML tag.</param>
        /// <returns>
        /// Returns query parameters
        /// </returns>
        private static ICollection<QueryParameterV2> GetQueryParameters(XContainer xmlDocument, IDictionary<string, string> placeholders, string xmlTag)
        {
            var parameters = new List<QueryParameterV2>();
            var queryConstructorTag = xmlDocument.Descendants(QueryConstructorXmlTag).Select(t => t).FirstOrDefault();
            var parameterTags = queryConstructorTag?.Descendants(xmlTag).Where(p => p.HasAttributes).Select(p =>
            {
                var nameAttribute = p.Attribute(NameAttribute);
                var valueAttribute = p.Attribute(ValueAttribute);
                var functionAttribute = p.Attribute(FunctionAttribute);
                var escapeAttribute = p.Attribute(EscapeAttribute);
                var languageAttribute = p.Attribute(LanguageAttribute);
                return nameAttribute != null ? new
                {
                    Key = nameAttribute.Value.Trim(),
                    Value = valueAttribute?.Value ?? p.Value,
                    Function = functionAttribute?.Value.Trim(),
                    Escape = escapeAttribute != null && string.Equals(escapeAttribute.Value, true.ToString(), StringComparison.OrdinalIgnoreCase),
                    Languages = languageAttribute != null && !string.IsNullOrWhiteSpace(languageAttribute.Value) ? languageAttribute.Value.Trim().Split(new[]{ ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList() : new List<string>()
                } : null;
            }).ToList();
            if (parameterTags?.Count > 0)
            {
                foreach (var parameterTag in parameterTags)
                {
                    var queryParameter = new QueryParameterV2 {Name = parameterTag.Key, Value = parameterTag.Value, Function = parameterTag.Function, Escape = parameterTag.Escape};
                    queryParameter.Languages.AddRange(parameterTag.Languages);
                    parameters.Add(GetQueryParameter(queryParameter, placeholders));
                }
            }
            return parameters;
        }

        /// <summary>
        /// Gets the search placeholders.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <returns>Returns search placeholders</returns>
        private static IDictionary<string, string> GetSearchPlaceholders(XContainer xmlDocument)
        {
            Dictionary<string, string> placeholders = null;
            var searchPlaceholdersTag = xmlDocument.Descendants(SearchPlaceholdersXmlTag).Select(t => t).FirstOrDefault();
            if (searchPlaceholdersTag != null)
            {
                placeholders = searchPlaceholdersTag.Descendants(PlaceholderXmlTag).Where(p => p.HasAttributes).Select(p =>
                {
                    var nameAttribute = p.Attribute(NameAttribute);
                    var valueAttribute = p.Attribute(ValueAttribute);
                    return new KeyValuePair<string, string>(nameAttribute?.Value.Trim(), valueAttribute?.Value ?? p.Value);
                }).Where(x => !string.IsNullOrWhiteSpace(x.Key)).ToDictionary(x => x.Key, y => y.Value);
            }
            return placeholders;
        }

        /// <summary>
        /// Gets the query parameter.
        /// </summary>
        /// <param name="parameter">The parameter.</param>
        /// <param name="placeholders">The placeholders.</param>
        /// <returns>
        /// Returns query parameter
        /// </returns>
        private static QueryParameterV2 GetQueryParameter(QueryParameterV2 parameter, IDictionary<string, string> placeholders)
        {
            if (parameter != null)
            {
                if (placeholders != null)
                {
                    parameter.Value = LI.Configuration.ApplicationServer.CommonFunctions.ReplacePlaceholder(parameter.Value, placeholders as Dictionary<string, string>, null);
                }
                parameter.Value = Regex.Replace(parameter.Value, MultipleSpaceRegex, " ", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)).Trim();
            }
            return parameter;
        }

        #endregion
    }
}
