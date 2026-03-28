using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LibraryBookPurchaseDataMigrationTool
{
    /// <summary>
    /// Solr document provider class.
    /// </summary>
    /// <seealso cref="ISolrDocumentProvider" />
    public class SolrDocumentProvider : ISolrDocumentProvider
    {
        #region Methods

        /// <summary>
        /// Gets the solr document.
        /// </summary>
        /// <param name="log">The log.</param>
        /// <returns>
        /// Returns the solr document
        /// </returns>
        public SolrDocument GetSolrDocument(LibraryBookPurchaseDetail log)
        {
            const DayOfWeek firstDayOfWeek = DayOfWeek.Monday;
            var fields = new List<DocumentField>
            {
                    new DocumentField(AppUsageIndex.Id, Guid.NewGuid().ToString()),
                    new DocumentField(AppUsageIndex.Timestamp, log.Timestamp),
                    new DocumentField(AppUsageIndex.ShortTimestamp, log.Timestamp.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture)),
                    new DocumentField(AppUsageIndex.Year, log.Timestamp.Year),
                    new DocumentField(AppUsageIndex.Week, LI.Core.Globalization.Calendar.GetWeek(log.Timestamp, firstDayOfWeek)),
                    new DocumentField(AppUsageIndex.Quarter, LI.Core.Globalization.Calendar.GetQuarter(log.Timestamp.Month)),
                    new DocumentField(AppUsageIndex.Month, log.Timestamp.Month)
            };
            FillIntegerTypeData(fields, AppUsageIndex.EventId, log.EventId);
            FillIntegerTypeData(fields, AppUsageIndex.UserId, log.UserId);
            FillTextTypeData(fields, AppUsageIndex.DocumentSource, log.DocumentSource);
            FillIntegerTypeData(fields, AppUsageIndex.ChangeByUserId, log.ChangesMadeByUserId);
            FillIntegerTypeData(fields, AppUsageIndex.AppId, log.ApplicationId);
            FillTextTypeData(fields, AppUsageIndex.Publisher, log.Publisher);
            FillIntegerTypeData(fields, AppUsageIndex.CompanyId, log.CompanyId);
            FillTextTypeData(fields, AppUsageIndex.Department, log.Department);
            FillTextTypeData(fields, AppUsageIndex.FunctionArea, log.FunctionArea);
            FillTextTypeData(fields, AppUsageIndex.CustomerSegment, log.CustomerSegment);
            FillTextTypeData(fields, AppUsageIndex.CustomerSegmentUnit, log.CustomerSegmentUnit);
            FillTextTypeData(fields, AppUsageIndex.LanguageCode, log.LanguageCode);
            FillIntegerTypeData(fields, AppUsageIndex.Licenses, log.Licenses);
            FillTextTypeData(fields, AppUsageIndex.BookPurchasedFrom, log.BookPurchasedFrom);
            FillTextTypeData(fields, AppUsageIndex.Remarks, log.Remarks);
            return new SolrDocument
            {
                Fields = fields
            };
        }

        /// <summary>
        /// Fills the integer type data.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        private static void FillIntegerTypeData(ICollection<DocumentField> fields, string field, int? value)
        {
            if (fields != null && value.HasValue && value.Value > 0)
            {
                fields.Add(new DocumentField(field, value.Value));
            }
        }

        /// <summary>
        /// Fills the text type data.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        private static void FillTextTypeData(ICollection<DocumentField> fields, string field, string value)
        {
            if (fields != null && !string.IsNullOrWhiteSpace(value))
            {
                fields.Add(new DocumentField(field, value));
            }
        }

        #endregion
    }
}
