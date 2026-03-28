using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert sender alert provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertSenderAlertProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSenderAlertProvider _target;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _target = new AlertSenderAlertProvider(SubSiteCode.LegalIntelligence, _mockAwarenessSentRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion
         
        #region Test Methods
        
        /// <summary>
        /// Scenario: Test method for verifying awareness list from solr.  
        /// Expectation: Expected alert ids list should not be null.
        /// </summary>
        [TestMethod]
        public void GetAwarenessIdsTest()
        {
            //Arrange
            const int userId = 1001;
            var awarenessSentList = new List<AwarenessSent> {new AwarenessSent {AlertId = 101}};
            _mockAwarenessSentRepository.Setup(x => x.GetUnsentAlerts(It.IsAny<ICollection<int>>(), It.IsAny<ICollection<int>>())).Returns(awarenessSentList);

            //Act
            var actual = _target.GetAwarenessIds(userId, new List<int> { 101 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(101, actual.FirstOrDefault());
        }
        #endregion

    }
}