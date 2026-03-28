using System.Collections.Generic;

namespace LI.Core.Net
{
    /// <summary>
    /// Email address utility class
    /// </summary>
    public static class EmailAddressUtility
    {
        #region Methods

        /// <summary>
        /// Gets the email suffix variations.
        /// </summary>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <returns>
        /// Returns variations
        /// </returns>
        public static ICollection<string> GetEmailSuffixVariations(string emailSuffix)
        {
            // Example:  test.li.com -> test.li.com, li.com
            var variations = new List<string>();
            if (!string.IsNullOrWhiteSpace(emailSuffix))
            {
                var emailSuffixParts = emailSuffix.Split(".".ToCharArray());
                for (var i = 0; i <= emailSuffixParts.Length - 2; i++)
                {
                    var part = string.Empty;
                    for (var j = i; j <= emailSuffixParts.Length - 1; j++)
                    {
                        part = string.IsNullOrWhiteSpace(part) ? emailSuffixParts[j] : part + "." + emailSuffixParts[j];
                    }
                    variations.Add(part);
                }
            }
            return variations;
        }

        #endregion
    }
}
