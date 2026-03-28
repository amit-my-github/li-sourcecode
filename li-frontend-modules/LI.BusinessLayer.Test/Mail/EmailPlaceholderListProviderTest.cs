using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// Email placeholder list provider test class.
    /// </summary>
    [TestClass]
    public class EmailPlaceholderListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IEmailPlaceholderListProvider _target;

        /// <summary>
        /// The mock email placeholder repository
        /// </summary>
        private Mock<IEmailPlaceholderRepository> _mockEmailPlaceholderRepository;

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
            _mockEmailPlaceholderRepository.SetupAllProperties();
            _target = new EmailPlaceholderListProvider("LI", _mockEmailPlaceholderRepository.Object)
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
        /// Scenario: Test method get fixed email placeholder
        /// Expectation: Result should not null and fix email placeholder list.
        /// </summary>
        [TestMethod]
        public void GetFixedEmailPlaceholdersTest()
        {
            //Arrange
            _mockEmailPlaceholderRepository.Setup(x => x.GetFixedEmailPlaceholders(It.IsAny<int>(), It.IsAny<int>(), null, It.IsAny<string>())).Returns(EmailPlaceholderListProviderTestData.EmailPlaceholderData);

            //Act
            var actual = _target.GetFixedEmailPlaceholders(1, null, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.EmailPlaceholders[0].Id);
            Assert.AreEqual("SIGNATURE", actual.EmailPlaceholders[0].Name);
            Assert.AreEqual("Test Data", actual.EmailPlaceholders[0].Value);
            Assert.AreEqual("Check Test", actual.EmailPlaceholders[0].Description);
            Assert.AreEqual(1, actual.EmailPlaceholders[0].SubSiteId);
            Assert.AreEqual(CultureCode.DutchNetherlands, actual.EmailPlaceholders[0].CultureCode);
        }

        /// <summary>
        /// Scenario: Test method get fixed email placeholder list criteria for null
        /// Expectation: Result should null and fix email placeholder list.
        /// </summary>
        [TestMethod]
        public void GetFixedEmailPlaceholdersNullTest()
        {
            //Arrange
            _mockEmailPlaceholderRepository.Setup(x => x.GetFixedEmailPlaceholders(It.IsAny<int>(), It.IsAny<int>(), null, It.IsAny<string>())).Returns(EmailPlaceholderListProviderTestData.EmptyEmailPlaceholder);

            //Act
            var actual = _target.GetFixedEmailPlaceholders(1, null, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(0, actual.EmailPlaceholders.Count);

        }

        #endregion
    }
}
