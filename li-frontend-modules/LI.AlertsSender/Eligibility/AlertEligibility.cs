using LI.AlertsSender.Log;
using LI.BusinessLayer.Awareness;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using static System.FormattableString;
using Alert = LI.Model.BusinessModel.Awareness.Alert;

namespace LI.AlertsSender.Eligibility
{
    /// <summary>
    /// Alert eligibility class
    /// </summary>
    public class AlertEligibility : IAlertEligibility
    {
        #region Member variables

        /// <summary>
        /// The alert sender document provider
        /// </summary>
        private IAlertSenderDocumentProvider _alertSenderDocumentProvider;

        /// <summary>
        /// The alert sender management
        /// </summary>
        private IAlertSenderManagement _alertSenderManagement;

        /// <summary>
        /// The _logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The _awareness box cleanup
        /// </summary>
        private IAwarenessBoxCleanup _awarenessBoxCleanup;

        #endregion

        #region  Properties

        /// <summary>
        /// Gets or sets the alert sender document provider.
        /// </summary>
        /// <value>
        /// The alert sender document provider.
        /// </value>
        public IAlertSenderDocumentProvider AlertSenderDocumentProvider
        {
            get { return _alertSenderDocumentProvider ?? (_alertSenderDocumentProvider = ObjectFactory.GetInstance<IAlertSenderDocumentProvider>()); }
            set { _alertSenderDocumentProvider = value; }
        }

        /// <summary>
        /// Gets or sets the alert sender management.
        /// </summary>
        /// <value>
        /// The alert sender management.
        /// </value>
        public IAlertSenderManagement AlertSenderManagement
        {
            get { return _alertSenderManagement ?? (_alertSenderManagement = ObjectFactory.GetInstance<IAlertSenderManagement>()); }
            set { _alertSenderManagement = value; }
        }

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the awareness box cleanup.
        /// </summary>
        /// <value>
        /// The awareness box cleanup.
        /// </value>
        public IAwarenessBoxCleanup AwarenessBoxCleanup
        {
            get { return _awarenessBoxCleanup ?? (_awarenessBoxCleanup = ObjectFactory.GetInstance<IAwarenessBoxCleanup>()); }
            set { _awarenessBoxCleanup = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified alert is alert eligible for processing.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userInfo">The user information.</param>
        /// <param name="currentDate">The current date.</param>
        /// <returns>
        /// Returns true if eligible; otherwise false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        public bool IsAlertEligible(Alert alertInfo, AppUserDTO userInfo, DateTime currentDate)
        {
            if (alertInfo.MarkDeleted)
            {
                var status = RemoveByAlertId(alertInfo, userInfo.UserID);
                if (status == HttpStatusCode.OK)
                {
                    Logger.Info(new LogData { OtherDetails = @" Alert is deleted - Cleanup operation has been performed for alert. ", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, UserEmailAddress = userInfo.Email, UserId = userInfo.UserID, SearchType = alertInfo.SearchType });
                }
                return false;
            }
            var isValidAlertForUser = CheckAlertValidity(alertInfo, userInfo);
            if (!isValidAlertForUser)
            {
                return false;
            }
            if (!alertInfo.SendAlertEmail && !alertInfo.ConnectedWithNewsletter)
            {
                var status = RemoveByAlertId(alertInfo, userInfo.UserID);
                if (status == HttpStatusCode.OK)
                {
                    Logger.Info(new LogData { Message = @" Alert is set to not send any email notification and also not connected to any newsletter dossier. Hence, Cleanup operation has been performed for alert. ", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, UserEmailAddress = userInfo.Email, UserId = userInfo.UserID, SearchType = alertInfo.SearchType, OtherDetails = Invariant($"[SentAlertEmail] = {alertInfo.SendAlertEmail} AND [ConnectedWithNewsletter] = {alertInfo.ConnectedWithNewsletter}") });
                }
                return false;
            }
            if (!alertInfo.SendAlertEmail && alertInfo.ConnectedWithNewsletter)
            {
                return true;
            }
            var day = alertInfo.Day > 0 ? alertInfo.Day : (int?)null;
            if (IsAlertEligible(alertInfo.AlertId, alertInfo.Frequency, day, userInfo.UserID, currentDate, alertInfo.SiteCode))
            {
                return true;
            }
            Logger.Info(new LogData { Message = @" Alert processing skipped. [REASON]: No unsent document exists in Awareness-box Or Alert doesn't satisfy cut-off-time...", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, UserEmailAddress = userInfo.Email, UserId = userInfo.UserID, SearchType = alertInfo.SearchType });
            return false;
        }

        /// <summary>
        /// Checks the alert validity with current user.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userInfo">The user information.</param>
        /// <returns>
        /// Returns validity of alert with current user.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        private bool CheckAlertValidity(Alert alertInfo, AppUserDTO userInfo)
        {
            AlertSenderManagement.SubSiteCode = alertInfo.SiteCode;
            var isOwner = userInfo.UserID == alertInfo.UserId;
            var isAlertEligibleForProcess = AlertSenderManagement.CheckAlertEligibility(alertInfo.AlertId, isOwner ? 0 : userInfo.UserID, alertInfo.SiteId);
            if (!isAlertEligibleForProcess)
            {
                var status = RemoveByAlertId(alertInfo, userInfo.UserID);
                var logInformation = new LogData {Message = @" For current user, alert is no longer valid to provide document updates. Hence, Cleanup operation has been performed for alert. ", AlertId = alertInfo.AlertId, AlertName = alertInfo.Name, UserEmailAddress = userInfo.Email, UserId = userInfo.UserID, SearchType = alertInfo.SearchType};
                if (!isOwner)
                {
                    logInformation.OtherDetails = Invariant($"[Owner UserId] = {alertInfo.UserId}");
                }
                if (status == HttpStatusCode.OK)
                {
                    Logger.Info(logInformation);
                }
                return false;
            }
            return true;
        }

        /// <summary>
        /// Removes the by alert identifier.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        private HttpStatusCode RemoveByAlertId(Alert alertInfo, int userId)
        {
            AwarenessBoxCleanup.SubSiteCode = alertInfo.SiteCode;
            return AwarenessBoxCleanup.RemoveByAlertId(alertInfo.AlertId, userId, string.Empty);
        }

        /// <summary>
        /// Determines whether the specified alert is alert eligible for processing.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="frequency">The frequency.</param>
        /// <param name="day">The day.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="siteCode">The site code.</param>
        /// <returns>Returns true if eligible; otherwise false.</returns>
        private bool IsAlertEligible(int alertId, string frequency, int? day, int userId, DateTime currentDate, string siteCode)
        {
            AlertSenderDocumentProvider.SubSiteCode = siteCode;
            if (frequency.Equals(Core.Common.Constants.AlertFrequency.Intraday, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            var eligibleDays = GetEligibleDays(frequency, day);
            var finalInterval = GetCutOffInterval(frequency, eligibleDays, currentDate);
            if (finalInterval.HasValue)
            {
                var finalCutOffTime = GetFinalCutOffTime(finalInterval.Value, currentDate);
                var unsentDocument = AlertSenderDocumentProvider.GetUnsentDocumentCount(alertId, userId, finalCutOffTime);
                if (unsentDocument > 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the eligible days.
        /// </summary>
        /// <param name="frequency">The frequency.</param>
        /// <param name="day">The day.</param>
        /// <returns>
        /// Returns eligible days
        /// </returns>
        private static List<int> GetEligibleDays(string frequency, int? day)
        {
            List<int> eligibleDays = null;
            if (frequency.Equals(Core.Common.Constants.AlertFrequency.Weekly, StringComparison.OrdinalIgnoreCase) && day.HasValue)
            {
                eligibleDays = new List<int> { day.Value };
            }
            else if (frequency.Equals(Core.Common.Constants.AlertFrequency.Daily, StringComparison.OrdinalIgnoreCase))
            {
                eligibleDays = new List<int> { 1, 2, 3, 4, 5, 6, 7 };
            }
            return eligibleDays;
        }

        /// <summary>
        /// Gets cutoff interval for alert processing
        /// </summary>
        /// <param name="mode">The alert mode.</param>
        /// <param name="eligibleDays">The eligible days.</param>
        /// <param name="currentDate">The current date.</param>
        /// <returns>
        /// Returns interval in hours
        /// </returns>
        private static int? GetCutOffInterval(string mode, List<int> eligibleDays, DateTime currentDate)
        {
            var currentDay = GetDayOfWeek(currentDate.DayOfWeek);
            if (mode.Equals(Core.Common.Constants.AlertFrequency.Intraday, StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }
            if (mode.Equals(Core.Common.Constants.AlertFrequency.Daily, StringComparison.OrdinalIgnoreCase))
            {
                return 24;
            }
            return mode.Equals(Core.Common.Constants.AlertFrequency.Weekly, StringComparison.OrdinalIgnoreCase) ? GetCutOffIntervalForWeekly(eligibleDays, currentDay) : null;
        }

        /// <summary>
        /// Gets the cut off interval for weekly alert.
        /// </summary>
        /// <param name="eligibleDays">The eligible days.</param>
        /// <param name="currentDay">The current day.</param>
        /// <returns>
        /// Returns interval in hours
        /// </returns>
        private static int? GetCutOffIntervalForWeekly(List<int> eligibleDays, int currentDay)
        {
            if (eligibleDays.HasItem())
            {
                if (eligibleDays.Contains(currentDay))
                {
                    return 24;
                }

                int alertCutOffInterval;
                var pastEligibleDays = eligibleDays.Where(x => x < currentDay).ToList();
                if (pastEligibleDays.HasItem())
                {
                    alertCutOffInterval = (currentDay - pastEligibleDays.Max() + 1) * 24;
                }
                else
                {
                    alertCutOffInterval = (7 - eligibleDays.Max() + currentDay + 1) * 24;
                }
                return alertCutOffInterval;
            }
            return null;
        }

        /// <summary>
        /// Gets the day of week.
        /// </summary>
        /// <param name="dayOfWeek">The day of week.</param>
        /// <returns>
        /// Returns day of week in integer
        /// </returns>
        private static int GetDayOfWeek(DayOfWeek dayOfWeek)
        {
            var weekDays = new[] { DayOfWeek.Monday.ToString(), DayOfWeek.Tuesday.ToString(), DayOfWeek.Wednesday.ToString(), DayOfWeek.Thursday.ToString(), DayOfWeek.Friday.ToString(), DayOfWeek.Saturday.ToString(), DayOfWeek.Sunday.ToString() };
            return Array.IndexOf(weekDays, dayOfWeek.ToString()) + 1;
        }

        /// <summary>
        /// Gets the final cut offtime.
        /// </summary>
        /// <param name="interval">The interval.</param>
        /// <param name="currentDate">The current date.</param>
        /// <returns>
        /// Returns cutoff time
        /// </returns>
        private static DateTime GetFinalCutOffTime(int interval, DateTime currentDate)
        {
            return currentDate.AddHours(-1 * interval).Date.AddDays(1);
        }

        #endregion
    }
}
