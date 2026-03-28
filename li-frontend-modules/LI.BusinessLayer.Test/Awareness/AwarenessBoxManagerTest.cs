using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using SearchType = LI.Core.Common.Constants.SearchType;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Awareness box manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AwarenessBoxManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAwarenessBoxManager _target;

        /// <summary>
        /// The mock solr indexer
        /// </summary>
        private Mock<ISolrIndexer> _mockSolrIndexer;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSolrIndexer = new Mock<ISolrIndexer>();
            _target = new AwarenessBoxManager("LI", _mockSolrIndexer.Object)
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
        /// Scenario: Test method for verifying solr commit.  
        /// Expectation: Commit method should be call once.
        /// </summary>
        [TestMethod]
        public void CommitTest()
        {
            //Act
            _target.Commit();

            //Assert
            _mockSolrIndexer.Verify(x => x.Commit(It.IsAny<SolrConfiguration>()), Times.Once, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Method to remove duplicate documents.
        /// Expectation: Expected result should not be null. 
        /// </summary>
        [TestMethod]
        public void RemoveDuplicateTest()
        {
            //Arrange 
            var documents = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081620"
                },
                new Model.BusinessModel.SearchV2.Document
                {
                    Id = "18081621"
                }
            };
            var documentIds = new List<string>
            {
                "18081620",
                "18081623",
                "18081624"
            };

            //Act
            var actual = _target.RemoveDuplicate(1, documents, documentIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("18081621", actual.ElementAt(0).Id);
        }

        /// <summary>
        /// Scenario: Test method for verifying add documents to solr.
        /// Expectation: UpdateAwarenessBox method should add bunch of documents in solr.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateAwarenessBoxTest()
        {
            //Arrange
            var viewId = Guid.NewGuid().ToString();
            var request = new AddAwarenessDocumentRequest {AlertId = 1, UserId = 1, Source = "ARBAC", IsCollection = true, ViewId = viewId, SearchType = SearchType.CurrentContent};
            request.Documents.AddRange(GetDocuments());
            var actualDocuments = new List<SolrDocument>();
            _mockSolrIndexer.Setup(x => x.Add(It.IsAny<SolrConfiguration>(), It.IsAny<List<SolrDocument>>())).Returns(HttpStatusCode.OK).Callback((SolrConfiguration configuration, IList<SolrDocument> documents) => { actualDocuments.AddRange(documents); });
            
            //Act
            _target.UpdateAwarenessBox(request);

            //Assert
            Assert.IsTrue(actualDocuments.All(x => string.Equals(x.GetValue<string>(AwarenessBoxIndex.ViewId), viewId, StringComparison.OrdinalIgnoreCase)));
            _mockSolrIndexer.Verify(x => x.Add(It.IsAny<SolrConfiguration>(), It.IsAny<IList<SolrDocument>>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for verifying add documents to solr.
        /// Expectation: UpdateAwarenessBox method should add bunch of documents in solr.
        /// </summary>
        [TestMethod]
        public void UpdateAwarenessBoxForSourceDocumentTest()
        {
            //Arrange
            var request = new AddAwarenessDocumentRequest { AlertId = 1, UserId = 1, Source = "ARBAC", IsCollection = true, SearchType = SearchType.Basic };
            request.Documents.AddRange(GetDocuments());
            _mockSolrIndexer.Setup(x => x.Add(It.IsAny<SolrConfiguration>(), It.IsAny<List<SolrDocument>>())).Returns(HttpStatusCode.OK);

            //Act
            _target.UpdateAwarenessBox(request);

            //Assert
            _mockSolrIndexer.Verify(x => x.Add(It.IsAny<SolrConfiguration>(), It.IsAny<IList<SolrDocument>>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for verifying add documents to solr.
        /// Expectation: UpdateAwarenessBox method should add bunch of documents in solr.
        /// </summary>
        [TestMethod]
        public void UpdateAwarenessBoxForTitleInfoNullTest()
        {
            //Arrange
            var request = new AddAwarenessDocumentRequest { AlertId = 1, UserId = 1, IsCollection = true, SearchType = SearchType.DocumentBrowserWithBron };
            request.Documents.AddRange(GetDocuments());
            _mockSolrIndexer.Setup(x => x.Add(It.IsAny<SolrConfiguration>(), It.IsAny<List<SolrDocument>>())).Returns(HttpStatusCode.OK);

            //Act
            _target.UpdateAwarenessBox(request);

            //Assert
            _mockSolrIndexer.Verify(x => x.Add(It.IsAny<SolrConfiguration>(), It.IsAny<IList<SolrDocument>>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method is verifying add documents functionality to solr for the library alert.
        /// Expectation: UpdateAwarenessBox method should add bunch of documents in solr.
        /// </summary>
        [TestMethod]
        public void UpdateAwarenessBoxForLibraryAlertTest()
        {
            //Arrange
            var request = new AddAwarenessDocumentRequest { AlertId = 1, UserId = 1, IsCollection = true, SearchType = SearchType.Library };
            request.Documents.AddRange(GetLibraryAlertDocuments());
            _mockSolrIndexer.Setup(x => x.Add(It.IsAny<SolrConfiguration>(), It.IsAny<List<SolrDocument>>())).Returns(HttpStatusCode.OK);

            //Act
            _target.UpdateAwarenessBox(request);

            //Assert
            _mockSolrIndexer.Verify(x => x.Add(It.IsAny<SolrConfiguration>(), It.IsAny<IList<SolrDocument>>()), Times.Exactly(1));
        }

        #endregion

        #region Test Data
        
        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>
        /// Returns the documents.
        /// </returns>
        private static ICollection<Model.BusinessModel.SearchV2.Document> GetDocuments()
        {
            var documents = new List<Model.BusinessModel.SearchV2.Document>();
            for (var i = 0; i <= 51; i++)
            {
                var document = new Model.BusinessModel.SearchV2.Document
                {
                    Id = i.ToString(CultureInfo.InvariantCulture),
                    Timestamp = new DateTime(2017, 05, 17, 10, 05, 25),
                    Sources = new List<string> { "Asser(erf) 4 Erfrecht en schenking" }
                };
                documents.Add(document);

            }
            return documents;
        }


        /// <summary>
        /// Gets the library alert documents.
        /// </summary>
        /// <returns>
        /// Returns library alert documents.
        /// </returns>
        private static ICollection<Model.BusinessModel.SearchV2.Document> GetLibraryAlertDocuments()
        {
            return new List<Model.BusinessModel.SearchV2.Document> { new Model.BusinessModel.SearchV2.Document { Id = "1", Timestamp = new DateTime(2017, 05, 17, 10, 05, 25), Sources = new List<string> { "Rechtspraak Vreemdelingenrecht 1950-2019 - druk: 4 - 2019" } }, new Model.BusinessModel.SearchV2.Document { Id = "1", Timestamp = new DateTime(2017, 05, 17, 10, 05, 25), Sources = new List<string> { "Schadebegroting - druk: 1 - 2017" } } };
        }

        #endregion

    }
}
