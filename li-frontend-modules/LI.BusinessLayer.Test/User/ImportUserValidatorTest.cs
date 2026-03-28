using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Import user validator test class.
    /// </summary>
    [TestClass]
    public class ImportUserValidatorTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IImportUserValidator _target;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ImportUserValidator("LI")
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
        /// Scenario: Request to check import user data, valid data.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(true, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, invlaid name lengh.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidInvalidNameLengthTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadrshadharshadharshadharshadharshadharshadharshadharshadharshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, blank name.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidBlankNameTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, blank email.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidBlankEmailTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, invalid email length.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidInvalidEmailLengthTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshadharshad@GTL.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, invalid email address.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidInvalidEmailAddressTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, invalid telephone length.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidInvalidTelephoneLengthTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gt.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "testtesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttest"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, invalid telephone.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidInvalidTelephoneTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "test"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, invalid department length.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidInvalidDepartmentLengthTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "testtesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttest",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, invalid function area length.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidInvalidFunctionAreaLengthTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "testtesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttesttest",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: The IsUserDataValid method should return false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidForNullRequestTest()
        {
            //Act
            var actual = _target.IsUserDataValid(null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Request to check import user data, blank department name.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidBlankDepartmentTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = string.Empty,
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(true, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data, blank function area.
        /// Expectation: The IsUserDataValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDataValidBlankFunctionAreaTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "10-10-2012",
                FullName = "harshad",
                FunctionArea = string.Empty,
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDataValid(importUsers);

            //Assert
            Assert.AreEqual(true, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, empty start date.
        /// Expectation: The IsUserDateValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidEmptyStartDateTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, UserManagementTestData.CompanyDetailDataSetForUserDateValidImportUsers);

            //Assert
            Assert.AreEqual(true, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, valid data.
        /// Expectation: The IsUserDateValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "11-10-2016",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, UserManagementTestData.CompanyDetailDataSetForUserDateValidImportUsers);

            //Assert
            Assert.AreEqual(true, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, invalid start date.
        /// Expectation: The IsUserDateValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidInvalidStartDateTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "111-10-2016",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, UserManagementTestData.CompanyDetailDataSetForImportUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, invalid end date.
        /// Expectation: The IsUserDateValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidInvalidEndDateTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "100-10-2017",
                StartDate = "11-10-2016",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, UserManagementTestData.CompanyDetailDataSetForImportUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, invalid start and end date.
        /// Expectation: The IsUserDateValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidInvalidStartEndDateTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2015",
                StartDate = "11-10-2016",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, UserManagementTestData.CompanyDetailDataSetForImportUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, invalid start date with contract date.
        /// Expectation: The IsUserDateValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidInvalidStartDateWithContractDateTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "11-10-2016",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, UserManagementTestData.CompanyDetailDataSetForImportUsersContractStartDate);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, invalid end date with contract date.
        /// Expectation: The IsUserDateValid method should return boolean value, if validation success return true else false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidInvalidEndDateWithContractDateTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "harshad@gtl.com",
                EndDate = "10-10-2017",
                StartDate = "11-10-2016",
                FullName = "harshad",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, UserManagementTestData.CompanyDetailDataSetForImportUsersContractEndDate);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, invalid end date earlier then contract start date.
        /// Expectation: The IsUserDateValid method should return false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidEndDateEarlierThenContractStartDateTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "amit@test.com",
                EndDate = "10-10-2011",
                StartDate = null,
                FullName = "amit",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, FutureCompanyDetailDataSetForImportUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to check import user data date validation, invalid start date later then contract end date.
        /// Expectation: The IsUserDateValid method should return false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidStartDateLaterThenContractEndDateTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "amit@test.com",
                StartDate = "10-10-2021",
                FullName = "amit",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, FutureCompanyDetailDataSetForImportUsers);

            //Assert
            Assert.AreEqual(false, actual, "Result should not be null");
        }
        
        /// <summary>
        /// Scenario: Test method with null dataset request.
        /// Expectation: The IsUserDataValid method should return false.
        /// </summary>
        [TestMethod]
        public void IsUserDateValidForNullDataSetRequestTest()
        {
            //Arrange
            var importUsers = new ImportUserDetails
            {
                Department = "CS",
                Email = "amit@test.com",
                StartDate = "10-10-2021",
                FullName = "amit",
                FunctionArea = "test",
                IsFree = "Ja",
                Telephone = "1111111"
            };

            //Act
            var actual = _target.IsUserDateValid(importUsers, null);

            //Assert
            Assert.AreEqual(false, actual);
        }
        #endregion

        #region Test Data

        /// <summary>
        /// Gets the future company detail data for import users.
        /// </summary>
        /// <value>
        /// The future company detail data for import users.
        /// </value>
        private static DataTable FutureCompanyDetailDataForImportUsers
        {
            get
            {
                var selectedData = new DataTable("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("Contract_Start", typeof(DateTime));
                selectedData.Columns.Add("Contract_End", typeof(DateTime));
                selectedData.Columns.Add("MaxUsers", typeof(int));
                selectedData.Columns.Add("ActualUsers", typeof(int));
                var dataRow = selectedData.NewRow();
                dataRow["Contract_Start"] = new DateTime(2018, 01, 01, 00, 00, 00);
                dataRow["Contract_End"] = new DateTime(2019, 09, 09, 00, 00, 00);
                dataRow["MaxUsers"] = 500;
                dataRow["ActualUsers"] = 40;
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the future company detail data set for import users.
        /// </summary>
        /// <value>
        /// The future company detail data set for import users.
        /// </value>
        private static DataSet FutureCompanyDetailDataSetForImportUsers
        {
            get
            {
                var response = new DataSet("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                var companyDetailTable = FutureCompanyDetailDataForImportUsers;
                response.Tables.Add(companyDetailTable);
                return response;
            }
        }

        #endregion

    }
}
