using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Knowhow customer management test class
    /// </summary>
    [TestClass]
    public class KnowhowCustomerManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IKnowhowCustomerManagement _target;

        /// <summary>
        /// The mock knowhow customer repository
        /// </summary>
        private Mock<IKnowhowCustomerRepository> _mockKnowhowCustomerRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockKnowhowCustomerRepository = new Mock<IKnowhowCustomerRepository>();
            _target = new KnowhowCustomerManagement("LI", _mockKnowhowCustomerRepository.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test method to delete knowhow customer
        /// Expectation: Repository method should be called to delete
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockKnowhowCustomerRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<int>())).Verifiable();

            //Act
            _target.Delete(1);
            _mockKnowhowCustomerRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method to get knowhow customer by companyid
        /// Expectation: Result should not be null and contain knowhow customer details
        /// </summary>
        [TestMethod]
        public void GetKnowhowCustomerByCompanyIdTest()
        {
            //Arrange
            const string expectedContactPersonEmail = "test@test.comx";
            const string expectedContactPersonName = "Test contact";
            const string expectedContactPersonTelephone = "1234568";
            const string expectedSyncProgramDownloadPath = "www.aaaa.bbbb";
            const string expectedTechnicalPersonEmail = "test@tech.comx";
            const string expectedTechnicalPersonName = "Test tech";
            const string expectedTechnicalPersonTelephone = "123456478";
            const int expectedId = 1;
            _mockKnowhowCustomerRepository.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns(KnowhowCustomerTestDto);

            //Act
            var actual = _target.GetKnowhowCustomerByCompanyId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedId, actual.Id, "Knowhow customer ids are not equal");
            Assert.AreEqual(expectedContactPersonName,actual.ContactPersonName, "Contact person name are not equal");
            Assert.AreEqual(expectedContactPersonEmail, actual.ContactPersonEmail, "Contact person email are not equal");
            Assert.AreEqual(expectedContactPersonTelephone, actual.ContactPersonTelephone, "Contact person telephone are not equal");
            Assert.AreEqual(expectedTechnicalPersonEmail, actual.TechnicalPersonEmail, "Technical person email are not equal");
            Assert.AreEqual(expectedTechnicalPersonName, actual.TechnicalPersonName, "Technical person name are not equal");
            Assert.AreEqual(expectedTechnicalPersonTelephone, actual.TechnicalPersonTelephone, "Technical person telephone are not equal");
            Assert.AreEqual(expectedSyncProgramDownloadPath, actual.SyncProgramDownloadPath, "Sync program download path are not equal");
            Assert.IsFalse(actual.IsNewKnowhowCustomer);
        }

        /// <summary>
        /// Scenario: Test method to get knowhow customer by companyid for first time
        /// Expectation: Result should not be null and contain company contact information
        /// </summary>
        [TestMethod]
        public void GetKnowhowCustomerByCompanyIdFirstTimeTest()
        {
            //Arrange
            const string expectedContactPersonEmail = "test@test.comx";
            const string expectedContactPersonName = "Test contact";
            const string expectedContactPersonTelephone = "1234568";
            _mockKnowhowCustomerRepository.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns((KnowhowCustomerDTO)null);
            _mockCompanyRepository.Setup(x => x.GetCompanyContactInformation(It.IsAny<int>())).Returns(CompanyContactInformation);

            //Act
            var actual = _target.GetKnowhowCustomerByCompanyId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Id, "Knowhow customer ids are not equal");
            Assert.AreEqual(expectedContactPersonName, actual.ContactPersonName, "Contact person name are not equal");
            Assert.AreEqual(expectedContactPersonEmail, actual.ContactPersonEmail, "Contact person email are not equal");
            Assert.AreEqual(expectedContactPersonTelephone, actual.ContactPersonTelephone, "Contact person telephone are not equal");
            Assert.IsNull(actual.TechnicalPersonEmail);
            Assert.IsNull(actual.TechnicalPersonName);
            Assert.IsNull(actual.TechnicalPersonTelephone);
            Assert.IsNull(actual.SyncProgramDownloadPath);
            Assert.IsTrue(actual.IsNewKnowhowCustomer);
        }

        /// <summary>
        /// Scenario: Test method to get knowhow customer by companyid null test
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetKnowhowCustomerByCompanyIdNullTest()
        {
            //Arrange
            _mockKnowhowCustomerRepository.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns((KnowhowCustomerDTO) null);
            _mockCompanyRepository.Setup(x => x.GetCompanyContactInformation(It.IsAny<int>())).Returns((KnowhowCustomerDTO)null);

            //Act
            var actual = _target.GetKnowhowCustomerByCompanyId(1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to save to add knowhow customer 
        /// Expectation: Result should be not null and have knowhow customer id 
        /// </summary>
        [TestMethod]
        public void SaveToAddKnowhowCustomerTest()
        {
            //Arrange
            _mockKnowhowCustomerRepository.Setup(x => x.GetIdByCompanyId(It.IsAny<int>())).Returns(0);
            _mockKnowhowCustomerRepository.Setup(x => x.Add(It.IsAny<KnowhowCustomer>())).Returns(1);

            //Act
            var actual = _target.Save(KnowhowCustomerSaveData,1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual, "Knowhow customer id are not equal");
        }

        /// <summary>
        /// Scenario: Test method to save to update knowhow customer 
        /// Expectation: Result should be not null and have knowhow customer id 
        /// </summary>
        [TestMethod]
        public void SaveToUpdateKnowhowCustomerTest()
        {
            //Arrange
            _mockKnowhowCustomerRepository.Setup(x => x.GetIdByCompanyId(It.IsAny<int>())).Returns(1);
            _mockKnowhowCustomerRepository.Setup(x => x.Update(It.IsAny<KnowhowCustomer>())).Returns(1);

            //Act
            var actual = _target.Save(KnowhowCustomerSaveData, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual, "Knowhow customer id are not equal");
        }

        /// <summary>
        /// Scenario: Test method to save to update knowhow customer For null request.
        /// Expectation: Result should be not null and knowhow customer no id.
        /// </summary>
        [TestMethod]
        public void SaveToUpdateKnowhowCustomerForNullRequestTest()
        {
            //Act
            var actual = _target.Save(null, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Scenario: Test method to check company exist
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void IsCompanyExistTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsCompanyExist(1);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method to check company exist 
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void IsCompanyExistForNonExistTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsCompanyExist(1);

            //Assert
            Assert.IsFalse(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the knowhow customer test DTO.
        /// </summary>
        /// <value>
        /// The knowhow customer test DTO.
        /// </value>
        private static KnowhowCustomerDTO KnowhowCustomerTestDto
        {
            get
            {
                return new KnowhowCustomerDTO
                {
                    Id = 1,
                    ContactPersonEmail = "test@test.comx",
                    ContactPersonName = "Test contact",
                    ContactPersonTelephone = "1234568",
                    SyncProgramDownloadPath = "www.aaaa.bbbb",
                    TechnicalPersonEmail = "test@tech.comx",
                    TechnicalPersonName = "Test tech",
                    TechnicalPersonTelephone = "123456478",
                };
            }
        }

        /// <summary>
        /// Gets the company contact information.
        /// </summary>
        /// <value>
        /// The company contact information.
        /// </value>
        private static KnowhowCustomerDTO CompanyContactInformation
        {
            get
            {
                return new KnowhowCustomerDTO
                {
                    ContactPersonEmail = "test@test.comx",
                    ContactPersonName = "Test contact",
                    ContactPersonTelephone = "1234568"
                };
            }
        }

        /// <summary>
        /// Gets the knowhow customer save data.
        /// </summary>
        /// <value>
        /// The knowhow customer save data.
        /// </value>
        private static KnowhowCustomerData KnowhowCustomerSaveData
        {
            get
            {
                return new KnowhowCustomerData
                {
                    ContactPersonEmail = "test@test.comx",
                    ContactPersonName = "Test contact",
                    ContactPersonTelephone = "1234568",
                    SyncProgramDownloadPath = "www.aaaa.bbbb",
                    TechnicalPersonEmail = "test@tech.comx",
                    TechnicalPersonName = "Test tech",
                    TechnicalPersonTelephone = "123456478",
                    IsNewKnowhowCustomer = true
                };
            }
        }

        #endregion
    }
}