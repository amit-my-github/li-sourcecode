using LI.BusinessLayer.Company;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Knowhow customer integration management test class
    /// </summary>
    [TestClass]
    public class KnowhowCustomerIntegrationManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IKnowhowCustomerIntegrationManagement _target;

        /// <summary>
        /// The mock knowhow customer integration repository
        /// </summary>
        private Mock<IKnowhowCustomerIntegrationRepository> _mockKnowhowCustomerIntegrationRepository;

        /// <summary>
        /// The mock log
        /// </summary>
        private Mock<ILogger> _mockLog;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockLog=new Mock<ILogger>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _target = new KnowhowCustomerIntegrationManagement("LI", _mockKnowhowCustomerIntegrationRepository.Object,_mockLog.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to get knowhow integration data by companyId
        /// Expectation: Result should not null and should return valid data
        /// </summary>
        [TestMethod]
        public void GetDataByCompanyIdTest()
        {
            //Arrange
            const string expectedAccountName = "Account-1";
            const string expectedAccountPassword = "xyz@-1";
            const string expectedRemotePath = "http://www.url1.comx";
            const string expectedLibrarySystemName = "Bibis";
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns(GetCustomerIntegrationDto);

            //Act
            var actual = _target.GetDataByCompanyId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedAccountName, actual.ElementAt(0).AccountName, "Account name are not equal");
            Assert.AreEqual(expectedAccountPassword, actual.ElementAt(0).AccountPassword, "Account password are not equal");
            Assert.AreEqual(expectedRemotePath, actual.ElementAt(0).RemotePath, "Remote path are not equal");
            Assert.AreEqual(expectedLibrarySystemName, actual.ElementAt(0).LibrarySystemName, "Library system are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get knowhow integration data by companyId for null
        /// Expectation: Result should not null and should return valid data
        /// </summary>
        [TestMethod]
        public void GetDataByCompanyIdNullTest()
        {
            //Arrange
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns((List<KnowhowCustomerIntegrationDTO>)null);

            //Act
            var actual = _target.GetDataByCompanyId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to save knowhow integration data 
        /// Expectation: Result should return response status as success
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            const int knowhowCustomerId = 84;
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.Save(It.IsAny<List<KnowhowCustomerIntegration>>())).Verifiable();
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.Update(It.IsAny<List<KnowhowCustomerIntegration>>())).Verifiable();
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.Delete(It.IsAny<List<int>>())).Verifiable();

            //Act
            var actualStatus = _target.Save(GetCustomerIntegrationWithOperation, knowhowCustomerId);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
            _mockKnowhowCustomerIntegrationRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method to save knowhow integration data with null
        /// Expectation: Result should return response status as success
        /// </summary>
        [TestMethod]
        public void SaveNullTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actualStatus = _target.Save(null, 0);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to change the status of deactivated  company.
        /// Expectation: Returns the list of deactivated company.
        /// </summary>
        [TestMethod]
        public void DeactivateKnowhowCustomersTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateKnowhowService)).Returns(true);
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.DeactivateKnowhow()).Returns(new Collection<CompanyDTO>
            {
                new CompanyDTO {CompID = 1, Name = "A"},
                new CompanyDTO {CompID = 2, Name = "B"}
            });
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.GetDeactivatedKnowhowCustomers();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Message);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Tests whether the deactivated knowhow customers are there or not
        /// Expectation: Returns the message that no deactivated customers are there
        /// </summary>
        [TestMethod]
        public void DeactivatedKnowhowCustomersNotFoundTest()
        {
            //Arrange
            const string expectedMessage = ResponseStatus.DeactivatedKnowhowCustomerNotFound;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateKnowhowService)).Returns(true);
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.DeactivateKnowhow()).Returns(new Collection<CompanyDTO>());
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.GetDeactivatedKnowhowCustomers();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedMessage, actual.Message);
            Assert.AreEqual(0, actual.DeactivatedKnowhowCustomers.Count);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Tests deactivated Knowhow customers when batch job is inactive
        /// Expectation: Returns the message that Batch job is inactive.
        /// </summary>
        [TestMethod]
        public void DeactivatedKnowhowCustomersForInactiveBatchJobTest()
        {
            //Arrange
            const string expectedMessage = ResponseStatus.BatchJobNotActive;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateKnowhowService)).Returns(false); 
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.GetDeactivatedKnowhowCustomers();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedMessage, actual.Message);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to deactivate knowhow when it throws exception.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void DeactivateKnowhowCustomersThrowsExceptionTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateKnowhowService)).Returns(true);
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.DeactivateKnowhow()).Returns(new Collection<CompanyDTO>
            {
                new CompanyDTO {CompID = 1, Name = "A"},
                new CompanyDTO {CompID = 2, Name = "B"}
            });
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());

            //Act
            var actual = _target.GetDeactivatedKnowhowCustomers();

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the get customer integration DTO.
        /// </summary>
        /// <value>
        /// The get customer integration DTO.
        /// </value>
        private static List<KnowhowCustomerIntegrationDTO> GetCustomerIntegrationDto
        {
            get
            {
                return new List<KnowhowCustomerIntegrationDTO>
                {
                    new KnowhowCustomerIntegrationDTO { AccountName = "Account-1", AccountPassword = "xyz@-1",RemotePath ="http://www.url1.comx",LibrarySystemName = "Bibis"},
                    new KnowhowCustomerIntegrationDTO { AccountName = "Account-2", AccountPassword = "abc@-1",RemotePath ="http://www.url2.comx",LibrarySystemName = "File scanner"},
                    new KnowhowCustomerIntegrationDTO { AccountName = "Account-3", AccountPassword = "efg@-1",RemotePath ="http://www.url3.comx",LibrarySystemName = "CardBox"}
                };
            }
        }

        /// <summary>
        /// Gets the get customer integration.
        /// </summary>
        /// <value>
        /// The get customer integration.
        /// </value>
        private static List<KnowhowCustomerIntegrationData> GetCustomerIntegrationWithOperation
        {
            get
            {
                return new List<KnowhowCustomerIntegrationData>
                {
                    new KnowhowCustomerIntegrationData {KnowhowLibrarySystemId = 1, AccountName = "Account-1", AccountPassword = "xyz@-1",RemotePath ="http://www.url1.comx",LibrarySystemName = "Bibis",Operation = KnowhowOperationMode.Add},
                    new KnowhowCustomerIntegrationData {KnowhowLibrarySystemId = 2, AccountName = "Account-2", AccountPassword = "abc@-1",RemotePath ="http://www.url2.comx",LibrarySystemName = "File scanner",Operation = KnowhowOperationMode.Edit},
                    new KnowhowCustomerIntegrationData {KnowhowLibrarySystemId = 3, AccountName = "Account-3", AccountPassword = "efg@-1",RemotePath ="http://www.url3.comx",LibrarySystemName = "CardBox",Operation = KnowhowOperationMode.Delete}
                };
            }
        }

        #endregion
    }
}