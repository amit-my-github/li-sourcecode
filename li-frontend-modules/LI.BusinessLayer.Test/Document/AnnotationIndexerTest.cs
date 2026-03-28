using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using Range = LI.Model.BusinessModel.Documents.Range;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Annotation indexer test class
    /// </summary>
    [TestClass]
    public class AnnotationIndexerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private AnnotationIndexer _target;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        /// <summary>
        /// The mock annotation XML generator
        /// </summary>
        private Mock<IAnnotationXmlGenerator> _mockAnnotationXmlGenerator;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockIndexer = new Mock<IIndexer>();
            _mockIndexer.SetupAllProperties();
            _mockAnnotationXmlGenerator = new Mock<IAnnotationXmlGenerator>();
            _mockAnnotationXmlGenerator.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _target = new AnnotationIndexer(SubSiteCode.LegalIntelligence, _mockIndexer.Object, _mockAnnotationXmlGenerator.Object, _mockCompanyRepository.Object)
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
        /// Scenario: test add annotation.
        /// Expectation: returns success message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Documents.SaveAnnotationRequest.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void AddTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            const string expectedDocumentId = "16037796";
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns("{\"result\":{\"deliveryId\":62010,\"documentIds\":{\"1\":\"16037796\"}}}");
            _mockAnnotationXmlGenerator.Setup(x => x.GenerateAddAnnotationXml(It.IsAny<SaveAnnotationRequest>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Records><Record><Action>upload</Action><UserID>12610</UserID><SpecialDocumentType>ANNOTATION</SpecialDocumentType><AccessCode>ANNOTATION_2_12610</AccessCode><Title><![CDATA[Volksgezondheid ]]></Title><Text><![CDATA[Quote for Volksgezondheid - Agreed point]]></Text><CompanyID>2</CompanyID><CompanyName><![CDATA[Legal Intelligence]]></CompanyName><UserEmail><![CDATA[test@testcompany.com]]></UserEmail><URL><![CDATA[http://www.legalintelligence.com/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56]]></URL><StartPath><![CDATA[/wie[1]]]></StartPath><EndPath><![CDATA[/wie[1]]]></EndPath><StartOffset>16</StartOffset><EndOffset>31</EndOffset><ForDocumentId><![CDATA[13219004]]></ForDocumentId><Source><![CDATA[BWBR0022160]]></Source><DateCreated>20161118</DateCreated></Record></Records></Batch>");
            var request = new SaveAnnotationRequest
                {
                    Uuid = "64d2361e-4002-4fe1-a1fc-566196492e56",
                    Quote = "Quote for Volksgezondheid - Agreed point",
                    Text = "Volksgezondheid",
                    ForDocumentId = "13219004",
                    Source = "BWBR0022160",
                    UserId = 12610,
                    CompanyId = 2,
                    Range = new Range
                        {
                            Start = "/wie[1]",
                            End = "/wie[1]",
                            StartOffset = 16,
                            EndOffset = 31
                        }
                };

            //Act
            var actual = _target.Add(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(expectedDocumentId, actual.DocumentId);
        }

        /// <summary>
        /// Scenario: test add annotation when data not indexed to solr.
        /// Expectation: returns blank response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Documents.SaveAnnotationRequest.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void UnsuccessfulAddTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()));
            _mockAnnotationXmlGenerator.Setup(x => x.GenerateAddAnnotationXml(It.IsAny<SaveAnnotationRequest>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Records><Record><Action>upload</Action><UserID>12610</UserID><SpecialDocumentType>ANNOTATION</SpecialDocumentType><AccessCode>ANNOTATION_2_12610</AccessCode><Title><![CDATA[Volksgezondheid ]]></Title><Text><![CDATA[Quote for Volksgezondheid - Agreed point]]></Text><CompanyID>2</CompanyID><CompanyName><![CDATA[Legal Intelligence]]></CompanyName><UserEmail><![CDATA[test@testcompany.com]]></UserEmail><URL><![CDATA[http://www.legalintelligence.com/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56]]></URL><StartPath><![CDATA[/wie[1]]]></StartPath><EndPath><![CDATA[/wie[1]]]></EndPath><StartOffset>16</StartOffset><EndOffset>31</EndOffset><ForDocumentId><![CDATA[13219004]]></ForDocumentId><Source><![CDATA[BWBR0022160]]></Source><DateCreated>20161118</DateCreated></Record></Records></Batch>");
            var request = new SaveAnnotationRequest
            {
                Uuid = "64d2361e-4002-4fe1-a1fc-566196492e56",
                Quote = "Quote for Volksgezondheid - Agreed point",
                Text = "Volksgezondheid",
                ForDocumentId = "13219004",
                Source = "BWBR0022160",
                UserId = 12610,
                CompanyId = 2,
                Range = new Range
                {
                    Start = "/wie[1]",
                    End = "/wie[1]",
                    StartOffset = 16,
                    EndOffset = 31
                }
            };

            //Act
            var actual = _target.Add(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: test add for null request.
        /// Expectation: method should be failure.
        /// </summary>
        [TestMethod]
        public void AddForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            
            //Act
            var actual = _target.Add(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: test update annotation.
        /// Expectation: method should update annotation.
        /// </summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns("{\"result\":{\"deliveryId\":62010,\"documentIds\":{\"1\":\"16037796\"}}}").Verifiable();
            _mockAnnotationXmlGenerator.Setup(x => x.GenerateUpdateAnnotationXml(It.IsAny<SaveAnnotationRequest>())).Returns(new UpdateXmlResponse { UpdateXml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Records><Record><Action>update</Action><UserID>12610</UserID><SpecialDocumentType>ANNOTATION</SpecialDocumentType><AccessCode>ANNOTATION_2_12610</AccessCode><Title><![CDATA[Volksgezondheid ]]></Title><Text><![CDATA[Quote for Volksgezondheid - Agreed point]]></Text><CompanyID>2</CompanyID><CompanyName><![CDATA[Legal Intelligence]]></CompanyName><UserEmail><![CDATA[test@testcompany.com]]></UserEmail><URL><![CDATA[http://www.legalintelligence.com/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56]]></URL><StartPath><![CDATA[/wie[1]]]></StartPath><EndPath><![CDATA[/wie[1]]]></EndPath><StartOffset>16</StartOffset><EndOffset>31</EndOffset><ForDocumentId><![CDATA[13219004]]></ForDocumentId><Source><![CDATA[BWBR0022160]]></Source><DateCreated>20161118</DateCreated><DocumentId><![CDATA[16037796]]></DocumentId></Record></Records></Batch>", Status = ResponseStatus.Success }).Verifiable();
            var request = new SaveAnnotationRequest
            {
                Uuid = "64d2361e-4002-4fe1-a1fc-566196492e56",
                Quote = "Quote for Volksgezondheid - DisAgreed point-updated",
                UserId = 12610,
                CompanyId = 2,
                IsAuthenticationRequired = true
            };

            //Act
            var actual = _target.Update(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: test update annotation for unauthorized data.
        /// Expectation: method should send no access status.
        /// </summary>
        [TestMethod]
        public void UpdateUnauthorizedDataTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns("{\"result\":{\"deliveryId\":62010,\"documentIds\":{\"1\":\"16037796\"}}}").Verifiable();
            _mockAnnotationXmlGenerator.Setup(x => x.GenerateUpdateAnnotationXml(It.IsAny<SaveAnnotationRequest>())).Returns(new UpdateXmlResponse { Status = ResponseStatus.NoAccess }).Verifiable();
            var request = new SaveAnnotationRequest
            {
                Uuid = "64d2361e-4002-4fe1-a1fc-566196492e56",
                Quote = "Quote for Volksgezondheid - DisAgreed point-updated",
                UserId = 12610,
                CompanyId = 2,
                IsAuthenticationRequired = true
            };

            //Act
            var actual = _target.Update(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test update for null request.
        /// Expectation: method should send no access status.
        /// </summary>
        [TestMethod]
        public void UpdateForNullRequestTest()
        {
            //Act
            var actual = _target.Update(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test delete annotation.
        /// Expectation: method should delete annotation.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();
            _mockAnnotationXmlGenerator.Setup(x => x.GenerateDeleteRequestQueryString(It.IsAny<DeleteAnnotationRequest>())).Returns(new DeleteResponse { Status = ResponseStatus.Success, QueryString = "documentid=16037796" }).Verifiable();
            var request = new DeleteAnnotationRequest { DocumentId = "16037796", UserId = 1 };

            //Act
            //Act
            var actual = _target.Delete(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: test delete for unauthorized data.
        /// Expectation: method should send no access status.
        /// </summary>
        [TestMethod]
        public void DeleteUnauthorizedDataTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();
            _mockAnnotationXmlGenerator.Setup(x => x.GenerateDeleteRequestQueryString(It.IsAny<DeleteAnnotationRequest>())).Returns(new DeleteResponse { Status = ResponseStatus.NoAccess }).Verifiable();
            var request = new DeleteAnnotationRequest { DocumentId = "16037796", UserId = 1 };

            //Act
            //Act
            var actual = _target.Delete(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test delete for null request.
        /// Expectation: method should send no access status.
        /// </summary>
        [TestMethod]
        public void DeleteForNullRequestTest()
        {
            //Act
            var actual = _target.Delete(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }


        #endregion
    }
}
