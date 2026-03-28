using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Results;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http;

namespace LI.WebApi.Test.Core.Results
{
    /// <summary>
    /// Error result test class
    /// </summary>
    [TestClass]
    public class ErrorResultTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ErrorResult _target;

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
            _target = new ErrorResult();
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
        /// Scenario: Test "ExecuteAsync" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.WebApi.Core.Results.ErrorMessage.set_Message(System.String)")]
        [SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        [TestMethod]
        public void ExecuteAsyncTest()
        {
            //Arrange
            var cancellationToken = new CancellationToken();
            var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/LIWebApi/Search?q=recht");
            request.SetConfiguration(new HttpConfiguration());
            _target.Request = request;
            _target.Content = new ErrorMessage{Code = ErrorCodes.TechnicalFault, Message = "technical error", ErrorId = Guid.NewGuid().ToString()};

            //Act
            var actual = _target.ExecuteAsync(cancellationToken);

            //Assert
            Assert.IsNotNull(actual.Result);
            Assert.AreEqual(HttpStatusCode.InternalServerError, actual.Result.StatusCode);
            
        }

        #endregion
    }
}
