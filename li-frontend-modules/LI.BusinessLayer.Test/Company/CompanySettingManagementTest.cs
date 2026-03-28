using LI.BusinessLayer.Company;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company setting provider test class
    /// </summary>
    [TestClass]
    public class CompanySettingManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanySettingManagement _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock logeer
        /// </summary>
        private Mock<ILogger> _mockLog;

        /// <summary>
        /// The mock appuser information
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockLog = new Mock<ILogger>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _target = new CompanySettingManagement("LI", _mockCompanyRepository.Object, _mockCompanySiteAccessRepository.Object, _mockLog.Object, _mockAppUserRepository.Object)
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

        #region Method

        /// <summary>
        /// Scenario: Test method get company information for company setting
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetCompanyInformationTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanySettings(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanySiteAccessList);

            //Act
            var actual = _target.GetCompanySettings(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id, "CompanyId are not equal");
            Assert.AreEqual("new company", actual.Name, "CompanyName are not equal");

        }

        /// <summary>
        /// Scenario: Test method get company information null test for company setting
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyInformationNullTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanySettings(It.IsAny<int>())).Returns(CompanySettingManagementTestData.InvalidCompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySettingManagementTestData.InvalidCompanySiteAccessList);
            //Act
            var actual = _target.GetCompanySettings(1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method get company site access null test for company setting
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void CompanySitAccessNullTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanySettings(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanySiteAccessList);

            //Act
            var actual = _target.GetCompanySettings(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method update company setting data 
        /// Expectation: Result should not null and success message.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySettingTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.UpdateCompanySettings(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySiteAccess(It.IsAny<List<Data.Entity.CompanySiteAccess>>()));
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanySettingManagementTestData.UserDetail);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.UpdateCompanySettings(CompanySettingManagementTestData.CompanySettingData);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test method update company setting for null request.
        /// Expectation: Result should not null and not found.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySettingNullRequestTest()
        {
            //Act
            var actual = _target.UpdateCompanySettings(null);

            //Assert
            Assert.AreEqual(ResponseStatus.NotFound, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test method update company setting not found data 
        /// Expectation: Result should not null and not found.
        /// </summary>
        [TestMethod]
        public void UpdateCompanySettingNotFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.UpdateCompanySettings(It.IsAny<Data.Entity.Company>())).Returns(false);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.UpdateCompanySettings(CompanySettingManagementTestData.CompanySettingData);

            //Assert
            Assert.AreEqual(ResponseStatus.NotFound, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test method check company name exist or not
        /// Expectation: Result should not null and true.
        /// </summary>
        [TestMethod]
        public void CompanyNameExistTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsCompanyNameExist(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.UpdateCompanySettings(CompanySettingManagementTestData.CompanySettingData);

            //Assert
            Assert.AreEqual(ResponseStatus.Duplicate, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test method check company name exist or not
        /// Expectation: Result should not null and false.
        /// </summary>
        [TestMethod]
        public void CompanyNameNotExistTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyNameExist(It.IsAny<Data.Entity.Company>())).Returns(false);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySettings(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySiteAccess(It.IsAny<List<Data.Entity.CompanySiteAccess>>()));
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanySettingManagementTestData.UserDetail);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.UpdateCompanySettings(CompanySettingManagementTestData.CompanySettingData);

            //Assert
            Assert.AreEqual(expectedStatus, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test method delete company logo data 
        /// Expectation: Result should not null and success messsage
        /// </summary>
        [TestMethod]
        public void DeleteCompanyLogoTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.DeleteCompanyLogo(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.DeleteCompanyLogo(1, 2);

            //Assert
            Assert.AreEqual(expectedStatus, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test method to get setting data for company.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetCompanySettingsDataTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanySettingsData(It.IsAny<int>(), It.IsAny<string>())).Returns(CompanySettingManagementTestData.CompanyDetail);

            //Act
            var actualResult = _target.GetLogoByCompanyId(1);

            //Assert
            Assert.IsNotNull(actualResult);
        }

        /// <summary>
        /// Scenario: Test method get logo.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetLogoTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetLogo(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanySettingManagementTestData.CompanyDetail);

            //Act
            var actual = _target.GetLogo(1, 1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to checked company logo exist the specified company identifier.
        /// Expectation: Excpected result should True if is company logo exist the specified company identifier.
        /// </summary>
        [TestMethod]
        public void IsCompanyLogoExistWithLogoExistTest()
        {
            //Arrange 
            const bool expectedResult = true;
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsCompanyLogoExist(1, 1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test method to checked company logo not exist the specified company identifier.
        /// Expectation: Excpected result should false because company logo not exist the specified company identifier.
        /// </summary>
        [TestMethod]
        public void IsCompanyLogoExistWithLogoNotExistTest()
        {
            //Arrange 
            const bool expectedResult = false;
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsCompanyLogoExist(2, 1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAuthorizedToRetrieveLibraryBooksViaApi" method with invalid user id.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedToRetrieveLibraryBooksViaApiWithInvalidUserIdTest()
        {
            //Act
            var actual = _target.IsAuthorizedToRetrieveLibraryBooksViaApi(0);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsAuthorizedToRetrieveLibraryBooksViaApi" method for the specified user identifier is authorized.
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedToRetrieveLibraryBooksViaApiWithUserAuthorizedTest()
        {
            //Arrange 
            _mockCompanyRepository.Setup(x => x.IsAllowLibraryBooksViaApi(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsAuthorizedToRetrieveLibraryBooksViaApi(1);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsAuthorizedToRetrieveLibraryBooksViaApi" method for the specified user identifier is unauthorized. 
        /// Expectation: Returns should match with expectation value.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedToRetrieveLibraryBooksViaApiWithUserUnauthorizedTest()
        {
            //Arrange 
            _mockCompanyRepository.Setup(x => x.IsAllowLibraryBooksViaApi(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsAuthorizedToRetrieveLibraryBooksViaApi(1);

            //Assert
            Assert.IsFalse(actual);
        }

        #endregion

    }
}
