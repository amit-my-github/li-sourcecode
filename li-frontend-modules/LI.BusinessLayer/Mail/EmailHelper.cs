using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Email helper class
    /// </summary>
    public static class EmailHelper
    {
        #region Methods

        /// <summary>
        /// Separates the email batches.
        /// </summary>
        /// <param name="emailAddresses">The email addresses.</param>
        /// <param name="maximumEmailRecipientLimit">The maximum email recipient limit.</param>
        /// <returns>
        /// Returns email batches
        /// </returns>
        public static ICollection<string> SeparateEmailBatches(ICollection<string> emailAddresses, int maximumEmailRecipientLimit)
        {
            var emailBatches = new List<string>();
            if (emailAddresses != null && emailAddresses.Count > 0)
            {
                if (emailAddresses.Count > maximumEmailRecipientLimit)
                {
                    var numberOfLists = emailAddresses.Count / maximumEmailRecipientLimit;
                    for (var i = 0; i <= numberOfLists; i++)
                    {
                        var emails = emailAddresses.Skip(i * maximumEmailRecipientLimit).Take(maximumEmailRecipientLimit).ToList();
                        if (emails.Count > 0)
                        {
                            emailBatches.Add(string.Join(",", emails));
                        }
                    }
                }
                else
                {
                    emailBatches.Add(string.Join(",", emailAddresses));
                }
            }
            return emailBatches;
        }

        #endregion
    }
}
