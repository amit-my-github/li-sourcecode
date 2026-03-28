using LI.BusinessLayer.Library.Request;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using System;
using System.Globalization;
using System.Xml.Linq;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library catalog XML generator class
    /// </summary>
    public static class LibraryCatalogXmlGenerator
    {
        #region Methods

        /// <summary>
        /// Generates the specified library catalog information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns xml
        /// </returns>
        public static string Generate(LibraryCatalogUploadRequest request)
        {
            var xml = string.Empty;
            if (request != null)
            {
                xml = ConvertToXml(GenerateXml(request));
            }
            return xml;
        }

        /// <summary>
        /// Generates the XML.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns xml
        /// </returns>
        private static XElement GenerateXml(LibraryCatalogUploadRequest request)
        {
            var recordsNode = new XElement(LibraryCatalogXmlField.Records);
            recordsNode.Add(GetRecordXml(request));
            var batchNode = new XElement(LibraryCatalogXmlField.Batch);
            batchNode.Add(recordsNode);
            return batchNode;
        }

        /// <summary>
        /// Gets the record XML.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns record XML
        /// </returns>
        private static object GetRecordXml(LibraryCatalogUploadRequest request)
        {
            var recordNode = new XElement(LibraryCatalogXmlField.Record);
            recordNode.Add(new XElement(LibraryCatalogXmlField.UploadBatchId, new XCData(request.CatalogId.ToString(CultureInfo.InvariantCulture))));
            recordNode.Add(new XElement(LibraryCatalogXmlField.CompanyId, new XCData(request.CompanyId.ToString(CultureInfo.InvariantCulture))));
            recordNode.Add(new XElement(LibraryCatalogXmlField.UserId, new XCData(request.UserId.ToString(CultureInfo.InvariantCulture))));
            recordNode.Add(new XElement(LibraryCatalogXmlField.CompanyName, new XCData(request.CompanyName)));
            recordNode.Add(new XElement(LibraryCatalogXmlField.UserEmail, new XCData(request.UserEmail)));
            recordNode.Add(new XElement(LibraryCatalogXmlField.Action, new XCData(request.Action)));
            recordNode.Add(new XElement(LibraryCatalogXmlField.AccessCode, new XCData(request.AccessCode)));
            recordNode.Add(new XElement(LibraryCatalogXmlField.UuId, new XCData(request.UniqueId)));
            if (string.Equals(request.Action, LibraryCatalogOperation.Update, StringComparison.OrdinalIgnoreCase))
            {
                recordNode.Add(new XElement(LibraryCatalogXmlField.DocumentId, new XCData(request.DocumentId)));
            }
            recordNode.Add(new XElement(LibraryCatalogXmlField.Title, new XCData(request.Title)));
            recordNode.Add(new XElement(LibraryCatalogXmlField.DocumentType, new XCData(request.DocumentType)));
            recordNode.Add(new XElement(LibraryCatalogXmlField.SourceType, new XCData(SourceType.Internal)));
            recordNode.Add(new XElement(LibraryCatalogXmlField.PublicationDate, request.PublicationDate.HasValue ? new XCData(request.PublicationDate.Value.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture)) : null));
            recordNode.Add(new XElement(LibraryCatalogXmlField.EnactmentDate));
            recordNode.Add(new XElement(LibraryCatalogXmlField.Url, new XCData(request.Url)));
            AddAuthorsXml(recordNode, request);
            recordNode.Add(new XElement(LibraryCatalogXmlField.Edition, !string.IsNullOrWhiteSpace(request.Edition) ? new XCData(request.Edition) : null));
            recordNode.Add(new XElement(LibraryCatalogXmlField.Isbn, !string.IsNullOrWhiteSpace(request.Isbn) ? new XCData(request.Isbn) : null));
            recordNode.Add(new XElement(LibraryCatalogXmlField.Publisher, new XCData(request.Publisher)));
            recordNode.Add(new XElement(LibraryCatalogXmlField.Summary, !string.IsNullOrWhiteSpace(request.Summary) ? new XCData(request.Summary) : null));
            recordNode.Add(new XElement(LibraryCatalogXmlField.SeriesName, !string.IsNullOrWhiteSpace(request.SeriesName) ? new XCData(request.SeriesName) : null));
            recordNode.Add(new XElement(LibraryCatalogXmlField.IssueYear, request.IssueYear.HasValue ? new XCData(request.IssueYear.Value.ToString(CultureInfo.InvariantCulture)) : null));
            recordNode.Add(new XElement(LibraryCatalogXmlField.PublicationNumber, !string.IsNullOrWhiteSpace(request.PublicationNumber) ? new XCData(request.PublicationNumber) : null));
            AddKeywordsXml(recordNode, request);
            AddLawAreaXml(recordNode, request);
            AddTopicXml(recordNode, request);
            recordNode.Add(new XElement(LibraryCatalogXmlField.SearchTerms, !string.IsNullOrWhiteSpace(request.SearchTerms) ? new XCData(request.SearchTerms) : null));
            recordNode.Add(new XElement(LibraryCatalogXmlField.FileLocation, !string.IsNullOrWhiteSpace(request.FileLocation) ? new XCData(request.FileLocation) : null));
            recordNode.Add(new XElement(LibraryCatalogXmlField.BookCode, !string.IsNullOrWhiteSpace(request.BookCode) ? new XCData(request.BookCode) : null));
            return recordNode;
        }

        /// <summary>
        /// Gets the topic XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        /// <param name="request">The request.</param>
        private static void AddTopicXml(XElement recordNode, LibraryCatalogUploadRequest request)
        {
            var topicsNode = new XElement(LibraryCatalogXmlField.Topics);
            if (request.Topics != null && request.Topics.Count > 0)
            {
                foreach (var topic in request.Topics)
                {
                    topicsNode.Add(new XElement(LibraryCatalogXmlField.Topic, new XCData(topic)));
                }
            }
            recordNode.Add(topicsNode);
        }

        /// <summary>
        /// Adds the law area XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        /// <param name="request">The request.</param>
        private static void AddLawAreaXml(XElement recordNode, LibraryCatalogUploadRequest request)
        {
            var lawAreasNode = new XElement(LibraryCatalogXmlField.LawAreas);
            if (request.LawAreas != null && request.LawAreas.Count > 0)
            {
                foreach (var lawArea in request.LawAreas)
                {
                    lawAreasNode.Add(new XElement(LibraryCatalogXmlField.LawArea, new XCData(lawArea)));
                }
            }
            recordNode.Add(lawAreasNode);
        }

        /// <summary>
        /// Adds the keywords XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        /// <param name="request">The request.</param>
        private static void AddKeywordsXml(XElement recordNode, LibraryCatalogUploadRequest request)
        {
            if (request.Keywords.Count > 0)
            {
                var keywordsNode = new XElement(LibraryCatalogXmlField.Keywords);
                foreach (var keyword in request.Keywords)
                {
                    keywordsNode.Add(new XElement(LibraryCatalogXmlField.Keyword, new XCData(keyword)));
                }
                recordNode.Add(keywordsNode);
            }
            else
            {
                recordNode.Add(new XElement(LibraryCatalogXmlField.Keywords));
            }
        }

        /// <summary>
        /// Adds the authors XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        /// <param name="request">The request.</param>
        private static void AddAuthorsXml(XElement recordNode, LibraryCatalogUploadRequest request)
        {
            if (request.Authors != null && request.Authors.Count > 0)
            {
                var authorsNode = new XElement(LibraryCatalogXmlField.Authors);
                foreach (var author in request.Authors)
                {
                    authorsNode.Add(new XElement(LibraryCatalogXmlField.Author, new XCData(author)));
                }
                recordNode.Add(authorsNode);
            }
            else
            {
                recordNode.Add(new XElement(LibraryCatalogXmlField.Authors));
            }
        }
        
        /// <summary>
        /// Converts to XML.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        private static string ConvertToXml(XElement node)
        {
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + node.ToString(SaveOptions.DisableFormatting);
        }

        #endregion
    }
}