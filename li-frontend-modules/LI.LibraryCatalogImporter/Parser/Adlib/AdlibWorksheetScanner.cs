using Ganss.Xss;
using LI.Core.Extensions;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser.Bibis;
using LI.LibraryCatalogImporter.Parser.Data;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.LibraryCatalogImporter.Parser.Adlib
{
    /// <summary>
    /// Work Sheet Scanner Class
    /// </summary>
    public class AdlibWorksheetScanner : IWorksheetScanner
    {
        #region MemberVariables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The adlibs excel columns
        /// </summary>
        private IDictionary<string, string> _adlibsExcelColumns;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BibisParser" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public AdlibWorksheetScanner(ILogger logger)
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
            var adlibWorksheet = worksheets.ElementAt(0);
            var adlibLocationWorksheet = worksheets.ElementAt(1);
            var libraryCatalogs = new List<LibraryCatalog>();

            if (adlibWorksheet != null)
            {
                _logger.FileName = FileName;
                _logger.Info(new LogData { Message = "Row scanning process is started:" });
                InitializeAdlibsExcelColumns();
                SetWorksheetColumnAddress(adlibWorksheet);
                SetWorksheetColumnAddress(adlibLocationWorksheet);
                for (var excelRow = 2; excelRow <= adlibWorksheet.Dimension.End.Row; excelRow++)
                {
                    try
                    {
                        var row = excelRow.ToString(CultureInfo.InvariantCulture);
                        var catalog = new LibraryCatalog
                        {
                            CatalogNumber = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Priref] + row].Text,
                            MaterialCode = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.BibliographicalForm] + row].Text
                        };
                        var title = ConstructTitle(adlibWorksheet, row);
                        if (string.IsNullOrWhiteSpace(title))
                        {
                            _logger.Warning(new LogData {Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Structure of title [lead_word title volume] is missing so skipping row.", row)});
                            continue;
                        }
                        if (string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Publisher] + row].Text))
                        {
                            _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Mandatory column {1} value is missing at Cell: [{2}] so skipping row.", row, AdlibCatalogExcelColumnName.Publisher, adlibLocationWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Publisher] + row].Address) });
                            continue;
                        }
                        GetPublisherDetails(adlibWorksheet, row, catalog);
                        if (!string.IsNullOrWhiteSpace(title))
                        {
                            catalog.Title = title.Trim();
                        }
                        catalog.Isbn = !string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Isbn] + row].Text) ? adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Isbn] + row].Text : adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Issn] + row].Text;
                        GetNonMandatoryValues(adlibWorksheet, row, catalog);
                        catalog.DocumentType = GetDocumentTypeMapping(adlibWorksheet, row).DocumentType;
                        if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Keyword] + row].Text))
                        {
                            catalog.Keywords.Add(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Keyword] + row].Text);
                        }
                        catalog.Url = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Url] + row].Text;
                        catalog.UrlTitle = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.UrlTitle] + row].Text;
                        catalog.Urls.Add(new LibraryCatalogUrl { Url = catalog.Url, Title = catalog.UrlTitle });
                        catalog.Annotation = ConstructAnnotation(adlibWorksheet, row);
                        if (!string.IsNullOrWhiteSpace(catalog.Title) && !string.IsNullOrWhiteSpace(catalog.DocumentType) && !string.IsNullOrWhiteSpace(catalog.Publisher))
                        {
                            catalog.RowId = excelRow;
                            _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]:", row), Title = catalog.Title, DocumentType = catalog.DocumentType, Publisher = catalog.Publisher });
                        }
                        catalog.LawArea = GetLawAreaMapping(adlibWorksheet, row).LIJurisdiction;
                        if (!string.IsNullOrWhiteSpace(catalog.LawArea))
                        {
                            catalog.LawAreas.Add(catalog.LawArea);
                        }
                        libraryCatalogs.Add(catalog);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Error: {0} occurred at [row] {1} number.", ex.Message, excelRow) });
                    }
                }
                if (libraryCatalogs.HasItem())
                {
                    GetLibraryCatalogInformation(adlibLocationWorksheet, libraryCatalogs);
                    _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total:[{0}/{1}] number of records found to Import.", libraryCatalogs.Count, adlibWorksheet.Dimension.End.Row - 1) });

                }
                _logger.Info(new LogData { Message = "Row scanning process is completed:" });
            }
            return libraryCatalogs;
        }

        /// <summary>
        /// Gets the non mandatory values.
        /// </summary>
        /// <param name="adlibWorksheet">The adlib worksheet.</param>
        /// <param name="row">The row.</param>
        /// <param name="catalog">The catalog.</param>
        private void GetNonMandatoryValues(ExcelWorksheet adlibWorksheet, string row, LibraryCatalog catalog)
        {
            var sanitizer = new HtmlSanitizer();
            var issueYear = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.IssueYear] + row].Text;
            if (!string.IsNullOrWhiteSpace(issueYear) && issueYear.IsNumeric() && int.TryParse(issueYear, NumberStyles.None, CultureInfo.InvariantCulture, out int numericYear) && numericYear > 0)
            {
                catalog.IssueYear = numericYear;
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.SeriesTitle] + row].Text))
            {
                catalog.SeriesTitle = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.SeriesTitle] + row].Text;
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.SeriesNumber] + row].Text))
            {
                catalog.SeriesNumber = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.SeriesNumber] + row].Text;
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.PlaceOfPublication] + row].Text))
            {
                catalog.PlaceOfPublication = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.PlaceOfPublication] + row].Text;
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.NumberOfPages] + row].Text))
            {
                catalog.NumberOfPages = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.NumberOfPages] + row].Text;
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Author] + row].Text))
            {
                catalog.Authors.Add(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Author] + row].Text);
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AuthorName] + row].Text))
            {
                catalog.Authors.Add(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AuthorName] + row].Text);
            }
            catalog.Summary = !string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Summary] + row].Text) ? sanitizer.Sanitize(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Summary] + row].Text) : string.Empty;
            catalog.Edition = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Edition] + row].Text;
            catalog.Language = adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.LanguageCode] + row].Text;
        }

        /// <summary>
        /// Constructs the title.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns consolidate title
        /// </returns>
        private string ConstructTitle(ExcelWorksheet worksheet, string row)
        {
            var leadWordTitle = worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.LeadWordTitle] + row].Text;
            var title = worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Title] + row].Text;
            var titleVolumn = worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.TitleVolumn] + row].Text;
            var adlidTilte = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", leadWordTitle, title, titleVolumn);
            return adlidTilte;
        }

        /// <summary>
        /// Constructs the annotation.
        /// </summary>
        /// <param name="adlibWorksheet">The adlib worksheet.</param>
        /// <param name="row">The row.</param>
        /// <returns></returns>
        private string ConstructAnnotation(ExcelWorksheet adlibWorksheet, string row)
        {
            var annotation = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AnnotationComments] + row].Text))
            {
                annotation.Append(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AnnotationComments] + row].Text).Append(" ");
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AnnotationHolding] + row].Text))
            {
                annotation.Append(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AnnotationHolding] + row].Text).Append(" ");
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AnnotationLastReceivedCopy] + row].Text))
            {
                annotation.Append(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AnnotationLastReceivedCopy] + row].Text).Append(" ");
            }
            if (!string.IsNullOrWhiteSpace(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AnnotationNotes] + row].Text))
            {
                annotation.Append(adlibWorksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.AnnotationNotes] + row].Text).Append(" ");
            }
            return annotation.Length > 0 ? annotation.ToString() : string.Empty;
        }

        /// <summary>
        /// Initializes the excel columns.
        /// </summary>
        private void InitializeAdlibsExcelColumns()
        {
            _adlibsExcelColumns = new Dictionary<string, string>
            {
                {AdlibCatalogExcelColumnName.Priref, string.Empty},
                {AdlibCatalogExcelColumnName.AnnotationNotes, string.Empty},
                {AdlibCatalogExcelColumnName.AnnotationHolding, string.Empty},
                {AdlibCatalogExcelColumnName.AnnotationLastReceivedCopy, string.Empty},
                {AdlibCatalogExcelColumnName.AnnotationComments, string.Empty},
                {AdlibCatalogExcelColumnName.IssueYear, string.Empty},
                {AdlibCatalogExcelColumnName.NumberOfPages, string.Empty},
                {AdlibCatalogExcelColumnName.DocumentType, string.Empty},
                {AdlibCatalogExcelColumnName.Edition, string.Empty},
                {AdlibCatalogExcelColumnName.Isbn, string.Empty},
                {AdlibCatalogExcelColumnName.Issn, string.Empty},
                {AdlibCatalogExcelColumnName.PlaceOfPublication, string.Empty},
                {AdlibCatalogExcelColumnName.Summary, string.Empty},
                {AdlibCatalogExcelColumnName.SeriesNumber, string.Empty},
                {AdlibCatalogExcelColumnName.SeriesTitle, string.Empty},
                {AdlibCatalogExcelColumnName.LanguageCode, string.Empty},
                {AdlibCatalogExcelColumnName.LeadWordTitle, string.Empty},
                {AdlibCatalogExcelColumnName.Title, string.Empty},
                {AdlibCatalogExcelColumnName.TitleVolumn, string.Empty},
                {AdlibCatalogExcelColumnName.Publisher, string.Empty},
                {AdlibCatalogExcelColumnName.Keyword, string.Empty},
                {AdlibCatalogExcelColumnName.Author, string.Empty},
                {AdlibCatalogExcelColumnName.AuthorName, string.Empty},
                {AdlibCatalogExcelColumnName.UrlTitle, string.Empty},
                {AdlibCatalogExcelColumnName.Url, string.Empty},
                {AdlibCatalogExcelColumnName.LawArea, string.Empty},
                {AdlibCatalogExcelColumnName.BibliographicalForm, string.Empty},
                {AdlibCatalogExcelColumnName.CatalogNumber, string.Empty},
                {AdlibCatalogExcelColumnName.VindplaatsStatus, string.Empty},
                {AdlibCatalogExcelColumnName.VindplaatsNote, string.Empty},
                {AdlibCatalogExcelColumnName.HomeSite, string.Empty},
                {AdlibCatalogExcelColumnName.BookCode, string.Empty},
                {AdlibCatalogExcelColumnName.LocationCode, string.Empty},
            };
        }

        /// <summary>
        /// Sets the worksheet column address.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        private void SetWorksheetColumnAddress(ExcelWorksheet worksheet)
        {
            foreach (var firstRowCell in worksheet.Cells[worksheet.Dimension.Start.Row, worksheet.Dimension.Start.Column, 1, worksheet.Dimension.End.Column])
            {
                if (_adlibsExcelColumns.ContainsKey(firstRowCell.Text.Trim()) && string.IsNullOrWhiteSpace(_adlibsExcelColumns[firstRowCell.Text.Trim()]))
                {
                    _adlibsExcelColumns[firstRowCell.Text.Trim()] = firstRowCell.Address.Substring(0, firstRowCell.Address.Length - 1);
                }
            }
        }

        /// <summary>
        /// Gets the publisher details.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="row">The row.</param>
        /// <param name="catalog">The catalog.</param>
        private void GetPublisherDetails(ExcelWorksheet worksheet, string row, LibraryCatalog catalog)
        {
            var publisherCode = worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.Publisher] + row].Text;
            var publisher = GetPublisherMapping(publisherCode);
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
        /// <returns>
        /// Return publisher from per defined mapping file
        /// </returns>
        private PublisherMapping GetPublisherMapping(string code)
        {
            var publisherMapping = CustomMappings?.Publishers.Where(x => x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            return publisherMapping ?? new PublisherMapping { Publisher = LI.Core.Common.Constants.PublisherName.Diversen };
        }

        /// <summary>
        /// Gets the document mapping.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Return document type mapping from pre defined json file mapping. 
        /// </returns>
        private DocumentTypeMapping GetDocumentTypeMapping(ExcelWorksheet worksheet, string row)
        {
            var docMaterial = CustomMappings?.DocumentTypes.Where(x => x.Code.Equals(worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.DocumentType] + row].Text, StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault() ?? new DocumentTypeMapping { DocumentType = "Onbekend" };
            return docMaterial;
        }

        /// <summary>
        /// Gets the law area mapping.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns adlib law-area mapping from per-defined json files
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Shelfmark")]
        private JurisdictionMapping GetLawAreaMapping(ExcelWorksheet worksheet, string row)
        {
            var lawArea = new JurisdictionMapping { LIJurisdiction = "Algemeen" };
            var shelfmarkCode = worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.LawArea] + row].Text;
            var removeSpace = Regex.Replace(shelfmarkCode, @"\s", "", RegexOptions.None, TimeSpan.FromSeconds(60));
            var regExp = new Regex(@"^([A0-9Z]{3,6})+", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(60));
            var match = regExp.Match(removeSpace);
            if (match.Success)
            {
                var lawCode = Regex.Replace(match.Value, @"\D", "", RegexOptions.None, TimeSpan.FromSeconds(60));
                if (!string.IsNullOrWhiteSpace(lawCode))
                {
                    foreach (var jurisdiction in CustomMappings.Jurisdictions)
                    {
                        var range = jurisdiction.Code.Split("-".ToCharArray()).Select(int.Parse).ToList();
                        if (range.Count > 0 && int.Parse(lawCode, CultureInfo.InvariantCulture) <= range[1] && int.Parse(lawCode, CultureInfo.InvariantCulture) >= range[0])
                        {
                            lawArea = new JurisdictionMapping { LIJurisdiction = jurisdiction.LIJurisdiction };
                            break;
                        }
                    }
                }
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Law-Area mapping details: [Copy.Shelfmark value:{1}]  [Extract Code:{2}]  [Law-Area LI:{3}].", row, shelfmarkCode, lawCode, lawArea.LIJurisdiction) });
            }
            return lawArea;
        }

        /// <summary>
        /// Gets the material mapping.
        /// </summary>
        /// <param name="materialCode">The material code.</param>
        /// <returns>
        /// Returns material information from pre defined json mapping
        /// </returns>
        private DocumentTypeMapping GetMaterialMapping(string materialCode)
        {
            var docMaterial = CustomMappings?.Materials.Where(x => x.Code.Equals(materialCode, StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            return docMaterial;
        }

        /// <summary>
        /// Gets the library catalog information.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="libraryCatalogs">The library catalogs.</param>
        /// <returns>
        /// Returns physical book location information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private void GetLibraryCatalogInformation(ExcelWorksheet worksheet, ICollection<LibraryCatalog> libraryCatalogs)
        {
            for (var excelRow = 2; excelRow <= worksheet.Dimension.End.Row; excelRow++)
            {
                var row = excelRow.ToString(CultureInfo.InvariantCulture);
                var libraryCatalog = libraryCatalogs.FirstOrDefault(x => x.CatalogNumber == worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.CatalogNumber] + row].Text);
                libraryCatalog?.BookLocations.Add(new LibraryCatalogInformation { Place = string.Format(CultureInfo.InvariantCulture, "{0} {1}", worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.VindplaatsStatus] + row].Text, worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.VindplaatsNote] + row].Text), Material = GetMaterialMapping(libraryCatalog.MaterialCode)?.Material, Location = worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.HomeSite] + row].Text, PlaceCode = worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.LocationCode] + row].Text, BookCode = string.Format(CultureInfo.InvariantCulture, "{0}", worksheet.Cells[_adlibsExcelColumns[AdlibCatalogExcelColumnName.BookCode] + row].Text) });
            }
        }
        #endregion
    }
}