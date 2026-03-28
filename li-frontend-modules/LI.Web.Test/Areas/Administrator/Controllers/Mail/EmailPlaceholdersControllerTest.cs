using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Mail;
using LI.Web.Areas.Administrator.Controllers.Mail;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Mail
{
    /// <summary>
    /// Test class for email place holder controller
    /// </summary>
    [TestClass]
    public class EmailPlaceholdersControllerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target controller
        /// </summary>
        private EmailPlaceholdersController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new EmailPlaceholdersController
            {
                EmailPlaceholderManagementService = MockEmailPlaceholderServiceProxy,
                SubSiteService = MockSubSiteServiceProxy,
                LanguageService = MockLanguageServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: Test Index action
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(TestData.SubSiteList);
            var actual = _target.Index(null, CultureCode.DutchNetherlands) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        ///Scenario: Test get email placeholder action
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetEmailPlaceholdersTest()
        {
            //Arrange
            var response = EmailPlaceholderListResponse;
            MockEmailPlaceholderServiceProxy.Expect(x => x.GetFixedEmailPlaceholders(1, null, CultureCode.DutchNetherlands)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.GetEmailPlaceholders(null, 0, CultureCode.DutchNetherlands) as JsonResult;

            //Assert
            CheckGetEmailPlaceholdersListResponse(actual, response);
        }

        /// <summary>
        /// Scenario: Test edit email placeholder.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditTest()
        {
            //Arrange
            const int id = 1;
            var response = EmailPlaceholder[0];
            MockEmailPlaceholderServiceProxy.Expect(x => x.GetEmailPlaceholder(id)).Return(response).IgnoreArguments();
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(TestData.SubSiteList);

            //Act
            var actual = _target.Edit(id) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");

            var viewModel = actual.Model as EmailPlaceholderViewModel;
            Assert.IsNotNull(viewModel, "ViewModel should not be null");
            Assert.AreEqual(response.Name, viewModel.Name);
            Assert.AreEqual(response.Value, viewModel.Value);
            Assert.AreEqual(response.Description, viewModel.Description);
            Assert.AreEqual(response.SubSiteId, viewModel.SubSiteId);
        }

        /// <summary>
        /// Scenario: Test edit email placeholder.
        /// Expectation: Result should return bad request status code.
        /// </summary>
        [TestMethod]
        public void EditBadRequestTest()
        {
            //Arrange
            const int id = 0;

            //Act
            var actual = _target.Edit(id) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario:Test save the email placeholder.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            const string response = ResponseStatus.Success;
            MockEmailPlaceholderServiceProxy.Expect(x => x.SaveFixedEmailPlaceholder(EmailPlaceholder[0])).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(EmailPlaceholderViewModel) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("Index", actual.RouteValues["Action"]);
        }

        /// <summary>
        /// Scenario:Test save the email placeholder.
        /// Expectation: Result should not be null and invalid model.
        /// </summary>
        [TestMethod]
        public void SaveInvalidModelTest()
        {
            //Arrange
            _target.ModelState.AddModelError("Name", @"Name is required");
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(TestData.SubSiteList);
            //Act
            var actual = _target.Save(EmailPlaceholderViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario:Test save not found for email placeholder.
        /// Expectation: Result should not be null and not found.
        /// </summary>
        [TestMethod]
        public void EmailPlaceholderNotFoundTest()
        {
            //Arrange
            const string response = ResponseStatus.NotFound;
            MockEmailPlaceholderServiceProxy.Expect(x => x.SaveFixedEmailPlaceholder(EmailPlaceholder[0])).Return(response).IgnoreArguments();
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(TestData.SubSiteList);
            //Act
            var actual = _target.Save(EmailPlaceholderViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");

        }

        /// <summary>
        /// Scenario:Test save duplicate record for email placeholder.
        /// Expectation: Result should not be null and duplicate email placeholder.
        /// </summary>
        [TestMethod]
        public void EmailPlaceholderDuplicateTest()
        {
            //Arrange
            const string response = ResponseStatus.Duplicate;
            MockEmailPlaceholderServiceProxy.Expect(x => x.SaveFixedEmailPlaceholder(EmailPlaceholder[0])).Return(response).IgnoreArguments();
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(TestData.SubSiteList);
            //Act
            var actual = _target.Save(EmailPlaceholderViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Get the email placeholder list response data
        /// </summary>
        /// <value>
        /// The list response of email placeholder
        /// </value>
        public static EmailPlaceholderListResponse EmailPlaceholderListResponse
        {
            get
            {
                var response = new EmailPlaceholderListResponse
                {
                    EmailPlaceholders = EmailPlaceholder,
                    GetFixedEmailPlaceholderCount = 10
                };
                return response;
            }

        }

        /// <summary>
        /// Get the email placeholder viewmodel data
        /// </summary>
        /// <value>
        /// The email placeholder viewmodel
        /// </value>
        public static EmailPlaceholderViewModel EmailPlaceholderViewModel
        {
            get
            {
                var response = new EmailPlaceholderViewModel
                {
                    Id = 1,
                    Name = "Testname",
                    Value = "<Test>",
                    Description = "Hello Test",
                    SubSiteId = 1
                };
                return response;
            }

        }

        /// <summary>
        /// Get the email placeholder list data
        /// </summary>
        ///<value>
        /// The list of email placeholder
        /// </value>
        public static List<EmailPlaceholder> EmailPlaceholder
        {
            get
            {
                var response = new List<EmailPlaceholder>();
                {
                    var data = new EmailPlaceholder
                    {
                        Id = 1,
                        Name = "Test name",
                        Value = "Test <Value>",
                        Description = "Check Test",
                        SubSiteId = 1,
                        CultureCode = CultureCode.DutchNetherlands
                    };
                    response.Add(data);

                    data = new EmailPlaceholder
                    {
                        Id = 2,
                        Name = "Test name 1",
                        Value = "Test <Value> New",
                        Description = "Check Test1",
                        SubSiteId = 2,
                        CultureCode = CultureCode.DutchNetherlands
                    };
                    response.Add(data);

                }
                return response;
            }
        }

        #endregion

        #region Methods
        /// <summary>
        /// Checks the get email placeholder list response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="response">The response.</param>
        private static void CheckGetEmailPlaceholdersListResponse(JsonResult actual, EmailPlaceholderListResponse response)
        {
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var emailPlaceholderItems = jsonToken.GetObject<List<EmailPlaceholder>>("response.EmailPlaceholders");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(response.GetFixedEmailPlaceholderCount, jsonToken.GetObject<int>("response.GetFixedEmailPlaceholderCount"));
            Assert.AreEqual(response.EmailPlaceholders.Count, emailPlaceholderItems.Count);
        }

        #endregion
    }
}
