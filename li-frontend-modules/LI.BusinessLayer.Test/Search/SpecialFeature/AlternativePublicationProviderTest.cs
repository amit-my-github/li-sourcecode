using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Alternative publication provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlternativePublicationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlternativePublicationProvider _target;

        /// <summary>
        /// The mock alternative publication searcher
        /// </summary>
        private Mock<IAlternativePublicationSearcher> _mockAlternativePublicationSearcher;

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
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlternativePublicationSearcher = new Mock<IAlternativePublicationSearcher>();
            _target = new AlternativePublicationProvider(SubSiteCode.LegalIntelligence, _mockAlternativePublicationSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test Reset method.
        /// Expectation: All properties should be reset to their default.
        /// </summary>
        [TestMethod]
        public void ResetTest()
        {
            //Arrange
            _target.ExcludedDocumentId = "10001";
            _target.SearchNumberQuery = "SearchNumbers:ECLI\\:NL\\:GHAMS\\:2012\\:BW6586";

            //Act
            _target.Reset();

            //Assert
            Assert.IsNull(_target.ExcludedDocumentId);
            Assert.IsNull(_target.SearchNumberQuery);
        }

        /// <summary>
        /// Scenario: Test "GetPublications" method.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsTest()
        {
            //Arrange
            const string expectedExcludedDocumentId = "10001";
            _target.ExcludedDocumentId = expectedExcludedDocumentId;
            _target.SearchNumberQuery = "SearchNumbers:ECLI\\:NL\\:GHAMS\\:2012\\:BW6586";
            _mockAlternativePublicationSearcher.Setup(x => x.Execute()).Returns(GetAlternativePublications());

            //Act
            var actual = _target.GetPublications();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.AlternativePublications.HasItem());
            Assert.AreEqual(2, actual.AlternativePublications.Count);
            Assert.AreEqual("ECLI:NL:GHAMS:2012:BW6586", actual.AlternativePublications.First().PublicationNumber);
            Assert.AreEqual("RN 2012/75", actual.AlternativePublications.Last().PublicationNumber);
        }

        /// <summary>
        /// Scenario: Test "GetPublications" method when search number query is invalid.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsWhenSearchNumberQueryIsInvalidTest()
        {
            //Arrange
            _target.ExcludedDocumentId = "10001";
            _mockAlternativePublicationSearcher.Setup(x => x.Execute()).Verifiable();

            //Act
            var actual = _target.GetPublications();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.AlternativePublications);
            _mockAlternativePublicationSearcher.Verify(x => x.Execute(), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the alternative publications.
        /// </summary>
        /// <returns>Returns alternative publications.</returns>
        private static ICollection<AlternativePublication> GetAlternativePublications()
        {
            return new List<AlternativePublication>
            {
                new AlternativePublication {PublicationNumber = "ECLI:NL:GHAMS:2012:BW6586"},
                new AlternativePublication {PublicationNumber = "RN 2012/75"}
            };
        }

        #endregion
    }
}
