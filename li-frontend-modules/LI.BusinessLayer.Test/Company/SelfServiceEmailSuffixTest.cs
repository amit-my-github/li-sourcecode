using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Self service email suffix test class
    /// </summary>
    [TestClass]
    public class SelfServiceEmailSuffixTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private ISelfServiceEmailSuffix _target;

        /// <summary>
        /// The mock self service email suffix repository
        /// </summary>
        private Mock<ISelfServiceEmailSuffixRepository> _mockSelfServiceEmailSuffixRepository;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSelfServiceEmailSuffixRepository = new Mock<ISelfServiceEmailSuffixRepository>();
            _target = new SelfServiceEmailSuffix(SubSiteCode.LegalIntelligence, _mockSelfServiceEmailSuffixRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test add self service email suffix data.
        /// Expectation: The SaveSelfServiceEmailSuffix function should call add email suffix method.
        /// </summary>
        [TestMethod]
        public void AddSelfServiceEmailSuffixTest()
        {
            //Arrange
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.GetEmailSuffixesDetail(It.IsAny<int>())).Returns(SelfServiceEmailSuffixDto);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.AddEmailSuffix(It.IsAny<List<Data.Entity.SelfServiceEmailSuffix>>())).Verifiable();

            //Act
            _target.SaveSelfServiceEmailSuffix(1, EmailSuffixes, true);

            //Assert
            _mockSelfServiceEmailSuffixRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test update self service email suffix data.
        /// Expectation: The SaveSelfServiceEmailSuffix function should call update/delet email suffix method.
        /// </summary>
        [TestMethod]
        public void UpdateSelfServiceEmailSuffixTest()
        {
            //Arrange
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.GetEmailSuffixesDetail(It.IsAny<int>())).Returns(SelfServiceEmailSuffixDto);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.AddEmailSuffix(It.IsAny<List<Data.Entity.SelfServiceEmailSuffix>>())).Verifiable();
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.DeleteEmailSuffixById(It.IsAny<List<int>>())).Verifiable();

            //Act
            _target.SaveSelfServiceEmailSuffix(1, EmailSuffixes, false);

            //Assert
            _mockSelfServiceEmailSuffixRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test null self service email suffix data.
        /// Expectation: The SaveSelfServiceEmailSuffix function should call add email suffix method.
        /// </summary>
        [TestMethod]
        public void UpdateNullSelfServiceEmailSuffixTest()
        {
            //Arrange
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.GetEmailSuffixesDetail(It.IsAny<int>())).Returns(NullSelfServiceEmailSuffixDto);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.AddEmailSuffix(It.IsAny<List<Data.Entity.SelfServiceEmailSuffix>>())).Verifiable();

            //Act
            _target.SaveSelfServiceEmailSuffix(1, EmailSuffixes, false);

            //Assert
            _mockSelfServiceEmailSuffixRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test update self service email suffix with null self email suffix.
        /// Expectation: The SaveSelfServiceEmailSuffix function should call repository method from business.
        /// </summary>
        [TestMethod]
        public void UpdateWithNullSelfServiceEmailSuffixTest()
        {
            //Arrange
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.GetEmailSuffixesDetail(It.IsAny<int>())).Returns(SelfServiceEmailSuffixDto);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();

            //Act
            _target.SaveSelfServiceEmailSuffix(1, null, false);

            //Assert
            _mockSelfServiceEmailSuffixRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test to get self email suffix.
        /// Expectation: The GetEmailSuffixes function should call repository method from business.
        /// </summary>
        [TestMethod]
        public void GetEmailSuffixesTest()
        {
            //Arrange
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.GetEmailSuffixes(It.IsAny<int>())).Returns(EmailSuffixes);

            //Act
            var actual = _target.GetEmailSuffixes(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(EmailSuffixes[0], actual[0], "Email suffix is not equal");
        }

        /// <summary>
        /// Scenario: Test to existence self email suffix.
        /// Expectation: The IsExistEmailSuffixExist function should call repository method from business.
        /// </summary>
        [TestMethod]
        public void IsExistEmailSuffixExistTest()
        {
            //Arrange
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsExistEmailSuffixExist(EmailSuffixes, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual, "Return falg is not equal");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the self service email suffix dto.
        /// </summary>
        /// <value>
        /// The self service email suffix dto.
        /// </value>
        private static List<SelfServiceEmailSuffixDTO> SelfServiceEmailSuffixDto
        {
            get
            {
                return new List<SelfServiceEmailSuffixDTO>
                    {
                        new SelfServiceEmailSuffixDTO {ID = 1, CompID = 1, EmailSuffix = "new.com"},
                        new SelfServiceEmailSuffixDTO {ID = 2, CompID = 1, EmailSuffix = "few.com"},
                    };
            }
        }

        /// <summary>
        /// Gets the email suffixes.
        /// </summary>
        /// <value>
        /// The email suffixes.
        /// </value>
        private static List<string> EmailSuffixes
        {
            get
            {
                var emailSuffixes = new List<string>
                    {
                        "test.com",
                        "new.com",
                        "11.com"
                    };
                return emailSuffixes;
            }
        }

        /// <summary>
        /// Gets the null self service email suffix dto.
        /// </summary>
        /// <value>
        /// The null self service email suffix dto.
        /// </value>
        private static List<SelfServiceEmailSuffixDTO> NullSelfServiceEmailSuffixDto
        {
            get { return null; }
        }
        #endregion
    }
}
