using LI.BusinessLayer.Document;
using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using Range = LI.Model.BusinessModel.Documents.Range;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Annotation xml generator test class
    /// </summary>
    [TestClass]
    public class AnnotationXmlGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private AnnotationXmlGenerator _target;

        /// <summary>
        /// The mock annotation provider XML generator
        /// </summary>
        private Mock<IAnnotationProvider> _mockAnnotationProvider;

        /// <summary>
        /// The mock app user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockAnnotationProvider = new Mock<IAnnotationProvider>();
            _mockAnnotationProvider.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _target = new AnnotationXmlGenerator(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockAnnotationProvider.Object)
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
        /// Scenario: test generate add annotation xml.
        /// Expectation: returns xml string as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Documents.SaveAnnotationRequest.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void GenerateAddAnnotationXmlTest()
        {
            //Arrange
            var date = DateTime.Now;
            var expectedString = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Records><Record><Action>upload</Action><UserID>12610</UserID><CompanyID>2</CompanyID><CompanyName><![CDATA[TestCompany]]></CompanyName><UserEmail><![CDATA[test@testcompany.com]]></UserEmail><SpecialDocumentType>ANNOTATION</SpecialDocumentType><AccessCode>ANNOTATION_2_12610</AccessCode><Title><![CDATA[Volksgezondheid]]></Title><Text><![CDATA[Quote for Volksgezondheid - Agreed point]]></Text><StartPath><![CDATA[/wie[1]]]></StartPath><EndPath><![CDATA[/wie[1]]]></EndPath><StartOffset>16</StartOffset><EndOffset>31</EndOffset><ForDocumentId><![CDATA[13219004]]></ForDocumentId><Source><![CDATA[BWBR0022160]]></Source><URL><![CDATA[https://localhost/LIWeb/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56]]></URL><DateCreated>" + date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture) + "</DateCreated></Record></Records></Batch>";
            _mockAppUserRepository.Setup(x => x.GetUserDataForDossierNoteIndexing(It.IsAny<List<int>>())).Returns(new List<AppUserDTO> { new AppUserDTO { CompanyName = "TestCompany", Email = "test@testcompany.com", CompID = 2, UserID = 12610 } });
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
                        },
                    DateCreated = date

                };

            //Act
            var actual = _target.GenerateAddAnnotationXml(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedString, actual);
        }

        /// <summary>
        /// Scenario: test generate update annotation xml.
        /// Expectation: returns xml string as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Documents.SaveAnnotationRequest.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Document.Data.Record.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void GenerateUpdateAnnotationXmlTest()
        {
            //Arrange
            var date = DateTime.Now;
            var expectedString = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Records><Record><Action>update</Action><UserID>12610</UserID><CompanyID>2</CompanyID><CompanyName><![CDATA[TestCompany]]></CompanyName><UserEmail><![CDATA[test@testcompany.com]]></UserEmail><SpecialDocumentType>ANNOTATION</SpecialDocumentType><AccessCode>ANNOTATION_2_12610</AccessCode><Title><![CDATA[Volksgezondheid]]></Title><Text><![CDATA[Quote for Volksgezondheid - Agreed point-updated]]></Text><StartPath><![CDATA[/wie[1]]]></StartPath><EndPath><![CDATA[/wie[1]]]></EndPath><StartOffset>16</StartOffset><EndOffset>31</EndOffset><ForDocumentId><![CDATA[13219004]]></ForDocumentId><Source><![CDATA[BWBR0022160]]></Source><URL><![CDATA[192.168.10.56/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56]]></URL><DateCreated>20161118</DateCreated><DateModified>" + date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture) + "</DateModified><DocumentId><![CDATA[16037796]]></DocumentId></Record></Records></Batch>";
            _mockAppUserRepository.Setup(x => x.GetUserDataForDossierNoteIndexing(It.IsAny<List<int>>())).Returns(new List<AppUserDTO> { new AppUserDTO { CompanyName = "TestCompany", Email = "test@testcompany.com", CompID = 2, UserID = 12610 } });
            _mockAnnotationProvider.Setup(x => x.GetAnnotationRecord(It.IsAny<AnnotationRequest>())).Returns(new RecordResponse { Status = ResponseStatus.Success , Record = new Record  { CompanyName = "TestCompany", UserEmail = "test@testcompany.com", CompanyId = 2, UserId = 12610, Text = "Quote for Volksgezondheid - Agreed point-updated", Title = "Volksgezondheid", ForDocumentId = "13219004", Source = "BWBR0022160", StartPath = "/wie[1]", EndPath = "/wie[1]", StartOffset = 16, EndOffset = 31, Url = "192.168.10.56/Permalink?annotationId=64d2361e-4002-4fe1-a1fc-566196492e56", DateCreated = "20161118"  }});
            var request = new SaveAnnotationRequest
            {
                Quote = "Quote for Volksgezondheid - Agreed point-updated",
                DocumentId = "16037796",
                Text = "Volksgezondheid",
                UserId = 12610,
                CompanyId = 2,
                DateModified = date,
                IsAuthenticationRequired = false
            };

            //Act
            var actual = _target.GenerateUpdateAnnotationXml(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(expectedString, actual.UpdateXml);
        }

        /// <summary>
        /// Scenario: test generate update annotation xml for unauthorized data.
        /// Expectation: method should send no access status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Documents.SaveAnnotationRequest.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void GenerateUpdateAnnotationXmlForUnauthorizedDataTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDataForDossierNoteIndexing(It.IsAny<List<int>>())).Returns(new List<AppUserDTO> { new AppUserDTO { CompanyName = "TestCompany", Email = "test@testcompany.com", CompID = 2, UserID = 12610 } });
            _mockAnnotationProvider.Setup(x => x.GetAnnotationRecord(It.IsAny<AnnotationRequest>())).Returns(new RecordResponse { Status = ResponseStatus.NoAccess });
            var request = new SaveAnnotationRequest
            {
                Quote = "Quote for Volksgezondheid - Agreed point-updated",
                DocumentId = "16037796",
                Text = "Volksgezondheid",
                UserId = 12610,
                CompanyId = 2,
                DateModified = DateTime.Now,
                IsAuthenticationRequired = true
            };

            //Act
            var actual = _target.GenerateUpdateAnnotationXml(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test generate delete request query string.
        /// Expectation: returns xml string as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void GenerateDeleteRequestQueryStringTest()
        {
            //Arrange
            var request = new DeleteAnnotationRequest
            {
                DocumentId = "16037796",
                UserId = 12610,
                CompanyId = 2,
                IsAuthenticationRequired = false
            };
            const string expectedString = "documentId=16037796";

            //Act
            var actual = _target.GenerateDeleteRequestQueryString(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(expectedString, actual.QueryString);
        }

        /// <summary>
        /// Scenario: test generate delete request query string for unauthorized data.
        /// Expectation: method should send no access status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void GenerateDeleteRequestQueryStringForUnauthorizedDataTest()
        {
            //Arrange
            var request = new DeleteAnnotationRequest
            {
                DocumentId = "16037796",
                UserId = 12610,
                CompanyId = 2,
                IsAuthenticationRequired = true
            };
            _mockAnnotationProvider.Setup(x => x.GetAnnotationRecord(It.IsAny<AnnotationRequest>())).Returns(new RecordResponse { Status = ResponseStatus.NoAccess });
            
            //Act
            var actual = _target.GenerateDeleteRequestQueryString(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: test generate delete request query string for null request.
        /// Expectation: method should send no access status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void GenerateDeleteRequestQueryStringForNullRequestTest()
        {
            //Act
            var actual = _target.GenerateDeleteRequestQueryString(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }


        #endregion
    }
}
