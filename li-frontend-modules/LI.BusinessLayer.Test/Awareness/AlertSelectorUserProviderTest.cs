using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert selector user provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertSelectorUserProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSelectorUserProvider _target;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _target = new AlertSelectorUserProvider("LI", _mockSharedAlertRepository.Object)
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
        /// Scenario: Test method to get subscribed shared users.  
        /// Expectation: Expected result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetSubscribedSharedUsersTest()
        {
            //Arrange
            _mockSharedAlertRepository.Setup(x => x.GetSubscribedSharedUsers(It.IsAny<int>())).Returns(new List<int> { 1, 2 });

            //Act
            var actual = _target.GetSubscribedSharedUsers(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ElementAt(0));
            Assert.AreEqual(2, actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test method to get subscribed shared users.  
        /// Expectation: Expected result should be null. 
        /// </summary>
        [TestMethod]
        public void GetSubscribedSharedUsersWithNullTest()
        {
            //Arrange
            _mockSharedAlertRepository.Setup(x => x.GetSubscribedSharedUsers(It.IsAny<int>())).Returns((ICollection<int>)null);

            //Act
            var actual = _target.GetSubscribedSharedUsers(It.IsAny<int>());

            //Assert
            Assert.IsNull(actual);
        }
        
        #endregion
    }
}
