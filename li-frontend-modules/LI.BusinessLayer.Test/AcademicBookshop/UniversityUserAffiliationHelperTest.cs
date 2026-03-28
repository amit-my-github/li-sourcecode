using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// University user affiliation helper test class
    /// </summary>
    [TestClass]
    public class UniversityUserAffiliationHelperTest : TestBase
    {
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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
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
        /// Scenario: Test method to get university user type.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUniversityUserTypeStudentTest()
        {
            //Act
            var actual = UniversityUserAffiliationHelper.GetUniversityUserType("student", null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(OpenAccessType.Student, actual);
        }

        /// <summary>
        /// Scenario: Test method to get university user type.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUniversityUserTypeEmployeeTest()
        {
            //Act
            var actual = UniversityUserAffiliationHelper.GetUniversityUserType("employee", null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(OpenAccessType.Employee, actual);
        }

        /// <summary>
        /// Scenario: Test method to get university user type.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUniversityUserTypeTeacherTest()
        {
            //Act
            var actual = UniversityUserAffiliationHelper.GetUniversityUserType("employee", "teacher");

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(OpenAccessType.Teacher, actual);
        }

        #endregion
    }
}