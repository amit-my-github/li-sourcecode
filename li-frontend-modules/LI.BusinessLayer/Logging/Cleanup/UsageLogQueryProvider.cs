using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Logging.Cleanup
{
    /// <summary>
    /// Usage logs query provider.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IUsageLogQueryProvider" />
    public class UsageLogQueryProvider : BusinessBase, IUsageLogQueryProvider
    {
        #region Member Variables

        /// <summary>
        /// Gets the cleanup event schedules.
        /// </summary>
        /// <value>
        /// The cleanup event schedules.
        /// </value>
        private ICollection<CleanupEventSchedule> CleanupEventSchedules { get; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageLogQueryProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public UsageLogQueryProvider(string subSiteCode)
        {
            CleanupEventSchedules = new List<CleanupEventSchedule>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the queries.
        /// </summary>
        /// <returns>
        /// Returns solr query.
        /// </returns>
        public ICollection<ISolrQuery> GetQueries()
        {
            CleanupEventSchedules.Clear();
            SetYearlyCleanupEvents();
            SetMonthlyCleanupEvents();
            return GetSolrQueries();
        }

        /// <summary>
        /// Sets the yearly cleanup events.
        /// </summary>
        private void SetYearlyCleanupEvents()
        {
            var eventsCleanupBeforeYear = GetYearlyCleanupEventSchedule(-1);
            var oneYearsEventIds = new[] { EventType.PasswordChanged, EventType.ContentCreated, EventType.ContentEdited, EventType.NewPasswordGenerated, EventType.PhpRemoveItem, EventType.CustomerSsoSettingsUpdated, EventType.FallbackSettingOn, EventType.FallbackSettingOff, EventType.UpdateLibraryBookPrice, EventType.DossierOwnershipChange, EventType.AlertOwnershipChange };
            eventsCleanupBeforeYear.CleanupEvents.AddRange(oneYearsEventIds.Select(x => new CleanupEvent(x)).ToList());
            eventsCleanupBeforeYear.CleanupEvents.Add(new CleanupEvent(EventType.PublisherSubscriptionApiInvoked, new List<long> { LoggingSearchType.PublisherSubscriptionApiGetCustomers, LoggingSearchType.PublisherSubscriptionApiGetCustomerSubscriptions }));
            CleanupEventSchedules.Add(eventsCleanupBeforeYear);
        }

        /// <summary>
        /// Sets the monthly cleanup events.
        /// </summary>
        private void SetMonthlyCleanupEvents()
        {
            var eventsCleanupBeforeMonth = GetMonthlyCleanupEventSchedule(-1);
            var monthlyEventIds = new[] { EventType.DocumentContentRequestedViaApi, EventType.GenerateAutoLoginToken, EventType.DocumentsRequestedViaApi, EventType.DocumentMetadataRequestedViaApi, EventType.DeletedDocumentsRequestedViaApi };
            eventsCleanupBeforeMonth.CleanupEvents.AddRange(monthlyEventIds.Select(x => new CleanupEvent(x)).ToList());
            CleanupEventSchedules.Add(eventsCleanupBeforeMonth);

            var eventsCleanupBeforeThreeMonths = GetMonthlyCleanupEventSchedule(-3);
            var threeMonthsEventIds = new[] {EventType.VisitedDocument, EventType.VisitedSource};
            eventsCleanupBeforeThreeMonths.CleanupEvents.AddRange(threeMonthsEventIds.Select(x => new CleanupEvent(x)).ToList());
            eventsCleanupBeforeThreeMonths.CleanupEvents.Add(new CleanupEvent(EventType.SearchSessionSearchQuery, new List<long> { LoggingSearchType.SimpleSearch }));
            eventsCleanupBeforeThreeMonths.CleanupEvents.Add(new CleanupEvent(EventType.SearchSessionFilter, new List<long>{LoggingSearchType.SimpleSearch}));
            eventsCleanupBeforeThreeMonths.CleanupEvents.Add(new CleanupEvent(EventType.SearchSessionClick, new List<long> { LoggingSearchType.SimpleSearch }));
            eventsCleanupBeforeThreeMonths.CleanupEvents.Add(new CleanupEvent(EventType.SearchSessionClickDwellStart, new List<long> { LoggingSearchType.SimpleSearch }));
            eventsCleanupBeforeThreeMonths.CleanupEvents.Add(new CleanupEvent(EventType.SearchSessionClickDwellEnd, new List<long> { LoggingSearchType.SimpleSearch }));
            eventsCleanupBeforeThreeMonths.CleanupEvents.Add(new CleanupEvent(EventType.SearchSessionQueryReformulation, new List<long> { LoggingSearchType.SimpleSearch }));
            eventsCleanupBeforeThreeMonths.CleanupEvents.Add(new CleanupEvent(EventType.SearchSessionPagination, new List<long> { LoggingSearchType.SimpleSearch }));
            CleanupEventSchedules.Add(eventsCleanupBeforeThreeMonths);

            var eventsCleanupBeforeSixMonths = GetMonthlyCleanupEventSchedule(-6);
            eventsCleanupBeforeSixMonths.CleanupEvents.Add(new CleanupEvent(EventType.PhpAutomaticUnpinnedItemRemoved));
            CleanupEventSchedules.Add(eventsCleanupBeforeSixMonths);
        }

        /// <summary>
        /// Gets the yearly cleanup event schedule.
        /// </summary>
        /// <param name="years">The years.</param>
        /// <returns>
        /// Returns yearly cleanup event schedule setup.
        /// </returns>
        private static CleanupEventSchedule GetYearlyCleanupEventSchedule(int years)
        {
            return new CleanupEventSchedule { ToDate = DateTime.Now.AddYears(years) };
        }

        /// <summary>
        /// Gets the monthly cleanup event schedule.
        /// </summary>
        /// <param name="months">The months.</param>
        /// <returns>
        /// Returns monthly cleanup event schedule setup.
        /// </returns>
        private static CleanupEventSchedule GetMonthlyCleanupEventSchedule(int months)
        {
            return new CleanupEventSchedule { ToDate = DateTime.Now.AddMonths(months) };
        }

        /// <summary>
        /// Gets the solr queries.
        /// </summary>
        /// <returns>
        /// Returns solr queries.
        /// </returns>
        private ICollection<ISolrQuery> GetSolrQueries()
        {
            ICollection<ISolrQuery> solrQueries = null;
            if (CleanupEventSchedules.HasItem())
            {
                solrQueries = new List<ISolrQuery>();
                foreach (var cleanupEventSchedule in CleanupEventSchedules)
                {
                    var solrQuery = GetCleanupEventQuery(cleanupEventSchedule);
                    if (solrQuery != null)
                    {
                        solrQueries.Add(solrQuery);
                    }
                }
            }
            return solrQueries;
        }

        /// <summary>
        /// Gets the cleanup event query.
        /// </summary>
        /// <param name="cleanupEventSchedule">The cleanup event schedule.</param>
        /// <returns>
        /// Returns cleanup event query.
        /// </returns>
        private static SolrMultipleCriteriaQuery GetCleanupEventQuery(CleanupEventSchedule cleanupEventSchedule)
        {
            SolrMultipleCriteriaQuery solrMultipleCriteriaQuery = null;
            if (cleanupEventSchedule != null && cleanupEventSchedule.CleanupEvents.HasItem())
            {
                var solrQueries = new List<ISolrQuery>
                {
                    new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, cleanupEventSchedule.CleanupEvents.Where(x => !x.SearchTypeIds.HasItem()).Select(x => x.EventId.ToString(CultureInfo.InvariantCulture)))
                };
                if (cleanupEventSchedule.CleanupEvents?.Count(x => x.SearchTypeIds.HasItem()) > 0)
                {
                    var searchTypeCleanUpEvents = cleanupEventSchedule.CleanupEvents.Where(x => x.SearchTypeIds.HasItem());
                    foreach (var searchTypeCleanUpEvent in searchTypeCleanUpEvents)
                    {
                        var searchTypeMultiCriteriaQuery = new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                        {
                            new SolrFieldQuery(AppUsageIndex.EventId, searchTypeCleanUpEvent.EventId.ToString(CultureInfo.InvariantCulture)),
                            new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, searchTypeCleanUpEvent.SearchTypeIds.Select(x => x.ToString(CultureInfo.InvariantCulture)))
                        }, QueryOperator.And);
                        solrQueries.Add(searchTypeMultiCriteriaQuery);
                    }
                }
                solrMultipleCriteriaQuery = new SolrMultipleCriteriaQuery(new List<ISolrQuery>{ new SolrRangeQuery<SolrDate?>(AppUsageIndex.Timestamp, null, new SolrDate(cleanupEventSchedule.ToDate)), new SolrMultipleCriteriaQuery(solrQueries, QueryOperator.Or)}, QueryOperator.And);
            }
            return solrMultipleCriteriaQuery;
        }

        #endregion

    }
}
