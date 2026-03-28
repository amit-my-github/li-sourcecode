using Ganss.Xss;
using LI.Core.Extensions;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser.Data;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.LibraryCatalogImporter.Parser.Bibis.VanTraa
{
    /// <summary>
    /// Bibis van traa worksheet scanner class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Traa")]
    public class BibisVanTraaWorksheetScanner : IWorksheetScanner
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The catalog excel columns
        /// </summary>
        private IDictionary<string, string> _catalogExcelColumns;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BibisVanTraaWorksheetScanner" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public BibisVanTraaWorksheetScanner(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the custom mappings.
        /// </summary>
        /// <value>
        /// The custom mappings.
        /// </value>
        public CustomMapping CustomMappings { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Excel Row Scanner.
        /// </summary>
        /// <param name="worksheets">The worksheets.</param>
        /// <returns>
        /// Returns LibraryCatalog objects list based of excel.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [CLSCompliant(false)]
        public ICollection<LibraryCatalog> RowScanner(ExcelWorksheets worksheets)
        {
            var worksheet = worksheets.FirstOrDefault();
            var libraryCatalogs = new List<LibraryCatalog>();
            if (worksheet != null)
            {
                _logger.FileName = FileName;
                _logger.Info(new LogData { Message = "Row scanning process has been started." });
                Initialize();
                foreach (var firstRowCell in worksheet.Cells[worksheet.Dimension.Start.Row, worksheet.Dimension.Start.Column, 1, worksheet.Dimension.End.Column])
                {
                    if (_catalogExcelColumns.ContainsKey(firstRowCell.Text.Trim().ToLower(CultureInfo.InvariantCulture)))
                    {
                        _catalogExcelColumns[firstRowCell.Text.Trim().ToLower(CultureInfo.InvariantCulture)] = firstRowCell.Address.Substring(0, firstRowCell.Address.Length - 1);
                    }
                }
                for (var excelRow = 2; excelRow <= worksheet.Dimension.End.Row; excelRow++)
                {
                    try
                    {
                        var row = excelRow.ToString(CultureInfo.InvariantCulture);
                        var catalog = new LibraryCatalog
                        {
                            Bibiscode = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Bibiscode] + row].Text
                        };
                        if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Title] + row].Text))
                        {
                            _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisVanTraaExcelColumnName.Title, worksheet) });
                            continue;
                        }
                        catalog.Title = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Title] + row].Text;
                        if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.DocumentType] + row].Text))
                        {
                            _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisVanTraaExcelColumnName.DocumentType, worksheet) });
                            continue;
                        }
                        catalog.DocumentType = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.DocumentType] + row].Text, row, worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Bibiscode] + row].Text, BibisVanTraaExcelColumnName.DocumentType)?.DocumentType;
                        if (string.IsNullOrWhiteSpace(catalog.DocumentType))
                        {
                            continue;
                        }
                        if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Publisher] + row].Text))
                        {
                            _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisVanTraaExcelColumnName.Publisher, worksheet) });
                            continue;
                        }
                        GetPublisherDetails(worksheet, row, catalog);
                        var issueYear = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.IssueYear] + row].Text;
                        if (!string.IsNullOrWhiteSpace(issueYear) && issueYear.IsNumeric() && int.TryParse(issueYear, NumberStyles.None, CultureInfo.InvariantCulture, out int numericYear) && numericYear > 0)
                        {
                            catalog.IssueYear = numericYear;
                        }
                        var signature = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Signature] + row].Text.Split("-".ToCharArray(), 2);
                        if (signature.Length > 0)
                        {
                            GetTopics(signature[0].Trim(), catalog, row, worksheet);
                            GetLawAreas(worksheet, catalog, row);
                        }
                        GetNonMandatoryValues(worksheet, row, catalog);
                        var skip = GetLibraryCatalogInformation(worksheet, row, catalog, libraryCatalogs);
                        GetCatalogUrls(catalog.Url, catalog.UrlTitle, catalog);
                        if (!string.IsNullOrWhiteSpace(catalog.Title) && !string.IsNullOrWhiteSpace(catalog.DocumentType) && !string.IsNullOrWhiteSpace(catalog.Publisher))
                        {
                            catalog.RowId = excelRow;
                            _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]:", row), Title = catalog.Title, DocumentType = catalog.DocumentType, Publisher = catalog.Publisher });
                        }
                        if (!skip)
                        {
                            libraryCatalogs.Add(catalog);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Error: {0} occurred at [row] {1} number.", ex.Message, excelRow) });
                    }
                }
                if (libraryCatalogs.HasItem())
                {
                    _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total:[{0}/{1}] number of records found to Import.", libraryCatalogs.Count, worksheet.Dimension.End.Row - 1) });
                }
                _logger.Info(new LogData { Message = "Row scanning process is completed:" });
            }
            return libraryCatalogs;
        }

        /// <summary>
        /// Initializes the dependencies.
        /// </summary>
        private void Initialize()
        {
            _catalogExcelColumns = new Dictionary<string, string>
            {
                {BibisVanTraaExcelColumnName.Bibiscode, string.Empty},
                {BibisVanTraaExcelColumnName.DocumentType, string.Empty},
                {BibisVanTraaExcelColumnName.Signature, string.Empty},
                {BibisVanTraaExcelColumnName.Title, string.Empty},
                {BibisVanTraaExcelColumnName.SeriesTitle, string.Empty},
                {BibisVanTraaExcelColumnName.SeriesNumber, string.Empty},
                {BibisVanTraaExcelColumnName.Author, string.Empty},
                {BibisVanTraaExcelColumnName.CorporateAuthor, string.Empty},
                {BibisVanTraaExcelColumnName.PlaceOfPublication, string.Empty},
                {BibisVanTraaExcelColumnName.Publisher, string.Empty},
                {BibisVanTraaExcelColumnName.IssueYear, string.Empty},
                {BibisVanTraaExcelColumnName.Keyword, string.Empty},
                {BibisVanTraaExcelColumnName.GeographicKeyword, string.Empty},
                {BibisVanTraaExcelColumnName.Language, string.Empty},
                {BibisVanTraaExcelColumnName.Url, string.Empty},
                {BibisVanTraaExcelColumnName.UrlTitle, string.Empty},
                {BibisVanTraaExcelColumnName.Summary, string.Empty},
                {BibisVanTraaExcelColumnName.Edition, string.Empty},
                {BibisVanTraaExcelColumnName.Isbn, string.Empty},
                {BibisVanTraaExcelColumnName.Place, string.Empty},
                {BibisVanTraaExcelColumnName.Location, string.Empty},
                {BibisVanTraaExcelColumnName.Annotation, string.Empty},
                {BibisVanTraaExcelColumnName.Cover, string.Empty},
                {BibisVanTraaExcelColumnName.Document, string.Empty},
                {BibisVanTraaExcelColumnName.Rubriek, string.Empty}
            };
        }

        /// <summary>
        /// Gets the publisher details.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="row">The row.</param>
        /// <param name="catalog">The catalog.</param>
        private void GetPublisherDetails(ExcelWorksheet worksheet, string row, LibraryCatalog catalog)
        {
            var publisherCode = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Publisher] + row].Text;
            var publisher = GetPublisherMapping(publisherCode, row, BibisVanTraaExcelColumnName.Publisher);
            if (publisher != null)
            {
                if (!string.IsNullOrWhiteSpace(publisher.Publisher) && !string.IsNullOrWhiteSpace(publisher.OtherPublisher) && !string.Equals(publisher.Publisher, publisher.OtherPublisher, StringComparison.OrdinalIgnoreCase))
                {
                    catalog.AlternativePublisher = publisher.OtherPublisher;
                    catalog.Publisher = publisher.Publisher;
                }
                else
                {
                    catalog.Publisher = publisher.Publisher;
                }
            }
        }

        /// <summary>
        /// Gets the publisher mapping.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="row">The row.</param>
        /// <param name="column">The column.</param>
        /// <returns>Returns the publisher mapping.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "OtherPublisher")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Diversen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private PublisherMapping GetPublisherMapping(string code, string row, string column)
        {
            var publisherMapping = CustomMappings?.Publishers.Where(x => x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            if (publisherMapping == null)
            {
                _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Publisher mapping for the [{1}] publisher is missing for [{2}] column so adding [{3}] publisher.", row, code.Trim(), column, LI.Core.Common.Constants.PublisherName.Diversen) });
            }
            else
            {
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Publisher-Mapping-Finding: Code: [{1}] Publisher: [{2}] OtherPublisher: [{3}].", row, publisherMapping.Code, publisherMapping.Publisher, publisherMapping.OtherPublisher) });
            }
            return publisherMapping ?? new PublisherMapping { Publisher = LI.Core.Common.Constants.PublisherName.Diversen };
        }

        /// <summary>
        /// Documents the type mapping.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="row">The row.</param>
        /// <param name="bibisCode">The bibis code.</param>
        /// <param name="column">The column.</param>
        /// <returns>Returns the document type mapping.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "DocumentType-Material-Mapping-Finding")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "DocumentType")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Bibiscode")]
        private DocumentTypeMapping GetDocumentAndMaterialMapping(string code, string row, string bibisCode, string column)
        {
            var docMaterial = CustomMappings?.DocumentTypes.Where(x => x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            if (docMaterial == null)
            {
                _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}|Bibiscode:{1}]: Document-Type or Material mapping for [{2}] is missing for [{3}] column so skipping row.", row, bibisCode, code.Trim(), column) });
            }
            else
            {
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}|Bibiscode:{1}]: DocumentType-Material-Mapping-Finding: Code: [{2}] Material: [{3}] DocumentType: [{4}].", row, bibisCode, docMaterial.Code, docMaterial.Material, docMaterial.DocumentType) });
            }
            return docMaterial;
        }

        /// <summary>
        /// Gets the library catalog information.
        /// </summary>
        /// <param name="worksheet">The work sheet.</param>
        /// <param name="row">The row.</param>
        /// <param name="catalog">The catalog.</param>
        /// <param name="libraryCatalogs">The library catalogs.</param>
        /// <returns>
        /// Returns bool indication weather skip to add a row or not.
        /// </returns>
        private bool GetLibraryCatalogInformation(ExcelWorksheet worksheet, string row, LibraryCatalog catalog, IEnumerable<LibraryCatalog> libraryCatalogs)
        {
            var isSkip = false;
            var libraryCatalog = libraryCatalogs.FirstOrDefault(x => x.Bibiscode == worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Bibiscode] + row].Text);
            if (libraryCatalog != null)
            {
                libraryCatalog.BookLocations.Add(new LibraryCatalogInformation { Place = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Place] + row].Text, Material = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.DocumentType] + row].Text, row, worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Bibiscode] + row].Text, BibisVanTraaExcelColumnName.DocumentType)?.Material, Location = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Location] + row].Text, PlaceCode = string.Empty, BookCode = string.Format(CultureInfo.InvariantCulture, "{0}", worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Signature] + row].Text) });
                isSkip = true;
            }
            else
            {
                catalog.BookLocations.Add(new LibraryCatalogInformation { Place = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Place] + row].Text, Material = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.DocumentType] + row].Text, row, worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Bibiscode] + row].Text, BibisVanTraaExcelColumnName.DocumentType)?.Material, Location = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Location] + row].Text, PlaceCode = string.Empty, BookCode = string.Format(CultureInfo.InvariantCulture, "{0}", worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Signature] + row].Text) });
            }
            return isSkip;
        }

        /// <summary>
        /// Gets the catalog urls.
        /// </summary>
        /// <param name="urls">The urls.</param>
        /// <param name="urlTitles">The URL titles.</param>
        /// <param name="catalog">The catalog.</param>
        private static void GetCatalogUrls(string urls, string urlTitles, LibraryCatalog catalog)
        {
            if (!string.IsNullOrWhiteSpace(urls))
            {
                var splitUrls = urls.Split(";".ToCharArray());
                var splitTitles = urlTitles.Split(";".ToCharArray());
                if (splitUrls.Length > 0)
                {
                    catalog.Urls.AddRange(splitUrls.Select((url, title) => new LibraryCatalogUrl { Url = url, Title = title <= splitTitles.Length ? splitTitles[title] : string.Empty }).ToList());
                }
            }
        }

        /// <summary>
        /// Gets the mandatory message.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <param name="column">The column.</param>
        /// <param name="workSheet">The work sheet.</param>
        /// <returns>
        /// Returns mandatory missing message
        /// </returns>
        private string GetMandatoryMessage(string row, string column, ExcelWorksheet workSheet)
        {
            return string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Mandatory column [{1}] value is missing at [Cell: {2}] so skipping row.", row, column, workSheet.Cells[_catalogExcelColumns[column] + row].Address);
        }

        /// <summary>
        /// Gets the non mandatory values.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="row">The row.</param>
        /// <param name="catalog">The catalog.</param>
        private void GetNonMandatoryValues(ExcelWorksheet worksheet, string row, LibraryCatalog catalog)
        {
            var sanitizer = new HtmlSanitizer();
            catalog.SeriesNumber = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.SeriesNumber] + row].Text;
            catalog.SeriesTitle = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.SeriesTitle] + row].Text;
            catalog.Url = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Url] + row].Text;
            catalog.UrlTitle = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.UrlTitle] + row].Text;
            var coverImage = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Cover] + row].Text;
            catalog.Isbn = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Isbn] + row].Text;
            if (!string.IsNullOrWhiteSpace(coverImage))
            {
                if (coverImage.IndexOf("/", StringComparison.Ordinal) != -1)
                {
                    var imagePart = coverImage.Split("/".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                    if (imagePart.Length > 1)
                    {
                        catalog.CoverImageFile = imagePart[1];
                    }
                }
                else
                {
                    catalog.CoverImageFile = coverImage;
                }
            }
            catalog.Summary = !string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Summary] + row].Text) ? sanitizer.Sanitize(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Summary] + row].Text) : string.Empty;
            catalog.Annotation = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Annotation] + row].Text;
            catalog.Edition = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Edition] + row].Text;
            catalog.Language = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Language] + row].Text;
            catalog.PlaceOfPublication = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.PlaceOfPublication] + row].Text;
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Author] + row].Text))
            {
                catalog.Authors.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Author] + row].Text.Split(";".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.CorporateAuthor] + row].Text))
            {
                catalog.Authors.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.CorporateAuthor] + row].Text.Split(";".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Keyword] + row].Text))
            {
                catalog.Keywords.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Keyword] + row].Text.Split("/".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.GeographicKeyword] + row].Text))
            {
                catalog.Keywords.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.GeographicKeyword] + row].Text.Split("/".ToCharArray()), p => p.Trim()));
            }
            catalog.Document = worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Document] + row].Text;
        }

        /// <summary>
        /// Gets the topic mapping.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="row">The row.</param>
        /// <param name="actualSignature">The actual signature.</param>
        /// <returns>Returns the topic mapping.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private TopicMapping GetTopicMapping(string code, string row, string actualSignature)
        {
            var topicMapping = CustomMappings?.Topics.Where(x => x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            if (topicMapping != null)
            {
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Topic-Mapping-Finding: Signature: {1} Code: [{2}] Topic: [{3}].", row, actualSignature, topicMapping.Code, topicMapping.Topic) });
            }
            return topicMapping;
        }

        /// <summary>
        /// Gets from jurisdiction mapping.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns the law area information.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private JurisdictionMapping GetJurisdictionMapping(string row, string code)
        {
            var jurisdictionMapping = CustomMappings?.Jurisdictions.Where(x => x.Code.Equals(code, StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            if (jurisdictionMapping != null)
            {
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Law-Area-Mapping-Finding: Code: [{1}] Jurisdiction: [{2}] LI-Jurisdiction: [{3}].", row, jurisdictionMapping.Code, jurisdictionMapping.Jurisdiction, jurisdictionMapping.LIJurisdiction) });
            }
            return jurisdictionMapping;
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="catalog">The catalog.</param>
        /// <param name="row">The row.</param>
        /// <param name="worksheet">The worksheet.</param>
        private void GetTopics(string code, LibraryCatalog catalog, string row, ExcelWorksheet worksheet)
        {
            catalog.Topic = GetTopicMapping(code, row, worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Signature] + row].Text)?.Topic;
            if (!string.IsNullOrWhiteSpace(catalog.Topic))
            {
                catalog.Topics.Add(catalog.Topic);
            }
        }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="catalog">The catalog.</param>
        /// <param name="row">The row.</param>
        private void GetLawAreas(ExcelWorksheet worksheet, LibraryCatalog catalog, string row)
        {
            catalog.LawArea = GetJurisdictionMapping(row, worksheet.Cells[_catalogExcelColumns[BibisVanTraaExcelColumnName.Rubriek] + row].Text)?.LIJurisdiction;
            if (!string.IsNullOrWhiteSpace(catalog.LawArea))
            {
                catalog.LawAreas.Add(catalog.LawArea);
            }
        }

        #endregion
    }
}