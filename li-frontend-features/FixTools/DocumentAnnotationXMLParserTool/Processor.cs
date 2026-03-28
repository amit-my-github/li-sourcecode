using DocumentAnnotationXMLParserTool.Configuration;
using DocumentAnnotationXMLParserTool.Logging;
using DocumentAnnotationXMLParserTool.Models;
using LI.Core.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace DocumentAnnotationXMLParserTool
{
    public class Processor : IProcessor
    {

        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="xmlParser">The XML parser.</param>
        public Processor(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        public void Process()
        {
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData { Message = "Process started." });
                var documentAnnotations = GetDocumentAnnotations();
                if (documentAnnotations.HasData())
                {
                    TruncateTable();
                    var documentHighlightedAnnotations = new List<DocumentAnnotationHighlightedText>();
                    _logger.Info(new LogData { Message = string.Format("Total {0} document annotation(s) found.", documentAnnotations.Tables[0].Rows.Count) });
                    foreach (DataRow documentAnnotation in documentAnnotations.Tables[0].Rows)
                    {
                        var xfdf = documentAnnotation.Field<string>("XFDF");
                        var highlightAnnotations = XmlParser.Parse<DocumentHighlighted>(xfdf);
                        if (highlightAnnotations != null && highlightAnnotations.Annots != null && highlightAnnotations.Annots != null && highlightAnnotations.Annots.Highlight.HasItem())
                        {
                            foreach (var item in highlightAnnotations.Annots.Highlight)
                            {
                                documentHighlightedAnnotations.Add(new DocumentAnnotationHighlightedText
                                {
                                    AnnotationId = item.Name,
                                    HighlightedText = ReplaceNewLineAndWhiteSpace(JsonConvert.DeserializeObject<AnnotationPreview>(item.TrnCustomData.Bytes).HighlightedText),
                                    PageNumber = Convert.ToInt32(item.Page, CultureInfo.InvariantCulture) + 1,
                                    SourceId = documentAnnotation.Field<int>("SourceId"),
                                    UserId = documentAnnotation.Field<int>("UserId"),
                                    DocumentAnnotationId = documentAnnotation.Field<long>("Id"),
                                    AddedDate = ParseDate(item.Date)
                                });
                            }
                        }
                    }
                    _logger.Info(new LogData { Message = string.Format("Total {0} document highlighted annotations found.", documentHighlightedAnnotations.Count) });
                    AddDocumentHighlightedAnnotations(documentHighlightedAnnotations);
                }
                else
                {
                    _logger.Info(new LogData { Message = "No document annotation(s) found." });
                }
                _logger.Info(new LogData { Message = "Process finished." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Replaces the new line and white space.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns text
        /// </returns>
        private static string ReplaceNewLineAndWhiteSpace(string text)
        {
            return !string.IsNullOrEmpty(text) ? text.Replace("\n", " ").Replace("\r", " ").Replace("\t", " ").Replace("  ", " ") : string.Empty;
        }

        /// <summary>
        /// Gets the document annotations.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private DataSet GetDocumentAnnotations()
        {
            const string query = "SELECT * FROM DocumentAnnotation";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(query);
            }
        }

        /// <summary>
        /// Truncates the table.
        /// </summary>
        private void TruncateTable()
        {
            const string query = "truncate table DocumentAnnotationHighlightedText";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.ExecuteNonQuery(query);
            }
        }

        /// <summary>
        /// Adds the document highlighted annotations.
        /// </summary>
        /// <param name="documentHighlightedAnnotations">The document highlighted annotations.</param>
        private void AddDocumentHighlightedAnnotations(ICollection<DocumentAnnotationHighlightedText> documentAnnotationHighlightedTexts)
        {
            if (documentAnnotationHighlightedTexts.HasItem())
            {
                _logger.Info(new LogData { Message = $"Total {documentAnnotationHighlightedTexts.Count} document highlighted annotations will be added." });
                _logger.Info(new LogData { Message = "Process to add document highlighted annotations into the database table is started." });
                var sqlQuery = "INSERT INTO DocumentAnnotationHighlightedText ([UserId], [SourceId], [AnnotationId], [PageNumber], [HighlightedText], [AddedDate]) VALUES (@UserId, @SourceId, @AnnotationId, @PageNumber, @HighlightedText, @AddedDate)";
                using (var objDb = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
                {
                    foreach (var document in documentAnnotationHighlightedTexts)
                    {
                        try
                        {
                            objDb.AddParameter("@UserId", document.UserId);
                            objDb.AddParameter("@SourceId", document.SourceId);
                            objDb.AddParameter("@AnnotationId", document.AnnotationId);
                            objDb.AddParameter("@PageNumber", document.PageNumber);
                            objDb.AddParameter("@HighlightedText", document.HighlightedText);
                            objDb.AddParameter("@AddedDate", document.AddedDate);
                            objDb.ExecuteNonQuery(sqlQuery);
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(new LogData { Message = $"Something went wrong while adding new document highlighted annotation. DocumentAnnotation Id: { document.DocumentAnnotationId }, Data: {JsonConvert.SerializeObject(document)}, Error Message: {ex.Message}" });
                        }
                        _logger.Info(new LogData { Message = "Document highlighted annotation Info: ", SourceId = document.SourceId, UserId = document.UserId, AnnotationId = document.AnnotationId });
                    }
                }
                _logger.Info(new LogData { Message = "Process to add document highlighted annotations into the database table is completed." });
            }
            else
            {
                _logger.Info(new LogData { Message = $"No addition in document highlighted annotation." });
            }
        }

        /// <summary>
        /// Parses the date.
        /// </summary>
        /// <param name="providedDate">The provided date.</param>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private static DateTime ParseDate(string providedDate)
        {
            try
            {
                string[] formats = { "yyyyMMddHHmmss" };
                providedDate = providedDate.Split(':')[1];
                if (providedDate.Contains("+"))
                {
                    providedDate = providedDate.Split('+')[0];
                }
                var dateFormatIsValid = DateTime.TryParseExact(
                providedDate,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime validDate);
                return dateFormatIsValid ? validDate : DateTime.Now;
            }
            catch (Exception)
            {
                return DateTime.Now;
            }
        }

        #endregion
    }
}
