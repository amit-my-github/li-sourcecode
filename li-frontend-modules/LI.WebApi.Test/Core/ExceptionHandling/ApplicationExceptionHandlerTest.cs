using LI.WebApi.Core.Constants;
using LI.WebApi.Core.ExceptionHandling;
using LI.WebApi.Core.Results;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;

namespace LI.WebApi.Test.Core.ExceptionHandling
{
    /// <summary>
    /// Application exception handler test class
    /// </summary>
    [TestClass]
    public class ApplicationExceptionHandlerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ApplicationExceptionHandler _target;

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
            _target = new ApplicationExceptionHandler();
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
        /// Scenario: Test "Handle" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void HandleTest()
        {
            //Arrange
            var context = GetExceptionHandlerContext("test");

            //Act
            _target.Handle(context);

            //Assert
            Assert.IsNotNull(context.Result);
            Assert.AreEqual(ErrorCodes.TechnicalFault, ((ErrorResult)context.Result).Content.Code);
        }

        /// <summary>
        /// Scenario: Test "ShouldHandle" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void ShouldHandleTest()
        {
            //Arrange
            var context = GetExceptionHandlerContext("test");
            const bool expected = true;

            //Act
            var actual = _target.ShouldHandle(context);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the exception handler context.
        /// </summary>
        /// <returns>
        /// Returns Exception handler context
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static ExceptionHandlerContext GetExceptionHandlerContext(string param)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/LIWebApi/Search?q=recht");
            request.SetConfiguration(new HttpConfiguration());
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);
            var exceptionContext = new ExceptionContext(new ArgumentNullException(param), new ExceptionContextCatchBlock("Test", true, true), request, response);
            var context = new ExceptionHandlerContext(exceptionContext);
            return context;
        }

        #endregion
    }
}
