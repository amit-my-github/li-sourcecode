using LI.BusinessLayer.Content.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Content;
using LI.Core.Common.Constants.Library;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Internal content XML file generator
    /// </summary>
    public static class InternalContentXmlGenerator
    {
        #region Methods

        /// <summary>
        /// Provides the specified internal content request.
        /// </summary>
        /// <param name="internalContentXmlRequest">The internal content XML request.</param>
        /// <returns>
        /// Return XML string
        /// </returns>
        public static string Generate(InternalContentXmlRequest internalContentXmlRequest)
        {
            var xml = string.Empty;
            if (internalContentXmlRequest != null)
            {
                xml = ConvertToXml(GenerateXml(internalContentXmlRequest));
            }
            return xml;
        }

        /// <summary>
        /// Generates the XML.
        /// </summary>
        /// <param name="internalContentXmlRequest">The internal content XML request.</param>
        /// <returns>
        /// Return XML string
        /// </returns>
        private static XElement GenerateXml(InternalContentXmlRequest internalContentXmlRequest)
        {
            var batchNode = new XElement(InternalContentXmlField.Batch);
            var recordNode = GetDocumentRecordNode(internalContentXmlRequest);
            batchNode.Add(recordNode);
            return batchNode;
        }

        /// <summary>
        /// Gets the document record node.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return record XML node</returns>
        private static XElement GetDocumentRecordNode(InternalContentXmlRequest request)
        {
            var recordNode = new XElement(InternalContentXmlField.Record);
            recordNode.Add(new XElement(InternalContentXmlField.CompanyId, new XCData(request.CompanyId.ToString(CultureInfo.InvariantCulture))));
            recordNode.Add(new XElement(InternalContentXmlField.UserId, new XCData(request.UserId.ToString(CultureInfo.InvariantCulture))));
            recordNode.Add(new XElement(InternalContentXmlField.CompanyName, GetData(request.CompanyName)));
            recordNode.Add(new XElement(InternalContentXmlField.UserEmail, GetData(request.UserEmailAddress)));
            recordNode.Add(new XElement(InternalContentXmlField.Action, GetData(request.Action)));
            recordNode.Add(new XElement(InternalContentXmlField.AccessCode, GetData(request.AccessCode)));
            recordNode.Add(new XElement(InternalContentXmlField.UuId, GetData(request.UniqueId)));
            if (string.Equals(request.Action, LibraryCatalogOperation.Update, StringComparison.OrdinalIgnoreCase))
            {
                recordNode.Add(new XElement(InternalContentXmlField.DocumentId, GetData(request.DocumentId)));
            }
            recordNode.Add(new XElement(InternalContentXmlField.DocumentTitle, GetData(request.Title)));
            recordNode.Add(new XElement(InternalContentXmlField.DocumentType, GetData(request.DocumentType)));
            recordNode.Add(new XElement(InternalContentXmlField.DocumentSubtype, GetData(request.Topic)));
            recordNode.Add(new XElement(InternalContentXmlField.PublicationDate, GetData(request.PublicationDate)));
            recordNode.Add(new XElement(InternalContentXmlField.EnactmentDate, GetData(request.EnactmentDate)));
            AddAuthorsXml(recordNode, request.Authors);
            AddLawAreasXml(recordNode, request.LawAreas);
            AddKeywordsXml(recordNode, request.Keywords);
            recordNode.Add(new XElement(InternalContentXmlField.SearchTerms, GetData(request.Text)));
            recordNode.Add(new XElement(InternalContentXmlField.LawName, GetData(request.LawName)));
            recordNode.Add(new XElement(InternalContentXmlField.Ecli, GetData(request.SearchNumber)));
            recordNode.Add(new XElement(InternalContentXmlField.IssuingInstitution, GetData(request.Institution)));
            recordNode.Add(new XElement(InternalContentXmlField.FileLocation, GetData(request.FileLocation)));
            return recordNode;
        }

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>Return XCData element</returns>
        private static XCData GetData(string data)
        {
            return !string.IsNullOrWhiteSpace(data) ? new XCData(data) : null;
        }

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>Return XCData element</returns>
        private static XCData GetData(DateTime? data)
        {
            return data.HasValue ? new XCData(data.Value.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture)) : null;
        }

        /// <summary>
        /// Converts to XML.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// Returns XML string
        /// </returns>
        private static string ConvertToXml(XElement node)
        {
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + node.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Adds the authors XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        /// <param name="authors">The authors.</param>
        private static void AddAuthorsXml(XElement recordNode, ICollection<string> authors)
        {
            var authorsNode = new XElement(InternalContentXmlField.Authors);
            if (authors != null && authors.Count > 0)
            {
                foreach (var author in authors)
                {
                    authorsNode.Add(new XElement(InternalContentXmlField.Author, new XCData(author)));
                }
            }
            recordNode.Add(authorsNode);
        }

        /// <summary>
        /// Adds the law areas XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        /// <param name="lawAreas">The law areas.</param>
        private static void AddLawAreasXml(XElement recordNode, ICollection<string> lawAreas)
        {
            var lawAreasNode = new XElement(InternalContentXmlField.LawAreas);
            if (lawAreas != null && lawAreas.Count > 0)
            {
                foreach (var lawArea in lawAreas)
                {
                    lawAreasNode.Add(new XElement(InternalContentXmlField.LawArea, new XCData(lawArea)));
                }
            }
            recordNode.Add(lawAreasNode);
        }

        /// <summary>
        /// Adds the keywords XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        /// <param name="keywords">The keywords.</param>
        private static void AddKeywordsXml(XElement recordNode, ICollection<string> keywords)
        {
            var keywordsNode = new XElement(InternalContentXmlField.Keywords);
            if (keywords != null && keywords.Count > 0)
            {
                foreach (var keyword in keywords)
                {
                    keywordsNode.Add(new XElement(InternalContentXmlField.Keyword, new XCData(keyword)));
                }
            }
            recordNode.Add(keywordsNode);
        }

        #endregion
    }
}