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

namespace LI.LibraryCatalogImporter.Parser.Bibis.Cxtb
{
    /// <summary>
    /// Bibis Cxtb Work sheet Scanner Class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Cxtb")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
    public class BibisCxtbWorksheetScanner : IWorksheetScanner
    {
        #region MemberVariables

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
        /// Initializes a new instance of the <see cref="BibisParser" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public BibisCxtbWorksheetScanner(ILogger logger)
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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [CLSCompliant(false)]
        public ICollection<LibraryCatalog> RowScanner(ExcelWorksheets worksheets)
        {
            var worksheet = worksheets.FirstOrDefault();
            var libraryCatalogs = new List<LibraryCatalog>();
            if (worksheet != null)
            {
                _logger.FileName = FileName;
                _logger.Info(new LogData { Message = "Row scanning process is started:" });
                Initialize();
                foreach (var firstRowCell in from firstRowCell in worksheet.Cells[worksheet.Dimension.Start.Row, worksheet.Dimension.Start.Column, 1, worksheet.Dimension.End.Column]
                                             where _catalogExcelColumns.ContainsKey(firstRowCell.Text.Trim().ToLower(CultureInfo.InvariantCulture))
                                             select firstRowCell)
                {
                    _catalogExcelColumns[firstRowCell.Text.Trim().ToLower(CultureInfo.InvariantCulture)] = firstRowCell.Address.Substring(0, firstRowCell.Address.Length - 1);
                }

                for (var excelRow = 2; excelRow <= worksheet.Dimension.End.Row; excelRow++)
                {
                    try

                    {
                        var row = excelRow.ToString(CultureInfo.InvariantCulture);
                        var isEmpty = false;
                        var catalog = new LibraryCatalog
                        {
                            Bibiscode = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Bibiscode] + row].Text
                        };
                        isEmpty = IsEmpty(worksheet, catalog, row);
                        if (isEmpty)
                        {
                            continue;
                        }
                        GetPublisherDetails(worksheet, row, catalog);
                        var issueYear = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.IssueYear] + row].Text;
                        if (!string.IsNullOrWhiteSpace(issueYear) && issueYear.IsNumeric() && int.TryParse(issueYear, NumberStyles.None, CultureInfo.InvariantCulture, out int numericYear) && numericYear > 0)
                        {
                            catalog.IssueYear = numericYear;
                        }
                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Signature] + row].Text))
                        {
                            catalog.Topic = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Signature] + row].Text.Trim();
                            if (!string.IsNullOrWhiteSpace(catalog.Topic))
                            {
                                catalog.Topics.Add(catalog.Topic);
                            }
                            var signature = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Signature] + row].Text.Split(" ".ToCharArray(), 2);
                            if (signature.Length > 0)
                            {
                                catalog.LawArea = GetJurisdictionMapping(signature[0].Trim(), row, worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Signature] + row].Text)?.LIJurisdiction;
                                if (!string.IsNullOrWhiteSpace(catalog.LawArea))
                                {
                                    catalog.LawAreas.Add(catalog.LawArea);
                                }
                            }
                            if (string.IsNullOrWhiteSpace(catalog.LawArea))
                                continue;
                        }
                        //Non mandatory cells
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
        /// Validates the mandatory cells.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="catalog">The catalog.</param>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private bool IsEmpty(ExcelWorksheet worksheet, LibraryCatalog catalog, string row)
        {
            var isEmpty = false;

            if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Title] + row].Text))
            {
                _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisCxtbExcelColumnName.Title, worksheet) });
                isEmpty = true;
            }
            catalog.Title = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Title] + row].Text;
            if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.DocumentType] + row].Text))
            {
                _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisCxtbExcelColumnName.DocumentType, worksheet) });
                isEmpty = true;
            }
            catalog.DocumentType = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.DocumentType] + row].Text, row, BibisCxtbExcelColumnName.DocumentType)?.DocumentType;
            if (string.IsNullOrWhiteSpace(catalog.DocumentType))
            {
                isEmpty = true;
            }
            if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Publisher] + row].Text))
            {
                _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisCxtbExcelColumnName.Publisher, worksheet) });
                isEmpty = true;
            }
            return isEmpty;
        }


        /// <summary>
        /// Initializes the dependencies.
        /// </summary>
        private void Initialize()
        {
            _catalogExcelColumns = new Dictionary<string, string>
            {
                {BibisCxtbExcelColumnName.Bibiscode, string.Empty},
                {BibisCxtbExcelColumnName.Title, string.Empty}, {BibisCxtbExcelColumnName.Publisher, string.Empty},
                {BibisCxtbExcelColumnName.Author, string.Empty}, {BibisCxtbExcelColumnName.Location, string.Empty},
                {BibisCxtbExcelColumnName.CorporateAuthor, string.Empty}, {BibisCxtbExcelColumnName.DocumentType, string.Empty},
                {BibisCxtbExcelColumnName.SeriesNumber, string.Empty}, {BibisCxtbExcelColumnName.SeriesTitle, string.Empty},
                {BibisCxtbExcelColumnName.Annotation, string.Empty}, {BibisCxtbExcelColumnName.NumberOfPages, string.Empty},
                {BibisCxtbExcelColumnName.CoverImageFile, string.Empty}, {BibisCxtbExcelColumnName.Edition, string.Empty},
                {BibisCxtbExcelColumnName.GeographicKeyword, string.Empty},
                {BibisCxtbExcelColumnName.Isbn, string.Empty}, {BibisCxtbExcelColumnName.IssueYear, string.Empty},
                {BibisCxtbExcelColumnName.PlaceOfPublication, string.Empty}, {BibisCxtbExcelColumnName.Summary, string.Empty},
                {BibisCxtbExcelColumnName.Signature, string.Empty}, {BibisCxtbExcelColumnName.Language, string.Empty},
                {BibisCxtbExcelColumnName.Keyword, string.Empty}, {BibisCxtbExcelColumnName.Vindplaats, string.Empty},
                {BibisCxtbExcelColumnName.BookCode, string.Empty}, {BibisCxtbExcelColumnName.Url, string.Empty},
                {BibisCxtbExcelColumnName.UrlTitle, string.Empty}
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
            var publisherCode = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Publisher] + row].Text;
            var publisher = GetPublisherMapping(publisherCode, row, BibisCxtbExcelColumnName.Publisher);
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
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "OtherPublisher")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Diversen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = " LI.Core.Common.Constants.PublisherName.Diversen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private PublisherMapping GetPublisherMapping(string code, string row, string column)
        {
            var publisherMapping = CustomMappings?.Publishers.Where(x => x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            _logger.Warning(publisherMapping == null ? new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Publisher mapping for the [{1}] publisher is missing for [{2}] column so adding [{3}] publisher.", row, code.Trim(), column, Core.Common.Constants.PublisherName.Diversen) } : new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Publisher-Mapping-Finding: Code: [{1}] Publisher: [{2}] OtherPublisher: [{3}].", row, publisherMapping.Code, publisherMapping.Publisher, publisherMapping.OtherPublisher) });
            return publisherMapping ?? new PublisherMapping { Publisher = Core.Common.Constants.PublisherName.Diversen };
        }

        /// <summary>
        /// Gets from jurisdiction mapping.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="row">The row.</param>
        /// <param name="actualSignature">The actual signature.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private JurisdictionMapping GetJurisdictionMapping(string code, string row, string actualSignature)
        {
            JurisdictionMapping jurisdictionMapping = CustomMappings?.Jurisdictions.Where(x => x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            if (jurisdictionMapping != null)
            {
                _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Law-Area-Mapping-Finding: Signature: {1} Code: [{2}] Jurisdiction: [{3}] LI-Jurisdiction: [{4}].", row, actualSignature, jurisdictionMapping.Code, jurisdictionMapping.Jurisdiction, jurisdictionMapping.LIJurisdiction) });
            }
            return jurisdictionMapping;
        }

        /// <summary>
        /// Documents the type mapping.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="row">The row.</param>
        /// <param name="column">The column.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "DocumentType-Material-Mapping-Finding")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "DocumentType")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private DocumentTypeMapping GetDocumentAndMaterialMapping(string code, string row, string column)
        {
            var docMaterial = CustomMappings?.DocumentTypes.Where(x => x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            if (docMaterial == null)
            {
                _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Document-Type or Material mapping for [{1}] is missing for [{2}] column so skipping row.", row, code.Trim(), column) });
            }
            _logger.Warning(docMaterial == null ? new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Document-Type or Material mapping for [{1}] is missing for [{2}] column so skipping row.", row, code.Trim(), column) } : new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: DocumentType-Material-Mapping-Finding: Code: [{1}] Material: [{2}] DocumentType: [{3}].", row, docMaterial.Code, docMaterial.Material, docMaterial.DocumentType) });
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
        private bool GetLibraryCatalogInformation(ExcelWorksheet worksheet, string row, LibraryCatalog catalog, ICollection<LibraryCatalog> libraryCatalogs)
        {
            var isSkip = false;
            var libraryCatalog = libraryCatalogs.FirstOrDefault(x => x.Bibiscode == worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Bibiscode] + row].Text);
            if (libraryCatalog != null)
            {
                libraryCatalog.BookLocations.Add(new LibraryCatalogInformation { Place = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Vindplaats] + row].Text, Material = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.DocumentType] + row].Text, row, BibisCxtbExcelColumnName.DocumentType)?.Material, Location = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Location] + row].Text, PlaceCode = string.Empty, BookCode = string.Format(CultureInfo.InvariantCulture, "{0}", worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.BookCode] + row].Text) });
                isSkip = true;
            }
            else
            {
                catalog.BookLocations.Add(new LibraryCatalogInformation { Place = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Vindplaats] + row].Text, Material = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.DocumentType] + row].Text, row, BibisCxtbExcelColumnName.DocumentType)?.Material, Location = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Location] + row].Text, PlaceCode = string.Empty, BookCode = string.Format(CultureInfo.InvariantCulture, "{0}", worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.BookCode] + row].Text) });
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
            catalog.SeriesNumber = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.SeriesNumber] + row].Text;
            catalog.SeriesTitle = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.SeriesTitle] + row].Text;
            catalog.Url = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Url] + row].Text;
            catalog.UrlTitle = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.UrlTitle] + row].Text;
            var coverImage = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.CoverImageFile] + row].Text;
            catalog.Isbn = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Isbn] + row].Text;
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
            catalog.Summary = !string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Summary] + row].Text) ? sanitizer.Sanitize(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Summary] + row].Text) : string.Empty;
            catalog.Annotation = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Annotation] + row].Text;
            catalog.Edition = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Edition] + row].Text;
            catalog.Language = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Language] + row].Text;
            catalog.PlaceOfPublication = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.PlaceOfPublication] + row].Text;
            catalog.NumberOfPages = worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.NumberOfPages] + row].Text;
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Author] + row].Text))
            {
                catalog.Authors.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Author] + row].Text.Split(";".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.CorporateAuthor] + row].Text))
            {
                catalog.Authors.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.CorporateAuthor] + row].Text.Split(";".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Keyword] + row].Text))
            {
                catalog.Keywords.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.Keyword] + row].Text.Split("/".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.GeographicKeyword] + row].Text))
            {
                catalog.Keywords.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisCxtbExcelColumnName.GeographicKeyword] + row].Text.Split("/".ToCharArray()), p => p.Trim()));
            }
        }

        #endregion
    }
}