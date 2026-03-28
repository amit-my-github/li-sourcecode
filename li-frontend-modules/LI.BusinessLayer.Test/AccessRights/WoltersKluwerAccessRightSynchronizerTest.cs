using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.AccessRights.Data;
using LI.BusinessLayer.Exceptions;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Publisher.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Wolters kluwer access rights synchronizer test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class WoltersKluwerAccessRightSynchronizerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IWoltersKluwerAccessRightSynchronizer _target;

        /// <summary>
        /// The mock wolters kluwer access right report sender
        /// </summary>
        private Mock<IWoltersKluwerAccessRightReportSender> _mockWoltersKluwerAccessRightReportSender;

        /// <summary>
        /// The mock wolters kluwer access right helper
        /// </summary>
        private Mock<IWoltersKluwerAccessRightHelper> _mockWoltersKluwerAccessRightHelper;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The publisher contract repository
        /// </summary>
        private Mock<IPublisherContractRepository> _mockPublisherContractRepository;

        /// <summary>
        /// The site access code mapping repository
        /// </summary>
        private Mock<ISiteAccessCodeMappingRepository> _mockSiteAccessCodeMappingRepository;

        /// <summary>
        /// The pub title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPublisherTitleContractRepository;

        /// <summary>
        /// The app user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock excluded publisher codes repository
        /// </summary>
        private Mock<IExcludedPublisherCodesRepository> _mockExcludedPublisherCodesRepository;

        /// <summary>
        /// The mock publication title code repository
        /// </summary>
        private Mock<IPublicationTitleCodeRepository> _mockPublicationTitleCodeRepository;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {

            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockWoltersKluwerAccessRightReportSender = new Mock<IWoltersKluwerAccessRightReportSender>();
            _mockWoltersKluwerAccessRightHelper = new Mock<IWoltersKluwerAccessRightHelper>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockSiteAccessCodeMappingRepository = new Mock<ISiteAccessCodeMappingRepository>();
            _mockPublisherTitleContractRepository = new Mock<IPubTitleContractRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockExcludedPublisherCodesRepository = new Mock<IExcludedPublisherCodesRepository>();
            _mockPublicationTitleCodeRepository = new Mock<IPublicationTitleCodeRepository>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            var accessRightUnitOfWork = new WoltersKluwerAccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockPublisherTitleContractRepository.Object, _mockAppUserRepository.Object, _mockUserAccessRepository.Object, _mockPublicationTitleRepository.Object, _mockExcludedPublisherCodesRepository.Object, _mockPublicationTitleCodeRepository.Object);
            InitializeTest();
            _target = new WoltersKluwerAccessRightSynchronizer(subSiteCode, _mockWoltersKluwerAccessRightReportSender.Object, _mockWoltersKluwerAccessRightHelper.Object, accessRightUnitOfWork, _mockBatchJobManager.Object)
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
        /// Scenario: Check wolters kluwer access-rights deviation report job is active or not.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void IsBachJobActiveTest()
        {
            //Arrange
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.IsBachJobActive()).Returns(true);

            //Act
            var actual = _target.IsBachJobActive();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request with invalid mode.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void SynchronizeWithInvalidModeTest()
        {
            //Act
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = "Update",
            };
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidMode, actual);
        }

        /// <summary>
        /// Scenario: Request with invalid company identifier parameter.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void SynchronizeWithInvalidCompanyIdSuppliedAsParameterTest()
        {
            //Act
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.ReadOnly,
                CompanyId = -1
            };
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidCompanyId, actual);
        }

        /// <summary>
        /// Scenario: Request with company identifier but it doesn't exist in our database records.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void SynchronizeWhenCompanyNotFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns((DataSet)null);
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.ReadOnly,
                CompanyId = 1
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test synchronize method with read mode.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Readonly")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SynchronizeWithReadonlyModeTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(CompanyDetails);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(GetAccessCodeSubSiteMappingData());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetail());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContract);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodes());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(GetSubSites());
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>())).Returns(Provide());
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.Is<int>(y => y.Equals(11)), It.IsAny<string>())).Returns(GetAlreadyAssignedAccess());
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.Is<int>(y => y.Equals(4)), It.IsAny<string>())).Throws(new Exception());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccesses(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(GetCompanyAccesses());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new CompanyAccess { IsExcluded = false });
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.Is<int>(y => y.Equals(1)), It.Is<int>(y => y.Equals(280)), It.Is<int>(y => y.Equals(1)))).Returns(new CompanyAccess { IsExcluded = true });
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.ReadOnly,
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never());
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test synchronize method with process mode.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SynchronizeWithProcessModeTest()
        {
            //Arrange
            const int requestedBy = 1;
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(CompanyDetails);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(GetAccessCodeSubSiteMappingData());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetail());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContract);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodes());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(GetSubSites());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.Is<int>(y => y.Equals(12)))).Returns(new List<CompanySiteAccessDTO>());
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>())).Returns(Provide());
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.Is<int>(y => y.Equals(11)), It.IsAny<string>())).Returns(GetAlreadyAssignedAccess());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccesses(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(GetCompanyAccesses());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new CompanyAccess { IsExcluded = false });
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.Is<int>(y => y.Equals(1)), It.Is<int>(y => y.Equals(280)), It.Is<int>(y => y.Equals(1)))).Returns(new CompanyAccess { IsExcluded = true });
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.Is<int>(y => y.Equals(1)), It.Is<int>(y => y.Equals(365)), It.Is<int>(y => y.Equals(2)))).Returns((CompanyAccess)null);
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(requestedBy)).Returns(new AppUserDTO { FullName = "User1" });
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
                RequestedBy = requestedBy,
                BatchJobRunId = 1
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(actualDeviationData.Count > 0);
            Assert.AreEqual(168, actualDeviationData.Count);
            Assert.AreEqual(3, actualDeviationData.Count(x => string.Equals("Access-right check is disabled", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(18, actualDeviationData.Count(x => string.Equals("Access-right is cleared", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(10, actualDeviationData.Count(x => string.Equals("Access-right is set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(6, actualDeviationData.Count(x => string.Equals("Contract is expired", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(2, actualDeviationData.Count(x => string.Equals("Incorrect access", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(9, actualDeviationData.Count(x => string.Equals("Incorrect access (Excluded)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(7, actualDeviationData.Count(x => string.Equals("Incorrect access (Inactive)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Incorrect access(Inactive)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(2, actualDeviationData.Count(x => string.Equals("Missing access", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(6, actualDeviationData.Count(x => string.Equals("Missing access (Excluded)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(21, actualDeviationData.Count(x => string.Equals("Missing access (Inactive)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(18, actualDeviationData.Count(x => string.Equals("Missing access (No access code)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(3, actualDeviationData.Count(x => string.Equals("Missing access(Inactive)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("No access to any site", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(3, actualDeviationData.Count(x => string.Equals("No access to Navigator/InView", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(4, actualDeviationData.Count(x => string.Equals("Publisher contract", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(54, actualDeviationData.Count(x => string.Equals("Unknown publisher code", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.AtLeastOnce);
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.AtLeastOnce);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.AtLeastOnce());
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.AtLeastOnce);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test synchronize method with process mode with some basic scenario with limited data.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SynchronizeWithMainScenariosTest()
        {
            //Arrange
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(CompanyDetailsForMainScenarios);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(GetAccessCodeSubSiteMappingDataForMainScenariosProvided());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetailForMainScenarios());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContractForMainScenarios);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodesForMainScenarios());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(new List<CompanySiteAccessDTO> { new CompanySiteAccessDTO { SiteID = 1, SiteName = "Legal Intelligence", SiteCode = "LI" } });
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>())).Returns(ProvideSubscriptionForMainScenarios());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccesses(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(GetCompanyAccessesForMainScenarios());
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(actualDeviationData.Count > 0);
            Assert.AreEqual(6, actualDeviationData.Count);
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Access-right is set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Access-right is cleared", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Missing access (Excluded)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(3, actualDeviationData.Count(x => string.Equals("Unknown publisher code", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.Once);
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.Once);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test synchronize method to process all companies, getting errors .
        /// Expectation: Result should be match with expectation
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SynchronizeWhileGettingErrorInBetweenAndContinueForTheNextCustomerTest()
        {
            //Arrange
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(TwoCompanyDetails);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(GetAccessCodeSubSiteMappingDataForMainScenariosProvided());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetailForMainScenarios());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContractForMainScenarios);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodesForMainScenarios());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(new List<CompanySiteAccessDTO> { new CompanySiteAccessDTO { SiteID = 1, SiteName = "Legal Intelligence", SiteCode = "LI" } });
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(2, It.IsAny<string>())).Throws(new SubscriptionServiceException("Cannot get access rights. Subscription service generated an error. Error Message:An error occurred while reading from the store provider's data reader. See the inner exception for details."));
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(1, It.IsAny<string>())).Returns(ProvideSubscriptionForMainScenarios());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccesses(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(GetCompanyAccessesForMainScenarios());
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(actualDeviationData.Count > 0);
            Assert.AreEqual(8, actualDeviationData.Count);
            Assert.AreEqual(2, actualDeviationData.Count(x => x.CompanyId == 2 && string.Equals("Unable to get access rights. Subscription service thrown error.", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Access-right is set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Access-right is cleared", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Missing access (Excluded)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(3, actualDeviationData.Count(x => string.Equals("Unknown publisher code", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.Once);
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.GetSubscription(2, It.IsAny<string>()), Times.Exactly(2));
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>()), Times.Exactly(3));
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.Once);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test synchronize method with process mode with some basic scenario with limited data for single company.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SynchronizeWhileGettingErrorInBetweenAndContinueForTheNextCustomerWithSingleCompanyTest()
        {
            //Arrange
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(CompanyDetailsForMainScenarios);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(GetAccessCodeSubSiteMappingDataForMainScenariosProvided());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetailForMainScenarios());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContractForMainScenarios);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodesForMainScenarios());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(new List<CompanySiteAccessDTO> { new CompanySiteAccessDTO { SiteID = 1, SiteName = "Legal Intelligence", SiteCode = "LI" } });
            _mockWoltersKluwerAccessRightHelper.SetupSequence(x => x.GetSubscription(1, It.IsAny<string>())).Throws(new SubscriptionServiceException("Cannot get access rights. Subscription service generated an error. Error Message:An error occurred while reading from the store provider's data reader. See the inner exception for details.")).Returns(ProvideSubscriptionForMainScenarios());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccesses(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(GetCompanyAccessesForMainScenarios());
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(actualDeviationData.Count > 0);
            Assert.AreEqual(7, actualDeviationData.Count);
            Assert.AreEqual(1, actualDeviationData.Count(x => x.CompanyId == 1 && string.Equals("Unable to get access rights. Subscription service thrown error.", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Access-right is set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Access-right is cleared", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Missing access (Excluded)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(3, actualDeviationData.Count(x => string.Equals("Unknown publisher code", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.Once);
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.GetSubscription(1, It.IsAny<string>()), Times.Exactly(2));
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.Once);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test synchronize method with process mode.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SynchronizeWithProcessModeForNewCompanyTest()
        {
            //Arrange
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(NewCompanyDetails);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(GetAccessCodeSubSiteMappingData());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetail());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns((DataSet)null);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodes());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(GetSubSites());
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>())).Returns(Provide());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccesses(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns((ICollection<CompanyAccessDTO>)null);
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns((CompanyAccess)null);
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(actualDeviationData.Count > 0);
            Assert.AreEqual("Gujarat Tourism", actualDeviationData.Select(x => x.CompanyName).FirstOrDefault());
            Assert.AreEqual(38, actualDeviationData.Count);
            Assert.AreEqual(22, actualDeviationData.Count(x => string.Equals("Access-right is set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(4, actualDeviationData.Count(x => string.Equals("Missing access (Inactive)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(3, actualDeviationData.Count(x => string.Equals("Missing access (No access code)", x.Difference, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(9, actualDeviationData.Count(x => string.Equals("Unknown publisher code", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.AtLeastOnce);
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test synchronize method with process mode.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void SynchronizeWithProcessModeWhereCompanyAlreadyHaveAccessRightsSetTest()
        {
            //Arrange
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(CompanyDetailsWhereNoChangeRequired);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(GetAccessCodeSubSiteMappingDataWhereNoChangeRequired());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetailWhereNoChangeRequired());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContract);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodes());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(GetSubSites());
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>())).Returns(GetAlreadyAssignedAccess());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccesses(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(GetCompanyAccessesWhereNoChangeRequired());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new CompanyAccess { IsExcluded = false });
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(actualDeviationData.Count > 0);
            Assert.AreEqual(3, actualDeviationData.Count);
            Assert.AreEqual(3, actualDeviationData.Count(x => string.Equals("Access-right is already set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never());
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test synchronize method with process mode with some exceptional scenario where access-rights first consider to cleanup then not as another title with same access-code mapped with it. In this scenario actually nothing change in company access-rights for that access-code.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void SynchronizeWithRemoveRecordedAsDeletedAccessCodeScenarioTest()
        {
            //Arrange
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(CompanyDetailsForMainScenarios);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(new List<SiteAccessCodeMapping> { new SiteAccessCodeMapping { SiteID = 1, AccessCodeID = 939 } });
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetailForRemoveRecordedAsDeletedAccessCodeScenarios());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContractForRemoveRecordedAsDeletedAccessCode);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodesForRemoveRecordedAsDeletedAccessCodeScenarios());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(new List<CompanySiteAccessDTO> { new CompanySiteAccessDTO { SiteID = 1, SiteName = "Legal Intelligence", SiteCode = "LI" } });
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>())).Returns(ProvideSubscriptionForRemoveRecordedAsDeletedAccessCodeScenarios());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccesses(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(new List<CompanyAccessDTO> { new CompanyAccessDTO { AccessCodeID = 939, SiteID = 1, IsExcluded = false } });
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new CompanyAccess { IsExcluded = false });
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(actualDeviationData.Count > 0);
            Assert.AreEqual(1, actualDeviationData.Count);
            Assert.AreEqual(1, actualDeviationData.Count(x => string.Equals("Access-right is set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.GetCompanyAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(3));
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Once);
        }

        /// <summary>
        /// Scenario: Synchronize access codes for specific company
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void SynchronizeWhenAccessCodeRightsHavingDeviationWithExistingAccessCodeScenarioTest()
        {
            //Arrange
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(CompanyDetailsForMainScenarios);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(new List<SiteAccessCodeMapping> { new SiteAccessCodeMapping { SiteID = 1, AccessCodeID = 939 } });
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetailForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenarios());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContractForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenario);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodesForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenario());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(new List<CompanySiteAccessDTO> { new CompanySiteAccessDTO { SiteID = 1, SiteName = "Legal Intelligence", SiteCode = "LI" } });
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>())).Returns(ProvideSubscriptionForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenarios());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.IsAny<int>(), 939, It.IsAny<int>())).Returns(new CompanyAccess { IsExcluded = false });
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(2, actualDeviationData.Count);
            Assert.AreEqual(2, actualDeviationData.Count(x => string.Equals("Access-right is set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.GetCompanyAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(3));
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test synchronize method with process mode with some exceptional scenario where based on the publication title and their associated access-codes, where two publication title having same access-code. For first publication title LI doesn't have access and for second publication title LI already given access.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void SynchronizeAccessCodesForSpecificCompanyTest()
        {
            //Arrange
            const int companyId = 1;
            const int requestedBy = 1;
            var actualDeviationData = new List<WoltersKluwerAccessRightDeviation>();
            _mockCompanyRepository.Setup(x => x.GetCompanies(It.IsAny<int?>(), It.IsAny<long>())).Returns(CompanyDetailsForMainScenarios);
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 114907 });
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(new List<SiteAccessCodeMapping> { new SiteAccessCodeMapping { SiteID = 1, AccessCodeID = 939 } });
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitleAccessDetail(It.IsAny<ICollection<int>>())).Returns(GetPublicationTitleAccessDetailForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenarios());
            _mockExcludedPublisherCodesRepository.Setup(x => x.GetExcludedPublisherCodes()).Returns(GetExcludedPublisherCodes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<ICollection<int>>())).Returns(CompanyPublicationTitleContractForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenario);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublicationTitleExternalCodes(It.IsAny<ICollection<long>>())).Returns(GetPublicationTitleExternalCodesForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenario());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(new List<CompanySiteAccessDTO> { new CompanySiteAccessDTO { SiteID = 1, SiteName = "Legal Intelligence", SiteCode = "LI" } });
            _mockWoltersKluwerAccessRightHelper.Setup(x => x.GetSubscription(It.IsAny<int>(), It.IsAny<string>())).Returns(ProvideSubscriptionForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenarios());
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccess(It.IsAny<int>(), 939, It.IsAny<int>())).Returns(new CompanyAccess { IsExcluded = false });
            _mockWoltersKluwerAccessRightReportSender.Setup(x => x.Send(It.IsAny<ICollection<WoltersKluwerAccessRightDeviation>>(), It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Callback((ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest syncRequest) => { actualDeviationData.AddRange(accessRightDeviationData); }).Returns(ResponseStatus.Success);
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                RequestedBy = requestedBy,
                CompanyId = companyId,
                Mode = ExecutionMode.Process
            };

            //Act
            var actual = _target.Synchronize(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(2, actualDeviationData.Count);
            Assert.AreEqual(2, actualDeviationData.Count(x => string.Equals("Access-right is set", x.Difference, StringComparison.OrdinalIgnoreCase)));
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.GetCompanyAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(3));
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeleteContractByAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.RemoveAccessCodeByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.LogAccessCodeRightsChange(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeCaches(), Times.Never);
            _mockWoltersKluwerAccessRightHelper.Verify(x => x.ExpireAccessCodeByCompany(companyId), Times.Once);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the company details where no change required.
        /// </summary>
        /// <value>
        /// The company details where no change required.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet CompanyDetailsWhereNoChangeRequired
        {
            get
            {
                var companyData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var company = new DataTable { Locale = CultureInfo.InvariantCulture };
                company.Columns.Add("CompID", typeof(int));
                company.Columns.Add("Name", typeof(string));
                company.Columns.Add("PilotType", typeof(string));
                company.Columns.Add("ContractStart", typeof(DateTime));
                company.Columns.Add("ContractEnd", typeof(DateTime));
                company.Columns.Add("IsKluwerEIP", typeof(bool));
                company.Columns.Add("IsExcludeKluwerAccessrightsCheck", typeof(bool));
                company.Columns.Add("IsPublisher", typeof(bool));
                company.Columns.Add("IsNoAutoCorrectKluwerAccessRights", typeof(bool));
                company.Columns.Add("SessionRequestVariable", typeof(string));
                company.Columns.Add("CompanySsoId", typeof(long));
                var dataRow = company.NewRow();
                dataRow["CompID"] = 11;
                dataRow["Name"] = "Kluwer deviation test - All Set";
                dataRow["PilotType"] = "CUSTOMER";
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);
                companyData.Tables.Add(company);
                return companyData;
            }
        }

        /// <summary>
        /// Gets the company details.
        /// </summary>
        /// <value>
        /// The company details.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet CompanyDetails
        {
            get
            {
                var companyData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var company = new DataTable { Locale = CultureInfo.InvariantCulture };
                company.Columns.Add("CompID", typeof(int));
                company.Columns.Add("Name", typeof(string));
                company.Columns.Add("PilotType", typeof(string));
                company.Columns.Add("ContractStart", typeof(DateTime));
                company.Columns.Add("ContractEnd", typeof(DateTime));
                company.Columns.Add("IsKluwerEIP", typeof(bool));
                company.Columns.Add("IsExcludeKluwerAccessrightsCheck", typeof(bool));
                company.Columns.Add("IsPublisher", typeof(bool));
                company.Columns.Add("IsNoAutoCorrectKluwerAccessRights", typeof(bool));
                company.Columns.Add("SessionRequestVariable", typeof(string));
                company.Columns.Add("CompanySsoId", typeof(long));

                var dataRow = company.NewRow();
                dataRow["CompID"] = 1;
                dataRow["Name"] = "Gujarat Tourism";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 2;
                dataRow["Name"] = "Kluwer deviation test";
                dataRow["PilotType"] = "CUSTOMER";
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 3;
                dataRow["Name"] = "MS-Company ";
                dataRow["PilotType"] = "INTERNAL";
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "3281";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 4;
                dataRow["Name"] = "MS-Company-Customer-Only";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = false;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "3281";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 5;
                dataRow["Name"] = "MS-Company-Not-Yet-Active";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddDays(1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = false;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = false;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "3281";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 6;
                dataRow["Name"] = "MS-Company-Expired";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddDays(-5);
                dataRow["IsKluwerEIP"] = false;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = false;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "3281";
                dataRow["CompanySsoId"] = 0;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 7;
                dataRow["Name"] = "MS-Company-No-Auto-Correct";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(1);
                dataRow["IsKluwerEIP"] = false;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = false;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = true;
                dataRow["SessionRequestVariable"] = "3281";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 8;
                dataRow["Name"] = "MS-Company-Exclude-Access-Right-Check";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(1);
                dataRow["IsKluwerEIP"] = false;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = true;
                dataRow["IsPublisher"] = false;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "3281";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 9;
                dataRow["Name"] = "MS-Company-Invalid-Sso-Identifier";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-2);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(-1);
                dataRow["IsKluwerEIP"] = false;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = true;
                dataRow["IsPublisher"] = false;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "3281";
                dataRow["CompanySsoId"] = 0;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 10;
                dataRow["Name"] = "MS-Company-External";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(1);
                dataRow["IsKluwerEIP"] = false;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = true;
                dataRow["IsPublisher"] = false;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "3281";
                dataRow["CompanySsoId"] = 0;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 11;
                dataRow["Name"] = "Kluwer deviation test - All Set";
                dataRow["PilotType"] = "CUSTOMER";
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 12;
                dataRow["Name"] = "Kluwer deviation test - No Subsite Access";
                dataRow["PilotType"] = "CUSTOMER";
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                companyData.Tables.Add(company);
                return companyData;
            }
        }

        /// <summary>
        /// Creates new company details.
        /// </summary>
        /// <value>
        /// The new company details.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet NewCompanyDetails
        {
            get
            {
                var companyData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var company = new DataTable { Locale = CultureInfo.InvariantCulture };
                company.Columns.Add("CompID", typeof(int));
                company.Columns.Add("Name", typeof(string));
                company.Columns.Add("PilotType", typeof(string));
                company.Columns.Add("ContractStart", typeof(DateTime));
                company.Columns.Add("ContractEnd", typeof(DateTime));
                company.Columns.Add("IsKluwerEIP", typeof(bool));
                company.Columns.Add("IsExcludeKluwerAccessrightsCheck", typeof(bool));
                company.Columns.Add("IsPublisher", typeof(bool));
                company.Columns.Add("IsNoAutoCorrectKluwerAccessRights", typeof(bool));
                company.Columns.Add("SessionRequestVariable", typeof(string));
                company.Columns.Add("CompanySsoId", typeof(long));
                var dataRow = company.NewRow();
                dataRow["CompID"] = 1;
                dataRow["Name"] = "Gujarat Tourism";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);
                companyData.Tables.Add(company);
                return companyData;
            }
        }

        /// <summary>
        /// Gets the access code sub site mapping data where no change required.
        /// </summary>
        /// <returns>Return access code sub site mapping data where no change required</returns>
        private static ICollection<SiteAccessCodeMapping> GetAccessCodeSubSiteMappingDataWhereNoChangeRequired()
        {
            return new List<SiteAccessCodeMapping>
            {
                new SiteAccessCodeMapping {AccessCodeID = 268, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 289, SiteID = 1},

                new SiteAccessCodeMapping {AccessCodeID = 268, SiteID = 3},
                new SiteAccessCodeMapping {AccessCodeID = 289, SiteID = 3}
            };
        }

        /// <summary>
        /// Gets the access code sub site mapping data.
        /// </summary>
        /// <returns>Access code sub-site mappings</returns>
        private static ICollection<SiteAccessCodeMapping> GetAccessCodeSubSiteMappingData()
        {
            return new List<SiteAccessCodeMapping>
            {
                new SiteAccessCodeMapping {AccessCodeID = 268, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 280, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 289, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 356, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 357, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 359, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 392, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 545, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 546, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 443, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 444, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 655, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 246, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 400, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 360, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 411, SiteID = 1},

                new SiteAccessCodeMapping {AccessCodeID = 356, SiteID = 2},
                new SiteAccessCodeMapping {AccessCodeID = 357, SiteID = 2},
                new SiteAccessCodeMapping {AccessCodeID = 359, SiteID = 2},
                new SiteAccessCodeMapping {AccessCodeID = 365, SiteID = 2},
                new SiteAccessCodeMapping {AccessCodeID = 392, SiteID = 2},
                new SiteAccessCodeMapping {AccessCodeID = 546, SiteID = 2},
                new SiteAccessCodeMapping {AccessCodeID = 246, SiteID = 2},
                new SiteAccessCodeMapping {AccessCodeID = 400, SiteID = 2},

                new SiteAccessCodeMapping {AccessCodeID = 268, SiteID = 3},
                new SiteAccessCodeMapping {AccessCodeID = 280, SiteID = 3},
                new SiteAccessCodeMapping {AccessCodeID = 289, SiteID = 3},
                new SiteAccessCodeMapping {AccessCodeID = 356, SiteID = 3},
                new SiteAccessCodeMapping {AccessCodeID = 365, SiteID = 3},
                new SiteAccessCodeMapping {AccessCodeID = 392, SiteID = 3},
                new SiteAccessCodeMapping {AccessCodeID = 546, SiteID = 3},
                new SiteAccessCodeMapping {AccessCodeID = 400, SiteID = 3},

            };
        }

        /// <summary>
        /// Gets the publication title access detail.
        /// </summary>
        /// <returns>Return publication title details</returns>
        private static ICollection<PublicationTitleDTO> GetPublicationTitleAccessDetail()
        {
            return new List<PublicationTitleDTO>
            {
                new PublicationTitleDTO
                {
                    ID = 109,
                    Name = "Asser Serie",
                    Displaycode = "Asser Serie",
                    AccessCodeID = null,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = string.Empty
                },
                new PublicationTitleDTO
                {
                    ID = 522,
                    Name = "Groene Serie Privaatrecht - Bijzondere overeenkomsten",
                    Displaycode = "Groene Serie Privaatrecht - Bijzondere overeenkomsten",
                    AccessCodeID = 267,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_Gro_gbzo_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 4262,
                    Name = "Groene Serie - Erfrecht",
                    Displaycode = "Groene Serie - Erfrecht",
                    AccessCodeID = 268,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_Gro_efht_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 535,
                    Name = "Jurisprudentie Algemene Bijstandswet",
                    Displaycode = "JABW",
                    AccessCodeID = 280,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_JABW_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 544,
                    Name = "NJ Feitenrechtspraak Strafzaken",
                    Displaycode = "NJFS",
                    AccessCodeID = 289,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_NJFS_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 5,
                    Name = "NJ Feitenrechtspraak",
                    Displaycode = "NJF",
                    AccessCodeID = 545,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_NJF_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 639,
                    Name = "Pensioen Jurisprudentie",
                    Displaycode = "PJ",
                    AccessCodeID = 356,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_PJ_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 640,
                    Name = "Prg. Arbeidsomstandigheden",
                    Displaycode = "Prg. Arbeidsomstandigheden",
                    AccessCodeID = 357,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_PRG_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 641,
                    Name = "Prg. Arbeidsrecht",
                    Displaycode = "Prg. Arbeidsrecht",
                    AccessCodeID = 357,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_PRG_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 649,
                    Name = "Rechtspraak Contractenrecht",
                    Displaycode = "RCR",
                    AccessCodeID = 359,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_RCR_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 656,
                    Name = "Rechtspraak Vastgoedrecht",
                    Displaycode = "RVR",
                    AccessCodeID = 365,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_RVR_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 8,
                    Name = "Vakstudie Nieuws",
                    Displaycode = "VN",
                    AccessCodeID = 392,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_VN_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 642,
                    Name = "Actuele Rechtspraak Ondernemingspraktijk",
                    Displaycode = "ARO",
                    AccessCodeID = 492,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_ARO_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 7,
                    Name = "Tijdschrift voor Ambtenarenrecht",
                    Displaycode = "TAR",
                    AccessCodeID = 546,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_TAR_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 6,
                    Name = "Praktijkgids",
                    Displaycode = "Prg.",
                    AccessCodeID = 357,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_PRG_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 156,
                    Name = "Actuele Rechtspraak Ondernemingspraktijk",
                    Displaycode = "ARO",
                    AccessCodeID = 492,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_ARO_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 537,
                    Name = "Milieurecht Totaal",
                    Displaycode = "Milieurecht Totaal",
                    AccessCodeID = 443,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_MILIEU_TOTAAL_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 733,
                    Name = "Sociaal Zakboek",
                    Displaycode = "Sociaal Zakboek",
                    AccessCodeID = 444,
                    Status = null,
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_ZB_SOCIAAL_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 770,
                    Name = "Aansprakelijkheid, Verzekering & Schade",
                    Displaycode = "AV&S",
                    AccessCodeID = 655,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_AV&S_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 686,
                    Name = "Tijdschrift Recht en Arbeid",
                    Displaycode = "TRA",
                    AccessCodeID = 246,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_TRA_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 820,
                    Name = "Module Bestuur en Management VO",
                    Displaycode = "Module Bestuur en Management VO",
                    AccessCodeID = 400,
                    Status = null,
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_MOD_B&M_VO_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 650,
                    Name = "Rechtspraak Financieel Recht",
                    Displaycode = "RF",
                    AccessCodeID = 360,
                    Status = null,
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_RF_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 2832,
                    Name = "VS 04 - Loonbelasting en premieheffingen",
                    Displaycode = "VS 04 - Loonbelasting en premieheffingen",
                    AccessCodeID = null,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_VST_lb_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 829,
                    Name = "Module Horeca",
                    Displaycode = "Module Horeca",
                    AccessCodeID = 411,
                    Status = "N",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_MOD_HORECA_NW"
                }
            };
        }

        /// <summary>
        /// Gets the publication title access detail where no change required.
        /// </summary>
        /// <returns>Return publication title access detail where no change required</returns>
        private static ICollection<PublicationTitleDTO> GetPublicationTitleAccessDetailWhereNoChangeRequired()
        {
            return new List<PublicationTitleDTO>
            {
                new PublicationTitleDTO
                {
                    ID = 4262,
                    Name = "Groene Serie - Erfrecht",
                    Displaycode = "Groene Serie - Erfrecht",
                    AccessCodeID = 268,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_Gro_efht_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 544,
                    Name = "NJ Feitenrechtspraak Strafzaken",
                    Displaycode = "NJFS",
                    AccessCodeID = 289,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_NJFS_NW"
                }
            };
        }

        /// <summary>
        /// Gets the excluded publisher codes.
        /// </summary>
        /// <returns>Returns excluded publisher codes</returns>
        private static ICollection<string> GetExcludedPublisherCodes()
        {
            return new List<string> { "WKNL-KL-PCK-SOO-10126677", "WKNL-KL-PCK-SOO-96062704", "KLW_10048136", "WKNL-KL-PCK-SOO-96062617", "WKNL-KL-PCK-SOO-10053769" };
        }

        /// <summary>
        /// Gets the get publication title contract.
        /// </summary>
        /// <value>
        /// The get publication title contract.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static DataSet CompanyPublicationTitleContract
        {
            get
            {
                var publicationTitles = new DataSet { Locale = CultureInfo.InvariantCulture };
                var publicationTitle = new DataTable { Locale = CultureInfo.InvariantCulture };
                publicationTitle.Columns.Add("CompID", typeof(int));
                publicationTitle.Columns.Add("SiteID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleName", typeof(string));
                publicationTitle.Columns.Add("AccessCodeID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleStartDate", typeof(DateTime));
                publicationTitle.Columns.Add("PublicationTitleEndDate", typeof(DateTime));

                var dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 2;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 3;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 5;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak";
                dataRow["AccessCodeID"] = 545;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 6;
                dataRow["PublicationTitleName"] = "Praktijkgids";
                dataRow["AccessCodeID"] = 357;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 535;
                dataRow["PublicationTitleName"] = "Jurisprudentie Algemene Bijstandswet";
                dataRow["AccessCodeID"] = 280;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 2;
                dataRow["PublicationTitleID"] = 535;
                dataRow["PublicationTitleName"] = "Jurisprudentie Algemene Bijstandswet";
                dataRow["AccessCodeID"] = 280;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 3;
                dataRow["PublicationTitleID"] = 535;
                dataRow["PublicationTitleName"] = "Jurisprudentie Algemene Bijstandswet";
                dataRow["AccessCodeID"] = 280;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 4262;
                dataRow["PublicationTitleName"] = "Groene Serie - Erfrecht";
                dataRow["AccessCodeID"] = 268;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 2;
                dataRow["PublicationTitleID"] = 4262;
                dataRow["PublicationTitleName"] = "Groene Serie - Erfrecht";
                dataRow["AccessCodeID"] = 268;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 3;
                dataRow["PublicationTitleID"] = 4262;
                dataRow["PublicationTitleName"] = "Groene Serie - Erfrecht";
                dataRow["AccessCodeID"] = 268;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 11;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 4262;
                dataRow["PublicationTitleName"] = "Groene Serie - Erfrecht";
                dataRow["AccessCodeID"] = 268;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 11;
                dataRow["SiteID"] = 3;
                dataRow["PublicationTitleID"] = 4262;
                dataRow["PublicationTitleName"] = "Groene Serie - Erfrecht";
                dataRow["AccessCodeID"] = 268;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 649;
                dataRow["PublicationTitleName"] = "Rechtspraak Contractenrecht";
                dataRow["AccessCodeID"] = 359;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-2);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(-1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 3;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 8;
                dataRow["PublicationTitleName"] = "Vakstudie Nieuws";
                dataRow["AccessCodeID"] = 392;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(2);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 2;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 3;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 11;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);


                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 11;
                dataRow["SiteID"] = 3;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 6;
                dataRow["PublicationTitleName"] = "Praktijkgids";
                dataRow["AccessCodeID"] = 357;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 535;
                dataRow["PublicationTitleName"] = "Jurisprudentie Algemene Bijstandswet";
                dataRow["AccessCodeID"] = 280;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 2;
                dataRow["PublicationTitleID"] = 535;
                dataRow["PublicationTitleName"] = "Jurisprudentie Algemene Bijstandswet";
                dataRow["AccessCodeID"] = 280;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 3;
                dataRow["PublicationTitleID"] = 535;
                dataRow["PublicationTitleName"] = "Jurisprudentie Algemene Bijstandswet";
                dataRow["AccessCodeID"] = 280;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 4262;
                dataRow["PublicationTitleName"] = "Groene Serie - Erfrecht";
                dataRow["AccessCodeID"] = 268;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 2;
                dataRow["PublicationTitleID"] = 4262;
                dataRow["PublicationTitleName"] = "Groene Serie - Erfrecht";
                dataRow["AccessCodeID"] = 268;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 3;
                dataRow["PublicationTitleID"] = 4262;
                dataRow["PublicationTitleName"] = "Groene Serie - Erfrecht";
                dataRow["AccessCodeID"] = 268;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 649;
                dataRow["PublicationTitleName"] = "Rechtspraak Contractenrecht";
                dataRow["AccessCodeID"] = 359;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-2);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(-1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 8;
                dataRow["PublicationTitleName"] = "Vakstudie Nieuws";
                dataRow["AccessCodeID"] = 392;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(2);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 1;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 650;
                dataRow["PublicationTitleName"] = "Rechtspraak Financieel Recht";
                dataRow["AccessCodeID"] = 360;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 2;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 829;
                dataRow["PublicationTitleName"] = "Module Horeca";
                dataRow["AccessCodeID"] = 411;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                publicationTitles.Tables.Add(publicationTitle);
                return publicationTitles;
            }
        }

        /// <summary>
        /// Gets the publication title external codes.
        /// </summary>
        /// <returns>Return publication title associated external codes</returns>
        private static Dictionary<long, ICollection<string>> GetPublicationTitleExternalCodes()
        {
            return new Dictionary<long, ICollection<string>>
            {
                {5, new List<string> { "92", "PRD-96058371"}},
                {6, new List<string> {"113", "PRD-97070347"}},
                {7, new List<string> {"151", "PRD-10028189"}},
                {8, new List<string> {"176", "PRD-10069892"}},
                {156, new List<string> { "5", "PRD-97067212"}},
                {535, new List<string> { "52"}},
                {544, new List<string> { "94", "PRD-10081519"}},
                {639, new List<string> { "108", "PRD-10105835"}},
                {649, new List<string> { "125", "PRD-10114675"}},
                {650, new List<string> { "127", "PRD-10092046"}},
                {656, new List<string> { "200", "PRD-10139216"}},
                {686, new List<string> { "246", "PRD-10125638"}},
                {4262, new List<string> { "409", "PRD-10048558"}},
                {770, new List<string> { "2", "PRD-10087987"}},
                {820, new List<string> { "480", "PRD-10102415"}},
                {2832, new List<string> { "608", "PRD-96062702"}},
                { 829, new List<string> { "470", "PRD-10090256" }}
            };
        }

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <returns>Return accessible site to company</returns>
        private static ICollection<CompanySiteAccessDTO> GetSubSites()
        {
            return new List<CompanySiteAccessDTO>
            {
                new CompanySiteAccessDTO{SiteID = 1, SiteName = "Legal Intelligence", SiteCode = "LI"},
                new CompanySiteAccessDTO{SiteID = 2, SiteName = "Tax Intelligence", SiteCode = "TI"},
                new CompanySiteAccessDTO{SiteID = 3, SiteName = "Public Intelligence", SiteCode = "PI"}
            };
        }

        /// <summary>
        /// Provides this instance.
        /// </summary>
        /// <returns>Return subscription information</returns>
        private static SubscriptionInformation Provide()
        {
            var subscriptionInformation = new SubscriptionInformation
            {
                Id = null,
                Email = "li0030002011@hybridkluwer.nlx",
                SubscriptionCodes = new List<SubscriptionCode>
                {
                    new SubscriptionCode {Code = "MPP-10061267", Titles = null},
                    new SubscriptionCode {Code = "MPP-10292400", Titles = null},
                    new SubscriptionCode {Code = "MPP-97052561", Titles = null},
                    new SubscriptionCode {Code = "PRD-97070347", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 6, Name = "Praktijkgids", DisplayCode = "Prg.", AccessCodeId = 357}}},
                    new SubscriptionCode {Code = "PRD-10028189", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 7, Name = "Tijdschrift voor Ambtenarenrecht", DisplayCode = "TAR", AccessCodeId = 546}}},
                    new SubscriptionCode {Code = "PRD-10069892", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 8, Name = "Vakstudie Nieuws", DisplayCode = "VN", AccessCodeId = 392}}},
                    new SubscriptionCode {Code = "PRD-10081519", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 544, Name = "NJ Feitenrechtspraak Strafzaken", DisplayCode = "NJFS", AccessCodeId = 289}}},
                    new SubscriptionCode {Code = "PRD-10105835", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 639, Name = "Pensioen Jurisprudentie", DisplayCode = "PJ", AccessCodeId = 356}}},
                    new SubscriptionCode {Code = "PRD-10114675", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 649, Name = "Rechtspraak Contractenrecht", DisplayCode = "RCR", AccessCodeId = 359}}},
                    new SubscriptionCode {Code = "PRD-10139216", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 656, Name = "Rechtspraak Vastgoedrecht", DisplayCode = "RVR", AccessCodeId = 365}}},
                    new SubscriptionCode {Code = "PRD-10048558", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 4262, Name = "Groene Serie - Erfrecht", DisplayCode = "Groene Serie - Erfrecht", AccessCodeId = 268}}},
                    new SubscriptionCode {Code = "PRD-10087987", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 770, Name = "Aansprakelijkheid, Verzekering & Schade", DisplayCode = "AV&S", AccessCodeId = 655 } }},
                    new SubscriptionCode {Code = "PRD-10125638", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 686, Name = "Tijdschrift Recht en Arbeid", DisplayCode = "TRA", AccessCodeId = 246 } }},
                    new SubscriptionCode {Code = "PRD-10102415", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 820, Name = "Module Bestuur en Management VO", DisplayCode = "Module Bestuur en Management VO", AccessCodeId = 400 } }},
                    new SubscriptionCode {Code = "PRD-96062702", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 2832, Name = "VS 04 - Loonbelasting en premieheffingen", DisplayCode = "VS 04 - Loonbelasting en premieheffingen", AccessCodeId = null } }},
                    new SubscriptionCode {Code = "PRD-10090256", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 829, Name = "Module Horeca", DisplayCode = "Module Horeca", AccessCodeId = 411 } }}
                }
            };
            return subscriptionInformation;
        }

        /// <summary>
        /// Provides this instance.
        /// </summary>
        /// <returns>Return subscription information</returns>
        private static SubscriptionInformation GetAlreadyAssignedAccess()
        {
            var subscriptionInformation = new SubscriptionInformation
            {
                Id = null,
                Email = "li0030002011@hybridkluwer.nlx",
                SubscriptionCodes = new List<SubscriptionCode>
                {
                    new SubscriptionCode {Code = "PRD-10081519", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 544, Name = "NJ Feitenrechtspraak Strafzaken", DisplayCode = "NJFS", AccessCodeId = 289}}},
                    new SubscriptionCode {Code = "PRD-10048558", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 4262, Name = "Groene Serie - Erfrecht", DisplayCode = "Groene Serie - Erfrecht", AccessCodeId = 268}}}
                }
            };
            return subscriptionInformation;
        }

        /// <summary>
        /// Gets the company accesses where no change required.
        /// </summary>
        /// <returns>Return company access</returns>
        private static ICollection<CompanyAccessDTO> GetCompanyAccessesWhereNoChangeRequired()
        {
            return new List<CompanyAccessDTO>
            {
                new CompanyAccessDTO {AccessCodeID = 268, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO {AccessCodeID = 268, IsExcluded = false, SiteID = 3},
                new CompanyAccessDTO {AccessCodeID = 289, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO {AccessCodeID = 289, IsExcluded = false, SiteID = 3}
            };
        }

        /// <summary>
        /// Gets the company accesses.
        /// </summary>
        /// <returns>Return company access</returns>
        private static ICollection<CompanyAccessDTO> GetCompanyAccesses()
        {
            return new List<CompanyAccessDTO>
            {
                new CompanyAccessDTO{AccessCodeID = 268, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 268, IsExcluded = false, SiteID = 2},
                new CompanyAccessDTO{AccessCodeID = 268, IsExcluded = false, SiteID = 3},
                new CompanyAccessDTO{AccessCodeID = 280, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 280, IsExcluded = false, SiteID = 2},
                new CompanyAccessDTO{AccessCodeID = 280, IsExcluded = false, SiteID = 3},
                new CompanyAccessDTO{AccessCodeID = 289, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 356, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 357, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 359, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 360, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 411, IsExcluded = false, SiteID = 1},

                new CompanyAccessDTO{AccessCodeID = 392, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 392, IsExcluded = false, SiteID = 3},
                new CompanyAccessDTO{AccessCodeID = 546, IsExcluded = false, SiteID = 1},

                new CompanyAccessDTO{AccessCodeID = 545, IsExcluded = true, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 655, IsExcluded = true, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 443, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 444, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 246, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 246, IsExcluded = false, SiteID = 3}
            };
        }

        /// <summary>
        /// Gets the company details for case when li excluded and wolters kluwer.
        /// </summary>
        /// <value>
        /// The company details for case when li excluded and wolters kluwer.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet CompanyDetailsForMainScenarios
        {
            get
            {
                var companyData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var company = new DataTable { Locale = CultureInfo.InvariantCulture };
                company.Columns.Add("CompID", typeof(int));
                company.Columns.Add("Name", typeof(string));
                company.Columns.Add("PilotType", typeof(string));
                company.Columns.Add("ContractStart", typeof(DateTime));
                company.Columns.Add("ContractEnd", typeof(DateTime));
                company.Columns.Add("IsKluwerEIP", typeof(bool));
                company.Columns.Add("IsExcludeKluwerAccessrightsCheck", typeof(bool));
                company.Columns.Add("IsPublisher", typeof(bool));
                company.Columns.Add("IsNoAutoCorrectKluwerAccessRights", typeof(bool));
                company.Columns.Add("SessionRequestVariable", typeof(string));
                company.Columns.Add("CompanySsoId", typeof(long));

                var dataRow = company.NewRow();
                dataRow["CompID"] = 1;
                dataRow["Name"] = "Gujarat Tourism";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                companyData.Tables.Add(company);
                return companyData;
            }
        }


        /// <summary>
        /// Gets the two company details.
        /// </summary>
        /// <value>
        /// The two company details.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet TwoCompanyDetails
        {
            get
            {
                var companyData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var company = new DataTable { Locale = CultureInfo.InvariantCulture };
                company.Columns.Add("CompID", typeof(int));
                company.Columns.Add("Name", typeof(string));
                company.Columns.Add("PilotType", typeof(string));
                company.Columns.Add("ContractStart", typeof(DateTime));
                company.Columns.Add("ContractEnd", typeof(DateTime));
                company.Columns.Add("IsKluwerEIP", typeof(bool));
                company.Columns.Add("IsExcludeKluwerAccessrightsCheck", typeof(bool));
                company.Columns.Add("IsPublisher", typeof(bool));
                company.Columns.Add("IsNoAutoCorrectKluwerAccessRights", typeof(bool));
                company.Columns.Add("SessionRequestVariable", typeof(string));
                company.Columns.Add("CompanySsoId", typeof(long));

                var dataRow = company.NewRow();
                dataRow["CompID"] = 2;
                dataRow["Name"] = "Kluwer deviation test";
                dataRow["PilotType"] = "CUSTOMER";
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                dataRow = company.NewRow();
                dataRow["CompID"] = 1;
                dataRow["Name"] = "Gujarat Tourism";
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ContractStart"] = DateTime.Now.AddYears(-1);
                dataRow["ContractEnd"] = DateTime.Now.AddYears(+1);
                dataRow["IsKluwerEIP"] = true;
                dataRow["IsExcludeKluwerAccessrightsCheck"] = false;
                dataRow["IsPublisher"] = true;
                dataRow["IsNoAutoCorrectKluwerAccessRights"] = false;
                dataRow["SessionRequestVariable"] = "2782";
                dataRow["CompanySsoId"] = 125;
                company.Rows.Add(dataRow);

                companyData.Tables.Add(company);
                return companyData;
            }
        }

        /// <summary>
        /// Gets the access code sub site mapping data for case when li excluded and wolters kluwer.
        /// </summary>
        /// <returns>Access code sub-site mappings</returns>
        private static ICollection<SiteAccessCodeMapping> GetAccessCodeSubSiteMappingDataForMainScenariosProvided()
        {
            return new List<SiteAccessCodeMapping>
            {
                new SiteAccessCodeMapping {AccessCodeID = 268, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 280, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 289, SiteID = 1},
                new SiteAccessCodeMapping {AccessCodeID = 246, SiteID = 1}
            };
        }


        /// <summary>
        /// Gets the publication title access detail for case when li excluded and wolters kluwer.
        /// </summary>
        /// <returns>Return publication title details</returns>
        private static ICollection<PublicationTitleDTO> GetPublicationTitleAccessDetailForMainScenarios()
        {
            return new List<PublicationTitleDTO>
            {
                new PublicationTitleDTO
                {
                    ID = 544,
                    Name = "NJ Feitenrechtspraak Strafzaken",
                    Displaycode = "NJFS",
                    AccessCodeID = 289,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_NJFS_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 639,
                    Name = "Pensioen Jurisprudentie",
                    Displaycode = "PJ",
                    AccessCodeID = 356,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_PJ_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 649,
                    Name = "Rechtspraak Contractenrecht",
                    Displaycode = "RCR",
                    AccessCodeID = 359,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_RCR_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 686,
                    Name = "Tijdschrift Recht en Arbeid",
                    Displaycode = "TRA",
                    AccessCodeID = 246,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_TRA_NW"
                }
            };
        }

        /// <summary>
        /// Gets the publication title access detail for remove recorded as deleted access code
        /// </summary>
        /// <returns>Return publication title details</returns>
        private static ICollection<PublicationTitleDTO> GetPublicationTitleAccessDetailForRemoveRecordedAsDeletedAccessCodeScenarios()
        {
            return new List<PublicationTitleDTO>
            {
                new PublicationTitleDTO
                {
                    ID = 64,
                    Name = "Verkeersrecht ANWB",
                    Displaycode = "VR",
                    AccessCodeID = 939,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_VR_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 3343,
                    Name = "Verkeersrecht Jurisprudentie ANWB",
                    Displaycode = "Verkeersrecht Jurisprudentie ANWB",
                    AccessCodeID = 939,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_VR_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 3363,
                    Name = "Verkeersrecht Artikelen ANWB",
                    Displaycode = "Verkeersrecht Artikelen ANWB",
                    AccessCodeID = 939,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_VR_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 3406,
                    Name = "Verkeersrecht ANWB",
                    Displaycode = "Verkeersrecht ANWB",
                    AccessCodeID = 939,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_VR_NW"
                }
            };
        }

        /// <summary>
        /// Gets the publication title access detail for access code rights having deviation with existing access code scenarios.
        /// </summary>
        /// <returns>Return publication title details</returns>
        private static ICollection<PublicationTitleDTO> GetPublicationTitleAccessDetailForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenarios()
        {
            return new List<PublicationTitleDTO>
            {
                new PublicationTitleDTO
                {
                    ID = 3406,
                    Name = "Verkeersrecht ANWB",
                    Displaycode = "Verkeersrecht ANWB",
                    AccessCodeID = 939,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_VR_NW"
                },
                new PublicationTitleDTO
                {
                    ID = 3363,
                    Name = "Verkeersrecht Artikelen ANWB",
                    Displaycode = "Verkeersrecht Artikelen ANWB",
                    AccessCodeID = 939,
                    Status = "Y",
                    PublisherName = "Kluwer",
                    AccessCode = "KLU_VR_NW"
                }
            };
        }

        /// <summary>
        /// Gets the company publication title contract for case when li excluded and wolters kluwer.
        /// </summary>
        /// <value>
        /// The company publication title contract for case when li excluded and wolters kluwer.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static DataSet CompanyPublicationTitleContractForMainScenarios
        {
            get
            {
                var publicationTitles = new DataSet { Locale = CultureInfo.InvariantCulture };
                var publicationTitle = new DataTable { Locale = CultureInfo.InvariantCulture };
                publicationTitle.Columns.Add("CompID", typeof(int));
                publicationTitle.Columns.Add("SiteID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleName", typeof(string));
                publicationTitle.Columns.Add("AccessCodeID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleStartDate", typeof(DateTime));
                publicationTitle.Columns.Add("PublicationTitleEndDate", typeof(DateTime));

                var dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 1;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 544;
                dataRow["PublicationTitleName"] = "NJ Feitenrechtspraak Strafzaken";
                dataRow["AccessCodeID"] = 289;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 1;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 686;
                dataRow["PublicationTitleName"] = "Tijdschrift Recht en Arbeid";
                dataRow["AccessCodeID"] = 246;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                publicationTitles.Tables.Add(publicationTitle);
                return publicationTitles;
            }
        }

        /// <summary>
        /// Gets the company publication title contract for case remove already recorded deleted access code.
        /// </summary>
        /// <value>
        /// The company publication title contract for case when li excluded and wolters kluwer.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static DataSet CompanyPublicationTitleContractForRemoveRecordedAsDeletedAccessCode
        {
            get
            {
                var publicationTitles = new DataSet { Locale = CultureInfo.InvariantCulture };
                var publicationTitle = new DataTable { Locale = CultureInfo.InvariantCulture };
                publicationTitle.Columns.Add("CompID", typeof(int));
                publicationTitle.Columns.Add("SiteID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleName", typeof(string));
                publicationTitle.Columns.Add("AccessCodeID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleStartDate", typeof(DateTime));
                publicationTitle.Columns.Add("PublicationTitleEndDate", typeof(DateTime));

                var dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 1;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 64;
                dataRow["PublicationTitleName"] = "Verkeersrecht ANWB";
                dataRow["AccessCodeID"] = 939;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 1;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 3343;
                dataRow["PublicationTitleName"] = "Verkeersrecht Jurisprudentie ANWB";
                dataRow["AccessCodeID"] = 939;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 1;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 3363;
                dataRow["PublicationTitleName"] = "Verkeersrecht Artikelen ANWB";
                dataRow["AccessCodeID"] = 939;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);

                dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 1;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 3406;
                dataRow["PublicationTitleName"] = "Verkeersrecht ANWB";
                dataRow["AccessCodeID"] = 939;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);
                publicationTitles.Tables.Add(publicationTitle);
                return publicationTitles;
            }
        }

        /// <summary>
        /// Gets the company publication title contract for access code rights having deviation with existing access code scenario.
        /// </summary>
        /// <value>
        /// The company publication title contract for access code rights having deviation with existing access code scenario.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        private static DataSet CompanyPublicationTitleContractForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenario
        {
            get
            {
                var publicationTitles = new DataSet { Locale = CultureInfo.InvariantCulture };
                var publicationTitle = new DataTable { Locale = CultureInfo.InvariantCulture };
                publicationTitle.Columns.Add("CompID", typeof(int));
                publicationTitle.Columns.Add("SiteID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleName", typeof(string));
                publicationTitle.Columns.Add("AccessCodeID", typeof(int));
                publicationTitle.Columns.Add("PublicationTitleStartDate", typeof(DateTime));
                publicationTitle.Columns.Add("PublicationTitleEndDate", typeof(DateTime));

                var dataRow = publicationTitle.NewRow();
                dataRow["CompID"] = 1;
                dataRow["SiteID"] = 1;
                dataRow["PublicationTitleID"] = 3363;
                dataRow["PublicationTitleName"] = "Verkeersrecht Artikelen ANWB";
                dataRow["AccessCodeID"] = 939;
                dataRow["PublicationTitleStartDate"] = DateTime.Today.AddYears(-1);
                dataRow["PublicationTitleEndDate"] = DateTime.Today.AddYears(+1);
                publicationTitle.Rows.Add(dataRow);
                publicationTitles.Tables.Add(publicationTitle);
                return publicationTitles;
            }
        }

        /// <summary>
        /// Gets the publication title external codes.
        /// </summary>
        /// <returns>Return publication title associated external codes</returns>
        private static Dictionary<long, ICollection<string>> GetPublicationTitleExternalCodesForMainScenarios()
        {
            return new Dictionary<long, ICollection<string>>
            {
                {544, new List<string> {"94", "PRD-10081519"}},
                {639, new List<string> {"108", "PRD-10105835"}},
                {649, new List<string> {"125", "PRD-10114675"}},
                {686, new List<string> {"201", "PRD-10125638"}}
            };
        }

        /// <summary>
        /// Gets the publication title external codes for remove recorded as deleted access code scenarios.
        /// </summary>
        /// <returns>Return publication title associated external codes</returns>
        private static Dictionary<long, ICollection<string>> GetPublicationTitleExternalCodesForRemoveRecordedAsDeletedAccessCodeScenarios()
        {
            return new Dictionary<long, ICollection<string>>
            {
                {3343, new List<string> {"179"}},
                {3363, new List<string> {"816"}},
                {3406, new List<string> {"1778", "PRD-10306615"}}
            };
        }

        /// <summary>
        /// Gets the publication title external codes for access code rights having deviation with existing access code scenario.
        /// </summary>
        /// <returns>Return publication title associated external codes</returns>
        private static Dictionary<long, ICollection<string>> GetPublicationTitleExternalCodesForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenario()
        {
            return new Dictionary<long, ICollection<string>>
            {
                {3363, new List<string> {"816"}},
                {3406, new List<string> {"1778", "PRD-10306615"}}
            };
        }

        /// <summary>
        /// Provides the subscription for remove recorded as deleted access code scenarios.
        /// </summary>
        /// <returns>Return subscription information</returns>
        private static SubscriptionInformation ProvideSubscriptionForRemoveRecordedAsDeletedAccessCodeScenarios()
        {
            var subscriptionInformation = new SubscriptionInformation
            {
                Id = null,
                Email = "li0030002011@hybridkluwer.nlx",
                SubscriptionCodes = new List<SubscriptionCode>
                {
                    new SubscriptionCode {Code = "PRD-10306615", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 3406, Name = "Verkeersrecht ANWB", DisplayCode = "Verkeersrecht ANWB", AccessCodeId = 939}}}
                }
            };
            return subscriptionInformation;
        }

        /// <summary>
        /// Provides the subscription for access code rights having deviation with existing access code scenarios.
        /// </summary>
        /// <returns>Return subscription information</returns>
        private static SubscriptionInformation ProvideSubscriptionForAccessCodeRightsHavingDeviationWithExistingAccessCodeScenarios()
        {
            var subscriptionInformation = new SubscriptionInformation
            {
                Id = null,
                Email = "li0030002011@hybridkluwer.nlx",
                SubscriptionCodes = new List<SubscriptionCode>
                {
                    new SubscriptionCode {Code = "PRD-10306615", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 3406, Name = "Verkeersrecht ANWB", DisplayCode = "Verkeersrecht ANWB", AccessCodeId = 939}}},
                    new SubscriptionCode {Code = "816", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 3363, Name = "Verkeersrecht Artikelen ANWB", DisplayCode = "Verkeersrecht Artikelen ANWB", AccessCodeId = 939}}}
                }
            };
            return subscriptionInformation;
        }

        /// <summary>
        /// Provides the subscription for case when li excluded and wolters kluwer.
        /// </summary>
        /// <returns>Return subscription information</returns>
        private static SubscriptionInformation ProvideSubscriptionForMainScenarios()
        {
            var subscriptionInformation = new SubscriptionInformation
            {
                Id = null,
                Email = "li0030002011@hybridkluwer.nlx",
                SubscriptionCodes = new List<SubscriptionCode>
                {
                    new SubscriptionCode {Code = "MPP-10061267", Titles = null},
                    new SubscriptionCode {Code = "MPP-10292400", Titles = null},
                    new SubscriptionCode {Code = "MPP-97052561", Titles = null},
                    new SubscriptionCode {Code = "PRD-10081519", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 544, Name = "NJ Feitenrechtspraak Strafzaken", DisplayCode = "NJFS", AccessCodeId = 289}}},
                    new SubscriptionCode {Code = "PRD-10105835", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 639, Name = "Pensioen Jurisprudentie", DisplayCode = "PJ", AccessCodeId = 356}}},
                    new SubscriptionCode {Code = "PRD-10114675", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 649, Name = "Rechtspraak Contractenrecht", DisplayCode = "RCR", AccessCodeId = 359}}}
                }
            };
            return subscriptionInformation;
        }

        /// <summary>
        /// Gets the company accesses for case when li excluded and wolters kluwer.
        /// </summary>
        /// <returns>Return company access</returns>
        private static ICollection<CompanyAccessDTO> GetCompanyAccessesForMainScenarios()
        {
            return new List<CompanyAccessDTO>
            {
                new CompanyAccessDTO{AccessCodeID = 289, IsExcluded = false, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 356, IsExcluded = true, SiteID = 1},
                new CompanyAccessDTO{AccessCodeID = 246, IsExcluded = false, SiteID = 1}
            };
        }

        #endregion

    }
}
