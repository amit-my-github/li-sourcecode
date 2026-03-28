using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// Email placeholder management test class
    /// </summary>
    [TestClass]
    public class EmailPlaceholderManagementTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IEmailPlaceholderManagement _target;

        /// <summary>
        /// The mock email placeholder repository
        /// </summary>
        private Mock<IEmailPlaceholderRepository> _mockEmailPlaceholderRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock email placeholder cache
        /// </summary>
        private Mock<IEmailPlaceholderCache> _mockEmailPlaceholderCache;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or set the test context 
        /// </summary>
        /// <value>
        ///The test context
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
            _mockEmailPlaceholderRepository = new Mock<IEmailPlaceholderRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockEmailPlaceholderRepository.SetupAllProperties();
            _mockEmailPlaceholderCache = new Mock<IEmailPlaceholderCache>();
            _target = new EmailPlaceholderManagement(SubSiteCode.DefaultSubSiteCode, _mockEmailPlaceholderRepository.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockEmailPlaceholderCache.Object)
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
        /// Scenario: Test method get email placeholder data based on id.
        /// Expectation: Result should not null and email placeholder data.
        /// </summary>
        [TestMethod]
        public void GetEmailPlaceholder()
        {
            //Arrange
            _mockEmailPlaceholderRepository.Setup(x => x.GetEmailPlaceholder(It.IsAny<int>())).Returns(EmailPlaceholderManagementTestData.Placeholder);

            //Act
            var actual = _target.GetEmailPlaceholder(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id);
            Assert.AreEqual("New name", actual.Name);
            Assert.AreEqual("<check>Test", actual.Value);
            Assert.AreEqual("New Text", actual.Description);
        }

        /// <summary>
        /// Scenario: Test method for save fixed email placeholder
        /// Expectation: Result should not null and get status data
        /// </summary>
        [TestMethod]
        public void SaveFixedEmailPlaceholderTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockEmailPlaceholderRepository.Setup(x => x.IsPlaceholderExist(It.IsAny<Data.Entity.EmailPlaceholder>())).Returns(false);
            _mockEmailPlaceholderRepository.Setup(x => x.SaveFixedEmailPlaceholder(It.IsAny<Data.Entity.EmailPlaceholder>())).Returns(true);
            _mockEmailPlaceholderCache.Setup(x => x.Expire());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.SaveFixedEmailPlaceholder(EmailPlaceholder);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }


        /// <summary>
        /// Scenario: Test method for duplicate fixemail placeholder
        /// Expectation: Result should not null and get duplicate data
        /// </summary>
        [TestMethod]
        public void SaveFixEmailDuplicatePlaceholderTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Duplicate;
            _mockEmailPlaceholderRepository.Setup(x => x.IsPlaceholderExist(It.IsAny<Data.Entity.EmailPlaceholder>())).Returns(true);

            //Act
            var actual = _target.SaveFixedEmailPlaceholder(EmailPlaceholder);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }
        #endregion

        #region TestData

        /// <summary>
        /// Gets the email placeholder data
        /// </summary>
        /// <value>
        /// The email placeholder data
        /// </value>
        private static EmailPlaceholder EmailPlaceholder
        {
            get
            {
                return new EmailPlaceholder
                {
                    Id = 1,
                    Name = "new name",
                    Value = "new value",
                    Description = "Test description"
                };
            }
        }

        #endregion
    }
}
