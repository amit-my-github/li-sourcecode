using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using LibraryCredit = LI.Model.BusinessModel.Publisher.LibraryCredit;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Library credit management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryCreditManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCreditManagement _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _target = new LibraryCreditManagement(SubSiteCode.LegalIntelligence, _mockLibraryCreditRepository.Object, _mockCompanyRepository.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test to add method with null argument.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void AddFailureTest()
        {
            //Act
            var actual = _target.Add(null);

            //Assert
            _mockLibraryCreditRepository.Verify(x => x.Add(It.IsAny<Data.Entity.LibraryCredit>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.UserDetailsByUserId(It.IsAny<int>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test to add method with valid input data.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddTest()
        {
            //Arrange
            var libraryCredit = new LibraryCredit
            {
                CompanyId = 1,
                Publisher = "Kluwer",
                Amount = 100,
                AddedBy = 1,
                StartDate = new DateTime(2019,11,01),
                EndDate = new DateTime(2019, 11, 10)
            };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockLibraryCreditRepository.Setup(x => x.Add(It.IsAny<Data.Entity.LibraryCredit>()));
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(User);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });

            //Act
            var actual = _target.Add(libraryCredit);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.LibraryCredit, expectedApplicationUsageLog.ElementAt(0).EventId);
        }

        /// <summary>
        /// Scenario: Test to change status method.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void ChangeStatusTest()
        {
            //Arrange
            var libraryCredit = new LibraryCredit
            {
                CompanyId = 1,
                Publisher = "Kluwer",
                Id = 1,
                IsEnabled = true
            };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockLibraryCreditRepository.Setup(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(User);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });

            //Act
            _target.ChangeStatus(libraryCredit);

            //Assert

            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.LibraryCredit, expectedApplicationUsageLog.ElementAt(0).EventId);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        private static AppUserDTO User => new AppUserDTO
        {
            FullName = "TestCompany",
            CompID = 1
        };

        #endregion
    }
}
