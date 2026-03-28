using System.Collections.Generic;
using System.Globalization;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Entity;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Knowhow management test class
    /// </summary>
    [TestClass]
    public class KnowhowManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IKnowhowManagement _target;

        /// <summary>
        /// The mock knowhow mail sender
        /// </summary>
        private Mock<IKnowhowMailSender> _mockKnowhowMailSender;

        /// <summary>
        /// The mock knowhow library system management
        /// </summary>
        private Mock<IKnowhowLibrarySystemRepository> _mockKnowhowLibrarySystemRepository;

        /// <summary>
        /// The mock knowhow customer integration management
        /// </summary>
        private Mock<IKnowhowCustomerIntegrationManagement> _mockKnowhowCustomerIntegrationManagement;

        /// <summary>
        /// The mock knowhow registration code management
        /// </summary>
        private Mock<IKnowhowRegistrationCodeManagement> _mockKnowhowRegistrationCodeManagement;

        /// <summary>
        /// The mock knowhow customer management
        /// </summary>
        private Mock<IKnowhowCustomerManagement> _mockKnowhowCustomerManagement;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockKnowhowMailSender = new Mock<IKnowhowMailSender>();
            _mockKnowhowCustomerIntegrationManagement = new Mock<IKnowhowCustomerIntegrationManagement>();
            _mockKnowhowLibrarySystemRepository = new Mock<IKnowhowLibrarySystemRepository>();
            _mockKnowhowRegistrationCodeManagement = new Mock<IKnowhowRegistrationCodeManagement>();
            _mockKnowhowCustomerManagement = new Mock<IKnowhowCustomerManagement>();
            _target = new KnowhowManagement("LI", _mockKnowhowRegistrationCodeManagement.Object, _mockKnowhowLibrarySystemRepository.Object, _mockKnowhowCustomerIntegrationManagement.Object, _mockKnowhowCustomerManagement.Object, _mockKnowhowMailSender.Object)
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
        /// Scenario: Test method to save knowhow details
        /// Expectation: Result should not null and should return response status success
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockKnowhowCustomerManagement.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(true);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetSyncProgramRegistrationCodeByCompanyId(It.IsAny<int>())).Returns(SyncProgramRegistrationCodeTest);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.AssignRegistrationCode(It.IsAny<int>(), It.IsAny<int>()));
            _mockKnowhowCustomerManagement.Setup(x => x.Save(It.IsAny<KnowhowCustomerData>(), It.IsAny<int>())).Returns(1);
            _mockKnowhowCustomerIntegrationManagement.Setup(x => x.Save(It.IsAny<List<KnowhowCustomerIntegrationData>>(), It.IsAny<int>()));
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetAvailableRegistrationCodeCount()).Returns(4);
            _mockKnowhowMailSender.Setup(x => x.RegistrationCodeAvailableLimitMail()).Verifiable(); 
            
            //Act
            var actualStatus = _target.Save(KnowhowTestRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus,"Status is not equal");
            _mockKnowhowMailSender.Verify(x => x.RegistrationCodeAvailableLimitMail(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to save knowhow details when company not exist or mark deleted
        /// Expectation: Result should not null and should return response status invalid
        /// </summary>
        [TestMethod]
        public void SaveCompanyNotExistTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Invalid;
            _mockKnowhowCustomerManagement.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(false);

            //Act
            var actualStatus = _target.Save(KnowhowTestRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Test method to savecompany For null request
        /// Expectation: Result should not null and should return response status invalid
        /// </summary>
        [TestMethod]
        public void SaveCompanyForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Invalid;

            //Act
            var actualStatus = _target.Save(KnowhowTestRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: Test Save method with null
        /// Expectation: Result should null and should return response status invalid
        /// </summary>
        [TestMethod]
        public void SaveNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Invalid;

            //Act
            var actualStatus = _target.Save(null);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: Test method to delete knowhow details by companyId
        /// Expectation: Result should not null and should return response status success
        /// </summary>
        [TestMethod]
        public void DeleteKnowhowByCompanyIdTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockKnowhowCustomerManagement.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(true);
            _mockKnowhowCustomerManagement.Setup(x => x.Delete(It.IsAny<int>()));
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.DeallocateRegistrationCode(It.IsAny<int>()));

            //Act
            var actualStatus = _target.DeleteKnowhowByCompanyId(1);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to delete knowhow details when company not exist or mark deleted
        /// Expectation: Result should not null and should return response status invalid
        /// </summary>
        [TestMethod]
        public void DeleteKnowhowByCompanyIdWhenCompanyNotExistTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Invalid;
            _mockKnowhowCustomerManagement.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(false);

            //Act
            var actualStatus = _target.DeleteKnowhowByCompanyId(1);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get knowhow details when company not exist or mark deleted
        /// Expectation: Result should not null and should return response status invalid
        /// </summary>
        [TestMethod]
        public void GetKnowhowDetailsByCompanyIdCompanyNotExistTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Invalid;
            _mockKnowhowCustomerManagement.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetKnowhowDetailsByCompanyId(1);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get knowhow details 
        /// Expectation: Result should not null and should return response status success
        /// </summary>
        [TestMethod]
        public void GetKnowhowDetailsByCompanyIdTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockKnowhowCustomerManagement.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(true);
            _mockKnowhowLibrarySystemRepository.Setup(x => x.GetLibrarySystems()).Returns(KnowhowTestData.LibrarySystems);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetSyncProgramRegistrationCodeByCompanyId(It.IsAny<int>())).Returns(SyncProgramRegistrationCodeTest);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetAvailableRegistrationCodes(It.IsAny<int>())).Returns(KnowhowTestData.RegistrationCodes);
            _mockKnowhowCustomerIntegrationManagement.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns(KnowhowTestData.GetCustomerIntegration);
            _mockKnowhowCustomerManagement.Setup(x => x.GetKnowhowCustomerByCompanyId(It.IsAny<int>())).Returns(KnowhowTestData.KnowhowCustomerTestData);

            //Act
            var actual = _target.GetKnowhowDetailsByCompanyId(1);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status are not equal");
            Assert.AreEqual(1, actual.SyncProgramRegistrationCodeId, "sync program registration codeId are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get knowhow details 
        /// Expectation: Result should not null and should return response status success
        /// </summary>
        [TestMethod]
        public void GetKnowhowDetailsByCompanyIdSyncProgramRegistrationCodeIdNullTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockKnowhowCustomerManagement.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(true);
            _mockKnowhowLibrarySystemRepository.Setup(x => x.GetLibrarySystems()).Returns(KnowhowTestData.LibrarySystems);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetSyncProgramRegistrationCodeByCompanyId(It.IsAny<int>())).Returns((SyncProgramRegistrationCode)null);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetAvailableRegistrationCodes(It.IsAny<int>())).Returns(KnowhowTestData.RegistrationCodes);
            _mockKnowhowCustomerIntegrationManagement.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns(KnowhowTestData.GetCustomerIntegration);
            _mockKnowhowCustomerManagement.Setup(x => x.GetKnowhowCustomerByCompanyId(It.IsAny<int>())).Returns(KnowhowTestData.KnowhowCustomerTestData);

            //Act
            var actual = _target.GetKnowhowDetailsByCompanyId(1);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status are not equal");
            Assert.IsNull(actual.SyncProgramRegistrationCodeId);
        }

        /// <summary>
        /// Scenario: Test method to save sync program registration code
        /// Expectation: Methods should be called
        /// </summary>
        [TestMethod]
        public void SaveSyncProgramRegistrationCodeTest()
        {
            //Arrange
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetSyncProgramRegistrationCodeByCompanyId(It.IsAny<int>())).Returns(SyncProgramRegistrationCodeTest);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.AssignRegistrationCode(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.DeallocateRegistrationCode(It.IsAny<int>())).Verifiable();

            //Act
            var po = new PrivateObject(_target);
            po.Invoke("SaveSyncProgramRegistrationCode", new object[] { 1, 2 }, CultureInfo.InvariantCulture);

            // Assert
            _mockKnowhowRegistrationCodeManagement.Verify(x => x.DeallocateRegistrationCode(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to save sync program registration code initially
        /// Expectation: Methods should be called 
        /// </summary>
        [TestMethod]
        public void SaveSyncProgramRegistrationCodeInitiallyTest()
        {
            //Arrange
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetSyncProgramRegistrationCodeByCompanyId(It.IsAny<int>())).Returns((SyncProgramRegistrationCode) null);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.AssignRegistrationCode(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            var po = new PrivateObject(_target);
            po.Invoke("SaveSyncProgramRegistrationCode", new object[] { 1, 1 }, CultureInfo.InvariantCulture);

            // Assert
            _mockKnowhowRegistrationCodeManagement.Verify(x => x.AssignRegistrationCode(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to save sync program registration code when sync program registrationCode id is null
        /// Expectation: Methods should be called 
        /// </summary>
        [TestMethod]
        public void SaveSyncProgramRegistrationCodeNullTest()
        {
            //Arrange
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.GetSyncProgramRegistrationCodeByCompanyId(It.IsAny<int>())).Returns(SyncProgramRegistrationCodeTest);
            _mockKnowhowRegistrationCodeManagement.Setup(x => x.DeallocateRegistrationCode(It.IsAny<int>())).Verifiable();

            //Act
            var po = new PrivateObject(_target);
            po.Invoke("SaveSyncProgramRegistrationCode", new object[] { 1, null }, CultureInfo.InvariantCulture);

            // Assert
            _mockKnowhowRegistrationCodeManagement.Verify(x => x.DeallocateRegistrationCode(It.IsAny<int>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the knowhow test request.
        /// </summary>
        /// <value>
        /// The knowhow test request.
        /// </value>
        private static KnowhowRequest KnowhowTestRequest
        {
            get
            {
                return new KnowhowRequest
                {
                    KnowhowCustomerIntegrationData = KnowhowTestData.GetCustomerIntegration,
                    CompanyId = 1,
                    KnowhowCustomerDetails = KnowhowTestData.KnowhowCustomerTestData,
                    SyncProgramRegistrationCodeId = 1
                };
            }
        }

        /// <summary>
        /// Gets the synchronize program registration code test.
        /// </summary>
        /// <value>
        /// The synchronize program registration code test.
        /// </value>
        private static SyncProgramRegistrationCode SyncProgramRegistrationCodeTest
        {
            get
            {
                return new SyncProgramRegistrationCode
                {
                    Id = 1,
                    CompanyId = 1,
                    RegistrationCode = "abcd-cdbd-dasd-erew",
                    RegistrationName = "RegistrationA"
                };
            }
        }

        #endregion
    }
}