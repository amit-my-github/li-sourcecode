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
    public class UserFunctionAreaAutoCompleteTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserFunctionAreaAutoComplete _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockAppUserRepository.SetupAllProperties();
            _target = new UserFunctionAreaAutoComplete("LI", _mockAppUserRepository.Object)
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
        /// Scenario: User presses down arrow key from auto complete function area textbox.
        /// Expectation: Method should return function area data. 
        ///</summary>
        [TestMethod]
        public void GetFunctionTest()
        {
            //Arrange 
            var searchText = string.Empty;
            const int companyId = 526;
            var expectedResult = FunctionAreas;
            _mockAppUserRepository.Setup(x => x.GetFunction(It.IsAny<int>(), It.IsAny<string>())).Returns(FunctionAreas);

            //Act
            var actual = _target.GetFunction(companyId, searchText);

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
        public void GetFunctionSearchTextTest()
        {
            //Arrange 
            const string searchText = "Sa";
            const int companyId = 526;
            var expectedResult = FunctionArea;
            _mockAppUserRepository.Setup(x => x.GetFunction(It.IsAny<int>(), It.IsAny<string>())).Returns(SingleFunctionAreas);

            //Act
            var actual = _target.GetFunction(companyId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.ElementAt(0), expectedResult);
        }

        /// <summary>
        /// Scenario: Test method get function area for null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetFunctionNullTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<string>())).Returns(EmptyFunctionArea);

            //Act
            var actual = _target.GetFunction(526, string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the function areas.
        /// </summary>
        /// <value>
        /// The function areas.
        /// </value>
        public static ICollection<string> FunctionAreas
        {
            get
            {
                return new List<string>
                    {
                        "Sales",
                        "Purchase",
                        "Registration"
                    };
            }
        }

        /// <summary>
        /// Gets the single function areas.
        /// </summary>
        /// <value>
        /// The single function areas.
        /// </value>
        public static ICollection<string> SingleFunctionAreas
        {
            get
            {
                return new List<string>
                    {
                        "Sales"
                    };
            }
        }

        /// <summary>
        /// Gets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public static string FunctionArea
        {
            get { return "Sales"; }
        }

        /// <summary>
        /// Gets the empty function area.
        /// </summary>
        /// <value>
        /// The empty function area.
        /// </value>
        public static ICollection<string> EmptyFunctionArea
        {
            get { return null; }
        }

        #endregion
    }
}
