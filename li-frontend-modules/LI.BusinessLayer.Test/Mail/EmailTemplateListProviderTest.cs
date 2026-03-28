using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// The email template list provider test class.
    /// </summary>
    [TestClass]
    public class EmailTemplateListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private IEmailTemplateListProvider _target;

        /// <summary>
        /// The mock email template repository
        /// </summary>
        private Mock<IEmailTemplateRepository> _mockEmailTemplateRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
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
            _mockEmailTemplateRepository = new Mock<IEmailTemplateRepository>();
            _mockEmailTemplateRepository.SetupAllProperties();
            _target = new EmailTemplateListProvider("LI", _mockEmailTemplateRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test method get email template response.
        /// Expectation: Result should not null and email template response.
        /// </summary>
        [TestMethod]
        public void GetEmailTemplatesTest()
        {
            //Arrange
            const int count = 100;
            _mockEmailTemplateRepository.Setup(x => x.GetEmailTemplates(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(EmailTemplateDtos);
            _mockEmailTemplateRepository.Setup(x => x.GetEmailTemplateCount(It.IsAny<string>(), It.IsAny<string>())).Returns(count);

            //Act
            var actual = _target.GetEmailTemplates(1, "nl-NL", string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.EmailTemplates[0].Id, "Template Id are not equal");
            Assert.AreEqual("abc test", actual.EmailTemplates[0].Name, "Name are not equals");
            Assert.AreEqual("new value", actual.EmailTemplates[0].Value, "Value are not equal");
            Assert.AreEqual("new test", actual.EmailTemplates[0].Description, "Description are not equal");
            Assert.AreEqual(100, actual.TotalResult, "Total Result are not equal");
        }


        /// <summary>
        /// Scenario: Test GetEmailTemplates method with search text.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetEmailTemplatesSearchTest()
        {
            //Arrange
            const string searchText = "AcademicBookshop_Incomplete_Order_Confirmation";
            _mockEmailTemplateRepository.Setup(x => x.GetEmailTemplates(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(EmailTemplateSearchResponse);
            _mockEmailTemplateRepository.Setup(x => x.GetEmailTemplateCount(It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            var actual = _target.GetEmailTemplates(1, "nl-NL", searchText);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.EmailTemplates[0].Id, "Template Id are not equal");
            Assert.AreEqual("AcademicBookshop_Incomplete_Order_Confirmation", actual.EmailTemplates[0].Name, "Name are not equals");
            Assert.AreEqual("new value", actual.EmailTemplates[0].Value, "Value are not equal");
            Assert.AreEqual("new test", actual.EmailTemplates[0].Description, "Description are not equal");
            Assert.AreEqual(1, actual.TotalResult, "Total Result are not equal");
        }


        #endregion

        #region Test Data

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        private static List<EmailTemplateDTO> EmailTemplateDtos
        {
            get
            {
                return new List<EmailTemplateDTO>
                    {
                        new EmailTemplateDTO
                            {ID = 1, Name = "abc test", Value = "new value", Description = "new test"},
                            new EmailTemplateDTO
                            {ID = 2, Name = "abc test1", Value = "new value", Description = "new test"},
                            new EmailTemplateDTO
                            {ID = 3, Name = "abc test2", Value = "new value", Description = "new test"}
                    };
            }
        }

        /// <summary>
        /// Gets the email template search response.
        /// </summary>
        /// <value>
        /// The email template search response.
        /// </value>
        private static List<EmailTemplateDTO> EmailTemplateSearchResponse
        {
            get
            {
                return new List<EmailTemplateDTO>
                {
                    new EmailTemplateDTO
                    {
                        ID = 1,
                        Name = "AcademicBookshop_Incomplete_Order_Confirmation", 
                        Value = "new value",
                        Description = "new test"
                    }
                };
            }
        }

        #endregion
    }
}
