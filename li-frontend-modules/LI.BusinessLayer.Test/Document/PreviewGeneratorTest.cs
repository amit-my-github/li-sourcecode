using LI.BusinessLayer.Document;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Preview generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PreviewGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPreviewGenerator _target;

        /// <summary>
        /// The mock dossier usage provider
        /// </summary>
        private Mock<IDossierUsageProvider> _mockDossierUsageProvider;

        /// <summary>
        /// The mock fallback status provider
        /// </summary>
        private Mock<IFallbackStatusProvider> _mockFallbackStatusProvider;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The special feature provider
        /// </summary>
        private ISpecialFeatureProvider _specialFeatureProvider;

        /// <summary>
        /// The mock special feature reader
        /// </summary>
        private Mock<ISpecialFeatureReader> _mockSpecialFeatureReader;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockDossierUsageProvider = new Mock<IDossierUsageProvider>();
            _mockFallbackStatusProvider = new Mock<IFallbackStatusProvider>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockSpecialFeatureReader = new Mock<ISpecialFeatureReader>();
            _specialFeatureProvider = new SpecialFeatureProvider(subSiteCode, new SpecialFeatureClient(subSiteCode, _mockSpecialFeatureReader.Object), _mockFeatureAccessProvider.Object);
            _target = new PreviewGenerator(subSiteCode, _mockDossierUsageProvider.Object, _mockFallbackStatusProvider.Object, _specialFeatureProvider)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockFallbackStatusProvider.SetupGet(x => x.Sources).Returns(new List<string>());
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
        /// Scenario: Test "Generate" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange
            _target.DocumentId = "10001";
            _target.UserId = 11109;
            _target.SearchType = "basic search";
            _target.DossierId = 342;
            _target.CompanyId = 2;
            _target.MetaFields.Clear();
            _target.MetaFields.AddRange(PreviewProvider.GetMetaFields(CultureCode.DutchNetherlands));
            var actualServiceCallUrl = "";
            var specialFeatureSequence = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawReference };
            const string expectedServiceCallUrl = "http://li-be-idx-t01:8181/content/viewer/references";
            var document = GetDocumentWithSpecialFeature();
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Verifiable();
            _mockSpecialFeatureReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>())).Callback((string url, SpecialFeatureLookupContent specialFeatureLookupContent) => { actualServiceCallUrl = url; }).Returns(Common.TestResourceHelper.GetFileData("SpecialFeatureLawReferenceOnly.json"));
            _mockDossierUsageProvider.Setup(x => x.GetRelatedDossiers(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<RelatedDossier> { new RelatedDossier { Id = 322, Name = "dossier1" }, new RelatedDossier { Id = 542, Name = "dossier2" }, new RelatedDossier { Id = 342, Name = "dossier3" } });
            _mockDossierUsageProvider.Setup(x => x.GetAssociatedTags(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<string> { "tag1", "tag2" });
            _mockDossierUsageProvider.Setup(x => x.GetDossierDocIdByDocumentId(It.IsAny<long>(), It.IsAny<string>())).Returns(7653);

            //Act
            var actual = _target.Generate(document);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.WithoutFallbackUrl);
            Assert.AreEqual("documents/10001?srcfrm=basic+search&hl=0", actual.WithoutHighlightingUrl);
            Assert.AreEqual("documents/10001", actual.PermalinkUrl);
            Assert.AreEqual(false, actual.IsLawBrowserDocument);
            Assert.AreEqual(13, actual.Metadata.Count);
            Assert.AreEqual(2, actual.RelatedDossiers.Count);
            Assert.AreEqual(0, actual.RelatedDossiers.Count(x => x.Id == 342));
            Assert.AreEqual(2, actual.Tags.Count);
            Assert.AreEqual("1-1-2000", GetMetadataValue(actual.Metadata, PreviewMetadataKey.PublicationDate));
            Assert.AreEqual("Nederland > Rechtspraak > Conclusie", GetMetadataValue(actual.Metadata, PreviewMetadataKey.JurisdictionHf));
            Assert.AreEqual("Centrale Nederlandse rechtscolleges > Hoge Raad", GetMetadataValue(actual.Metadata, PreviewMetadataKey.IssuingInstitutionHf));
            Assert.AreEqual("AWB97/1572", GetMetadataValue(actual.Metadata, PreviewMetadataKey.CaseNumber));
            Assert.IsNotNull(actual.SpecialFeatureLinks);
            Assert.AreEqual(2, actual.SpecialFeatureLinks.Count);
            Assert.AreEqual(expectedServiceCallUrl, actualServiceCallUrl);
            CollectionAssert.AreEqual(specialFeatureSequence, actual.SpecialFeatureLinks.Select(x => x.Name).ToArray());
            _mockSpecialFeatureReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Generate" method with law document.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateWithLawDocumentTest()
        {
            //Arrange
            _target.DocumentId = "7179059";
            _target.UserId = 11108;
            _target.SearchType = "basic search";
            _target.MetaFields.Clear();
            _target.MetaFields.AddRange(PreviewProvider.GetMetaFields(CultureCode.DutchNetherlands));
            var document = GetLawDocument();
            _mockDossierUsageProvider.Setup(x => x.GetRelatedDossiers(It.IsAny<int>(), It.IsAny<string>())).Returns((List<RelatedDossier>)null);
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(true);

            //Act
            var actual = _target.Generate(document);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Auteurswet", actual.Title);
            Assert.AreEqual(null, actual.Summary);
            Assert.AreEqual("documents/7179059?srcfrm=basic+search&fb=0", actual.WithoutFallbackUrl);
            Assert.AreEqual("documents/7179059?srcfrm=basic+search&hl=0", actual.WithoutHighlightingUrl);
            Assert.AreEqual("documents/7179059", actual.PermalinkUrl);
            Assert.AreEqual(true, actual.IsLawBrowserDocument);
            Assert.AreEqual(null, actual.DossierDocumentId);
            Assert.AreEqual(10, actual.Metadata.Count);
            Assert.AreEqual(null, actual.RelatedDossiers);
            Assert.AreEqual(null, actual.Tags);
            Assert.AreEqual("Naslagwerken > Wetten.nl", GetMetadataValue(actual.Metadata, PreviewMetadataKey.SourceHf));
            Assert.AreEqual("1-11-1912", GetMetadataValue(actual.Metadata, PreviewMetadataKey.PublicationDate));
        }

        /// <summary>
        /// Scenario: Test "Generate" method with book document.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateForBookTest()
        {
            //Arrange
            _target.DocumentId = "8413030";
            _target.UserId = 11109;
            _target.SearchType = "basic search";
            _target.CompanyId = 2;
            _target.MetaFields.Clear();
            _target.MetaFields.AddRange(PreviewProvider.GetMetaFields(CultureCode.DutchNetherlands));
            var document = BookDocument;
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);

            //Act
            var actual = _target.Generate(document);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.IsFallbackOn);
            Assert.AreEqual(true, actual.IsBook);
        }


        #endregion

        #region Test Data

        /// <summary>
        /// Gets the metadata value.
        /// </summary>
        /// <param name="metadata">The metadata.</param>
        /// <param name="label">The label.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        private static string GetMetadataValue(IEnumerable<PreviewMetadata> metadata, string label)
        {
            return metadata.Where(x => string.Equals(x.Label, label, StringComparison.Ordinal)).Select(x => x.Value).FirstOrDefault();
        }

        /// <summary>
        /// Gets the document with special feature.
        /// </summary>
        /// <returns></returns>
        private static SolrDocument GetDocumentWithSpecialFeature()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "10001"),
                    new DocumentField(SearchIndex.SearchNumber, "SN10001"),
                    new DocumentField(SearchIndex.PublicationNumber, "AB 2000/180"),
                    new DocumentField(SearchIndex.CaseNumber, "AWB97/1572"),
                    new DocumentField(SearchIndex.Source, new[] {"AB", "Module Algemeen Bestuursrecht", "Rechtspraak.nl"}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.LawDocumentType, ""),
                    new DocumentField(SearchIndex.Publisher, "Kluwer"),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2000, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.LawArea, new[] {"Staats- en Bestuursrecht (o.m. Awb)"}),
                    new DocumentField(SearchIndex.Authors, new[] {"Veen van der, J.H."}),
                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2000, 01, 11, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.IssueNumber, "AB 2000/180"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2012, 09, 18, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak", "2|010_Nederland|010_Rechtspraak|250_Conclusie"}),
                    new DocumentField(SearchIndex.Annotated, false, typeof(bool?)),
                    new DocumentField(SearchIndex.Topic, new[] {"Civiel recht; Personen- en familierecht"}),
                    new DocumentField(SearchIndex.IssuingInstitutionHf, new[] {"0|001_Centrale Nederlandse rechtscolleges", "1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad"}),
                    new DocumentField(SearchIndex.Status, "Onopgemaakt"),
                    new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBDHA:2017:2111"),
                    new DocumentField(SearchIndex.SearchNumbers, new[] {"SN10001/1", "SN10001/2"}),
                    new DocumentField(SearchIndex.SpecialFeatures, new[]
                    {
                        "LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"TRB/2018/000223\"}",
                        "LAW_REFERENCE|SearchNumbers"
                    })
                }
            };
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        private static SolrDocument GetLawDocument()
        {
            return new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "7179059"),
                    new DocumentField(SearchIndex.TitleText, "Auteurswet"),
                    new DocumentField(SearchIndex.SearchNumber, "BWBR0001886"),
                    new DocumentField(SearchIndex.PublicationNumber, "BWBR0001886"),
                    new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                    new DocumentField(SearchIndex.LawId, "BWBR0001886"),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Wetten.nl"}),
                    new DocumentField(SearchIndex.Publisher, "Diversen"),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1912, 11, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.LawArea, new[] {"Intellectuele eigendom"}),
                    new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1912, 11, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2013, 11, 06, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|020_Wet- en regelgeving", "2|010_Nederland|020_Wet- en regelgeving|250_Wet"}),
                    new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                    new DocumentField(SearchIndex.Topic, new[] {"Economie en ondernemen"}),
                    new DocumentField(SearchIndex.IssuingInstitutionHf, new[] {"0|005_Rijksoverheid", "1|005_Rijksoverheid|000_Veiligheid en Justitie"}),
                }
            };
        }

        /// <summary>
        /// Gets the book document.
        /// </summary>
        /// <value>
        /// The book document.
        /// </value>
        private static SolrDocument BookDocument => new SolrDocument
        {
            Fields = new List<DocumentField>
            {
                new DocumentField(SearchIndex.Id, "17301059"),
                new DocumentField(SearchIndex.TitleText, "Nederlands detentierecht."),
                new DocumentField(SearchIndex.Source, new[] { "Nederlands nationaliteitsrecht"}),
                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                new DocumentField(SearchIndex.LawDocumentType, ""),
                new DocumentField(SearchIndex.SourceHf, new[] { "0|550_Boeken", "1|550_Boeken|250_MastermonografieÃ«n staats- en bestuursrecht", "2|550_Boeken|250_MastermonografieÃ«n staats- en bestuursrecht|250_Nederlands waterrecht in Europese context"}),
                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                new DocumentField(SearchIndex.LawArea, new[] {"Belastingrecht"}),
                new DocumentField(SearchIndex.IssuingInstitution, "Onbekend"),
                new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2017, 05, 29, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2017, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                new DocumentField(SearchIndex.SourceType, SourceType.BookKiosk)
            }
        };

        #endregion
    }
}
