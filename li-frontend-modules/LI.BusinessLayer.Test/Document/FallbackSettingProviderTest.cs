using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Fallback setting list provider test class
    /// </summary>
    [TestClass]
    public class FallbackSettingListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private FallbackSettingProvider _target;

        /// <summary>
        /// The mock document fallback repository
        /// </summary>
        private Mock<IDocumentFallbackRepository> _mockDocumentFallbackRepository;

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
            _mockDocumentFallbackRepository = new Mock<IDocumentFallbackRepository>();
            _mockDocumentFallbackRepository.SetupAllProperties();
            _target = new FallbackSettingProvider(SubSiteCode.LegalIntelligence, _mockDocumentFallbackRepository.Object)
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
        /// Scenario: tests fallback setting list display.
        /// Expectation: returns fallback setting list.
        /// </summary>
        [TestMethod]
        public void GetDocumentFallbacksTest()
        {
            //Arrange
            _mockDocumentFallbackRepository.Setup(x => x.GetDocumentFallbackSettings()).Returns(DocumentFallback);

            //Act
            var actual = _target.GetDocumentFallbacks();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.Count, FallbackSettings.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the fallback settings.
        /// </summary>
        /// <value>
        /// The fallback settings.
        /// </value>
        public static ICollection<DocumentFallbackDTO> FallbackSettings
        {
            get
            {
                var fallback = new List<DocumentFallbackDTO>();
                var fallbackItem = new DocumentFallbackDTO
                {
                    Id = 1,
                    Publisher = "Diversen",
                    Source = "Blog - BirdBuzz"
                };
                fallback.Add(fallbackItem);
                var fallbackItem2 = new DocumentFallbackDTO
                {
                    Id = 1,
                    Publisher = "SDU",
                    Source = "CAOweb"
                };
                fallback.Add(fallbackItem2);
                return fallback;
            }
        }

        /// <summary>
        /// Gets the document fallback.
        /// </summary>
        /// <value>
        /// The document fallback.
        /// </value>
        private static ICollection<DocumentFallbackDTO> DocumentFallback => new List<DocumentFallbackDTO>
        {
            new DocumentFallbackDTO {Id = 1, Source = "Dirkzwager Arbeidsrecht", Publisher = "Diversen"},
            new DocumentFallbackDTO {Id = 2, Source = "Dirkzwager Gezondheidszorg", Publisher = "Diversen"},
        };

        #endregion
    }
}
