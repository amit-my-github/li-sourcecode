using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User and department autocomplete test class
    /// </summary>
    [TestClass]
    public class UserAndDepartmentAutoCompleteTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserAndDepartmentAutoComplete _target;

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
            _target = new UserAndDepartmentAutoComplete("LI", _mockAppUserRepository.Object)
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
        /// Scenario: User presses down arrow key from shared alert light box
        /// Expectation: Method should return user and department data. 
        ///</summary>
        [TestMethod]
        public void GetUserAndDepartmentAutoCompleteListTest()
        {
            //Arrange 
            var searchText = string.Empty;
            const int userId = 1;
            var expectedResult = Common.TestData.UserAndDepartmentAutoCompleteDataSet;
            _mockAppUserRepository.Setup(x => x.GetUserAndDepartmentAutoComplete(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Common.TestData.UserAndDepartmentAutoCompleteDataSet);

            //Act
            var actual = _target.GetUserAndDepartmentAutoCompleteList(searchText, userId,string.Empty);

            //Assert
            Assert.AreEqual(actual.Count, expectedResult.Tables[0].Rows.Count);
            Assert.AreEqual(actual.ElementAt(0).ItemType, expectedResult.Tables[0].Rows[0]["Type"].ToString());
            Assert.AreEqual(actual.ElementAt(0).Value, expectedResult.Tables[0].Rows[0]["Value"].ToString());
            Assert.AreEqual(actual.ElementAt(0).Email, expectedResult.Tables[0].Rows[0]["Email"].ToString());
            Assert.AreEqual(actual.ElementAt(0).DisplayText, expectedResult.Tables[0].Rows[0]["Value"].ToString());
            Assert.AreEqual(actual.ElementAt(3).ItemType, expectedResult.Tables[0].Rows[3]["Type"].ToString());
            Assert.AreEqual(actual.ElementAt(3).Value, expectedResult.Tables[0].Rows[3]["Value"].ToString());
            Assert.AreEqual(actual.ElementAt(3).Email, expectedResult.Tables[0].Rows[3]["Email"].ToString());
            Assert.AreEqual(actual.ElementAt(3).DisplayText, expectedResult.Tables[0].Rows[3]["Value"].ToString());
        }

        /// <summary>
        /// Scenario: User enter geen search text from shared alert light box.
        /// Expectation: Method should return geen properties. 
        ///</summary>
        [TestMethod]
        public void GetUserAndDepartmentAutoCompleteListWithGeenSearchTextTest()
        {
            //Arrange 
            var searchText = DepartmentType.SearchText;
            const int userId = 1;
            var expectedResult = Common.TestData.SharingAutoCompleteDataListWithGeenSearchText;

            //Act
            var actual = _target.GetUserAndDepartmentAutoCompleteList(searchText, userId,string.Empty);

            //Assert
            Assert.AreEqual(actual.ElementAt(0).Value, expectedResult[0].Value);
            Assert.AreEqual(actual.ElementAt(0).ItemType, expectedResult[0].ItemType);
            Assert.AreEqual(actual.ElementAt(0).Text, expectedResult[0].Text);
        }

        #endregion
    }
}
