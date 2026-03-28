using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Ganss.Xss;
using LI.Core.Extensions;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser.Data;
using OfficeOpenXml;

namespace LI.LibraryCatalogImporter.Parser.Bibis
{
    /// <summary>
    /// Work Sheet Scanner Class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
    public class BibisWorksheetScanner : IWorksheetScanner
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
        public BibisWorksheetScanner(ILogger logger)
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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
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
                SetWorksheetExcelColumns(worksheet);
                for (var excelRow = 2; excelRow <= worksheet.Dimension.End.Row; excelRow++)
                {
                    try
                    {
                        var row = excelRow.ToString(CultureInfo.InvariantCulture);
                        var catalog = new LibraryCatalog
                        {
                            Bibiscode = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Bibiscode] + row].Text
                        };
                        if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Title] + row].Text))
                        {
                            _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisCatalogExcelColumnName.Title, worksheet) });
                            continue;
                        }
                        catalog.Title = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Title] + row].Text;
                        if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.DocumentType] + row].Text))
                        {
                            _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisCatalogExcelColumnName.DocumentType, worksheet) });
                            continue;
                        }
                        catalog.DocumentType = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.DocumentType] + row].Text, row, BibisCatalogExcelColumnName.DocumentType)?.DocumentType;
                        if (string.IsNullOrWhiteSpace(catalog.DocumentType))
                        {
                            continue;
                        }
                        if (string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Publisher] + row].Text))
                        {
                            _logger.Warning(new LogData { Message = GetMandatoryMessage(row, BibisCatalogExcelColumnName.Publisher, worksheet) });
                            continue;
                        }
                        GetPublisherDetails(worksheet, row, catalog);
                        var issueYear = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.IssueYear] + row].Text;
                        if (!string.IsNullOrWhiteSpace(issueYear) && issueYear.IsNumeric() && int.TryParse(issueYear, NumberStyles.None, CultureInfo.InvariantCulture, out int numericYear) && numericYear > 0)
                        {
                            catalog.IssueYear = numericYear;
                        }
                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Signature] + row].Text))
                        {
                            var signature = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Signature] + row].Text.Split("-".ToCharArray());
                            if (signature.Length > 0)
                            {
                                catalog.LawArea = GetJurisdictionMapping(signature[0].Trim(), row, BibisCatalogExcelColumnName.Signature, worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Signature] + row].Text)?.LIJurisdiction;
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
        /// Initializes the dependencies.
        /// </summary>
        private void Initialize()
        {
            _catalogExcelColumns = new Dictionary<string, string>
            {
                {BibisCatalogExcelColumnName.Bibiscode, string.Empty},
                {BibisCatalogExcelColumnName.Title, string.Empty}, {BibisCatalogExcelColumnName.Publisher, string.Empty},
                {BibisCatalogExcelColumnName.Author, string.Empty}, {BibisCatalogExcelColumnName.Location, string.Empty},
                {BibisCatalogExcelColumnName.CorporateAuthor, string.Empty}, {BibisCatalogExcelColumnName.DocumentType, string.Empty},
                {BibisCatalogExcelColumnName.SeriesNumber, string.Empty}, {BibisCatalogExcelColumnName.SeriesTitle, string.Empty},
                {BibisCatalogExcelColumnName.Annotation, string.Empty}, {BibisCatalogExcelColumnName.NumberOfPages, string.Empty},
                {BibisCatalogExcelColumnName.CoverImageFile, string.Empty}, {BibisCatalogExcelColumnName.Edition, string.Empty},
                {BibisCatalogExcelColumnName.GeographicKeyword, string.Empty},
                {BibisCatalogExcelColumnName.Isbn, string.Empty}, {BibisCatalogExcelColumnName.IssueYear, string.Empty},
                {BibisCatalogExcelColumnName.PlaceOfPublication, string.Empty}, {BibisCatalogExcelColumnName.Summary, string.Empty},
                {BibisCatalogExcelColumnName.Signature, string.Empty}, {BibisCatalogExcelColumnName.Language, string.Empty},
                {BibisCatalogExcelColumnName.Keyword, string.Empty}, {BibisCatalogExcelColumnName.Vindplaats, string.Empty},
                {BibisCatalogExcelColumnName.BookCode, string.Empty}, {BibisCatalogExcelColumnName.Url, string.Empty},
                {BibisCatalogExcelColumnName.UrlTitle, string.Empty}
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
            var publisherCode = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Publisher] + row].Text;
            var publisher = GetPublisherMapping(publisherCode, row, BibisCatalogExcelColumnName.Publisher);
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
            _logger.Warning(publisherMapping == null ? new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Publisher mapping for the [{1}] publisher is missing for [{2}] column so adding [{3}] publisher.", row, code.Trim(), column, LI.Core.Common.Constants.PublisherName.Diversen) } : new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Publisher-Mapping-Finding: Code: [{1}] Publisher: [{2}] OtherPublisher: [{3}].", row, publisherMapping.Code, publisherMapping.Publisher, publisherMapping.OtherPublisher) });
            return publisherMapping ?? new PublisherMapping { Publisher = LI.Core.Common.Constants.PublisherName.Diversen };
        }

        /// <summary>
        /// Gets from jurisdiction mapping.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="row">The row.</param>
        /// <param name="column">The column.</param>
        /// <param name="actualSignature">The actual signature.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private JurisdictionMapping GetJurisdictionMapping(string code, string row, string column, string actualSignature)
        {
            JurisdictionMapping jurisdictionMapping = null;
            var startWith = code.Substring(0, 1);
            var jurisdictionCode = CustomMappings?.Jurisdictions.Where(x => x.Code.StartsWith(startWith, StringComparison.OrdinalIgnoreCase)).OrderByDescending(y => y.Code).Select(x => x.Code).ToList();
            if (jurisdictionCode != null && jurisdictionCode.HasItem())
            {
                foreach (var itemCode in jurisdictionCode)
                {
                    if (code.LastIndexOf(itemCode, StringComparison.OrdinalIgnoreCase) != -1)
                    {
                        var extractCode = code.Substring(code.LastIndexOf(itemCode, StringComparison.OrdinalIgnoreCase), itemCode.Length);
                        if (extractCode.Length > 0)
                        {
                            jurisdictionMapping = CustomMappings?.Jurisdictions.Where(x => x.Code.Equals(extractCode.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
                            break;
                        }
                    }
                }
                _logger.Warning(jurisdictionMapping == null ? new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Jurisdictions mapping for [{1}] is missing for [{2}] column so skipping row.", row, code.Trim(), column) } : new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Law-Area-Mapping-Finding: Signature: {1} Code: [{2}] Jurisdiction: [{3}] LI-Jurisdiction: [{4}].", row, actualSignature, jurisdictionMapping.Code, jurisdictionMapping.Jurisdiction, jurisdictionMapping.LIJurisdiction) });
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
            var libraryCatalog = libraryCatalogs.FirstOrDefault(x => x.Bibiscode == worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Bibiscode] + row].Text);
            if (libraryCatalog != null)
            {
                libraryCatalog.BookLocations.Add(new LibraryCatalogInformation { Place = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Vindplaats] + row].Text, Material = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.DocumentType] + row].Text, row, BibisCatalogExcelColumnName.DocumentType)?.Material, Location = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Location] + row].Text, PlaceCode = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Signature] + row].Text, BookCode = string.Format(CultureInfo.InvariantCulture, "{0}", worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.BookCode] + row].Text) });
                isSkip = true;
            }
            else
            {
                catalog.BookLocations.Add(new LibraryCatalogInformation { Place = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Vindplaats] + row].Text, Material = GetDocumentAndMaterialMapping(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.DocumentType] + row].Text, row, BibisCatalogExcelColumnName.DocumentType)?.Material, Location = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Location] + row].Text, PlaceCode = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Signature] + row].Text, BookCode = string.Format(CultureInfo.InvariantCulture, "{0}", worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.BookCode] + row].Text) });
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
            catalog.SeriesNumber = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.SeriesNumber] + row].Text;
            catalog.SeriesTitle = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.SeriesTitle] + row].Text;
            catalog.Url = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Url] + row].Text;
            catalog.UrlTitle = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.UrlTitle] + row].Text;
            var coverImage = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.CoverImageFile] + row].Text;
            catalog.Isbn = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Isbn] + row].Text;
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
            catalog.Summary = !string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Summary] + row].Text) ? sanitizer.Sanitize(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Summary] + row].Text) : string.Empty;
            catalog.Annotation = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Annotation] + row].Text;
            catalog.Edition = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Edition] + row].Text;
            catalog.Language = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Language] + row].Text;
            catalog.PlaceOfPublication = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.PlaceOfPublication] + row].Text;
            catalog.NumberOfPages = worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.NumberOfPages] + row].Text;
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Author] + row].Text))
            {
                catalog.Authors.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Author] + row].Text.Split(";".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.CorporateAuthor] + row].Text))
            {
                catalog.Authors.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.CorporateAuthor] + row].Text.Split(";".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Keyword] + row].Text))
            {
                catalog.Keywords.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.Keyword] + row].Text.Split("/".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.GeographicKeyword] + row].Text))
            {
                catalog.Keywords.AddRange(Array.ConvertAll(worksheet.Cells[_catalogExcelColumns[BibisCatalogExcelColumnName.GeographicKeyword] + row].Text.Split("/".ToCharArray()), p => p.Trim()));
            }
        }

        /// <summary>
        /// Sets the worksheet excel columns.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        private void SetWorksheetExcelColumns(ExcelWorksheet worksheet)
        {
            foreach (var firstRowCell in worksheet.Cells[worksheet.Dimension.Start.Row, worksheet.Dimension.Start.Column, 1, worksheet.Dimension.End.Column])
            {
                if (_catalogExcelColumns.ContainsKey(firstRowCell.Text.Trim()))
                {
                    _catalogExcelColumns[firstRowCell.Text.Trim()] = firstRowCell.Address.Substring(0, firstRowCell.Address.Length - 1);
                }
            }
        }

        #endregion
    }
}