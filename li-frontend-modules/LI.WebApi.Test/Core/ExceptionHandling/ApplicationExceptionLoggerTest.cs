using LI.WebApi.Core.ExceptionHandling;
using LI.WebApi.Core.Logging;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;

namespace LI.WebApi.Test.Core.ExceptionHandling
{
    /// <summary>
    /// Application exception logger test class
    /// </summary>
    [TestClass]
    public class ApplicationExceptionLoggerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ApplicationExceptionLogger _target;

        /// <summary>
        /// The mock logging manager
        /// </summary>
        private Mock<ILoggingManager> _mockLoggingManager;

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
            _mockLoggingManager = new Mock<ILoggingManager>();
            _target = new ApplicationExceptionLogger {LoggingService = _mockLoggingManager.Object};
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
        /// Scenario: Test "Log" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        [TestMethod]
        public void LogTest()
        {
            //Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/LIWebApi/Search?q=recht");
            request.SetConfiguration(new HttpConfiguration());
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);
            var exceptionContext = GetExceptionContext(request, response, "test");
            var context = new ExceptionLoggerContext(exceptionContext);
            Exception expected = null;
            _mockLoggingManager.Setup(x => x.LogException(It.IsAny<Exception>(), It.IsAny<HttpRequestMessage>())).Callback((Exception exception, HttpRequestMessage request1) => { expected = exception; });
            //Act
            _target.Log(context);

            //Assert
            Assert.IsNotNull(expected);
            Assert.AreEqual(1, expected.Data.Count);
        }

        /// <summary>
        /// Gets the exception context.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="param">The parameter.</param>
        /// <returns>
        /// Returns Exception context
        /// </returns>
        private static ExceptionContext GetExceptionContext(HttpRequestMessage request, HttpResponseMessage response, string param)
        {
            return new ExceptionContext(new ArgumentNullException(param), new ExceptionContextCatchBlock("Test", true, true), request, response);
        }

        #endregion
    }
}
