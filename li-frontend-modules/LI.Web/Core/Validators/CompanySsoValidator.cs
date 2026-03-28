using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.Web.Core.Validators
{
    /// <summary>
    /// Company sso validation class
    /// </summary>
    public static class CompanySsoValidator
    {
        #region Methods

        /// <summary>
        /// Determines whether is valid ip address or not.
        /// </summary>
        /// <param name="ipAddresses">The customer ips.</param>
        /// <returns>Returns true if customer ips are valid; otherwise false.</returns>
        public static bool IsValidIpAddress(IList<CompanyIp> ipAddresses)
        {
            return !ipAddresses.HasItem() || !ipAddresses.Any(itm => !string.IsNullOrWhiteSpace(itm.IpAddress) && !IsValidEntry(itm.IpAddress));
        }

        /// <summary>
        /// Determines whether is valid email suffix for the specified email suffixes.
        /// </summary>
        /// <param name="emailSuffixes">The email suffixes.</param>
        /// <returns>Returns true if customer email suffies are valid; otherwise false.</returns>
        public static bool IsValidEmailSuffix(IList<CompanyEmailSuffix> emailSuffixes)
        {
            var regParamValue = new Regex(DomainRegex.Default, RegexOptions.None, TimeSpan.FromSeconds(60));
            return !emailSuffixes.HasItem() || !emailSuffixes.Any(itm => !string.IsNullOrWhiteSpace(itm.EmailSuffix) && !regParamValue.IsMatch(itm.EmailSuffix));
        }

        /// <summary>
        /// Determines whether is valid entry for the specified ip address.
        /// </summary>
        /// <param name="ipAddress">The ip address.</param>
        /// <returns>Returns true if customer ip is valid; otherwise false.</returns>
        private static bool IsValidEntry(string ipAddress)
        {
            var value = ipAddress;
            var regParamValue = new Regex(IpAddressRegex.IpAddress, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (!string.IsNullOrWhiteSpace(value.Trim()))
            {
                if (value.Contains('/') && value.Split('/').Length == 2)
                {
                    var values = value.Split('/');
                    return Array.TrueForAll(values, x => regParamValue.IsMatch(x));
                }
                return regParamValue.IsMatch(value);
            }
            return false;
        }

        #endregion

    }
}