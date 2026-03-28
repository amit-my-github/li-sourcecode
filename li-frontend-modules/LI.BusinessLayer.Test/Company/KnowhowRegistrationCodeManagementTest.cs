using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Knowhow registration code management test class
    /// </summary>
    [TestClass]
    public class KnowhowRegistrationCodeManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IKnowhowRegistrationCodeManagement _target;

        /// <summary>
        /// The mock synchronize program registration code repository
        /// </summary>
        private Mock<ISyncProgramRegistrationCodeRepository> _mockSyncProgramRegistrationCodeRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockSyncProgramRegistrationCodeRepository = new Mock<ISyncProgramRegistrationCodeRepository>();
            _target = new KnowhowRegistrationCodeManagement("LI", _mockSyncProgramRegistrationCodeRepository.Object)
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
        /// Scenario: Test method to get available registration codes
        /// Expectation: Result should not null and should return valid data
        /// </summary>
        [TestMethod]
        public void GetAvailableRegistrationCodesTest()
        {
            //Arrange
            const int expectedId = 1;
            const string expectedRegistrationName = "RegistrationA";
            const string expectedRegistrationCode = "aaaa-bbbb-cccc-dddd";
            _mockSyncProgramRegistrationCodeRepository.Setup(x => x.GetRegistrationCodes(1)).Returns(TestRegistrationCodes);

            //Act
            var actual = _target.GetAvailableRegistrationCodes(1);

            //Assert
            Assert.IsNotNull(actual);
            var availableCodes = actual.ToList();
            Assert.AreEqual(3, availableCodes.Count, "Available registration code count is not equal");
            Assert.AreEqual(expectedId, availableCodes[0].Id, "SyncProgramRegistrationCodeIds are not equal");
            Assert.AreEqual(expectedRegistrationName, availableCodes[0].RegistrationName, "SyncProgramRegistrationCodeIds are not equal");
            Assert.AreEqual(expectedRegistrationCode, availableCodes[0].RegistrationCode, "SyncProgramRegistrationCodeIds are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get available registration codes for null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetAvailableRegistrationCodesNullTest()
        {
            //Arrange
            _mockSyncProgramRegistrationCodeRepository.Setup(x => x.GetRegistrationCodes(1)).Returns((List<SyncProgramRegistrationCodeDTO>)null);

            //Act
            var actual = _target.GetAvailableRegistrationCodes(1);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to assign registration code
        /// Expectation: Method for assign registration code should be called 
        /// </summary>
        [TestMethod]
        public void AssignRegistrationCodeTest()
        {
            //Arrange
            _mockSyncProgramRegistrationCodeRepository.Setup(x => x.AssignRegistrationCode(1, 1)).Verifiable();

            //Act
            _target.AssignRegistrationCode(1, 1);
            _mockSyncProgramRegistrationCodeRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method to get available registration code count
        /// Expectation: Result should return count of available registration code 
        /// </summary>
        [TestMethod]
        public void GetAvailableRegistrationCodeCountTest()
        {
            //Arrange
            const int expectedCount = 10;
            _mockSyncProgramRegistrationCodeRepository.Setup(x => x.GetAvailableRegistrationCodeCount()).Returns(10);

            //Act
            var actualCount = _target.GetAvailableRegistrationCodeCount();

            //Assert
            Assert.AreEqual(expectedCount, actualCount, "Available registration code count are not equal");
        }

        /// <summary>
        /// Scenario: Test method to deallocate registration code
        /// Expectation: Method for deallocate registration code should be called 
        /// </summary>
        [TestMethod]
        public void DeallocateRegistrationCodeTest()
        {
            //Arrange
            _mockSyncProgramRegistrationCodeRepository.Setup(x => x.DeallocateRegistrationCode(It.IsAny<List<int>>())).Verifiable();

            //Act
            _target.DeallocateRegistrationCode(1);
            _mockSyncProgramRegistrationCodeRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method to get sync program registration code
        /// Expectation: Result should not null and return sync program registration data
        /// </summary>
        [TestMethod]
        public void GetSyncProgramRegistrationCodeTest()
        {
            //Arrange
            const int expectedId = 1;
            const string expectedRegistrationName = "RegistrationA";
            const string expectedRegistrationCode = "aaaa-bbbb-cccc-dddd";
            _mockSyncProgramRegistrationCodeRepository.Setup(x => x.GetSyncProgramRegistrationCodeByCompanyId(1)).Returns(SyncProgramRegistrationTestData);

            //Act
            var actual = _target.GetSyncProgramRegistrationCodeByCompanyId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedId, actual.Id, "SyncProgramRegistrationCodeIds are not equal");
            Assert.AreEqual(expectedRegistrationName, actual.RegistrationName, "SyncProgramRegistrationCodeIds are not equal");
            Assert.AreEqual(expectedRegistrationCode, actual.RegistrationCode, "SyncProgramRegistrationCodeIds are not equal");
        }

        /// <summary>
        /// Scenario: Test method to get sync program registration code for null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetSyncProgramRegistrationCodeNullTest()
        {
            //Arrange
            _mockSyncProgramRegistrationCodeRepository.Setup(x => x.GetSyncProgramRegistrationCodeByCompanyId(1)).Returns((SyncProgramRegistrationCode)null);

            //Act
            var actual = _target.GetSyncProgramRegistrationCodeByCompanyId(1);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Registrations the codes.
        /// </summary>
        /// <returns>
        /// Returns registration codes
        /// </returns>
        private static List<SyncProgramRegistrationCodeDTO> TestRegistrationCodes
        {
            get
            {
                return new List<SyncProgramRegistrationCodeDTO>
                {
                    new SyncProgramRegistrationCodeDTO {Id = 1,RegistrationName = "RegistrationA",RegistrationCode = "aaaa-bbbb-cccc-dddd"},
                    new SyncProgramRegistrationCodeDTO {Id = 2,RegistrationName = "RegistrationA", RegistrationCode = "aaaa-cccc-bbbb-dddd"},
                    new SyncProgramRegistrationCodeDTO {Id = 3,RegistrationName = "RegistrationA",RegistrationCode = "aaaa-bbbb-dddd-cccc"}
                };
            }
        }

        /// <summary>
        /// Gets the synchronize program registration test data.
        /// </summary>
        /// <value>
        /// The synchronize program registration test data.
        /// </value>
        private static SyncProgramRegistrationCode SyncProgramRegistrationTestData
        {
            get
            {
                return new SyncProgramRegistrationCode
                {
                    Id = 1,
                    RegistrationName = "RegistrationA",
                    RegistrationCode = "aaaa-bbbb-cccc-dddd"
                };
            }
        }

        #endregion
    }
}