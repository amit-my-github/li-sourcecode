using LI.BusinessLayer.Document;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier result option provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DossierResultOptionProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierResultOptionProvider _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock document option provider
        /// </summary>
        private Mock<IDocumentOptionProvider> _mockDocumentOptionProvider;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDocumentOptionProvider = new Mock<IDocumentOptionProvider>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _target = new DossierResultOptionProvider(SubSiteCode.LegalIntelligence, _mockDossierAuthorization.Object, _mockDocumentOptionProvider.Object, _mockDossierNoteRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test get dossier result option with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithNullRequestTest()
        {
            //Act
            var actual = _target.GetDossierResultOption(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get dossier result option without documents in request.
        /// Expectation: Result should have only sources and notes options
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierResultOptionWithoutDocumentsRequestTest()
        {
            //Arrange
            var request = GetDossierResultOptionRequest(false, true, true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId }, DossierAuthorizationMode.Access)).Returns(true);
            _mockDocumentOptionProvider.Setup(x => x.GetOption(It.IsAny<DocumentOptionRequest>())).Returns(DocumentOptionResult(false));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetail(It.IsAny<ICollection<long>>(), It.IsAny<int>())).Returns(DossierNoteDetail);
            var expectedDocumentOptionResponseMetadataCount = GetDocumentOptionResponseData(false, true).Count;
            var expectedFirstSourceOption = GetDocumentOptionResponseData(false, true).First();
            var expectedFirstDossierNoteOption = DossierNoteOptionResponseData.First();

            //Act
            var actual = _target.GetDossierResultOption(request);

            //Assert
            Assert.IsNotNull(actual);

            Assert.IsNotNull(actual.DocumentOptionResponse);
            Assert.AreEqual(expectedDocumentOptionResponseMetadataCount, actual.DocumentOptionResponse.DocumentOptionResponseMetadata.Count);
            var actualDocumentOptionCount = actual.DocumentOptionResponse.DocumentOptionResponseMetadata.Count(x => x.DocumentId != null);
            Assert.AreEqual(0, actualDocumentOptionCount);
            var actualFirstSourceOption = actual.DocumentOptionResponse.DocumentOptionResponseMetadata.First(x => x.DocumentId == null);
            Assert.AreEqual(expectedFirstSourceOption.Source, actualFirstSourceOption.Source);
            Assert.AreEqual(expectedFirstSourceOption.RelatedDossierCount, actualFirstSourceOption.RelatedDossierCount);
            Assert.AreEqual(expectedFirstSourceOption.ShowInOriginalSource, actualFirstSourceOption.ShowInOriginalSource);
            Assert.IsNull(actualFirstSourceOption.DocumentId);
            Assert.IsNull(actualFirstSourceOption.PermalinkUrl);
            Assert.IsNull(actualFirstSourceOption.WithoutFallbackUrl);
            Assert.IsNull(actualFirstSourceOption.WithoutHighlightingUrl);

            Assert.IsNotNull(actual.DossierNoteOptionResponse);
            Assert.AreEqual(DossierNoteOptionResponseData.Count, actual.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Count);
            var actualFirstNoteOption = actual.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstDossierNoteOption.DossierNoteId, actualFirstNoteOption.DossierNoteId);
            Assert.AreEqual(expectedFirstDossierNoteOption.NoteUrl, actualFirstNoteOption.NoteUrl);
            Assert.AreEqual(expectedFirstDossierNoteOption.UniqueId, actualFirstNoteOption.UniqueId);
            Assert.AreEqual(expectedFirstDossierNoteOption.Status, actualFirstNoteOption.Status);
        }

        /// <summary>
        /// Scenario: Test get dossier result option without sources in request.
        /// Expectation: Result should have only documents and notes options
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierResultOptionWithoutSourcesRequestTest()
        {
            //Arrange
            var request = GetDossierResultOptionRequest(true, false, true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId }, DossierAuthorizationMode.Access)).Returns(true);
            _mockDocumentOptionProvider.Setup(x => x.GetOption(It.IsAny<DocumentOptionRequest>())).Returns(DocumentOptionResult(true, false));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetail(It.IsAny<ICollection<long>>(), It.IsAny<int>())).Returns(DossierNoteDetail);
            var expectedDocumentOptionResponseMetadataCount = GetDocumentOptionResponseData(true).Count;
            var expectedFirstDocumentOption = GetDocumentOptionResponseData(true).First();
            var expectedFirstDossierNoteOption = DossierNoteOptionResponseData.First();

            //Act
            var actual = _target.GetDossierResultOption(request);

            //Assert
            Assert.IsNotNull(actual.DocumentOptionResponse);
            Assert.AreEqual(expectedDocumentOptionResponseMetadataCount, actual.DocumentOptionResponse.DocumentOptionResponseMetadata.Count);
            var actualFirstDocumentOption = actual.DocumentOptionResponse.DocumentOptionResponseMetadata.First(x => x.DocumentId != null);
            Assert.AreEqual(expectedFirstDocumentOption.DocumentId, actualFirstDocumentOption.DocumentId);
            Assert.AreEqual(expectedFirstDocumentOption.PermalinkUrl, actualFirstDocumentOption.PermalinkUrl);
            Assert.AreEqual(expectedFirstDocumentOption.RelatedDossierCount, actualFirstDocumentOption.RelatedDossierCount);
            Assert.AreEqual(expectedFirstDocumentOption.ShowInOriginalSource, actualFirstDocumentOption.ShowInOriginalSource);
            Assert.AreEqual(expectedFirstDocumentOption.Source, actualFirstDocumentOption.Source);
            Assert.AreEqual(expectedFirstDocumentOption.WithoutFallbackUrl, actualFirstDocumentOption.WithoutFallbackUrl);
            Assert.AreEqual(expectedFirstDocumentOption.WithoutHighlightingUrl, actualFirstDocumentOption.WithoutHighlightingUrl);
            var actualSourceOptionCount = actual.DocumentOptionResponse.DocumentOptionResponseMetadata.Count(x => x.DocumentId == null);
            Assert.AreEqual(0, actualSourceOptionCount);

            Assert.IsNotNull(actual.DossierNoteOptionResponse);
            Assert.AreEqual(DossierNoteOptionResponseData.Count, actual.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Count);
            var actualFirstNoteOption = actual.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstDossierNoteOption.DossierNoteId, actualFirstNoteOption.DossierNoteId);
            Assert.AreEqual(expectedFirstDossierNoteOption.NoteUrl, actualFirstNoteOption.NoteUrl);
            Assert.AreEqual(expectedFirstDossierNoteOption.UniqueId, actualFirstNoteOption.UniqueId);
            Assert.AreEqual(expectedFirstDossierNoteOption.Status, actualFirstNoteOption.Status);
        }

        /// <summary>
        /// Scenario: Test get dossier result option without sources and notes in request.
        /// Expectation: Result should have only document options.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithoutNotesAndSourceRequestTest()
        {
            //Arrange
            var request = GetDossierResultOptionRequest(true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId }, DossierAuthorizationMode.Access)).Returns(true);
            _mockDocumentOptionProvider.Setup(x => x.GetOption(It.IsAny<DocumentOptionRequest>())).Returns(DocumentOptionResult(true, false));
            var expectedFirstDocumentOption = GetDocumentOptionResponseData(true).First();

            //Act
            var actual = _target.GetDossierResultOption(request);

            //Assert
            Assert.IsNotNull(actual);

            Assert.IsNotNull(actual.DocumentOptionResponse);
            Assert.AreEqual(GetDocumentOptionResponseData(true).Count, actual.DocumentOptionResponse.DocumentOptionResponseMetadata.Count);
            var actualFirstDocumentOption = actual.DocumentOptionResponse.DocumentOptionResponseMetadata.First(x => x.DocumentId != null);
            Assert.AreEqual(expectedFirstDocumentOption.DocumentId, actualFirstDocumentOption.DocumentId);
            Assert.AreEqual(expectedFirstDocumentOption.PermalinkUrl, actualFirstDocumentOption.PermalinkUrl);
            Assert.AreEqual(expectedFirstDocumentOption.RelatedDossierCount, actualFirstDocumentOption.RelatedDossierCount);
            Assert.AreEqual(expectedFirstDocumentOption.ShowInOriginalSource, actualFirstDocumentOption.ShowInOriginalSource);
            Assert.AreEqual(expectedFirstDocumentOption.Source, actualFirstDocumentOption.Source);
            Assert.AreEqual(expectedFirstDocumentOption.WithoutFallbackUrl, actualFirstDocumentOption.WithoutFallbackUrl);
            Assert.AreEqual(expectedFirstDocumentOption.WithoutHighlightingUrl, actualFirstDocumentOption.WithoutHighlightingUrl);
            Assert.AreEqual(0, actual.DocumentOptionResponse.DocumentOptionResponseMetadata.Count(x => x.DocumentId == null));
            Assert.IsNull(actual.DossierNoteOptionResponse);
        }

        /// <summary>
        /// Scenario: Test get dossier result option with notes in request.
        /// Expectation: Result should have only notes options.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithNoteRequestTest()
        {
            //Arrange
            var request = GetDossierResultOptionRequest(false, false, true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId }, DossierAuthorizationMode.Access)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetail(It.IsAny<ICollection<long>>(), It.IsAny<int>())).Returns(DossierNoteDetail);
            var expectedFirstDossierNoteOption = DossierNoteOptionResponseData.First();

            //Act
            var actual = _target.GetDossierResultOption(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.DocumentOptionResponse);

            Assert.IsNotNull(actual.DossierNoteOptionResponse);
            Assert.AreEqual(DossierNoteOptionResponseData.Count, actual.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Count);
            var actualFirstNoteOption = actual.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstDossierNoteOption.DossierNoteId, actualFirstNoteOption.DossierNoteId);
            Assert.AreEqual(expectedFirstDossierNoteOption.NoteUrl, actualFirstNoteOption.NoteUrl);
            Assert.AreEqual(expectedFirstDossierNoteOption.UniqueId, actualFirstNoteOption.UniqueId);
            Assert.AreEqual(expectedFirstDossierNoteOption.Status, actualFirstNoteOption.Status);
        }

        /// <summary>
        /// Scenario: Test get dossier result option with not authorized dossier access.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDossierResultOptionWithNotAuthorizeDossierAccessTest()
        {
            //Arrange
            var request = GetDossierResultOptionRequest();
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId }, DossierAuthorizationMode.Access)).Returns(false);

            //Act
            var actual = _target.GetDossierResultOption(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test get dossier result option.
        /// Expectation: Returns dossier result option response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierResultOptionTest()
        {
            //Arrange
            var request = GetDossierResultOptionRequest(true, true, true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId }, DossierAuthorizationMode.Access)).Returns(true);
            _mockDocumentOptionProvider.Setup(x => x.GetOption(It.IsAny<DocumentOptionRequest>())).Returns(DocumentOptionResult());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetail(It.IsAny<ICollection<long>>(), It.IsAny<int>())).Returns(DossierNoteDetail);
            var expectedFirstDocumentOption = GetDocumentOptionResponseData(true).First();
            var expectedFirstSourceOption = GetDocumentOptionResponseData(false, true).First();
            var expectedFirstDossierNoteOption = DossierNoteOptionResponseData.First();

            //Act
            var actual = _target.GetDossierResultOption(request);

            //Assert
            Assert.IsNotNull(actual);

            Assert.IsNotNull(actual.DocumentOptionResponse);
            Assert.AreEqual(GetDocumentOptionResponseData(true, true).Count, actual.DocumentOptionResponse.DocumentOptionResponseMetadata.Count);
            var actualFirstDocumentOption = actual.DocumentOptionResponse.DocumentOptionResponseMetadata.First(x => x.DocumentId != null);
            Assert.AreEqual(expectedFirstDocumentOption.DocumentId, actualFirstDocumentOption.DocumentId);
            Assert.AreEqual(expectedFirstDocumentOption.PermalinkUrl, actualFirstDocumentOption.PermalinkUrl);
            Assert.AreEqual(expectedFirstDocumentOption.RelatedDossierCount, actualFirstDocumentOption.RelatedDossierCount);
            Assert.AreEqual(expectedFirstDocumentOption.ShowInOriginalSource, actualFirstDocumentOption.ShowInOriginalSource);
            Assert.AreEqual(expectedFirstDocumentOption.Source, actualFirstDocumentOption.Source);
            Assert.AreEqual(expectedFirstDocumentOption.WithoutFallbackUrl, actualFirstDocumentOption.WithoutFallbackUrl);
            Assert.AreEqual(expectedFirstDocumentOption.WithoutHighlightingUrl, actualFirstDocumentOption.WithoutHighlightingUrl);
            var actualFirstSourceOption = actual.DocumentOptionResponse.DocumentOptionResponseMetadata.First(x => x.DocumentId == null);
            Assert.AreEqual(expectedFirstSourceOption.Source, actualFirstSourceOption.Source);
            Assert.AreEqual(expectedFirstSourceOption.RelatedDossierCount, actualFirstSourceOption.RelatedDossierCount);
            Assert.AreEqual(expectedFirstSourceOption.ShowInOriginalSource, actualFirstSourceOption.ShowInOriginalSource);
            Assert.IsNull(actualFirstSourceOption.DocumentId);
            Assert.IsNull(actualFirstSourceOption.PermalinkUrl);
            Assert.IsNull(actualFirstSourceOption.WithoutFallbackUrl);
            Assert.IsNull(actualFirstSourceOption.WithoutHighlightingUrl);

            Assert.IsNotNull(actual.DossierNoteOptionResponse);
            Assert.AreEqual(DossierNoteOptionResponseData.Count, actual.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Count);
            var actualFirstNoteOption = actual.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.First();
            Assert.AreEqual(expectedFirstDossierNoteOption.DossierNoteId, actualFirstNoteOption.DossierNoteId);
            Assert.AreEqual(expectedFirstDossierNoteOption.NoteUrl, actualFirstNoteOption.NoteUrl);
            Assert.AreEqual(expectedFirstDossierNoteOption.UniqueId, actualFirstNoteOption.UniqueId);
            Assert.AreEqual(expectedFirstDossierNoteOption.Status, actualFirstNoteOption.Status);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier result option for documents and notes request.
        /// </summary>
        /// <param name="isIncludeDocument">if set to <c>true</c> [is include document].</param>
        /// <param name="isIncludeSource">if set to <c>true</c> [is include source].</param>
        /// <param name="isIncludeNote">if set to <c>true</c> [is include note].</param>
        /// <returns>Returns dossier result option request</returns>
        private static DossierResultOptionRequest GetDossierResultOptionRequest(bool isIncludeDocument = false, bool isIncludeSource = false, bool isIncludeNote = false)
        {
            var dossierResultOptionRequest = new DossierResultOptionRequest
            {
                UserId = 114907,
                CompanyId = 729,
                DossierId = 4885
            };
            if (isIncludeDocument)
            {
                dossierResultOptionRequest.Documents.AddRange(DocumentOptionRequest);
            }
            if (isIncludeSource)
            {
                dossierResultOptionRequest.Documents.AddRange(SourceOptionRequest);
            }
            if (isIncludeNote)
            {
                dossierResultOptionRequest.DossierNoteIds.AddRange(new List<long> { 5299, 5300 });
            }
            return dossierResultOptionRequest;
        }

        /// <summary>
        /// Gets the document option request.
        /// </summary>
        /// <value>
        /// The document option request.
        /// </value>
        private static ICollection<DocumentOptionRequestMetadata> DocumentOptionRequest
        {
            get
            {
                var documentOptionRequestMetadata = new List<DocumentOptionRequestMetadata>();
                var documentOptionMetadata = new DocumentOptionRequestMetadata { DocumentId = "19397786", IsDocument = true };
                documentOptionMetadata.Sources.Add("Overheid.nl - Lagere overheden");
                documentOptionRequestMetadata.Add(documentOptionMetadata);

                documentOptionMetadata = new DocumentOptionRequestMetadata { DocumentId = "20397932", IsDocument = true };
                documentOptionMetadata.Sources.Add("Rechtspraak.nl");
                documentOptionRequestMetadata.Add(documentOptionMetadata);

                documentOptionMetadata = new DocumentOptionRequestMetadata { DocumentId = "20321740", IsDocument = true };
                documentOptionMetadata.Sources.Add("Rechtspraak.nl");
                documentOptionRequestMetadata.Add(documentOptionMetadata);

                documentOptionMetadata = new DocumentOptionRequestMetadata { DocumentId = "20312510", IsDocument = true };
                documentOptionMetadata.Sources.Add("Overheid.nl");
                documentOptionRequestMetadata.Add(documentOptionMetadata);

                documentOptionMetadata = new DocumentOptionRequestMetadata { DocumentId = "20373153", IsDocument = true };
                documentOptionMetadata.Sources.Add("Nieuws Vermogensrecht");
                documentOptionRequestMetadata.Add(documentOptionMetadata);
                return documentOptionRequestMetadata;
            }
        }

        /// <summary>
        /// Gets the source option request.
        /// </summary>
        /// <value>
        /// The source option request.
        /// </value>
        private static ICollection<DocumentOptionRequestMetadata> SourceOptionRequest
        {
            get
            {
                var documentOptionRequestMetadata = new List<DocumentOptionRequestMetadata>();
                var documentOptionMetadata = new DocumentOptionRequestMetadata { IsSourcePreview = true };
                documentOptionMetadata.Sources.Add("Compendium voor de Jaarrekening");
                documentOptionRequestMetadata.Add(documentOptionMetadata);

                documentOptionMetadata = new DocumentOptionRequestMetadata { IsSourcePreview = true };
                documentOptionMetadata.Sources.Add("Intellectuele eigendom");
                documentOptionRequestMetadata.Add(documentOptionMetadata);

                documentOptionMetadata = new DocumentOptionRequestMetadata { IsSourcePreview = true };
                documentOptionMetadata.Sources.Add("Praktijkgidsen Warenwet");
                documentOptionRequestMetadata.Add(documentOptionMetadata);

                documentOptionMetadata = new DocumentOptionRequestMetadata { IsSourcePreview = true };
                documentOptionMetadata.Sources.Add("Handboek voor de fiscaal adviseur in de agrarische sector");
                documentOptionRequestMetadata.Add(documentOptionMetadata);

                documentOptionMetadata = new DocumentOptionRequestMetadata { IsSourcePreview = true };
                documentOptionMetadata.Sources.Add("Fiscale beleggingsinstellingen");
                documentOptionRequestMetadata.Add(documentOptionMetadata);
                return documentOptionRequestMetadata;
            }
        }

        /// <summary>
        /// Gets the document option result.
        /// </summary>
        /// <param name="isIncludeDocument">True, if need to include documents.</param>
        /// <param name="isIncludeSource">True, if need to include sources.</param>
        /// <returns>Returns document option response based on parameters.</returns>
        private static DocumentOptionResponse DocumentOptionResult(bool isIncludeDocument = true, bool isIncludeSource = true)
        {
            var documentOptionResponse = new DocumentOptionResponse();
            documentOptionResponse.DocumentOptionResponseMetadata.AddRange(GetDocumentOptionResponseData(isIncludeDocument, isIncludeSource));
            return documentOptionResponse;
        }

        /// <summary>
        /// Documents the option response data h.
        /// </summary>
        /// <param name="isIncludeDocument">True, if need to include documents.</param>
        /// <param name="isIncludeSource">True, if need to include sources.</param>
        /// <returns>Returns documents and source response data.</returns>
        private static ICollection<DocumentOptionResponseMetadata> GetDocumentOptionResponseData(bool isIncludeDocument = false, bool isIncludeSource = false)
        {
            List<DocumentOptionResponseMetadata> documentOptionResponseData = null;
            if (isIncludeDocument || isIncludeSource)
            {
                documentOptionResponseData = new List<DocumentOptionResponseMetadata>();
                if (isIncludeDocument)
                {
                    documentOptionResponseData.AddRange(new List<DocumentOptionResponseMetadata> {
                            new DocumentOptionResponseMetadata {DocumentId = "19397786", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/19397786", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/19397786?srcfrm=Dossiers&hl=0", RelatedDossierCount = 3},
                            new DocumentOptionResponseMetadata {DocumentId = "20397932", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/20397932", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/20397932?srcfrm=Dossiers&hl=0", RelatedDossierCount = 2},
                            new DocumentOptionResponseMetadata {DocumentId = "20321740", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/20321740", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/20321740?srcfrm=Dossiers&hl=0", RelatedDossierCount = 4},
                            new DocumentOptionResponseMetadata {DocumentId = "20312510", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/20312510", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/20312510?srcfrm=Dossiers&hl=0", RelatedDossierCount = 5},
                            new DocumentOptionResponseMetadata {DocumentId = "20373153", Source = null, ShowInOriginalSource = false, PermalinkUrl = "documents/20373153", WithoutFallbackUrl = null, WithoutHighlightingUrl = "documents/20373153?srcfrm=Dossiers&hl=0", RelatedDossierCount = 2}
                        }
                    );
                }
                if (isIncludeSource)
                {
                    documentOptionResponseData.AddRange(new List<DocumentOptionResponseMetadata> {
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Compendium voor de Jaarrekening", ShowInOriginalSource = true, RelatedDossierCount = 2},
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Intellectuele eigendom", ShowInOriginalSource = false, RelatedDossierCount = 1},
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Praktijkgidsen Warenwet", ShowInOriginalSource = false, RelatedDossierCount = 0},
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Handboek voor de fiscaal adviseur in de agrarische sector", ShowInOriginalSource = false, RelatedDossierCount = 2},
                            new DocumentOptionResponseMetadata {DocumentId = null, Source = "Fiscale beleggingsinstellingen", ShowInOriginalSource = false, RelatedDossierCount = 5}
                        }
                    );
                }
            }
            return documentOptionResponseData;
        }

        /// <summary>
        /// Gets the dossier note detail.
        /// </summary>
        /// <value>
        /// The dossier note detail.
        /// </value>
        private static DataSet DossierNoteDetail
        {
            get
            {
                var notes = new DataSet("Notes")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var notedetail = new DataTable("NoteDetail")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                notedetail.Clear();
                notedetail.Columns.Add("DossierNoteId", typeof(long));
                notedetail.Columns.Add("Uuid", typeof(string));
                notedetail.Columns.Add("Url", typeof(string));
                notedetail.Columns.Add("Status", typeof(string));

                var dataRow = notedetail.NewRow();
                dataRow["DossierNoteId"] = 5299;
                dataRow["Uuid"] = "9d73c6a4-4986-4603-ad4f-55e2ab2e976c";
                dataRow["Url"] = "https://www.lipsum.com/aboutus";
                dataRow["Status"] = "PENDING";
                notedetail.Rows.Add(dataRow);

                dataRow = notedetail.NewRow();
                dataRow["DossierNoteId"] = 5300;
                dataRow["Uuid"] = "ff2f52bb-1301-4e18-9a73-5b3ff1768aa1";
                dataRow["Url"] = "https://www.lipsum.com";
                dataRow["Status"] = "PROCESSED";
                notedetail.Rows.Add(dataRow);

                notes.Tables.Add(notedetail);
                return notes;
            }
        }

        /// <summary>
        /// Gets the dossier note option response data.
        /// </summary>
        /// <value>
        /// The dossier note option response data.
        /// </value>
        private static ICollection<DossierNoteOptionResponseMetadata> DossierNoteOptionResponseData => new List<DossierNoteOptionResponseMetadata>
        {
            new DossierNoteOptionResponseMetadata { DossierNoteId = 5299, UniqueId = "9d73c6a4-4986-4603-ad4f-55e2ab2e976c", NoteUrl = "https://www.lipsum.com/aboutus", Status = "PENDING"},
            new DossierNoteOptionResponseMetadata { DossierNoteId = 5300, UniqueId = "ff2f52bb-1301-4e18-9a73-5b3ff1768aa1", NoteUrl = "https://www.lipsum.com", Status = "PROCESSED"}
        };

        #endregion

    }
}
