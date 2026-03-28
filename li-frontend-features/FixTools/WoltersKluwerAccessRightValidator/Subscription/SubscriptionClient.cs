using LI.Core.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using WoltersKluwerAccessRightValidator.Constants;
using WoltersKluwerExternalCodeValidator.Data;

namespace WoltersKluwerAccessRightValidator.Subscription
{
    /// <summary>
    /// Subscription client class
    /// </summary>
    public class SubscriptionClient
    {
        /// <summary>
        /// The subscription reader
        /// </summary>
        private readonly SubscriptionReader _subscriptionReader;

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscriptionClient"/> class.
        /// </summary>
        public SubscriptionClient()
        {
            _subscriptionReader = new SubscriptionReader();
        }

        /// <summary>
        /// Gets the external codes from ping federate.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>Get external codes from ping federate endpoint</returns>
        public static ICollection<string> GetExternalCodesFromPingFederate(string customerId)
        {
            var customerExternalCodes = new List<string>();
            var response = SubscriptionReader.GetSubscriptionsFromPingFederate(customerId);
            if (!string.IsNullOrWhiteSpace(response))
            {
                var externalCodes = FetchInfoFromPingFederateResponse(KluwerPingFederate.Code, response);
                if (externalCodes.HasItem())
                {
                    customerExternalCodes.AddRange(externalCodes);
                }
            }
            return customerExternalCodes;
        }

        /// <summary>
        /// Gets the external codes from scim.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>Get external codes from SCIM endpoint</returns>
        public ICollection<string> GetExternalCodesFromScim(string customerId)
        {
            var customerExternalCodes = new List<string>();
            var userSubscription = _subscriptionReader.GetSubscriptionFromScim(customerId);
            if (userSubscription != null && userSubscription.TotalResult > 0 && userSubscription.Resources.Count > 0)
            {
                var externalCodes = ProcessScimSubscriptionCodes(userSubscription.Resources);
                if (externalCodes?.Count > 0)
                {
                    customerExternalCodes.AddRange(externalCodes);
                }
            }
            return customerExternalCodes;
        }

        /// <summary>
        /// Processes the scim subscription codes.
        /// </summary>
        /// <param name="subscriptionsDetail">The subscriptions detail.</param>
        /// <returns>Return user subscription codes</returns>
        private static ICollection<string> ProcessScimSubscriptionCodes(ICollection<SubscriptionDetail> subscriptionsDetail)
        {
            var data = new List<string>();
            if (subscriptionsDetail != null && subscriptionsDetail.Count > 0)
            {
                foreach (var subscription in subscriptionsDetail.Where(x => x.SubscriptionCodes.Count > 0))
                {
                    data.AddRange(subscription.SubscriptionCodes.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Split(':').Last()));
                }
            }
            return data;
        }

        /// <summary>
        /// Gets the ping federate details.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        private static List<string> FetchInfoFromPingFederateResponse(string key, string value)
        {
            var data = new List<string>();
            if (!string.IsNullOrWhiteSpace(value))
            {
                var matchRegx = new Regex(key + @"=\n[\s]*(.*)", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                var matchCollection = matchRegx.Matches(value);
                if (matchCollection.Count > 0)
                {
                    foreach (Match matchItem in matchCollection)
                    {
                        if (matchItem?.Groups.Count > 0)
                        {
                            data.Add(matchItem.Groups[1].Value.Trim());
                        }
                    }
                }
            }
            return data;
        }
        
    }
}
