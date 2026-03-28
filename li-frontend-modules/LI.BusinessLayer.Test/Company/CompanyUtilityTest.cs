using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company utility test class
    /// </summary>
    [TestClass]
    public class CompanyUtilityTest : TestBase
    {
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
        /// Scenario: Test method for company type regular
        /// Expectation: Company type should be regular
        /// </summary>
        [TestMethod]
        public void GetCompanyTypeRegularTest()
        {
            //Arrange
            const string expectedCompanyType = CompanyType.Regular;

            //Act
            var actual = CompanyUtility.GetCompanyType("REGULAR", null, null);

            //Assert
            Assert.AreEqual(expectedCompanyType, actual, "Company type is not regular");
        }

        /// <summary>
        /// Scenario: Test method for company type pilot customer
        /// Expectation: Company type should be pilot
        /// </summary>
        [TestMethod]
        public void GetCompanyTypePilotTest()
        {
            //Arrange
            const string expectedCompanyType = PilotType.Customer;

            //Act
            var actual = CompanyUtility.GetCompanyType("REGULAR", null, PilotType.Customer);

            //Assert
            Assert.AreEqual(expectedCompanyType, actual, "Company type is not pilot");
        }

        /// <summary>
        /// Scenario: Test method for company type government
        /// Expectation: Company type should be government
        /// </summary>
        [TestMethod]
        public void GetCompanyTypeGovernmentTest()
        {
            //Arrange
            const string expectedCompanyType = CompanyType.Government;

            //Act
            var actual = CompanyUtility.GetCompanyType("GOVERNMENT", null, null);

            //Assert
            Assert.AreEqual(expectedCompanyType, actual, "Company type is not government");
        }

        /// <summary>
        /// Scenario: Test method for company type publisher
        /// Expectation: Company type should be publisher
        /// </summary>
        [TestMethod]
        public void GetCompanyTypePublisherTest()
        {
            //Arrange
            const string expectedCompanyType = CompanyType.Publisher;

            //Act
            var actual = CompanyUtility.GetCompanyType("REGULAR", true, null);

            //Assert
            Assert.AreEqual(expectedCompanyType, actual, "Company type is not publisher");
        }

        /// <summary>
        /// Scenario: Test method for company type university
        /// Expectation: Company type should be university
        /// </summary>
        [TestMethod]
        public void GetCompanyTypeUniversityTest()
        {
            //Arrange
            const string expectedCompanyType = CompanyType.University;

            //Act
            var actual = CompanyUtility.GetCompanyType("UNIVERSITY", null, null);

            //Assert
            Assert.AreEqual(expectedCompanyType, actual, "Company type is not university");
        }

        /// <summary>
        /// Scenario: Test method for company type Alumni
        /// Expectation: Company type should be Alumni
        /// </summary>
        [TestMethod]
        public void GetCompanyTypeAlumniTest()
        {
            //Arrange
            const string expectedCompanyType = CompanyType.Alumni;

            //Act
            var actual = CompanyUtility.GetCompanyType("ALUMNI", null, null);

            //Assert
            Assert.AreEqual(expectedCompanyType, actual, "Company type is not alumni");
        }

        /// <summary>
        /// Scenario: Test method for company type university and pilot then company should considered as pilot internal company
        /// Expectation: Company type should be pilot
        /// </summary>
        [TestMethod]
        public void GetCompanyTypePilotAndUniversityTest()
        {
            //Arrange
            const string expectedCompanyType = PilotType.Internal;

            //Act
            var actual = CompanyUtility.GetCompanyType("UNIVERSITY", null, PilotType.Internal);

            //Assert
            Assert.AreEqual(expectedCompanyType, actual, "Company type is not pilot");
        }

        /// <summary>
        /// Scenario: Test method for company status not yet active
        /// Expectation: Company status should be not yet active
        /// </summary>
        [TestMethod]
        public void GetCompanyStatusNotYetActiveTest()
        {
            //Arrange
            const string expectedCompanyStatus = CompanyStatus.NotYetActive;
            var startDate = new DateTime(2015, 07, 01, 00, 00, 00);
            var currentDate = new DateTime(2015, 06, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.GetCompanyStatus(startDate, null, currentDate);

            //Assert
            Assert.AreEqual(expectedCompanyStatus, actual, "Company status are not match for not yet active");
        }

        /// <summary>
        /// Scenario: Test method for company status expired
        /// Expectation: Company status should be expired
        /// </summary>
        [TestMethod]
        public void GetCompanyStatusExpiredTest()
        {
            //Arrange
            const string expectedCompanyStatus = CompanyStatus.Expired;
            var startDate = new DateTime(2014, 03, 01, 00, 00, 00);
            var endDate = new DateTime(2015, 06, 01, 00, 00, 00);
            var currentDate = new DateTime(2015, 07, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.GetCompanyStatus(startDate, endDate, currentDate);

            //Assert
            Assert.AreEqual(expectedCompanyStatus, actual, "Company status are not match for expired");
        }

        /// <summary>
        /// Scenario: Test method for company status valid
        /// Expectation: Company status should be valid
        /// </summary>
        [TestMethod]
        public void GetCompanyStatusValidTest()
        {
            //Arrange
            const string expectedCompanyStatus = CompanyStatus.Valid;
            var startDate = new DateTime(2015, 03, 01, 00, 00, 00);
            var endDate = new DateTime(2016, 06, 01, 00, 00, 00);
            var currentDate = new DateTime(2015, 07, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.GetCompanyStatus(startDate, endDate, currentDate);

            //Assert
            Assert.AreEqual(expectedCompanyStatus, actual, "Company status are not match for valid");
        }

        /// <summary>
        /// Scenario: Test method for company status valid when start date and current date are same 
        /// Expectation: Company status should be valid
        /// </summary>
        [TestMethod]
        public void GetCompanyStatusValidForStartDateCurrentDateSameTest()
        {
            //Arrange
            const string expectedCompanyStatus = CompanyStatus.Valid;
            var startDate = new DateTime(2015, 03, 01, 00, 00, 00);
            var currentDate = new DateTime(2015, 03, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.GetCompanyStatus(startDate, null, currentDate);

            //Assert
            Assert.AreEqual(expectedCompanyStatus, actual, "Company status is not valid");
        }

        /// <summary>
        /// Scenario: Test method for company status valid when end date and current date are same 
        /// Expectation: Company status should be valid
        /// </summary>
        [TestMethod]
        public void GetCompanyStatusValidForEndDateCurrentDateSameTest()
        {
            //Arrange
            const string expectedCompanyStatus = CompanyStatus.Valid;
            var startDate = new DateTime(2014, 03, 01, 00, 00, 00);
            var endDate = new DateTime(2015, 07, 01, 00, 00, 00);
            var currentDate = new DateTime(2015, 07, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.GetCompanyStatus(startDate, endDate, currentDate);

            //Assert
            Assert.AreEqual(expectedCompanyStatus, actual, "Company status is not valid");
        }

        /// <summary>
        /// Scenario: Test method for number of days to complete company contract
        /// Expectation: Number of days to complete company contract should not null or negative
        /// </summary>
        [TestMethod]
        public void GetNumberOfDaysToCompleteCompanyContractTest()
        {
            //Arrange
            const int expectedDays = 336;
            var endDate = new DateTime(2016, 06, 01, 00, 00, 00);
            var currentDate = new DateTime(2015, 07, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.GetNumberOfDaysToCompleteCompanyContract(endDate, currentDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDays, actual, "Number of days to complete company contract are not match");
        }

        /// <summary>
        /// Scenario: Test method for number of days to complete company contract for enddate and current date same
        /// Expectation: Return number of days to complete company contract for end date and current date are equal
        /// </summary>
        [TestMethod]
        public void GetNumberOfDaysToCompleteCompanyContractEndDateCurrentDateSameTest()
        {
            //Arrange
            const int expectedDays = 0;
            var endDate = new DateTime(2015, 07, 31, 00, 00, 00);
            var currentDate = new DateTime(2015, 07, 31, 00, 00, 00);

            //Act
            var actual = CompanyUtility.GetNumberOfDaysToCompleteCompanyContract(endDate, currentDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDays, actual, "Number of days to complete company contract are not match for end date and current date same");
        }

        /// <summary>
        /// Scenario: Test method for number of days to complete company contract for enddate and current date one day before
        /// Expectation: Return number of days to complete company contract for end date and current date when current date is one day before end date
        /// </summary>
        [TestMethod]
        public void GetNumberOfDaysToCompleteCompanyContractEndDateCurrentDateOneDayBeforeTest()
        {
            //Arrange
            const int expectedDays = 1;
            var endDate = new DateTime(2015, 07, 31, 00, 00, 00);
            var currentDate = new DateTime(2015, 07, 30, 23, 00, 00);

            //Act
            var actual = CompanyUtility.GetNumberOfDaysToCompleteCompanyContract(endDate, currentDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDays, actual, "Number of days to complete company contract are not match for end date and current date same");
        }

        /// <summary>
        /// Scenario: Test method when company contract end date is null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetNumberOfDaysToCompleteCompanyContractNullTest()
        {
            //Arrange
            var currentDate = new DateTime(2015, 07, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.GetNumberOfDaysToCompleteCompanyContract(null, currentDate);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to check company is expired when end date is before current date
        /// Expectation: Result should not be null and return true.
        /// </summary>
        [TestMethod]
        public void IsCompanyExpiredForEndDateBeforeCurrentDateTest()
        {
            //Arrange
            var currentDate = new DateTime(2015, 07, 31, 00, 00, 00);
            var endDate = new DateTime(2015, 07, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.IsCompanyExpired(endDate, currentDate);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method to check company is expired when end date is after current date
        /// Expectation: Result should not be null and return false.
        /// </summary>
        [TestMethod]
        public void IsCompanyExpiredForEndDateAfterCurrentDateTest()
        {
            //Arrange
            var currentDate = new DateTime(2015, 07, 31, 00, 00, 00);
            var endDate = new DateTime(2015, 08, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.IsCompanyExpired(endDate, currentDate);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to check company is expired when start date is before current date
        /// Expectation: Result should not be null and return true.
        /// </summary>
        [TestMethod]
        public void IsCompanyNotYetStartForStartDateBeforeCurrentDateTest()
        {
            //Arrange
            var currentDate = new DateTime(2015, 07, 31, 00, 00, 00);
            var startDate = new DateTime(2015, 07, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.IsCompanyNotYetStart(startDate, currentDate);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to check company is expired when start date is after current date
        /// Expectation: Result should not be null and return false.
        /// </summary>
        [TestMethod]
        public void IsCompanyNotYetStartForStartDateAfterCurrentDateTest()
        {
            //Arrange
            var currentDate = new DateTime(2015, 07, 31, 00, 00, 00);
            var startDate = new DateTime(2015, 08, 01, 00, 00, 00);

            //Act
            var actual = CompanyUtility.IsCompanyNotYetStart(startDate, currentDate);

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion
    }
}
