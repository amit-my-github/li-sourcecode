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
    /// Security logs query provider.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISecurityLogQueryProvider" />
    public class SecurityLogQueryProvider : BusinessBase, ISecurityLogQueryProvider
    {

        #region Member variables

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
        /// Initializes a new instance of the <see cref="SecurityLogQueryProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SecurityLogQueryProvider(string subSiteCode)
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
            var oneYearsEventIds = new[] { 
                EventType.LogOnFailed, 
                EventType.LogOff, 
                EventType.AccountBlocked, 
                EventType.SessionExpiryLogOff, 
                EventType.ForgotPassword, 
                EventType.SsoUnsuccessLogOn, 
                EventType.SsoUserLogOff, 
                EventType.SsoAutoCreateNotAllowed, 
                EventType.SsoUserLimitExceeded, 
                EventType.SsoAutoCreateNotAllowedToUser, 
                EventType.ForceLogOffByApplication, 
                EventType.DeactivateAccount, 
                EventType.SsoUserAccountActivated, 
                EventType.UserAccountBlockedAndNewPasswordGenerated, 
                EventType.UserAccountNewPasswordGenerated, 
                EventType.ForgotPasswordRequestFail, 
                EventType.ApiTokenRequestSuccess, 
                EventType.ApiTokenRequestFail, 
                EventType.InvalidPublicDocumentOpenUrlToken, 
                EventType.PublicDocumentOpenUrlExpired, 
                EventType.PublicDocumentOpenUrlLimitExceeded, 
                EventType.InvalidPublicDocumentOpenUrlId, 
                EventType.AutoLogOnDocumentOpenUrlWithInvalidToken, 
                EventType.AutoLogOnDocumentOpenUrlExpired, 
                EventType.SsoAccountValidationRequired, 
                EventType.EmailDeliveryFailure, 
                EventType.AutoLogOnDocumentOpenUrlAccessed,
                EventType.AccountValidationEmailSent,
                EventType.AccountValidationSuccess,
                EventType.AccountValidationFail
            };
            eventsCleanupBeforeYear.CleanupEvents.AddRange(oneYearsEventIds.Select(x => new CleanupEvent(x)).ToList());
            CleanupEventSchedules.Add(eventsCleanupBeforeYear);

            var eventsCleanupBeforeTwoYears = GetYearlyCleanupEventSchedule(-2);
            var twoYearsEventIds = new[] {EventType.LogOnSuccess, EventType.SsoSuccessLogOn};
            eventsCleanupBeforeTwoYears.CleanupEvents.AddRange(twoYearsEventIds.Select(x => new CleanupEvent(x)).ToList());
            CleanupEventSchedules.Add(eventsCleanupBeforeTwoYears);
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
                solrMultipleCriteriaQuery = new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrRangeQuery<SolrDate?>(SecurityLogIndex.Timestamp, null, new SolrDate(cleanupEventSchedule.ToDate)), new SolrMultipleCriteriaQuery(new List<ISolrQuery>{
                    new SolrMultipleValueFieldQuery(SecurityLogIndex.EventId, cleanupEventSchedule.CleanupEvents.Select(x => x.EventId.ToString(CultureInfo.InvariantCulture)))}, QueryOperator.Or) }, QueryOperator.And);
            }
            return solrMultipleCriteriaQuery;
        }

        /// <summary>
        /// Sets the monthly cleanup events.
        /// </summary>
        private void SetMonthlyCleanupEvents()
        {
            var eventsCleanupBeforeSixMonths = GetMonthlyCleanupEventSchedule(-6);
            var sixMonthsEventIds = new[] { EventType.EmailSent, EventType.InvalidAutoLoginToken, EventType.UnknownWebsiteAccessViaToken, EventType.UnauthorizedAttemptOfAutoLogin };
            eventsCleanupBeforeSixMonths.CleanupEvents.AddRange(sixMonthsEventIds.Select(x => new CleanupEvent(x)).ToList());
            CleanupEventSchedules.Add(eventsCleanupBeforeSixMonths);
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

        #endregion

    }
}
