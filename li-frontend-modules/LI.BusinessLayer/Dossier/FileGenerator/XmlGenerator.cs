using LI.BusinessLayer.Document;
using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;

namespace LI.BusinessLayer.Dossier.FileGenerator
{
    /// <summary>
    /// XML generator class
    /// </summary>
    [CLSCompliant(false)]
    public class XmlGenerator : BusinessBase, IXmlGenerator
    {
        #region Member variables

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private readonly IDossierPermalink _dossierPermalink;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="XmlGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        public XmlGenerator(string subSiteCode, IDossierPermalink dossierPermalink)
        {
            SubSiteCode = subSiteCode;
            _dossierPermalink = dossierPermalink;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the document.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>
        /// Returns byte array of generated document
        /// </returns>
        public byte[] GenerateDocument(DossierData dossier)
        {
            return dossier != null ? GetDocumentNodes(dossier) : new byte[0];
        }

        /// <summary>
        /// Gets the document nodes.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>
        /// Returns the document in byte array format.
        /// </returns>
        private byte[] GetDocumentNodes(DossierData dossier)
        {
            var xmlDocument = new XmlDocument();
            byte[] xmlBytes;
            using (var output = new MemoryStream())
            {
                xmlDocument.AppendChild(xmlDocument.CreateProcessingInstruction("xml", "version='1.0' encoding='UTF-8'"));
                var root = xmlDocument.CreateElement("Documents");
                var nodeKeys = GetNodeKeys();
                if (string.Equals(DossierType.Citation, dossier.DossierInformation?.DossierType, StringComparison.OrdinalIgnoreCase))
                {
                    nodeKeys.Add(new KeyValuePair<string, string>("HasAccess", "HasAccess"));
                }
                for (var i = 0; i < dossier.Documents.Count; i++)
                {
                    var document = dossier.Documents.ElementAt(i);
                    var element = xmlDocument.CreateElement("Document");
                    SetNodes(document, xmlDocument, element, nodeKeys);
                    root.AppendChild(element);
                }
                xmlDocument.AppendChild(root);
                xmlDocument.Save(output);
                xmlBytes = output.ToArray();
            }
            return xmlBytes;
        }

        /// <summary>
        /// Gets the inner node name.
        /// </summary>
        /// <returns>Returns the inner node name</returns>
        private static string SetInnerNodeName(string key)
        {
            var nodes = GetNestedKeyNames();
            var nodeName = nodes.FirstOrDefault(node => string.Equals(node.Key, key, StringComparison.OrdinalIgnoreCase)).Value;
            return !string.IsNullOrWhiteSpace(nodeName) ? nodeName : null;
        }

        /// <summary>
        /// Gets the nodes.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="element">The element.</param>
        /// <param name="nodeKeys">The node keys.</param>
        private void SetNodes(Model.BusinessModel.SearchV2.Document document, XmlDocument xmlDocument, XmlElement element, IDictionary<string, string> nodeKeys)
        {
            foreach (var nodeKey in nodeKeys)
            {
                SetNodeValue(document, xmlDocument, element, nodeKey);
            }
            SetDossierNoteUrlNode(document, xmlDocument, element);
        }

        /// <summary>
        /// Gets the node value.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="element">The element.</param>
        /// <param name="nodeKey">The node key.</param>
        private void SetNodeValue(Model.BusinessModel.SearchV2.Document document, XmlDocument xmlDocument, XmlElement element, KeyValuePair<string, string> nodeKey)
        {
            var property = document.GetType().GetProperty(nodeKey.Value);
            if (property != null && property.GetValue(document) != null)
            {
                if (property.PropertyType != typeof(ICollection<string>))
                {
                    var propertyValue = property.GetValue(document).ToString();
                    if (string.Equals(property.Name, "Url", StringComparison.OrdinalIgnoreCase))
                    {
                        if (string.Equals(document.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(document.DossierSearchInformation?.NoteUuid))
                        {
                            propertyValue = _dossierPermalink.GetDossierNotePermalink(document.DossierSearchInformation?.NoteUuid);
                        }
                        else
                        {
                            propertyValue = _dossierPermalink.GetDocumentPermalink(propertyValue);
                        }
                    }
                    if (string.Equals(property.Name, "OriginalUrl", StringComparison.OrdinalIgnoreCase) && (!IsShowOriginalUrl(propertyValue) || string.Equals(document.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase) || string.Equals(document.ResultDocumentType, ResultDocumentType.Source, StringComparison.OrdinalIgnoreCase)))
                    {
                        propertyValue = null;
                    }
                    if (!string.IsNullOrWhiteSpace(propertyValue))
                    {
                        var node = xmlDocument.CreateNode(XmlNodeType.Element, nodeKey.Key, string.Empty);
                        node.InnerXml = IsCDataTagRequired(property) && !IsSpecialCaseForNoCDataTag(property) ? xmlDocument.CreateCDataSection(propertyValue).OuterXml : propertyValue;
                        element.AppendChild(node);
                    }
                }
                else if (property.PropertyType == typeof(ICollection<string>))
                {
                    var nodes = xmlDocument.CreateNode(XmlNodeType.Element, nodeKey.Key, string.Empty);
                    var nodeValue = property.GetValue(document) as string[];
                    if (nodeValue != null && nodeValue.Length > 0)
                    {
                        var getInnerNodeKey = SetInnerNodeName(nodeKey.Key);
                        if (!string.IsNullOrWhiteSpace(getInnerNodeKey))
                        {
                            foreach (var value in nodeValue)
                            {
                                if (!string.IsNullOrWhiteSpace(value))
                                {
                                    var nodeLawArea = xmlDocument.CreateNode(XmlNodeType.Element, getInnerNodeKey, string.Empty);
                                    nodeLawArea.InnerXml = xmlDocument.CreateCDataSection(value).OuterXml;
                                    nodes.AppendChild(nodeLawArea);
                                }
                            }
                        }
                    }
                    element.AppendChild(nodes);
                }
            }
        }

        /// <summary>
        /// Determines whether is show original URL.
        /// </summary>
        /// <param name="originalUrl">The original URL.</param>
        /// <returns>
        ///  True, if is show original URL; otherwise false.
        /// </returns>
        private static bool IsShowOriginalUrl(string originalUrl)
        {
            return !DocumentUtility.IsProtectedContentUrl(originalUrl) && !originalUrl.StartsWith("/search", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether C data tag required.
        /// </summary>
        /// <param name="property">The property.</param>
        /// <returns>
        /// True, if C data tag required; otherwise, False.
        /// </returns>
        private static bool IsCDataTagRequired(PropertyInfo property)
        {
            if (property.PropertyType == typeof(int?) || property.PropertyType == typeof(int) || property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Determines whether is special case for no c data tag.
        /// </summary>
        /// <param name="property">The property.</param>
        /// <returns>
        /// True, if is special case for no c data tag; otherwise, false.
        /// </returns>
        private static bool IsSpecialCaseForNoCDataTag(PropertyInfo property)
        {
            if (string.Equals(property.Name, "Id", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Sets the dossier note URL node.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="element">The element.</param>
        private static void SetDossierNoteUrlNode(Model.BusinessModel.SearchV2.Document document, XmlDocument xmlDocument, XmlElement element)
        {
            if (!string.IsNullOrWhiteSpace(document.DossierSearchInformation?.DossierNoteUrl))
            {
                var node = xmlDocument.CreateNode(XmlNodeType.Element, "NoteUrl", string.Empty);
                node.InnerXml = xmlDocument.CreateCDataSection(document.DossierSearchInformation.DossierNoteUrl).OuterXml;
                element.AppendChild(node);
            }
        }

        #endregion

        #region Configuration

        /// <summary>
        /// Gets the node keys.
        /// </summary>
        /// <returns>
        /// Returns the keys to be export in xml
        /// </returns>
        private static IDictionary<string, string> GetNodeKeys()
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"Id", "Id"},
                {"Title", "DisplayTitle"},
                {"Subtitle", "DisplaySubtitle"},
                {"Summary", "Summary"},
                {"Url", "Url"},
                {"OriginalUrl", "OriginalUrl"},
                {"Jurisdiction", "Jurisdiction"},
                {"DocumentType", "DocumentType"},
                {"LawAreas", "LawArea"},
                {"IssuingInstitution", "IssuingInstitution"},
                {"CaseNumber", "CaseNumber"},
                {"IssueNumber", "IssueNumber"},
                {"PublicationNumber", "PublicationNumber"},
                {"PublicationDate", "NumericPublicationDate"},
                {"EnactmentDate", "NumericEnactmentDate"},
                {"DateAdded", "NumericDateAdded"},
                {"Sources", "Sources"}
            };
        }

        /// <summary>
        /// Gets the nested key names.
        /// </summary>
        /// <returns>Returns nested key name in case of multiple values.</returns>
        private static IDictionary<string, string> GetNestedKeyNames()
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"LawAreas", "LawArea"},
                {"Sources", "Source" }
            };
        }

        #endregion

    }
}