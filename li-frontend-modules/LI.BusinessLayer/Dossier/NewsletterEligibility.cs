using LI.Core.Common.Constants;
using System;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Newsletter eligibility class.
    /// </summary>
    public static class NewsletterEligibility
    {
        #region Method

        /// <summary>
        /// Determines whether send newsletter or not.
        /// </summary>
        /// <param name="subscribeFrom">The subscribe from.</param>
        /// <param name="todayDate">The today date.</param>
        /// <param name="frequency">The frequency.</param>
        /// <returns>Returns, true if send newsletter; otherwise, false.</returns>
        public static bool IsSendNewsletter(DateTime todayDate, DateTime subscribeFrom, string frequency)
        {
            bool status;
            switch (frequency)
            {
                case NewsletterSubscriptionType.None:
                    status = subscribeFrom == todayDate;
                    break;
                default:
                    status = (todayDate - subscribeFrom).TotalDays >= 0 && ((todayDate - subscribeFrom).TotalDays) % NewsletterSubscriptionTypeValue.GetNewsletterSubscriptionTypeValue(frequency) <= 0;
                    break;
            }
            return status;
        }

        #endregion
    }
}