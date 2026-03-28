using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User department autocomplete test class
    /// </summary>
    [TestClass]
    public class UserDepartmentAutoCompleteTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserDepartmentAutoComplete _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private IUserManagementUnitOfWork _userManagementUnitOfWork;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _userManagementUnitOfWork = new UserManagementUnitOfWork(_mockAppUserRepository.Object, null, null,  null, null, null, null, null, null, null, null);
            _mockAppUserRepository.SetupAllProperties();
            _target = new UserDepartmentAutoComplete("LI", _mockAppUserRepository.Object, _userManagementUnitOfWork)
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

        #region Methods

        /// <summary>
        /// Scenario: User presses down arrow key from auto complete department textbox.
        /// Expectation: Method should return department data. 
        ///</summary>
        [TestMethod]
        public void GetDepartmentTest()
        {
            //Arrange 
            var searchText = string.Empty;
            const int companyId = 526;
            var expectedResult = Departments;
            _mockAppUserRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<string>())).Returns(Departments);

            //Act
            var actual = _target.GetDepartment(companyId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.Count, expectedResult.Count);
            Assert.AreEqual(actual.ElementAt(0), expectedResult.ElementAt(0));
        }

        /// <summary>
        /// Scenario: User enter search text from department auto complete.
        /// Expectation: Method should return search value. 
        ///</summary>
        [TestMethod]
        public void GetDepartmentSearchTextTest()
        {
            //Arrange 
            const string searchText = "Acc";
            const int companyId = 526;
            var expectedResult = Department;
            _mockAppUserRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<string>())).Returns(SingleDepartment);

            //Act
            var actual = _target.GetDepartment(companyId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.ElementAt(0), expectedResult);
        }

        /// <summary>
        /// Scenario: User add bulk emails and press add button from shared dossier/alert light box
        /// Expectation: Method should return users valid data and invalid emails from added emails. 
        ///</summary>
        [TestMethod]
        public void GetValidateBulkUserListForSharedDossierTest()
        {
            //Arrange 
            const int userId = 1;
            string[] emails = {"user1@li.comx", "user2@li.comx", "user3@li.comx", "user4@li.comx", "user5@li.comx", "user6@li.comx", "user7@li.comx", "user8@li.comx", "user9@li.comx" };
            var expectedResult = Common.TestData.ValidateUsersBulkListResponse;
            _mockAppUserRepository.Setup(x => x.GetValidateBulkUserList( It.IsAny<int>(), It.IsAny<string[]>())).Returns(Common.TestData.ValidateUsersBulkListResponse);

            //Act
            var actual = _target.GetValidateBulkUserList(userId, emails);

            //Assert
            Assert.AreEqual(actual.ValidBulkEmailResponse.Count, expectedResult.Count);
            Assert.AreEqual(actual.ValidBulkEmailResponse.ElementAt(0).UserId, expectedResult[0].UserID);
            Assert.AreEqual(actual.ValidBulkEmailResponse.ElementAt(0).FullName, expectedResult[0].FullName);
            Assert.AreEqual(actual.ValidBulkEmailResponse.ElementAt(0).Email, expectedResult[0].Email);
            Assert.AreEqual(actual.ValidBulkEmailResponse.ElementAt(3).UserId, expectedResult[3].UserID);
            Assert.AreEqual(actual.ValidBulkEmailResponse.ElementAt(3).FullName, expectedResult[3].FullName);
            Assert.AreEqual(actual.ValidBulkEmailResponse.ElementAt(3).Email, expectedResult[3].Email);
            Assert.AreEqual(actual.InvalidEmails.Count(), emails.Count() - expectedResult.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <value>
        /// The departments.
        /// </value>
        public static ICollection<string> Departments
        {
            get
            {
                return new List<string>
                    {
                        "IT",
                        "HR",
                        "New",
                        "Account"
                    };
            }
        }

        /// <summary>
        /// Scenario: Test method get departments for null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDepartmentNullTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<string>())).Returns(EmptyDepartments);

            //Act
            var actual = _target.GetDepartment(526, string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Gets the single department.
        /// </summary>
        /// <value>
        /// The single department.
        /// </value>
        public static ICollection<string> SingleDepartment
        {
            get
            {
                return new List<string>
                    {
                        "Account"
                    };
            }
        }

        /// <summary>
        /// Gets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public static string Department
        {
            get { return "Account"; }
        }

        /// <summary>
        /// Gets the empty departments.
        /// </summary>
        /// <value>
        /// The empty departments.
        /// </value>
        public static ICollection<string> EmptyDepartments
        {
            get { return null; }
        }

        #endregion
    }
}
