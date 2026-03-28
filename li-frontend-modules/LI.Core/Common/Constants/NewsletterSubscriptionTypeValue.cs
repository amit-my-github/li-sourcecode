using System.Collections.Generic;

namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Newsletter subscription type value class
    /// </summary>
    public static class NewsletterSubscriptionTypeValue
    {
        #region Member variables

        /// <summary>
        /// The newsletter subscription
        /// </summary>
        private static readonly Dictionary<string, int> NewsletterSubscription = new Dictionary<string, int>
        {
            {NewsletterSubscriptionType.None, 0},
            {NewsletterSubscriptionType.Daily, 1},
            {NewsletterSubscriptionType.Week, 7},
            {NewsletterSubscriptionType.TwoWeeks, 14},
            {NewsletterSubscriptionType.Month, 30}
        };

        #endregion

        #region Methods
        /// <summary>
        /// Gets the newsletter subscription type value.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>Returns the value of newsletter subscription type.</returns>
        public static int GetNewsletterSubscriptionTypeValue(string type)
        {
            return NewsletterSubscription.ContainsKey(type) ? NewsletterSubscription[type] : 0;
        }

        #endregion
    }
}