using LI.Core.Common.Constants;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Logging;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.Owin;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;

namespace LI.WebApi.Test.Core.Logging
{
    /// <summary>
    /// Logging manager test class
    /// </summary>
    [TestClass]
    public class LoggingManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILoggingManager _target;
        
        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new LoggingManager();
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

        #region Methods

        /// <summary>
        /// Scenario: Test "LogException" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
#pragma warning disable S2699 // Tests should include assertions - Unable to assert log4net call
        public void LogExceptionTest()
#pragma warning restore S2699 // Tests should include assertions
        {
            //Arrange
            var exception = GetException(null);
            var request = GetHttpRequestMessage();
            _target.AdditionalData.Add("Key1", "Value1");

            //Act
            _target.LogException(exception, request);
        }
        
        /// <summary>
        /// Scenario: Test "LogException" method with OwinRequest
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
#pragma warning disable S2699 // Tests should include assertions - Unable to assert log4net call
        public void LogExceptionTestWithOwinRequest()
#pragma warning restore S2699 // Tests should include assertions
        {
            //Arrange
            var exception = GetException(null);
            var request = GetOwinRequest();
            _target.AdditionalData.Add("Key1", "Value1");

            //Act
            _target.LogException(exception, request);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the HTTP request message.
        /// </summary>
        /// <returns>
        /// Returns HTTP request message
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static HttpRequestMessage GetHttpRequestMessage()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/LIWebApi/Search?q=recht");
            request.Headers.Add(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            return request;
        }

        /// <summary>
        /// Gets the owin request.
        /// </summary>
        /// <returns>
        /// Returns owin request
        /// </returns>
        private static IOwinRequest GetOwinRequest()
        {
            IOwinRequest request = new OwinRequest();
            request.Headers.Add(Headers.SubSiteCode, new[] { SubSiteCode.LegalIntelligence });
            request.Set("owin.RequestMethod", HttpMethod.Get);
            request.Set("owin.RequestMethod", HttpMethod.Get);
            request.Scheme = "https";
            request.Host = new HostString("localhost");
            request.PathBase = new PathString("/LIWebApi");
            request.Path = new PathString("/Search");
            request.Protocol = "HTTP/1.1";
            return request;
        }

        /// <summary>
        /// Gets the exception.
        /// </summary>
        /// <param name="param">The parameter.</param>
        /// <returns>
        /// Returns Exception
        /// </returns>
        private static Exception GetException(string param)
        {
            return new ArgumentNullException(param);
        }

        #endregion
    }
}
