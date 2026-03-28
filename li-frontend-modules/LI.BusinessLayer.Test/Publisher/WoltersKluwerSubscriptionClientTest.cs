using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Publisher.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Wolters kluwer Subscription Client test 
    /// </summary>
    [TestClass]
    public class WoltersKluwerSubscriptionClientTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubscriptionClient _target;

        /// <summary>
        /// The mock subscription reader
        /// </summary>
        private Mock<ISubscriptionReader> _mockSubscriptionReader;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSubscriptionReader = new Mock<ISubscriptionReader>();
            _target = new WoltersKluwerSubscriptionClient(SubSiteCode.LegalIntelligence, _mockSubscriptionReader.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test to get wolters kluwer publications subscriptions.
        /// Expectation: Expected result count should be same.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionDetailsTest()
        {
            //Arrange
            _mockSubscriptionReader.Setup(x => x.GetSubscription(It.IsAny<string>())).Returns(GetSubscription());

            //Act
            var actual = _target.GetSubscription("2178");

            //Assert
            Assert.IsNotNull(actual);            
            Assert.IsNotNull(actual.Resources);
            Assert.AreEqual(2, actual.Resources.Count);
            Assert.AreEqual(2, actual.Resources.First().SubscriptionCodes.Count);
            Assert.AreEqual(3, actual.Resources.Last().SubscriptionCodes.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the subscription.
        /// </summary>
        /// <returns>Return subscription details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static Subscription GetSubscription()
        {
            var subscription = new Subscription();

            var firstSubscriptionDetails = new SubscriptionDetail();
            firstSubscriptionDetails.SubscriptionCodes.AddRange(new List<string>
            {
                "urn:wkid:subscription:101:258565:258566:164:454535:PRD-10306398",
                "urn:wkid:subscription:101:258565:258566:164:454544:PRD-10309090"
            });
            subscription.Resources.Add(firstSubscriptionDetails);

            var secondSubscriptionDetails = new SubscriptionDetail();
            secondSubscriptionDetails.SubscriptionCodes.AddRange(new List<string>
            {
                "urn:wkid:subscription:101:258565:258566:164:454528:PRD-10025143",
                "urn:wkid:subscription:101:258565:258566:164:454523:PRD-96062700",
                "urn:wkid:subscription:101:258565:258566:164:454563:PRD-10292400",
            });
            subscription.Resources.Add(secondSubscriptionDetails);

            return subscription;
        }

        #endregion
    }
}