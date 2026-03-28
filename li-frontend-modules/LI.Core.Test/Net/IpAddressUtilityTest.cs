using LI.Core.Net;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Test.Net
{
    /// <summary>
    /// Ip address utility test class
    /// </summary>
    [TestClass]
    public class IpAddressUtilityTest : TestBase
    {
        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region TestMethods

        /// <summary>
        /// Scenario: Test the given IP Address is valid or not but passes null as argument
        /// Expectation: Result should not be null and returns false
        /// </summary>
        [TestMethod]
        public void IsValidIpAddressNullTest()
        {
            //Act
            var actual = IpAddressUtility.IsValidIpAddress(null, null, null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test the given IP Address is valid or not
        /// Expectation: Result should not be null and returns false
        /// </summary>
        [TestMethod]
        public void IsValidIpAddressTest()
        {
            //Arrange
            const string inputIpAddress = "192.168.10.120";
            const string subnetMask = "192.160.0.0";
            const string networkPortion = "127.0.0.0";

            //Act
            var actual = IpAddressUtility.IsValidIpAddress(inputIpAddress, subnetMask, networkPortion);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test the given local IP Address is valid or not
        /// Expectation: Result should not be null and returns false
        /// </summary>
        [TestMethod]
        public void IsValidIpAddressWithLocalIp()
        {
            //Arrange
            const string inputIpAddress = "192.168.10.120";
            const string subnetMask = "10.0.0.0";
            const string networkPortion = "127.0.0.0";

            //Act
            var actual = IpAddressUtility.IsValidIpAddress(inputIpAddress, subnetMask, networkPortion);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test the given IP Address of the same network is valid or not
        /// Expectation: Result should not be null and returns true
        /// </summary>
        [TestMethod]
        public void IsValidIpAddressWithSameNetwork()
        {
            //Arrange
            const string inputIpAddress = "192.168.10.120";
            const string subnetMask = "192.160.0.0";
            const string networkPortion = "192.160.0.0";

            //Act
            var actual = IpAddressUtility.IsValidIpAddress(inputIpAddress, subnetMask, networkPortion);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test the given IP Address of the same network is valid or not
        /// Expectation: Result should not be null and returns true
        /// </summary>
        [TestMethod]
        public void IsValidIpAddressWithValidIpAddress()
        {
            //Arrange
            const string inputIpAddress = "185.21.56.80"; //Valid for: 185.21.56.65 - 185.21.56.126
            const string subnetMask = "255.255.255.192";
            const string networkPortion = "185.21.56.64";

            //Act
            var actual = IpAddressUtility.IsValidIpAddress(inputIpAddress, subnetMask, networkPortion);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test the given IP Address is valid or not with valid subnet mask
        /// Expectation: Result should not be null and returns false
        /// </summary>
        [TestMethod]
        public void IsValidIpAddressWithSubnetMask()
        {
            //Arrange
            const string inputIpAddress = "192.168.10.120";
            const string subnetMask = "2607:f0d0:1002:51::4";
            const string networkPortion = "192.160.0.0";

            //Act
            var actual = IpAddressUtility.IsValidIpAddress(inputIpAddress, subnetMask, networkPortion);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test the given IP Address is valid or not with empty subnet mask
        /// Expectation: Result should not be null and returns false
        /// </summary>
        [TestMethod]
        public void IsValidIpAddressWithEmptySubnetMask()
        {
            //Arrange
            const string inputIpAddress = "192.168.10.120";
            const string networkPortion = "192.160.0.0";

            //Act
            var actual = IpAddressUtility.IsValidIpAddress(inputIpAddress, string.Empty, networkPortion);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsValidIpAddress with invalid IP
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void IsValidIpAddressWithInvalidIpAddressMask()
        {
            //Arrange
            const string inputIpAddress = "apple";
            const string subnetMask = "apple";
            const string networkPortion = "192.160.0.0";

            //Act
            var actual = IpAddressUtility.IsValidIpAddress(inputIpAddress, subnetMask, networkPortion);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress when HTTP_X_FORWARDED_FOR_IP and remoteAddress are null.
        /// Expectation: Result should be empty
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressNullTest()
        {
            //Act
            var actual = IpAddressUtility.GetClientIpAddress(null, null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress when single HTTP_X_FORWARDED_FOR_IP
        /// Expectation: Result should be 84.207.225.37
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressTest()
        {
            //Arrange
            const string xForwardedForIp = "84.207.225.37";
            const string remoteAddress = "127.0.0.1";

            //Act
            var actual = IpAddressUtility.GetClientIpAddress(xForwardedForIp, remoteAddress);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("84.207.225.37", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress when HTTP_X_FORWARDED_FOR_IP is null
        /// Expectation: Result should be 84.207.225.37
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressNullXForwardedForTest()
        {
            //Arrange
            const string remoteAddress = "84.207.225.37";

            //Act
            var actual = IpAddressUtility.GetClientIpAddress(null, remoteAddress);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("84.207.225.37", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress when HTTP_X_FORWARDED_FOR_IP is invalid
        /// Expectation: Result should be empty list
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressInvalidXForwardedForTest()
        {
            //Arrange
            const string xForwardedForIp = "apple, red";
            const string remoteAddress = "127.0.0.1";

            //Act
            var actual = IpAddressUtility.GetClientIpAddress(xForwardedForIp, remoteAddress);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress when multiple ip address in HTTP_X_FORWARDED_FOR_IP
        /// Expectation: Result should be 84.207.225.37
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressTestWithMultipleXForwardedFor()
        {
            //Arrange
            const string xForwardedForIp = "84.207.225.37, 127.0.0.1";
            const string remoteAddress = "127.0.0.1";

            //Act
            var actual = IpAddressUtility.GetClientIpAddress(xForwardedForIp, remoteAddress);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("84.207.225.37", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress when multiple ip address in HTTP_X_FORWARDED_FOR_IP and some are start with 10.
        /// Expectation: Result should be 85.159.97.4
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressTestWithNoLocalIp()
        {
            //Arrange
            const string xForwardedForIp = "10.132.209.216, 10.159.97.4, 85.159.97.4 , ";
            const string remoteAddress = "127.0.0.1";
            
            //Act
            var actual = IpAddressUtility.GetClientIpAddress(xForwardedForIp, remoteAddress);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("85.159.97.4", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress when single ip address in HTTP_X_FORWARDED_FOR_IP
        /// Expectation: Result should be 10.132.209.216
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressTestWithSingleIp()
        {
            //Arrange
            const string xForwardedForIp = "10.132.209.216";
            const string remoteAddress = "127.0.0.1";
            
            //Act
            var actual = IpAddressUtility.GetClientIpAddress(xForwardedForIp, remoteAddress);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("10.132.209.216", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress with multiple non-private ip address in HTTP_X_FORWARDED_FOR_IP
        /// Expectation: Result count should be 2
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressTestWithMultipleIpAddresses()
        {
            //Arrange
            const string xForwardedForIp = "83.82.216.71, 20.86.96.172";
            const string remoteAddress = "127.0.0.1";

            //Act
            var actual = IpAddressUtility.GetClientIpAddress(xForwardedForIp, remoteAddress);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("83.82.216.71", actual.ElementAt(0));
            Assert.AreEqual("20.86.96.172", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress with multiple private ip address in HTTP_X_FORWARDED_FOR_IP
        /// Expectation: Result should be 83.82.216.71
        /// </summary>
        [TestMethod]
        public void GetClientIpAddressTestWithMultipleIpPrivateAddresses()
        {
            //Arrange
            const string xForwardedForIp = "10.3.23.89, 192.168.3.56, 83.82.216.71, 172.23.55.55";
            const string remoteAddress = "127.0.0.1";

            //Act
            var actual = IpAddressUtility.GetClientIpAddress(xForwardedForIp, remoteAddress);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("83.82.216.71", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test GetIpAddresses method
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetIpAddressesWithIp6Test()
        {
            //Arrange
            var remoteAddresses = new List<string> {"::1"};
            const string userHostAddress = "::1";
            
            //Act
            var actual = IpAddressUtility.GetIpAddresses(remoteAddresses, userHostAddress);

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetIpAddresses method with null remote address
        /// Expectation: Result should be empty list
        /// </summary>
        [TestMethod]
        public void GetIpAddressesWithNullTest()
        {
            //Arrange
            const string userHostAddress = "::1";

            //Act
            var actual = IpAddressUtility.GetIpAddresses(null, userHostAddress);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetIpAddresses method
        /// Expectation: Result should be 192.168.10.56
        /// </summary>
        [TestMethod]
        public void GetIpAddressesTest()
        {
            //Arrange
            var remoteAddresses = new List<string> { "192.168.10.56", "83.82.216.71" };
            const string userHostAddress = "127.0.0.1";

            //Act
            var actual = IpAddressUtility.GetIpAddresses(remoteAddresses, userHostAddress);

            //Assert
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetClientIpAddress with multiple IPv6 passing. 
        /// Expectation: Result should be same list of x forwarded ip while passing
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pv")]
        [TestMethod]
        public void GetClientIpAddressWithIPv6Test()
        {
            //Arrange
            const string xForwardedForIp = "2605:2700:0:3::4713:93e3,2605:2700:0:3::4714:93e3";
            const string remoteAddress = "127.0.0.1";

            //Act
            var actual = IpAddressUtility.GetClientIpAddress(xForwardedForIp, remoteAddress);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2605:2700:0:3::4713:93e3", actual.ElementAt(0));
            Assert.AreEqual("2605:2700:0:3::4714:93e3", actual.ElementAt(1));
        }

        #endregion
    }
}
