using Ganss.Xss;
using LI.Core.Extensions;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Mapping;
using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser.Data;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.LibraryCatalogImporter.Parser.Bibis.Akd
{
    /// <summary>
    /// Bibis Akd Worksheet Scanner Class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Akd")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
    public class BibisAkdWorksheetScanner : IWorksheetScanner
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
        /// Initializes a new instance of the <see cref="BibisAkdWorksheetScanner"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public BibisAkdWorksheetScanner(ILogger logger)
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
                InitializeMappings();
                var start = worksheet.Dimension.Start;
                var end = worksheet.Dimension.End;
                var startCol = start.Column;
                var startRow = start.Row;
                var endCol = end.Column;
                var endRow = end.Row;
                var columns = GetExcelMaps(startCol, endCol, worksheet, startRow);
                GetCatalogInfo(startRow, endRow, columns, worksheet, libraryCatalogs);
                if (libraryCatalogs.HasItem())
                {
                    _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total:[{0}/{1}] number of records found to Import.", libraryCatalogs.Count, endRow - 1) });
                }
                _logger.Info(new LogData { Message = "Row scanning process is completed:" });
            }
            return libraryCatalogs;
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private void GetCatalogInfo(int startRow, int endRow, IReadOnlyCollection<ExcelMap> columns, ExcelWorksheet worksheet, ICollection<LibraryCatalog> libraryCatalogs)
        {
            var props = typeof(LibraryCatalog).GetProperties()
                .Select(prop =>
                {
                    return new
                    {
                        prop.Name,
                        DisplayName = _catalogExcelColumns.Where(x => x.Value == prop.Name).Select(x => x.Key).FirstOrDefault() ?? string.Empty,
                        PropertyInfo = prop,
                        prop.PropertyType,
                    };
                }).Where(prop => !string.IsNullOrWhiteSpace(prop.DisplayName)).ToList();

            for (var rowIndex = startRow + 1; rowIndex <= endRow; rowIndex++)
            {
                var catalog = new LibraryCatalog
                {
                    RowId = rowIndex
                };
                try
                {
                    if(columns != null && columns.Count > 0)
                    {
#pragma warning disable S2259 // Null pointers should not be dereferenced - Null check is already done.
                        foreach (var column in columns)
                        {
                            catalog.ColumnName = column.Name;
                            var value = worksheet.Cells[rowIndex, column.Index].Value;
                            var valueStr = value == null ? string.Empty : value.ToString().Trim();
                            var prop = string.IsNullOrWhiteSpace(column.MappedTo) ? null : props.First(p => p.Name.Equals(column.MappedTo, StringComparison.OrdinalIgnoreCase));
                            if (prop != null)
                            {
                                if (string.Equals(column.Name, BibisExcelColumnName.Title, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                                {
                                    _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, BibisExcelColumnName.Title, worksheet.Cells[rowIndex, column.Index].Address) });
                                    continue;
                                }
                                if (string.Equals(column.Name, BibisExcelColumnName.Categorie, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                                {
                                    _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, BibisExcelColumnName.Categorie, worksheet.Cells[rowIndex, column.Index].Address) });
                                    continue;
                                }
                                if (string.Equals(column.Name, BibisExcelColumnName.Uitgever, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                                {
                                    _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, BibisExcelColumnName.Uitgever, worksheet.Cells[rowIndex, column.Index].Address) });
                                    continue;
                                }
                                var propertyType = prop.PropertyType;
                                var parsedValue = GetParsedValue(propertyType, valueStr);
                                prop.PropertyInfo.SetValue(catalog, parsedValue);
                            }
                        }
#pragma warning restore S2259 // Null pointers should not be dereferenced
                    }
                    catalog.DocumentType = GetDocumentMapping(catalog.DocumentTypeAndMaterialCode, rowIndex, catalog.ColumnName)?.DocumentType;
                    if (string.IsNullOrWhiteSpace(catalog.DocumentType))
                    {
                        continue;
                    }
                    GetPublisherDetails(catalog.Publisher, rowIndex, catalog);
                    GetLawAreas(catalog);
                    GetOtherExcelValues(catalog);
                    GetCatalogUrls(catalog.Url, catalog.UrlTitle, catalog);
                    var skip = GetLibraryCatalogInformation(rowIndex, catalog, libraryCatalogs);
                    if (!skip)
                    {
                        libraryCatalogs.Add(catalog);
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Error: {0} occurred at [row] {1} number and column name {2}.", ex.Message, rowIndex, catalog.ColumnName) });
                }
            }
        }

        /// <summary>
        /// Gets the excel maps.
        /// </summary>
        /// <param name="startCol">The start col.</param>
        /// <param name="endCol">The end col.</param>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="startRow">The start row.</param>
        /// <returns></returns>
        private List<ExcelMap> GetExcelMaps(int startCol, int endCol, ExcelWorksheet worksheet, int startRow)
        {
            var mapColumn = new List<ExcelMap>();
            for (int col = startCol; col <= endCol; col++)
            {
                var cellValue = (worksheet.Cells[startRow, col].Value ?? string.Empty).ToString().Trim();
                if (!string.IsNullOrWhiteSpace(cellValue) && _catalogExcelColumns.Count > 0 && _catalogExcelColumns.ContainsKey(cellValue))
                {
                    mapColumn.Add(new ExcelMap()
                    {
                        Name = cellValue,
                        MappedTo = _catalogExcelColumns[cellValue],
                        Index = col,
                    });
                }
            }
            return mapColumn;
        }

        /// <summary>
        /// Initializes the mappings.
        /// </summary>
        private void InitializeMappings()
        {
            _catalogExcelColumns = new Dictionary<string, string>
            {
                {BibisExcelColumnName.Bibiscode, "Bibiscode"},
                {BibisExcelColumnName.Categorie, "DocumentTypeAndMaterialCode"},
                {BibisExcelColumnName.StamboeknrLeveranciernr, "BookCode"},
                {BibisExcelColumnName.Title, "Title"},
                {BibisExcelColumnName.Serietitel, "SeriesTitle"},
                {BibisExcelColumnName.Serienr, "SeriesNumber"},
                {BibisExcelColumnName.Author, "Author"},
                {BibisExcelColumnName.CorporatieveAuteur, "OtherAuthor"},
                {BibisExcelColumnName.PlaatsVanUitgave, "PlaceOfPublication"},
                {BibisExcelColumnName.Uitgever, "Publisher"},
                {BibisExcelColumnName.JaarVanUitgave, "IssueYear"},
                {BibisExcelColumnName.Keywords, "Keyword"},
                {BibisExcelColumnName.GeographicKeyword, "OtherKeyword"},
                {BibisExcelColumnName.Rubriek, "LawArea"},
                {BibisExcelColumnName.Taal, "Language"},
                {BibisExcelColumnName.Webadres, "Url"},
                {BibisExcelColumnName.WebadresOmschrijving, "UrlTitle"},
                {BibisExcelColumnName.Abstract, "Summary"},
                {BibisExcelColumnName.EditieFreqOpnKwa, "Edition"},
                {BibisExcelColumnName.IsbnIssn, "Isbn"},
                {BibisExcelColumnName.CollatieAantalInboeklijst, "NumberOfPages"},
                {BibisExcelColumnName.Vindplaats, "Place"},
                {BibisExcelColumnName.Deelbibliotheek, "LocationCode"},
                {BibisExcelColumnName.Annotation, "Annotation"},
                {BibisExcelColumnName.Cover, "CoverImageFile"},
            };
        }

        /// <summary>
        /// Gets the publisher details.
        /// </summary>
        /// <param name="publisherCode">The publisher code.</param>
        /// <param name="row">The row.</param>
        /// <param name="catalog">The catalog.</param>
        private void GetPublisherDetails(string publisherCode, int row, LibraryCatalog catalog)
        {
            var publisher = GetPublisherMapping(publisherCode, row, BibisExcelColumnName.Uitgever);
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
        /// <returns>
        /// Returns publishers
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "OtherPublisher")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Diversen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = " LI.Core.Common.Constants.PublisherName.Diversen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private PublisherMapping GetPublisherMapping(string code, int row, string column)
        {
            var publisherMapping = CustomMappings?.Publishers.Where(x => x.Code.Equals(code, StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            _logger.Warning(publisherMapping == null ? new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Publisher mapping for the [{1}] publisher is missing for [{2}] column so adding [{3}] publisher.", row, code, column, LI.Core.Common.Constants.PublisherName.Diversen) } : new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Publisher-Mapping-Finding: Code: [{1}] Publisher: [{2}] OtherPublisher: [{3}].", row, publisherMapping.Code, publisherMapping.Publisher, publisherMapping.OtherPublisher) });
            return publisherMapping ?? new PublisherMapping { Publisher = LI.Core.Common.Constants.PublisherName.Diversen };
        }

        /// <summary>
        /// Gets from jurisdiction mapping.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns law-area info 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        private JurisdictionMapping GetJurisdictionMapping(string code)
        {
            return CustomMappings?.Jurisdictions.Where(x => x.Code.Equals(code, StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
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
        private DocumentTypeMapping GetDocumentMapping(string code, int row, string column)
        {
            var docMaterial = CustomMappings?.DocumentTypes.Where(x => x.Code.Equals(code, StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            _logger.Warning(docMaterial == null ? new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Document-Type mapping for [{1}] is missing for [{2}] column so skipping row.", row, code, column) } : new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: DocumentType-Mapping-Finding: Code: [{1}] DocumentType: [{2}].", row, docMaterial.Code, docMaterial.DocumentType) });
            return docMaterial;
        }

        /// <summary>
        /// Gets the material mapping.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="row">The row.</param>
        /// <param name="column">The column.</param>
        /// <returns></returns>
        private DocumentTypeMapping GetMaterialMapping(string code, int row, string column)
        {
            var docMaterial = CustomMappings?.DocumentTypes.Where(x => x.Code.Equals(code, StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
            _logger.Warning(docMaterial == null ? new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Material mapping for [{1}] is missing for [{2}] column so skipping row.", row, code, column) } : new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Material-Mapping-Finding: Code: [{1}] Material: [{2}].", row, docMaterial.Code, docMaterial.Material) });
            return docMaterial;
        }

        /// <summary>
        /// Gets the library catalog information.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <param name="catalog">The catalog.</param>
        /// <param name="libraryCatalogs">The library catalogs.</param>
        /// <returns>
        /// Returns bool indication weather skip to add a row or not.
        /// </returns>
        private bool GetLibraryCatalogInformation(int row, LibraryCatalog catalog, ICollection<LibraryCatalog> libraryCatalogs)
        {
            var isSkip = false;
            var libraryCatalog = libraryCatalogs.FirstOrDefault(x => x.Bibiscode == catalog.Bibiscode);
            if (libraryCatalog != null)
            {
                libraryCatalog.BookLocations.Add(new LibraryCatalogInformation { Place = catalog.Place, Material = GetMaterialMapping(catalog.DocumentTypeAndMaterialCode, row, BibisCatalogExcelColumnName.DocumentType)?.Material, Location = catalog.LocationCode, PlaceCode = string.Empty, BookCode = catalog.BookCode });
                isSkip = true;
            }
            else
            {
                catalog.BookLocations.Add(new LibraryCatalogInformation { Place = catalog.Place, Material = GetMaterialMapping(catalog.DocumentTypeAndMaterialCode, row, BibisCatalogExcelColumnName.DocumentType)?.Material, Location = catalog.LocationCode, PlaceCode = string.Empty, BookCode = catalog.BookCode });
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
        /// <param name="cellAddress">The cell address.</param>
        /// <returns>
        /// Returns mandatory missing message
        /// </returns>
        private static string GetMandatoryMessage(int row, string column, string cellAddress)
        {
            return string.Format(CultureInfo.InvariantCulture, "[Row:{0}]: Mandatory column [{1}] value is missing at [Cell: {2}] so skipping row.", row, column, cellAddress);
        }

        /// <summary>
        /// Gets the non mandatory values.
        /// </summary>
        /// <param name="catalog">The catalog.</param>
        private static void GetOtherExcelValues(LibraryCatalog catalog)
        {
            var sanitizer = new HtmlSanitizer();
            var coverImage = catalog.CoverImageFile;
            if (!string.IsNullOrWhiteSpace(catalog.CoverImageFile))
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
            if (!string.IsNullOrWhiteSpace(catalog.Author))
            {
                catalog.Authors.AddRange(Array.ConvertAll(catalog.Author.Split(";".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(catalog.OtherAuthor))
            {
                catalog.Authors.AddRange(Array.ConvertAll(catalog.OtherAuthor.Split(";".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(catalog.Keyword))
            {
                catalog.Keywords.AddRange(Array.ConvertAll(catalog.Keyword.Split("/".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(catalog.OtherKeyword))
            {
                catalog.Keywords.AddRange(Array.ConvertAll(catalog.OtherKeyword.Split("/".ToCharArray()), p => p.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(catalog.Summary))
            {
                catalog.Summary = sanitizer.Sanitize(catalog.Summary);
            }
        }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="catalog">The catalog.</param>
        private void GetLawAreas(LibraryCatalog catalog)
        {
            var lawAreas = new List<string>();
            if (!string.IsNullOrWhiteSpace(catalog.LawArea))
            {
                lawAreas.AddRange(Array.ConvertAll(catalog.LawArea.Split("/".ToCharArray()), p => p.Trim()));
            }
            if (lawAreas.Count > 0)
            {
                foreach (var lawArea in lawAreas)
                {
                    var mappedLawArea = GetJurisdictionMapping(lawArea)?.LIJurisdiction;
                    catalog.LawAreas.Add(mappedLawArea);
                }
            }
        }

        /// <summary>
        /// Gets the parsed value.
        /// </summary>
        /// <param name="propertyType">Type of the property.</param>
        /// <param name="valueStr">The value string.</param>
        /// <returns>Returns the parsed value.</returns>
        private static object GetParsedValue(Type propertyType, string valueStr)
        {
            object parsedValue = null;
            if (propertyType == typeof(int?) || propertyType == typeof(int))
            {
                if (!int.TryParse(valueStr, out var val))
                {
                    val = default(int);
                }
                parsedValue = val;
            }
            else if (propertyType == typeof(string))
            {
                parsedValue = valueStr;
            }
            return parsedValue;
        }

        #endregion
    }
}