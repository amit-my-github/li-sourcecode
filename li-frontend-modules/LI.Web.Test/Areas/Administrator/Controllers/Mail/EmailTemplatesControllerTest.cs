using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Mail;
using LI.Web.Areas.Administrator.Controllers.Mail;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;
using EmailTemplate = LI.Model.BusinessModel.Mail.EmailTemplate;

namespace LI.Web.Test.Areas.Administrator.Controllers.Mail
{
    /// <summary>
    /// Test class for email templates controller.
    /// </summary>
    [TestClass]
    public class EmailTemplatesControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller.
        /// </summary>
        private EmailTemplatesController _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new EmailTemplatesController
            {
                EmailTemplateManagementService = MockEmailTemplateServiceProxy,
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
        /// Scenario: Test Index action.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index(CultureCode.DutchNetherlands) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test the get email templates action.
        /// Expectation: Email templates list should not be null.
        /// </summary>
        [TestMethod]
        public void GetEmailTemplatesTest()
        {
            //Arrange
            var response = EmailTemplateListResponse;
            const string searchText = "";
            MockEmailTemplateServiceProxy.Expect(x => x.GetEmailTemplates(0, CultureCode.DutchNetherlands, searchText)).Return(response);

            //Act
            var actual = _target.GetEmailTemplates(0, CultureCode.DutchNetherlands, searchText) as JsonResult;

            //Assert
            CheckEmailTemplateListResponse(actual, response);
        }

        /// <summary>
        /// Scenario: Test the get edit email templates action result.
        /// Expectation: Email templates list should not be null.
        /// </summary>
        [TestMethod]
        public void EditEmailTemplatesTest()
        {
            //Arrange
            const int id = 1934;
            var response = EmailTemplate;
            MockEmailTemplateServiceProxy.Expect(x => x.GetEmailTemplate(id)).Return(response);

            //Act
            var actual = _target.Edit(id) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as EmailTemplateViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(response.Name, viewModel.Name, "Invalid Name");
            Assert.AreEqual(response.Description, viewModel.Description, "Invalid Description");
            Assert.AreEqual(response.Value, viewModel.Value, "Invalid Value");
            Assert.AreEqual(response.Subject, viewModel.Subject, "Invalid Subject");
        }

        /// <summary>
        /// Scenario: Test the get edit email templates action result.
        /// Expectation: Email templates list should be null.
        /// </summary>
        [TestMethod]
        public void EditEmailTemplatesNullTest()
        {
            //Arrange
            MockEmailTemplateServiceProxy.Expect(x => x.GetEmailTemplate(0)).Return(null);

            //Act
            var actual = _target.Edit(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the get email template preview action result.
        /// Expectation: Email template preview should be null.
        /// </summary>
        [TestMethod]
        public void EmailTemplatePreviewNullTest()
        {
            //Arrange
            MockEmailTemplateServiceProxy.Expect(x => x.ProcessEmailTemplate(0)).Return(null);

            //Act
            var actual = _target.GetEmailTemplatePreview(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test the get email template preview action result.
        /// Expectation: Email template preview should not be null.
        /// </summary>
        [TestMethod]
        public void EmailTemplatePreviewTest()
        {
            //Arrange
            const int id = 1934;
            const string response = "<title></title><meta charset='utf-8' <table border='0' cellpadding='0' cellspacing='0' width='100%'><tbody><tr><td bgcolor='#cc0000' style='background: #cc0000'><center></td><td bgcolor='#cc0000' style='background: #cc0000'><center></td></tr> />";
            MockEmailTemplateServiceProxy.Expect(x => x.ProcessEmailTemplate(id)).Return(response);

            //Act
            var actual = _target.GetEmailTemplatePreview(id) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        #endregion

        #region Test Data




        /// <summary>
        /// Gets the email template list response.
        /// </summary>
        /// <value>
        /// The email template list response.
        /// </value>
        public static EmailTemplateListResponse EmailTemplateListResponse
        {
            get
            {
                return new EmailTemplateListResponse
                {
                    EmailTemplates = EmailTemplates,
                    TotalResult = 20
                };
            }
        }

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <value>
        /// The email template list response.
        /// </value>
        public static List<EmailTemplate> EmailTemplates
        {
            get
            {
                return new List<EmailTemplate>
                    {
                        new EmailTemplate{Id = 1,Name = "Test1",Value = "New test value",Description = "Test description"},
                        new EmailTemplate{Id = 1,Name = "Test2",Value = "New test value1",Description = "Test description1"},
                        new EmailTemplate{Id = 1,Name = "Test3",Value = "New test value2",Description = "Test description2"},
                        new EmailTemplate{Id = 1,Name = "Test4",Value = "New test value3",Description = "Test description3"}
                    };
            }
        }

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <value>
        /// The email template list response.
        /// </value>
        public static EmailTemplate EmailTemplate
        {
            get
            {
                return new EmailTemplate { Id = 1, Name = "Test1", Value = "New test value", Description = "Test description" };
            }
        }


        /// <summary>
        /// Gets the email template view model.
        /// </summary>
        /// <value>
        /// The email template view model.
        /// </value>
        public static EmailTemplateViewModel EmailTemplateViewModel
        {
            get
            {
                return new EmailTemplateViewModel { Id = 1, Name = "Test1", Value = "New test value", Description = "Test description" };
            }
        }

        #endregion

        #region Private Method
        /// <summary>
        /// Checks the get email templates list response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="response">The response.</param>
        private static void CheckEmailTemplateListResponse(JsonResult actual, EmailTemplateListResponse response)
        {
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var emailTemplateItems = jsonToken.GetObject<List<EmailTemplate>>("response.EmailTemplates");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(response.TotalResult, jsonToken.GetObject<int>("response.TotalResult"));
            Assert.AreEqual(response.EmailTemplates.Count, emailTemplateItems.Count);
        }

        #endregion
    }
}
