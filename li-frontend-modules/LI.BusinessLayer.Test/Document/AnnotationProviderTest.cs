using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Annotation provider test class
    /// </summary>
    [TestClass]
    public class AnnotationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private AnnotationProvider _target;

        /// <summary>
        /// The mock metadata provider
        /// </summary>
        private Mock<IMetadataProvider> _mockMetadataProvider;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockMetadataProvider = new Mock<IMetadataProvider>();
            _mockMetadataProvider.SetupAllProperties();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _target = new AnnotationProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockMetadataProvider.Object)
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
        /// Scenario: test get annotations.
        /// Expectation: returns list of annotations same as expected.
        /// </summary>
        [TestMethod]
        public void GetAnnotationsTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "16037796")
                                        }
                                }
                        }
            });
            _mockMetadataProvider.Setup(x => x.GetData(It.IsAny<string>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Record><Action>upload</Action><UserID>12610</UserID><SpecialDocumentType>ANNOTATION</SpecialDocumentType><AccessCode>ANNOTATION_2_12610</AccessCode><Title><![CDATA[Volksgezondheid ]]></Title><Text><![CDATA[Quote for Volksgezondheid - Agreed point]]></Text><CompanyID>2</CompanyID><CompanyName><![CDATA[Legal Intelligence]]></CompanyName><UserEmail><![CDATA[test@testcompany.com]]></UserEmail><URL><![CDATA[http://www.legalintelligence.com/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56]]></URL><StartPath><![CDATA[/wie[1]]]></StartPath><EndPath><![CDATA[/wie[1]]]></EndPath><StartOffset>16</StartOffset><EndOffset>31</EndOffset><ForDocumentId><![CDATA[13219004]]></ForDocumentId><Source><![CDATA[BWBR0022160]]></Source><DateCreated>20161118</DateCreated></Record></Batch>");
            var request = new AnnotationListRequest
            {
                ForDocumentId = "13219004",
                UserId = 12610,
                CompanyId = 2,
            };

            //Act
            var actual = _target.GetAnnotations(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("16037796", actual.First().DocumentId);
            Assert.AreEqual("Quote for Volksgezondheid - Agreed point", actual.First().Quote);
            Assert.AreEqual("Volksgezondheid ", actual.First().Text);
            Assert.AreEqual("/wie[1]", actual.First().Range.Start);
            Assert.AreEqual("/wie[1]", actual.First().Range.End);
            Assert.AreEqual(16, actual.First().Range.StartOffset);
            Assert.AreEqual(31, actual.First().Range.EndOffset);
        }

        /// <summary>
        /// Scenario: test get annotations when no annotation available for requested document id.
        /// Expectation: response should be null.
        /// </summary>
        [TestMethod]
        public void GetNotExistAnnotationsTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            var request = new AnnotationListRequest
            {
                ForDocumentId = "13219005",
                UserId = 12610,
                CompanyId = 2,
            };

            //Act
            var actual = _target.GetAnnotations(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: test get annotation.
        /// Expectation: returns data of annotation same as expected.
        /// </summary>
        [TestMethod]
        public void GetAnnotationTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "13219004")
                                        }
                                }
                        }
            });
            _mockMetadataProvider.Setup(x => x.GetData(It.IsAny<string>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Record><Action>upload</Action><UserID>12610</UserID><SpecialDocumentType>ANNOTATION</SpecialDocumentType><AccessCode>ANNOTATION_2_12610</AccessCode><Title><![CDATA[Volksgezondheid ]]></Title><Text><![CDATA[Quote for Volksgezondheid - Agreed point]]></Text><CompanyID>2</CompanyID><CompanyName><![CDATA[Legal Intelligence]]></CompanyName><UserEmail><![CDATA[test@testcompany.com]]></UserEmail><URL><![CDATA[http://www.legalintelligence.com/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56]]></URL><StartPath><![CDATA[/wie[1]]]></StartPath><EndPath><![CDATA[/wie[1]]]></EndPath><StartOffset>16</StartOffset><EndOffset>31</EndOffset><ForDocumentId><![CDATA[13219004]]></ForDocumentId><Source><![CDATA[BWBR0022160]]></Source><DateCreated>20161118</DateCreated></Record></Batch>");
            var request = new AnnotationRequest
            {
                DocumentId = "13219004",
                UserId = 12610,
                CompanyId = 2,
                IsAuthenticationRequired = true
            };

            //Act
            var actual = _target.GetAnnotation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual("13219004", actual.Annotation.DocumentId);
            Assert.AreEqual("Quote for Volksgezondheid - Agreed point", actual.Annotation.Quote);
            Assert.AreEqual("Volksgezondheid ", actual.Annotation.Text);
            Assert.AreEqual("/wie[1]", actual.Annotation.Range.Start);
            Assert.AreEqual("/wie[1]", actual.Annotation.Range.End);
            Assert.AreEqual(16, actual.Annotation.Range.StartOffset);
            Assert.AreEqual(31, actual.Annotation.Range.EndOffset);
        }

        /// <summary>
        /// Scenario: test get annotation for unauthorized access.
        /// Expectation: returns no access status.
        /// </summary>
        [TestMethod]
        public void GetNotAccessibleAnnotationTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                Documents = null
            });
            var request = new AnnotationRequest
            {
                DocumentId = "13219005",
                UserId = 12610,
                CompanyId = 2,
                IsAuthenticationRequired = true
            };

            //Act
            var actual = _target.GetAnnotation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test get annotation for null request.
        /// Expectation: returns no access status.
        /// </summary>
        [TestMethod]
        public void GetAnnotationForNullRequestTest()
        {
            //Act
            var actual = _target.GetAnnotation(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test get annotation record.
        /// Expectation: returns data of annotation same as expected.
        /// </summary>
        [TestMethod]
        public void GetAnnotationRecordTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "16037796")
                                        }
                                }
                        }
            });
            _mockMetadataProvider.Setup(x => x.GetData(It.IsAny<string>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Record><Action>upload</Action><UserID>12610</UserID><SpecialDocumentType>ANNOTATION</SpecialDocumentType><AccessCode>ANNOTATION_2_12610</AccessCode><Title><![CDATA[Volksgezondheid ]]></Title><Text><![CDATA[Quote for Volksgezondheid - Agreed point]]></Text><CompanyID>2</CompanyID><CompanyName><![CDATA[Legal Intelligence]]></CompanyName><UserEmail><![CDATA[test@testcompany.com]]></UserEmail><URL><![CDATA[http://www.legalintelligence.com/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56]]></URL><StartPath><![CDATA[/wie[1]]]></StartPath><EndPath><![CDATA[/wie[1]]]></EndPath><StartOffset>16</StartOffset><EndOffset>31</EndOffset><ForDocumentId><![CDATA[13219004]]></ForDocumentId><Source><![CDATA[BWBR0022160]]></Source><DateCreated>20161118</DateCreated></Record></Batch>");
            var request = new AnnotationRequest
            {
                DocumentId = "13219004",
                UserId = 12610,
                CompanyId = 2,
                IsAuthenticationRequired = true
            };

            //Act
            var actual = _target.GetAnnotationRecord(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual("Quote for Volksgezondheid - Agreed point", actual.Record.Text);
            Assert.AreEqual("Volksgezondheid ", actual.Record.Title);
            Assert.AreEqual("/wie[1]", actual.Record.StartPath);
            Assert.AreEqual("/wie[1]", actual.Record.EndPath);
            Assert.AreEqual(16, actual.Record.StartOffset);
            Assert.AreEqual(31, actual.Record.EndOffset);
        }

        /// <summary>
        /// Scenario: test get annotation record for unauthorized access.
        /// Expectation: returns no access status.
        /// </summary>
        [TestMethod]
        public void GetNotAccessibleAnnotationRecordTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                Documents = null
            });
            var request = new AnnotationRequest
            {
                DocumentId = "13219005",
                UserId = 12610,
                CompanyId = 2,
                IsAuthenticationRequired = true
            };

            //Act
            var actual = _target.GetAnnotationRecord(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test get annotation record for null request.
        /// Expectation: returns no access status.
        /// </summary>
        [TestMethod]
        public void GetAnnotationRecordForNullRequestTest()
        {
            //Act
            var actual = _target.GetAnnotationRecord(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test IsRequestAuthorized for null request.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsRequestAuthorizedForNullRequestTest()
        {
            //Act
            var actual = _target.IsRequestAuthorized(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        #endregion
    }
}
