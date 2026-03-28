using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace LI.Core.Net
{
    /// <summary>
    /// Ip address utility class
    /// </summary>
    public static class IpAddressUtility
    {
        #region Methods

        /// <summary>
        /// Determines whether the given ip address is valid
        /// </summary>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="subnetMask">The sub net mask.</param>
        /// <param name="networkPortion">The network portion.</param>
        /// <returns>
        /// True, if the given IP address is valid, else false
        /// </returns>
        public static bool IsValidIpAddress(string ipAddress, string subnetMask, string networkPortion)
        {
            var binaryIp = string.Empty;
            var binarySubnetMask = string.Empty;
            if (!string.IsNullOrWhiteSpace(ipAddress) && IPAddress.TryParse(ipAddress, out var parsedIpAddress))
            {
                var ipBytes = parsedIpAddress.GetAddressBytes();
                if (ipBytes.Length > 0)
                {
                    binaryIp = ipBytes.Aggregate(binaryIp, (current, item) => current + ConvertToBinary(item));
                }
            }
            if (!string.IsNullOrWhiteSpace(subnetMask) && IPAddress.TryParse(subnetMask, out var parsedSubnetMask))
            {
                var subnetMaskBytes = parsedSubnetMask.GetAddressBytes();
                if (subnetMaskBytes.Length > 0)
                {
                    binarySubnetMask = subnetMaskBytes.Aggregate(binarySubnetMask, (current, item) => current + ConvertToBinary(item));
                }
            }
            if (!string.IsNullOrWhiteSpace(binaryIp) && !string.IsNullOrWhiteSpace(binarySubnetMask) && binaryIp.Length == binarySubnetMask.Length)
            {
                var binaryNetWorkPortion = PerformAnd(binaryIp, binarySubnetMask);
                if (!string.IsNullOrWhiteSpace(networkPortion) && string.Equals(GetDecimalFormat(binaryNetWorkPortion), networkPortion, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the client ip addresses.
        /// </summary>
        /// <param name="forwardedForIp">The forwarded for ip.</param>
        /// <param name="remoteAddress">The remote address.</param>
        /// <returns>Returns client ip addresses from HTTP_X_FORWARDED_FOR variable if exist; otherwise from REMOTE_ADDR variable</returns>
        public static ICollection<string> GetClientIpAddress(string forwardedForIp, string remoteAddress)
        {
            var ipAddresses = new List<string>();
            if (!string.IsNullOrWhiteSpace(forwardedForIp) && !string.Equals(forwardedForIp, "unknown", StringComparison.OrdinalIgnoreCase))
            {
                ipAddresses.AddRange(ParseForwardedForIp(forwardedForIp));
            }
            else if(!string.IsNullOrWhiteSpace(remoteAddress))
            {
                ipAddresses.Add(remoteAddress);
            }
            return ipAddresses;
        }

        /// <summary>
        /// Gets the ip addresses.
        /// </summary>
        /// <param name="remoteAddresses">The remote addresses.</param>
        /// <param name="userHostAddress">The user host address.</param>
        /// <returns>
        /// Returns ip addresses
        /// </returns>
        public static ICollection<string> GetIpAddresses(ICollection<string> remoteAddresses, string userHostAddress)
        {
            var ipv4Addresses = new List<string>();
            if (remoteAddresses != null && remoteAddresses.Count > 0)
            {
                var refinedRemoteAddresses = remoteAddresses.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                foreach (var ipAddress in refinedRemoteAddresses)
                {
                    if (ipAddress.Contains(":"))
                    {
                        // IP v6
                        var ipv4Address = GetIp4Address(userHostAddress);
                        if (!string.IsNullOrWhiteSpace(ipv4Address))
                        {
                            ipv4Addresses.Add(ipv4Address);
                        }
                    }
                    else
                    {
                        ipv4Addresses.Add(ipAddress);
                    }
                }
            }
            return ipv4Addresses.Distinct().ToList();
        }

        /// <summary>
        /// Converts to binary.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns the binary format of the given number</returns>
        private static string ConvertToBinary(int value)
        {
            return Convert.ToString(value, 2).PadLeft(8, '0');
        }

        /// <summary>
        /// Performs the and.
        /// </summary>
        /// <param name="binaryIp">The binary ip.</param>
        /// <param name="binarySubnetMask">The binary sub net mask.</param>
        /// <returns>Returns the result after AND operation</returns>
        private static string PerformAnd(string binaryIp, string binarySubnetMask)
        {
            var andResultBinary = new StringBuilder();
            for (var i = 0; i < binaryIp.Length; i++)
            {
                if (binaryIp[i] == '1' && binarySubnetMask[i] == '1')
                {
                    andResultBinary.Append("1");
                }
                else if (binaryIp[i] == '1' && binarySubnetMask[i] == '0')
                {
                    andResultBinary.Append("0");
                }
                else if (binaryIp[i] == '0' && binarySubnetMask[i] == '1')
                {
                    andResultBinary.Append("0");
                }
                else if (binaryIp[i] == '0' && binarySubnetMask[i] == '0')
                {
                    andResultBinary.Append("0");
                }
            }
            return andResultBinary.ToString();
        }

        /// <summary>
        /// Gets the decimal format.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns decimal data</returns>
        private static string GetDecimalFormat(string value)
        {
            var result = string.Empty;
            result += ConvertToDecimal(value.Trim().Substring(0, 8)).ToString(CultureInfo.InvariantCulture) + ".";
            result += ConvertToDecimal(value.Trim().Substring(8, 8)).ToString(CultureInfo.InvariantCulture) + ".";
            result += ConvertToDecimal(value.Trim().Substring(16, 8)).ToString(CultureInfo.InvariantCulture) + ".";
            result += ConvertToDecimal(value.Trim().Substring(24, 8)).ToString(CultureInfo.InvariantCulture);
            return result;
        }

        /// <summary>
        /// Converts to decimal.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns integer value after converting from given binary value</returns>
        private static int ConvertToDecimal(string value)
        {
            return Convert.ToInt32(value, 2);
        }

        /// <summary>
        /// Parses the forwarded for ip.
        /// </summary>
        /// <param name="forwardedForIp">The forwarded for ip.</param>
        /// <returns>
        /// Returns forwarded for ip addresses
        /// </returns>
        private static ICollection<string> ParseForwardedForIp(string forwardedForIp)
        {
            var ipAddresses = new List<string>();
            var forwardedIps = forwardedForIp.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x) && IPAddress.TryParse(x.Trim(), out _)).Select(x => x.Trim()).ToList();
            if (forwardedIps.Count > 0)
            {
                if (forwardedIps.Count == 1)
                {
                    ipAddresses.Add(forwardedIps[0]);
                }
                else
                {
                    for (var i = 0; i < forwardedIps.Count; i++)
                    {
                        if (IPAddress.TryParse(forwardedIps[i], out var address) && address.AddressFamily != AddressFamily.InterNetworkV6)
                        {
                            if (i == 0)
                            {
                                var ipParts = forwardedIps[i].Split(new[] { "." }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
                                if (ipParts.Length > 0 && ipParts[0] != 10)
                                {
                                    ipAddresses.Add(forwardedIps[i]);
                                }
                            }
                            else if (!IsPrivateIpAddress(forwardedIps[i]))
                            {
                                ipAddresses.Add(forwardedIps[i]);
                            }
                        }
                        else
                        {
                            ipAddresses.Add(forwardedIps[i]);
                        }
                    }
                }
            }
            return ipAddresses;
        }

        /// <summary>
        /// Determines whether the specified ip address is private ip address.
        /// </summary>
        /// <param name="ipAddress">The ip address.</param>
        /// <returns>
        ///   <c>true</c> if the specified ip address is private ip address; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsPrivateIpAddress(string ipAddress)
        {
            var ipParts = ipAddress.Split(new[] { "." }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
            //In private ip range?
            return ipParts[0] == 10 || (ipParts[0] == 192 && ipParts[1] == 168) || (ipParts[0] == 172 && ipParts[1] >= 16 && ipParts[1] <= 31) || string.Equals(ipAddress, "127.0.0.1", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the ip4 address.
        /// </summary>
        /// <param name="userHostAddress">The user host address.</param>
        /// <returns>
        /// Returns ip4 address
        /// </returns>
        [ExcludeFromCodeCoverage]
        private static string GetIp4Address(string userHostAddress)
        {
            var ip4Address = string.Empty;
            foreach (var ipAddress in Dns.GetHostAddresses(userHostAddress))
            {
                if (ipAddress.AddressFamily == AddressFamily.InterNetwork)
                {
                    ip4Address = ipAddress.ToString();
                    break;
                }
            }
            if (!string.IsNullOrWhiteSpace(ip4Address))
            {
                return ip4Address;
            }
            foreach (var ipAdd in Dns.GetHostAddresses(Dns.GetHostName()))
            {
                if (ipAdd.AddressFamily == AddressFamily.InterNetwork)
                {
                    ip4Address = ipAdd.ToString();
                    break;
                }
            }
            return ip4Address;
        }

        #endregion
    }
}