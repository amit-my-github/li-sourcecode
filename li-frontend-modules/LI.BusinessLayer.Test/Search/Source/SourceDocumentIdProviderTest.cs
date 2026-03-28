using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Search.SourceSearch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source document identifier provider test class
    /// </summary>
    [TestClass]
    public class SourceDocumentIdProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceDocumentIdProvider _target;
        
        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockSourceInformationProvider.SetupAllProperties();
            _mockSourceInformationProvider.Setup(x => x.Sources).Returns(new List<string>());
            _mockSourceInformationProvider.Setup(x => x.PublicationTitleIds).Returns(new List<int>());
            _target = new SourceDocumentIdProvider(_mockSourceInformationProvider.Object)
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
        /// Scenario: Test GetSourceDocumentId with null data
        /// Expectation: Actual output should be null
        /// </summary>
        [TestMethod]
        public void GetSourceDocumentIdNullRequestTest()
        {
            //Act
            var actual=_target.GetSourceDocumentId(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetSourceDocumentId with no access
        /// Expectation: Actual output should be null
        /// </summary>
        [TestMethod]
        public void GetSourceDocumentIdNoAccessTest()
        {
            //Arrange 
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns((List<SourceItem>) null);

            //Act
            var actual = _target.GetSourceDocumentId(new SourceDocumentIdRequest {SourceId = 123, CompanyId = 1, UserId = 1});

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetSourceDocumentId with valid data
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void GetSourceDocumentIdValidDataTest()
        {
            //Arrange 
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(new List<SourceItem> {new SourceItem {DocumentId = "tst-book-000-0000"}});

            //Act
            var actual = _target.GetSourceDocumentId(new SourceDocumentIdRequest {SourceId = 123, CompanyId = 1, UserId = 1}) as List<SourceItem>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("tst-book-000-0000", actual[0].DocumentId);
        }

        #endregion

    }
}
