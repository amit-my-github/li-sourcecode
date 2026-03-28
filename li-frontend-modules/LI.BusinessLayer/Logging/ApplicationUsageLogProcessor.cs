using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Application usage log processor class
    /// </summary>
    public class ApplicationUsageLogProcessor : BusinessBase, ILogProcessor
    {
        #region Member variables

        /// <summary>
        /// The solr timeout
        /// </summary>
        public const int SolrTimeout = 30000;

        /// <summary>
        /// The application log data filler
        /// </summary>
        private readonly IApplicationUsageLogDataFiller _applicationLogDataFiller;

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageLogProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="applicationLogDataFiller">The application log data filler.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        public ApplicationUsageLogProcessor(string subSiteCode, IApplicationUsageLogDataFiller applicationLogDataFiller, ISolrIndexer solrIndexer)
        {
            _applicationLogDataFiller = applicationLogDataFiller;
            _solrIndexer = solrIndexer;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _applicationLogDataFiller.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _applicationLogDataFiller.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified message body.
        /// </summary>
        /// <param name="messageBody">The message body.</param>
        public void Process(object messageBody)
        {
            if (messageBody == null) return;
            var log = DeserializeMessage<ApplicationUsageLog>(messageBody);
            if (log != null)
            {
                _applicationLogDataFiller.FillData(log);
                AddLog(log);
            }
        }

        /// <summary>
        /// Deserializes the message.
        /// </summary>
        /// <typeparam name="T">Type of data</typeparam>
        /// <param name="body">The body.</param>
        /// <returns>
        /// Returns deserialized data
        /// </returns>
        public static T DeserializeMessage<T>(object body)
        {
            return body != null ? JsonConvert.DeserializeObject<T>(body.ToString()) : default;
        }

        /// <summary>
        /// Adds the log.
        /// </summary>
        /// <param name="log">The log.</param>
        private void AddLog(ApplicationUsageLog log)
        {
            var document = GetSolrDocument(log);
            var configuration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), SolrTimeout);
            var status = _solrIndexer.Add(configuration, new List<SolrDocument> { document });
            if (status != HttpStatusCode.OK)
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Unable to log application usage. Response status: {0}", status));
            }
        }

        /// <summary>
        /// Gets the solr document.
        /// </summary>
        /// <param name="log">The log.</param>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        private static SolrDocument GetSolrDocument(ApplicationUsageLog log)
        {
            const DayOfWeek firstDayOfWeek = DayOfWeek.Monday;
            var fields = new List<DocumentField>
                {
                    new DocumentField(AppUsageIndex.Id, string.IsNullOrWhiteSpace(log.Id) ? Guid.NewGuid().ToString() : log.Id),
                    new DocumentField(AppUsageIndex.Timestamp, log.Timestamp),
                    new DocumentField(AppUsageIndex.ShortTimestamp, log.Timestamp.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture)),
                    new DocumentField(AppUsageIndex.Year, log.Timestamp.Year),
                    new DocumentField(AppUsageIndex.Week, Core.Globalization.Calendar.GetWeek(log.Timestamp, firstDayOfWeek)),
                    new DocumentField(AppUsageIndex.Quarter, Core.Globalization.Calendar.GetQuarter(log.Timestamp.Month)),
                    new DocumentField(AppUsageIndex.Month, log.Timestamp.Month)
                };

            FillIntegerTypeData(fields, AppUsageIndex.EventId, log.EventId);
            FillIntegerTypeData(fields, AppUsageIndex.SearchTypeId, log.SearchTypeId);
            FillIntegerTypeData(fields, AppUsageIndex.UserId, log.UserId);
            FillTextTypeData(fields, AppUsageIndex.DocumentUrl, log.DocumentUrl);
            FillTextTypeData(fields, AppUsageIndex.DocumentSource, log.DocumentSource);
            FillTextTypeData(fields, AppUsageIndex.FilterUsed, log.FilterUsed);
            FillTextTypeData(fields, AppUsageIndex.ChangesMade, log.ChangesMade);
            FillIntegerTypeData(fields, AppUsageIndex.ChangeByUserId, log.ChangesMadeByUserId);
            FillTextTypeData(fields, AppUsageIndex.Remarks, log.Remarks);
            FillTextTypeData(fields, AppUsageIndex.DocumentId, log.DocumentId);
            FillIntegerTypeData(fields, AppUsageIndex.AppId, log.ApplicationId);
            FillTextTypeData(fields, AppUsageIndex.Publisher, log.Publisher);
            FillIntegerTypeData(fields, AppUsageIndex.CompanyId, log.CompanyId);
            FillTextTypeData(fields, AppUsageIndex.Department, log.Department);
            FillTextTypeData(fields, AppUsageIndex.FunctionArea, log.FunctionArea);
            FillIntegerTypeData(fields, AppUsageIndex.SiteId, log.SubSiteId);
            FillTextTypeData(fields, AppUsageIndex.AdminCompanyName, log.AdministratorCompanyName);
            FillTextTypeData(fields, AppUsageIndex.AdminName, log.AdministratorName);
            FillIntegerTypeData(fields, AppUsageIndex.CustomerCompanyId, log.CustomerCompanyId);
            FillTextTypeData(fields, AppUsageIndex.CustomerCompanyName, log.CustomerCompanyName);
            FillTextTypeData(fields, AppUsageIndex.SearchText, log.SearchText);
            FillTextTypeData(fields, AppUsageIndex.FilterPath, log.FilterPath);
            FillTextTypeData(fields, AppUsageIndex.CampaignTemplate, log.CampaignTemplate);
            FillTextTypeData(fields, AppUsageIndex.IpAddress, log.IpAddress);
            FillTextTypeData(fields, AppUsageIndex.Channel, log.Channel);
            FillTextTypeData(fields, AppUsageIndex.Token, log.Token);
            FillTextTypeData(fields, AppUsageIndex.VisitedSource, log.VisitedSource);
            FillTextTypeData(fields, AppUsageIndex.SearchSessionId, log.SearchSessionId);
            FillTextTypeData(fields, AppUsageIndex.DwellId, log.DwellId);
            FillIntegerTypeData(fields, AppUsageIndex.Duration, log.Duration);
            FillIntegerTypeData(fields, AppUsageIndex.PaginationCount, log.PaginationCount);
            FillDoubleTypeData(fields, AppUsageIndex.Difference, log.Difference);
            FillIntegerTypeData(fields, AppUsageIndex.DocumentPosition, log.DocumentPosition);
            FillBooleanTypeData(fields, AppUsageIndex.IsRemoved, log.IsRemoved);
            FillTextTypeData(fields, AppUsageIndex.AutoCompleteSearchText, log.AutoCompleteSearchText);
            FillTextTypeData(fields, AppUsageIndex.AutoCompleteCategory, log.AutoCompleteCategory);
            FillIntegerTypeData(fields, AppUsageIndex.AutoCompleteResultPosition, log.AutoCompleteResultPosition);
            FillTextTypeData(fields, AppUsageIndex.RunId, log.RunId);
            FillTextTypeData(fields, AppUsageIndex.CustomerSegment, log.CustomerSegment);
            FillTextTypeData(fields, AppUsageIndex.CustomerSegmentUnit, log.CustomerSegmentUnit);
            FillTextTypeData(fields, AppUsageIndex.ResponseHeader, log.ResponseHeader);
            FillTextTypeData(fields, AppUsageIndex.DocumentIds, log.DocumentIds);
            FillIntegerTypeDataWithZero(fields, AppUsageIndex.SatisfactionScore, log.SatisfactionScore);
            FillTextTypeData(fields, AppUsageIndex.Topic, log.Topic);
            FillTextTypeData(fields, AppUsageIndex.Subtopic, log.Subtopic);
            FillTextTypeData(fields, AppUsageIndex.AutoCompletePreSearchText, log.AutoCompletePreSearchText);
            FillIntegerTypeData(fields, AppUsageIndex.AutoCompleteKeystrokesSaved, log.AutoCompleteKeystrokesSaved);
            FillTextTypeData(fields, AppUsageIndex.LanguageCode, log.LanguageCode);
            FillTextTypeData(fields, AppUsageIndex.Browser, log.Browser);
            FillIntegerTypeData(fields, AppUsageIndex.ResponseTime, log.ResponseTime);
            FillTextTypeData(fields, AppUsageIndex.UserEmailAddress, log.UserEmailAddress);
            FillIntegerTypeData(fields, AppUsageIndex.Licenses, log.Licenses);
            FillTextTypeData(fields, AppUsageIndex.BookPurchasedFrom, log.BookPurchasedFrom);
            FillIntegerTypeData(fields, AppUsageIndex.AutoClickResponseTime, log.AutoClickResponseTime);
            SetBookShopFields(log, fields);
            FillTextTypeData(fields, AppUsageIndex.SourceType, log.SourceType);
            FillTextTypeData(fields, AppUsageIndex.PresentationType, log.PresentationType);
            SetQueryAssistantFields(log, fields);
            ParallelPrecedentsFields(log, fields);

            if (log.TotalResult.HasValue)
            {
                fields.Add(new DocumentField(AppUsageIndex.TotalResult, log.TotalResult.Value));
            }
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
        public static void FillIntegerTypeData(ICollection<DocumentField> fields, string field, int? value)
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
        public static void FillTextTypeData(ICollection<DocumentField> fields, string field, string value)
        {
            if (fields != null && !string.IsNullOrWhiteSpace(value))
            {
                fields.Add(new DocumentField(field, value.RemoveASCIIControlCharacters()));
            }
        }

        /// <summary>
        /// Fills the double type data.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        public static void FillDoubleTypeData(ICollection<DocumentField> fields, string field, double? value)
        {
            if (fields != null && value.HasValue && value.Value > 0)
            {
                fields.Add(new DocumentField(field, value.Value));
            }
        }

        /// <summary>
        /// Fills the boolean type data.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        public static void FillBooleanTypeData(ICollection<DocumentField> fields, string field, bool? value)
        {
            if (fields != null && value.HasValue)
            {
                fields.Add(new DocumentField(field, value.Value));
            }
        }

        /// <summary>
        /// Fills the float type data.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        public static void FillFloatTypeData(ICollection<DocumentField> fields, string field, float? value)
        {
            if (fields != null && value.HasValue && value.Value > 0)
            {
                fields.Add(new DocumentField(field, value.Value));
            }
        }

        /// <summary>
        /// Fills the string collection data.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        private static void FillStringCollectionData(ICollection<DocumentField> fields, string field, ICollection<string> value)
        {
            if (fields != null && value.Count > 0)
            {
                fields.Add(new DocumentField(field, value));
            }
        }

        /// <summary>
        /// Fills the integer type data with zero.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        private static void FillIntegerTypeDataWithZero(ICollection<DocumentField> fields, string field, int? value)
        {
            if (fields != null && value.HasValue)
            {
                fields.Add(new DocumentField(field, value.Value));
            }
        }

        /// <summary>
        /// Fills the long type data.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        private static void FillLongTypeData(ICollection<DocumentField> fields, string field, long? value)
        {
            if (fields != null && value.HasValue && value.Value > 0)
            {
                fields.Add(new DocumentField(field, value.Value));
            }
        }

        /// <summary>
        /// Sets the book shop fields.
        /// </summary>
        /// <param name="log">The log.</param>
        /// <param name="fields">The fields.</param>
        private static void SetBookShopFields(ApplicationUsageLog log, List<DocumentField> fields)
        {
            FillStringCollectionData(fields, AppUsageIndex.IsbnIssn, log.IsbnIssn);
            FillTextTypeData(fields, AppUsageIndex.BookTitle, log.BookTitle);
            FillFloatTypeData(fields, AppUsageIndex.OrderAmount, log.OrderAmount);
            FillTextTypeData(fields, AppUsageIndex.PaymentProviderId, log.PaymentProviderId);
            FillTextTypeData(fields, AppUsageIndex.OrderReferenceId, log.OrderReferenceId);
            FillFloatTypeData(fields, AppUsageIndex.BookPrice, log.BookPrice);
            FillTextTypeData(fields, AppUsageIndex.OrderStatus, log.OrderStatus);
        }

        /// <summary>
        /// Sets the query assistant fields.
        /// </summary>
        /// <param name="log">The log.</param>
        /// <param name="fields">The fields.</param>
        private static void SetQueryAssistantFields(ApplicationUsageLog log, List<DocumentField> fields)
        {
            FillLongTypeData(fields, AppUsageIndex.ConfigurationId, log.ConfigurationId);
            FillIntegerTypeData(fields, AppUsageIndex.CompletionTokens, log.CompletionTokens);
            FillIntegerTypeData(fields, AppUsageIndex.PromptTokens, log.PromptTokens);
            FillIntegerTypeData(fields, AppUsageIndex.TotalTokens, log.TotalTokens);
            FillTextTypeData(fields, AppUsageIndex.Input, log.Input);
            FillTextTypeData(fields, AppUsageIndex.Output, log.Output);
            FillTextTypeData(fields, AppUsageIndex.Query, log.Query);
            FillTextTypeData(fields, AppUsageIndex.ModifiedQuery, log.ModifiedQuery);
            FillStringCollectionData(fields, AppUsageIndex.LawArea, log.LawAreas);
            FillStringCollectionData(fields, AppUsageIndex.ModifiedLawArea, log.ModifiedLawAreas);
        }

        /// <summary>
        /// Parallels the precedents fields.
        /// </summary>
        /// <param name="log">The log.</param>
        /// <param name="fields">The fields.</param>
        private static void ParallelPrecedentsFields(ApplicationUsageLog log, List<DocumentField> fields)
        {
            FillStringCollectionData(fields, AppUsageIndex.ChunkId, log.ChunkIds);
        }

        #endregion
    }
}
