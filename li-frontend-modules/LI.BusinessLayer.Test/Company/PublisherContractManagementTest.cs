using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using PublisherContract = LI.Model.BusinessModel.Publisher.PublisherContract;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Publisher contract management test class
    /// </summary>
    [TestClass]
    public class PublisherContractManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The log
        /// </summary>
        private Mock<ILogger> _log;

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
        /// The publication title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPublicationTitleContractRepository;

        /// <summary>
        /// The Application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The publisher unit of work
        /// </summary>
        private IPublisherUnitOfWork _publisherUnitOfWork;

        /// <summary>
        /// The access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The target
        /// </summary>
        private IPublisherContractManagement _target;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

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
            _log = new Mock<ILogger>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockPublicationTitleContractRepository = new Mock<IPubTitleContractRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _publisherUnitOfWork = new PublisherUnitOfWork(_mockCompanyAccessRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockPublicationTitleContractRepository.Object, _mockAppUserRepository.Object, _mockUserAccessRepository.Object, _mockPublicationTitlesRepository.Object, _mockCompanySiteAccessRepository.Object, _mockBatchJobRepository.Object);
            _target = new PublisherContractManagement(SubSiteCode.LegalIntelligence, _log.Object, _publisherUnitOfWork, _mockAccessCodeCache.Object)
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
        /// Scenario: Test for saving publisher contract details.
        /// Expectation: Response status should be successful.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 2,
                SubSiteId = 2,
                PublishersIds = null,
                PublishersContracts = PublishersContractData,
                AdminCompanyId = 1,
                AdminId = 1,
                PublicationChanged = null,
                PublisherChanged = null
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Client-Company-XYZ");
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(AdminInformation);

            //Act
            var actual = _target.Save(saveRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status is not equal");

        }

        /// <summary>
        /// Scenario: Test for nullable.
        /// Expectation: Response status should be fail.
        /// </summary>
        [TestMethod]
        public void SaveNullTest()
        {

            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test for saving publisher contract details when contract type opt as [AllIN] option.
        /// Expectation: Response status should be successful.
        /// </summary>
        [TestMethod]
        public void SaveAllInContractTypeTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 644,
                SubSiteId = 1,
                PublishersIds = new List<int> { 3 },
                PublishersContracts = AllInPublishersContractData,
                AdminCompanyId = 1,
                AdminId = 11810,
                PublicationChanged = null,
                PublisherChanged = null
            };
            _mockCompanySiteAccessRepository.Setup(x => x.IsMultiSubSiteAccess(It.IsAny<int>())).Returns(true);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDetailsForPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(AccessCodesDetailsForPublisherContract);
            _mockPublicationTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleContractByCompanyDataSet);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Client-Company-XYZ");
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(AdminInformation);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>())).Returns(ChangedInAccessCodeDataSet);

            //Act
            var actual = _target.Save(saveRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test for saving publisher contract details when contract type opt as [AllIN] option.
        /// Expectation: Response status should be successful.
        /// </summary>
        [TestMethod]
        public void SaveAllInContractTypeUpdateAccessCodeTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 644,
                SubSiteId = 1,
                PublishersIds = new List<int> { 3 },
                PublishersContracts = AllInPublishersContractData,
                AdminCompanyId = 1,
                AdminId = 11810,
                PublicationChanged = null,
                PublisherChanged = null
            };
            _mockCompanySiteAccessRepository.Setup(x => x.IsMultiSubSiteAccess(It.IsAny<int>())).Returns(true);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDetailsForPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(UpdateAccessCodesDetailsForPublisherContractDataSet);
            _mockPublicationTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns((DataSet)null);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Client-Company-XYZ");
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(AdminInformation);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>())).Returns(ChangedInAccessCodeDataSet);

            //Act
            var actual = _target.Save(saveRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test is verifying any changes in contract and log that changes .
        /// Expectation: Response status should be successful.
        /// </summary>
        [TestMethod]
        public void SaveContractChangeTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 2,
                SubSiteId = 2,
                PublishersIds = null,
                PublishersContracts = PublishersContractData,
                AdminCompanyId = 1,
                AdminId = 1,
                PublicationChanged = null,
                PublisherChanged = null
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Client-Company-XYZ");
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(AdminInformation);
            var publisherChanged = new List<UpdatedPublisherContract> { new UpdatedPublisherContract { Name = "Ars Aequi", ContractType = null, Start = "02-01-2016", End = "31-12-2016", Remarks = "Tested-Remark-1", Title = null } };
            saveRequest.PublisherChanged = publisherChanged;
            var publicationChanged = new List<UpdatedPublisherContract> { new UpdatedPublisherContract { Name = "Ars Aequi", Start = "01-01-2016", End = "31-11-2016", Title = "AA - Ars Aequi Maandblad" } };
            saveRequest.PublicationChanged = publicationChanged;

            //Act
            var actual = _target.Save(saveRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test for update active access code. 
        /// Expectation: Response status should be successful
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Updation")]
        [TestMethod]
        public void SaveActiveAccessCodeUpdationTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 2,
                SubSiteId = 2,
                PublishersIds = null,
                PublishersContracts = PublishersContractData,
                AdminCompanyId = 1,
                AdminId = 1,
                PublicationChanged = null,
                PublisherChanged = null
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Client-Company-XYZ");
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(AdminInformation);
            _mockCompanyAccessRepository.Setup(x => x.GetRecentActiveAccessCodes(It.IsAny<int?>())).Returns(ActiveAccessCodeDataSet);
            var publisherChanged = new List<UpdatedPublisherContract> { new UpdatedPublisherContract { Name = "Ars Aequi", ContractType = null, Start = "02-01-2016", End = "31-12-2016", Remarks = "Tested-Remark-1", Title = null } };
            saveRequest.PublisherChanged = publisherChanged;
            var publicationChanged = new List<UpdatedPublisherContract> { new UpdatedPublisherContract { Name = "Ars Aequi", Start = "01-01-2016", End = "31-11-2016", Title = "AA - Ars Aequi Maandblad" } };
            saveRequest.PublicationChanged = publicationChanged;

            //Act
            var actual = _target.Save(saveRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test for update active access code. 
        /// Expectation: Response status should be successful
        /// </summary>
        [TestMethod]
        public void SaveActiveAccessCodeTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 2,
                SubSiteId = 2,
                PublishersIds = null,
                PublishersContracts = PublishersContractData,
                AdminCompanyId = 1,
                AdminId = 1,
                PublicationChanged = null,
                PublisherChanged = null
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Client-Company-XYZ");
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(AdminInformation);
            _mockCompanyAccessRepository.Setup(x => x.GetRecentActiveAccessCodes(It.IsAny<int?>())).Returns(ActiveAccessCodesSet);
            var publisherChanged = new List<UpdatedPublisherContract> { new UpdatedPublisherContract { Name = "Ars Aequi", ContractType = null, Start = "02-01-2016", End = "31-12-2016", Remarks = "Tested-Remark-1", Title = null } };
            saveRequest.PublisherChanged = publisherChanged;
            var publicationChanged = new List<UpdatedPublisherContract> { new UpdatedPublisherContract { Name = "Ars Aequi", Start = "01-01-2016", End = "31-11-2016", Title = "AA - Ars Aequi Maandblad" } };
            saveRequest.PublicationChanged = publicationChanged;

            //Act
            var actual = _target.Save(saveRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test "ProcessAllInContractType" for publisher contract details when contract type opt as [AllIN] option.
        /// Expectation: Response should be affected access code.
        /// </summary>
        [TestMethod]
        public void ProcessAllInContractTypeTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 644,
                SubSiteId = 1,
                PublishersIds = new List<int> { 3 }
            };
            _mockCompanySiteAccessRepository.Setup(x => x.IsMultiSubSiteAccess(It.IsAny<int>())).Returns(true);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDetailsForPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(AccessCodesDetailsForPublisherContract);
            _mockPublicationTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleContractByCompanyDataSet);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Client-Company-XYZ");
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>())).Returns(ChangedInAccessCodeDataSet);

            //Act
            var actual = _target.ProcessAllInContractType(saveRequest, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(135, actual.ElementAt(0));
            Assert.AreEqual(143, actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "ProcessAllInContractType" for update publisher contract details when contract type opt as [AllIN] option.
        /// Expectation: Response should be affected access code.
        /// </summary>
        [TestMethod]
        public void ProcessAllInContractTypeUpdateAccessCodeTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 644,
                SubSiteId = 1,
                PublishersIds = new List<int> { 3 }
            };
            _mockCompanySiteAccessRepository.Setup(x => x.IsMultiSubSiteAccess(It.IsAny<int>())).Returns(true);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDetailsForPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(UpdateAccessCodesDetailsForPublisherContractDataSet);
            _mockPublicationTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns((DataSet)null);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Client-Company-XYZ");
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>())).Returns(ChangedInAccessCodeDataSet);

            //Act
            var actual = _target.ProcessAllInContractType(saveRequest, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(135, actual.ElementAt(0));
            Assert.AreEqual(136, actual.ElementAt(1));
            Assert.AreEqual(143, actual.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "ProcessAllInContractType" for publisher contract details when contract type opt as [AllIN] option with call from service.
        /// Expectation: Response should be affected access code.
        /// </summary>
        [TestMethod]
        public void ProcessAllInContractTypeWithCallFromServiceTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 644,
                SubSiteId = 1,
                PublishersIds = new List<int> { 3 }
            };
            _mockCompanySiteAccessRepository.Setup(x => x.IsMultiSubSiteAccess(It.IsAny<int>())).Returns(true);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDetailsForPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(AccessCodesDetailsForPublisherContract);
            _mockPublicationTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleContractByCompanyDataSet);

            //Act
            var actual = _target.ProcessAllInContractType(saveRequest, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(135, actual.ElementAt(0));
            Assert.AreEqual(143, actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "ProcessAllInContractType" for update publisher contract details when contract type opt as [AllIN] option with call from service.
        /// Expectation: Response should be affected access code.
        /// </summary>
        [TestMethod]
        public void ProcessAllInContractTypeUpdateAccessCodeWithCallFromServiceTest()
        {
            //Arrange
            var saveRequest = new SavePublisherContractRequest
            {
                CompanyId = 644,
                SubSiteId = 1,
                PublishersIds = new List<int> { 3 }
            };
            _mockCompanySiteAccessRepository.Setup(x => x.IsMultiSubSiteAccess(It.IsAny<int>())).Returns(true);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDetailsForPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(UpdateAccessCodesDetailsForPublisherContractDataSet);
            _mockPublicationTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(PublicationTitleContractByCompanyDataSet);

            //Act
            var actual = _target.ProcessAllInContractType(saveRequest, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(135, actual.ElementAt(0));
            Assert.AreEqual(136, actual.ElementAt(1));
            Assert.AreEqual(143, actual.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "ProcessAllInContractType" for null request.
        /// Expectation: Response should not return any affected access code.
        /// </summary>
        [TestMethod]
        public void ProcessAllInContractTypeNullTest()
        {
            //Act
            var actual = _target.ProcessAllInContractType(null, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "RemoveContractExpireAccessCodesTest" for active access codes. 
        /// Expectation: No access codes remove from DB as publisher contract has not been expired.
        /// </summary>
        [TestMethod]
        public void RemoveContractExpireAccessCodesTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyAccessRepository.Setup(x => x.GetRecentActiveAccessCodes(It.IsAny<int?>())).Returns(ActiveAccessCodesDataSet);
            _mockCompanyAccessRepository.Setup(x => x.RemoveAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Verifiable();

            //Act
            var actual = _target.RemoveContractExpireAccessCodes(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1,actual.Tables.Count);
            Assert.AreEqual(0, actual.Tables[0].Rows.Count);
            _mockCompanyAccessRepository.Verify(x => x.RemoveAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);

        }

        /// <summary>
        /// Scenario: Test "RemoveExpireAccessCodesTest" for active access codes. 
        /// Expectation: Publisher contract has expired so access codes should be removed from DB.
        /// </summary>
        [TestMethod]
        public void RemoveExpireAccessCodesTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyAccessRepository.Setup(x => x.GetRecentActiveAccessCodes(It.IsAny<int?>())).Returns(ActiveAccessCodesSet2);
            _mockCompanyAccessRepository.Setup(x => x.RemoveAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Verifiable();

            //Act
            var actual = _target.RemoveContractExpireAccessCodes(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
            Assert.AreEqual(1, actual.Tables[0].Rows.Count);
            _mockCompanyAccessRepository.Verify(x => x.RemoveAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Once);

        }

        /// <summary>
        /// Scenario: Test "RemoveExpireAccessCodesTest" for active access codes. 
        /// Expectation: Publisher contract has expired so access codes should be removed from DB.
        /// </summary>
        [TestMethod]
        public void RemoveMultipleExpireAccessCodesTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyAccessRepository.Setup(x => x.GetRecentActiveAccessCodes(It.IsAny<int?>())).Returns(ActiveAccessCodesSet3);
            _mockCompanyAccessRepository.Setup(x => x.RemoveAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Verifiable();

            //Act
            var actual = _target.RemoveContractExpireAccessCodes(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables.Count);
            Assert.AreEqual(3, actual.Tables[0].Rows.Count);
            _mockCompanyAccessRepository.Verify(x => x.RemoveAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Exactly(2));

        }

        #endregion

        #region TestData

        /// <summary>
        /// Actives the access codes data set.
        /// </summary>
        /// <returns>
        /// Returns access codes data
        /// </returns>
        private static DataSet ActiveAccessCodesDataSet()
        {
            var accessCodes = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("CompId", typeof(int));
            dataTable.Columns.Add("Title", typeof(string));
            dataTable.Columns.Add("AccessCode", typeof(string));
            dataTable.Columns.Add("AccessCodeId", typeof(int));
            dataTable.Columns.Add("SiteId", typeof(int));
            dataTable.Columns.Add("SiteName", typeof(string));
            dataTable.Columns.Add("StartDate", typeof(DateTime));
            dataTable.Columns.Add("EndDate", typeof(DateTime));
            dataTable.Columns.Add("PubTitleStartDate", typeof(DateTime));
            dataTable.Columns.Add("PubTitleEndDate", typeof(DateTime));
            var dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "M D Enterprice";
            dataRow["CompId"] = 186;
            dataRow["SiteId"] = 1;
            dataRow["SiteName"] = "Legal Intelligence";
            dataRow["Title"] = "Ars Aequi KwartaalSignaal";
            dataRow["AccessCode"] = "ARS_AAK";
            dataRow["AccessCodeID"] = 135;
            dataRow["StartDate"] = new DateTime(2011, 02, 23);
            dataRow["EndDate"] = new DateTime(2012, 04, 23);
            dataRow["PubTitleStartDate"] = new DateTime(2011, 02, 23);
            dataRow["PubTitleEndDate"] = new DateTime(DateTime.Now.Year + 2, 04, 23);
            dataTable.Rows.Add(dataRow);
            dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "M D Enterprice";
            dataRow["CompId"] = 186;
            dataRow["SiteId"] = 1;
            dataRow["SiteName"] = "Legal Intelligence";
            dataRow["Title"] = "AA - Ars Aequi Maandblad";
            dataRow["AccessCode"] = "ARS_AA";
            dataRow["AccessCodeID"] = 136;
            dataRow["StartDate"] = new DateTime(2011, 02, 23);
            dataRow["EndDate"] = new DateTime(2012, 04, 23);
            dataRow["PubTitleStartDate"] = new DateTime(2011, 02, 23);
            dataRow["PubTitleEndDate"] = new DateTime(DateTime.Now.Year + 2, 04, 23);
            dataTable.Rows.Add(dataRow);
            accessCodes.Tables.Add(dataTable);
            return accessCodes;
        }

        /// <summary>
        /// Actives the access codes data set2.
        /// </summary>
        /// <returns>
        /// Returns access codes data
        /// </returns>
        private static DataSet ActiveAccessCodesSet2()
        {
            var accessCodes = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("CompId", typeof(int));
            dataTable.Columns.Add("Title", typeof(string));
            dataTable.Columns.Add("AccessCode", typeof(string));
            dataTable.Columns.Add("AccessCodeId", typeof(int));
            dataTable.Columns.Add("SiteId", typeof(int));
            dataTable.Columns.Add("SiteName", typeof(string));
            dataTable.Columns.Add("StartDate", typeof(DateTime));
            dataTable.Columns.Add("EndDate", typeof(DateTime));
            dataTable.Columns.Add("PubTitleStartDate", typeof(DateTime));
            dataTable.Columns.Add("PubTitleEndDate", typeof(DateTime));
            var dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "M D Enterprice";
            dataRow["CompId"] = 186;
            dataRow["SiteId"] = 1;
            dataRow["SiteName"] = "Legal Intelligence";
            dataRow["Title"] = "Ars Aequi KwartaalSignaal";
            dataRow["AccessCode"] = "ARS_AAK";
            dataRow["AccessCodeID"] = 135;
            dataRow["StartDate"] = new DateTime(2011, 02, 23);
            dataRow["EndDate"] = new DateTime(2012, 04, 23);
            dataRow["PubTitleStartDate"] = DBNull.Value;
            dataRow["PubTitleEndDate"] = DBNull.Value;
            dataTable.Rows.Add(dataRow);
            accessCodes.Tables.Add(dataTable);
            return accessCodes;
        }


        /// <summary>
        /// Actives the access codes set3.
        /// </summary>
        /// <returns>
        /// Returns access codes data
        /// </returns>
        private static DataSet ActiveAccessCodesSet3()
        {
            var accessCodes = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("CompId", typeof(int));
            dataTable.Columns.Add("Title", typeof(string));
            dataTable.Columns.Add("AccessCode", typeof(string));
            dataTable.Columns.Add("AccessCodeId", typeof(int));
            dataTable.Columns.Add("SiteId", typeof(int));
            dataTable.Columns.Add("SiteName", typeof(string));
            dataTable.Columns.Add("StartDate", typeof(DateTime));
            dataTable.Columns.Add("EndDate", typeof(DateTime));
            dataTable.Columns.Add("PubTitleStartDate", typeof(DateTime));
            dataTable.Columns.Add("PubTitleEndDate", typeof(DateTime));
            var dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "M D Enterprice";
            dataRow["CompId"] = 186;
            dataRow["SiteId"] = 1;
            dataRow["SiteName"] = "Legal Intelligence";
            dataRow["Title"] = "Ars Aequi KwartaalSignaal";
            dataRow["AccessCode"] = "ARS_AAK";
            dataRow["AccessCodeID"] = 135;
            dataRow["StartDate"] = new DateTime(2011, 02, 23);
            dataRow["EndDate"] = new DateTime(2012, 04, 23);
            dataRow["PubTitleStartDate"] = DBNull.Value;
            dataRow["PubTitleEndDate"] = DBNull.Value;
            dataTable.Rows.Add(dataRow);
            dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "M D Enterprice";
            dataRow["CompId"] = 186;
            dataRow["SiteId"] = 2;
            dataRow["SiteName"] = "Public Intelligence";
            dataRow["Title"] = "AA - Aequi Maandblad";
            dataRow["AccessCode"] = "ARS_AA";
            dataRow["AccessCodeID"] = 136;
            dataRow["StartDate"] = new DateTime(2011, 02, 23);
            dataRow["EndDate"] = new DateTime(2012, 04, 23);
            dataRow["PubTitleStartDate"] = DBNull.Value;
            dataRow["PubTitleEndDate"] = DBNull.Value;
            dataTable.Rows.Add(dataRow);
            dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "M D Enterprice";
            dataRow["CompId"] = 186;
            dataRow["SiteId"] = 2;
            dataRow["SiteName"] = "Public Intelligence";
            dataRow["Title"] = "Ars Aequi KwartaalSignaal";
            dataRow["AccessCode"] = "ARS_AAK";
            dataRow["AccessCodeID"] = 135;
            dataRow["StartDate"] = new DateTime(2011, 02, 23);
            dataRow["EndDate"] = new DateTime(2012, 04, 23);
            dataRow["PubTitleStartDate"] = DBNull.Value;
            dataRow["PubTitleEndDate"] = DBNull.Value;
            dataTable.Rows.Add(dataRow);
            accessCodes.Tables.Add(dataTable);
            return accessCodes;
        }

        /// <summary>
        /// Gets the admin information.
        /// </summary>
        /// <value>
        /// The admin information.
        /// </value>
        private static AppUserDTO AdminInformation
        {
            get
            {
                return new AppUserDTO { UserID = 11810, FullName = "User-1", Email = "admin@companyabc.comx", CompanyName = "Company-ABC", CompID = 1 };
            }
        }

        /// <summary>
        /// Gets the publishers contract data.
        /// </summary>
        /// <value>
        /// The publishers contract data.
        /// </value>
        private static ICollection<PublisherContract> PublishersContractData
        {
            get
            {
                return new List<PublisherContract>
                {
                    new PublisherContract
                    {
                        Name =null,Id = 3,ContractStartDate = new DateTime(2016,01,01),ContractEndDate = new DateTime(2016,12,31),Remarks = "Tested-Remark-1" ,ContractType =null,
                        TitleContracts = new List<PublicationTitleContract>
                        {
                           new PublicationTitleContract
                           {
                               PublisherId = 3,Id = 135,Code = "ARS_AAK",ContractStartDate =new DateTime(2016,01,01),ContractEndDate = new DateTime(2016,12,31),Title =null
                           },
                           new PublicationTitleContract
                           {
                               PublisherId = 3,Id = 136,Code = "ARS_AA",ContractStartDate =new DateTime(2016,01,01),ContractEndDate = new DateTime(2016,12,31),Title = null
                           },
                           new PublicationTitleContract
                           {
                               PublisherId = 3,Id = 143,Code = "ARS_JPB_MediaEnInfo",ContractStartDate =new DateTime(2016,01,01),ContractEndDate = new DateTime(2016,12,31),Title = null
                           }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets all in publishers contract data.
        /// </summary>
        /// <value>
        /// All in publishers contract data.
        /// </value>
        private static ICollection<PublisherContract> AllInPublishersContractData
        {
            get
            {
                return new List<PublisherContract>
                {
                    new PublisherContract
                    {
                        Name =null,Id = 3,ContractStartDate = null,ContractEndDate = null,Remarks = null ,ContractType =ContractType.AllIn,
                        TitleContracts = new List<PublicationTitleContract>
                        {
                           new PublicationTitleContract {  PublisherId = 3,Id = 136,Code = null,ContractStartDate = null,ContractEndDate = null,Title = null }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the publication title details by publisher data set.
        /// </summary>
        /// <value>
        /// The publication title details by publisher data set.
        /// </value>
        private static DataSet PublicationTitleDetailsByPublisherDataSet
        {
            get
            {
                var response = new DataSet("PublicationTitleDetailsByPublisherDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitleDetailsByPublisherDataTable = PublicationTitleDetailsByPublisherDataTable;
                response.Tables.Add(publicationTitleDetailsByPublisherDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publication title details by publisher data table.
        /// </summary>
        /// <value>
        /// The publication title details by publisher data table.
        /// </value>
        private static DataTable PublicationTitleDetailsByPublisherDataTable
        {
            get
            {
                var dataTable = new DataTable("PublicationTitleDetailsByPublisherDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeId", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["AccessCode"] = "ARS_AAK";
                dataRow["AccessCodeID"] = 135;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["AccessCode"] = "ARS_AA";
                dataRow["AccessCodeID"] = 136;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["AccessCode"] = "ARS_JPB_MediaEnInfo";
                dataRow["AccessCodeID"] = 143;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the access codes details for publisher contract.
        /// </summary>
        /// <value>
        /// The access codes details for publisher contract.
        /// </value>
        private static DataSet AccessCodesDetailsForPublisherContract
        {
            get
            {
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("AccessCode") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("CompID", typeof(int));
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataTable.Columns.Add("IsAccessToAllUsers", typeof(bool));
                    var dataRow = dataTable.NewRow();
                    dataRow["CompID"] = 644;
                    dataRow["AccessCodeID"] = 136;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataTable.Rows.Add(dataRow);
                    publisher.Tables.Add(dataTable);
                    dataTable = new DataTable("AccessCodeDetails") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataTable.Rows.Add(dataRow);
                    publisher.Tables.Add(dataTable);
                }
                return publisher;
            }
        }

        /// <summary>
        /// Gets the update access codes details for publisher contract.
        /// </summary>
        /// <value>
        /// The update access codes details for publisher contract.
        /// </value>
        private static DataSet UpdateAccessCodesDetailsForPublisherContractDataSet
        {
            get
            {
                var response = new DataSet("UpdateAccessCodesDetailsForPublisherContractDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var accessCodeDataTable = AccessCodeDataTable;
                response.Tables.Add(accessCodeDataTable);
                var accessCodeDetailsDataTable = AccessCodeDetailsDataTable;
                response.Tables.Add(accessCodeDetailsDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the access code data table.
        /// </summary>
        /// <value>
        /// The access code data table.
        /// </value>
        private static DataTable AccessCodeDataTable
        {
            get
            {
                var dataTable = new DataTable("AccessCodeDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("CompID", typeof(int));
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                dataTable.Columns.Add("IsAccessToAllUsers", typeof(bool));
                var dataRow = dataTable.NewRow();
                dataRow["CompID"] = 644;
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = false;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the access code details data table.
        /// </summary>
        /// <value>
        /// The access code details data table.
        /// </value>
        private static DataTable AccessCodeDetailsDataTable
        {
            get
            {
                var dataTable = new DataTable("AccessCodeDetailsDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["AccessCodeID"] = 135;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["AccessCodeID"] = 136;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["AccessCodeID"] = 143;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the publication title contract by company data set.
        /// </summary>
        /// <value>
        /// The publication title contract by company data set.
        /// </value>
        private static DataSet PublicationTitleContractByCompanyDataSet
        {
            get
            {
                var response = new DataSet("PublicationTitleContractByCompanyDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitleContractByCompanyDataTable = PublicationTitleContractByCompanyDataTable;
                response.Tables.Add(publicationTitleContractByCompanyDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publication title contract by company data table.
        /// </summary>
        /// <value>
        /// The publication title contract by company data table.
        /// </value>
        private static DataTable PublicationTitleContractByCompanyDataTable
        {
            get
            {
                var dataTable = new DataTable("PublicationTitleContractByCompanyDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                dataTable.Columns.Add("CompID", typeof(int));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                dataTable.Columns.Add("Type", typeof(string));
                dataTable.Columns.Add("SiteID", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["AccessCodeID"] = 136;
                dataRow["CompID"] = 644;
                dataRow["StartDate"] = DBNull.Value;
                dataRow["EndDate"] = DBNull.Value;
                dataRow["Type"] = "R";
                dataRow["SiteID"] = 1;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the changed in access code data set.
        /// </summary>
        /// <value>
        /// The changed in access code data set.
        /// </value>
        private static DataSet ChangedInAccessCodeDataSet
        {
            get
            {
                var response = new DataSet("ChangedInAccessCodeDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var changedInAccessCodeDataTable = ChangedInAccessCodeDataTable;
                response.Tables.Add(changedInAccessCodeDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the changed in access code data table.
        /// </summary>
        /// <value>
        /// The changed in access code data table.
        /// </value>
        private static DataTable ChangedInAccessCodeDataTable
        {
            get
            {
                var dataTable = new DataTable("ChangedInAccessCodeDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("PublicationTitleName", typeof(string));
                dataTable.Columns.Add("PublisherID", typeof(int));
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                dataTable.Columns.Add("PublisherName", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["PublicationTitleName"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherID"] = 3;
                dataRow["AccessCode"] = "ARS_AAK";
                dataRow["AccessCodeID"] = 135;
                dataRow["PublisherName"] = "Ars Aequi";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["PublicationTitleName"] = "Juris. Media- en Informatierecht";
                dataRow["PublisherID"] = 3;
                dataRow["AccessCode"] = "ARS_JPB_MediaEnInfo";
                dataRow["AccessCodeID"] = 143;
                dataRow["PublisherName"] = "Ars Aequi";
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the active access code data set.
        /// </summary>
        /// <value>
        /// The active access code data set.
        /// </value>
        private static DataSet ActiveAccessCodeDataSet
        {
            get
            {
                var response = new DataSet("ActiveAccessCodeDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var activeAccessCodeDataTable = ActiveAccessCodeDataTable;
                response.Tables.Add(activeAccessCodeDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the active access code data table.
        /// </summary>
        /// <value>
        /// The active access code data table.
        /// </value>
        private static DataTable ActiveAccessCodeDataTable
        {
            get
            {
                var dataTable = new DataTable("ActiveAccessCodesDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("CompanyName", typeof(string));
                dataTable.Columns.Add("CompId", typeof(int));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeId", typeof(int));
                dataTable.Columns.Add("SiteId", typeof(int));
                dataTable.Columns.Add("SiteName", typeof(string));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                dataTable.Columns.Add("PubTitleStartDate", typeof(DateTime));
                dataTable.Columns.Add("PubTitleEndDate", typeof(DateTime));
                var dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "M D Enterprice";
                dataRow["CompId"] = 186;
                dataRow["SiteId"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["Title"] = "Ars Aequi KwartaalSignaal";
                dataRow["AccessCode"] = "ARS_AAK";
                dataRow["AccessCodeID"] = 135;
                dataRow["StartDate"] = new DateTime(2011, 02, 23);
                dataRow["EndDate"] = new DateTime(2012, 04, 23);
                dataRow["PubTitleStartDate"] = DateTime.Now.AddDays(10);
                dataRow["PubTitleEndDate"] = DateTime.Now;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "M D Enterprice";
                dataRow["CompId"] = 186;
                dataRow["SiteId"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["Title"] = "AA - Ars Aequi Maandblad";
                dataRow["AccessCode"] = "ARS_AA";
                dataRow["AccessCodeID"] = 136;
                dataRow["StartDate"] = new DateTime(2011, 02, 23);
                dataRow["EndDate"] = new DateTime(2012, 04, 23);
                dataRow["PubTitleStartDate"] = DateTime.Now.AddDays(10);
                dataRow["PubTitleEndDate"] = DateTime.Now;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "M D Enterprice";
                dataRow["CompId"] = 186;
                dataRow["SiteId"] = 2;
                dataRow["SiteName"] = "Tax Intelligence";
                dataRow["Title"] = "AA - Ars Aequi Maandblad";
                dataRow["AccessCode"] = "ARS_AA";
                dataRow["AccessCodeID"] = 136;
                dataRow["StartDate"] = new DateTime(2011, 02, 23);
                dataRow["EndDate"] = new DateTime(2012, 04, 23);
                dataRow["PubTitleStartDate"] = DateTime.Now.AddDays(10);
                dataRow["PubTitleEndDate"] = DateTime.Now.AddDays(1);
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the active access codes data set.
        /// </summary>
        /// <value>
        /// The active access codes data set.
        /// </value>
        private static DataSet ActiveAccessCodesSet
        {
            get
            {
                var response = new DataSet("ActiveAccessCodes")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var activeAccessCodesTable = ActiveAccessCodesTable;
                response.Tables.Add(activeAccessCodesTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the active access codes data table.
        /// </summary>
        /// <value>
        /// The active access codes data table.
        /// </value>
        private static DataTable ActiveAccessCodesTable
        {
            get
            {
                var dataTable = new DataTable("ActiveAccessCodes")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("CompanyName", typeof(string));
                dataTable.Columns.Add("CompId", typeof(int));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeId", typeof(int));
                dataTable.Columns.Add("SiteId", typeof(int));
                dataTable.Columns.Add("SiteName", typeof(string));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                dataTable.Columns.Add("PubTitleStartDate", typeof(DateTime));
                dataTable.Columns.Add("PubTitleEndDate", typeof(DateTime));
                var dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "M D Enterprice";
                dataRow["CompId"] = 186;
                dataRow["SiteId"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["Title"] = "Ars Aequi KwartaalSignaal";
                dataRow["AccessCode"] = "ARS_AAK";
                dataRow["AccessCodeID"] = 135;
                dataRow["StartDate"] = new DateTime(2011, 02, 23);
                dataRow["EndDate"] = new DateTime(2012, 04, 23);
                dataRow["PubTitleStartDate"] = new DateTime(2011, 02, 23);
                dataRow["PubTitleEndDate"] = new DateTime(DateTime.Now.Year + 2, 04, 23);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "M D Enterprice";
                dataRow["CompId"] = 186;
                dataRow["SiteId"] = 2;
                dataRow["SiteName"] = "Public Intelligence";
                dataRow["Title"] = "AA - Ars Aequi Maandblad";
                dataRow["AccessCode"] = "ARS_AA";
                dataRow["AccessCodeID"] = 136;
                dataRow["StartDate"] = new DateTime(2011, 02, 23);
                dataRow["EndDate"] = new DateTime(2012, 04, 23);
                dataRow["PubTitleStartDate"] = new DateTime(2011, 02, 23);
                dataRow["PubTitleEndDate"] = new DateTime(DateTime.Now.Year + 2, 04, 23);
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        #endregion
    }
}