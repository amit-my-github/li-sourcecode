using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document utility test class
    /// </summary>
    [TestClass]
    public class DocumentUtilityTest : TestBase
    {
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
        /// Scenario: Test method for "IsKluwer".
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsKluwerTest()
        {
            //Arrange
            const string publisherName = "Kluwer";

            //Act
            var actual = DocumentUtility.IsKluwer(publisherName);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsKluwer" with other publisher.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsKluwerWithOtherPublisherTest()
        {
            //Arrange
            const string publisherName = "SDU";

            //Act
            var actual = DocumentUtility.IsKluwer(publisherName);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsKluwer" with null value.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsKluwerWithNullValueTest()
        {
            //Arrange
            const string publisherName = null;

            //Act
            var actual = DocumentUtility.IsKluwer(publisherName);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsProtectedContentUrl".
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsProtectedContentUrlTest()
        {
            //Arrange
            const string url = "https://www.legalintelligence.com/protectedcontent/sdu/12678.pdf";

            //Act
            var actual = DocumentUtility.IsProtectedContentUrl(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsProtectedContentUrl" method with local content url.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsProtectedContentUrlWithLocalContentUrlTest()
        {
            //Arrange
            const string url = "http://www.legalintelligence.com/documents/local?publisher=SDU&extId=j-JV-2017-2";

            //Act
            var actual = DocumentUtility.IsProtectedContentUrl(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsProtectedContentUrl" for other url.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsProtectedContentUrlForOtherUrlTest()
        {
            //Arrange
            const string url = "https://www.wetten.nl/1.html";

            //Act
            var actual = DocumentUtility.IsProtectedContentUrl(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsProtectedContentUrl" with null value.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsProtectedContentUrlWithNullValueTest()
        {
            //Arrange
            const string url = null;

            //Act
            var actual = DocumentUtility.IsProtectedContentUrl(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsLocalContentUrl" method with local content url.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsLocalContentUrlTest()
        {
            //Arrange
            const string url = "http://www.legalintelligence.com/documents/local?publisher=SDU&extId=j-JV-2017-2";

            //Act
            var actual = DocumentUtility.IsLocalContentUrl(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsLocalContentUrl" method with other content url.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsLocalContentUrlWithOtherUrlTest()
        {
            //Arrange
            const string url = "https://wetten.overheid.nl/BWBR0001854#BoekEerste_TiteldeelVI_Artikel63";

            //Act
            var actual = DocumentUtility.IsLocalContentUrl(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsLocalContentUrl" with null value.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsLocalContentUrlWithNullValueTest()
        {
            //Arrange
            const string url = null;

            //Act
            var actual = DocumentUtility.IsLocalContentUrl(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsDigibiebContentUrl" method with digibieb content url.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsDigibiebContentUrlTest()
        {
            //Arrange
            const string url = "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013142341_Compendium_personen-%20en_familierecht_2018.pdf?Page=2";

            //Act
            var actual = DocumentUtility.IsDigibiebContentUrl(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsDigibiebContentUrl" method with other content url.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsDigibiebContentUrlWithOtherUrlTest()
        {
            //Arrange
            const string url = "http://www.legalintelligence.com/documents/local?publisher=SDU&extId=j-JV-2017-2";

            //Act
            var actual = DocumentUtility.IsDigibiebContentUrl(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsDigibiebContentUrl" with null value.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsDigibiebContentUrlWithNullValueTest()
        {
            //Arrange
            const string url = null;

            //Act
            var actual = DocumentUtility.IsDigibiebContentUrl(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsWebsiteInternalUrl".
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsWebsiteInternalUrlTest()
        {
            //Arrange
            const string url = "https://www.legalintelligence.com/documents?treesource=Handboek+Strafzaken";

            //Act
            var actual = DocumentUtility.IsWebsiteInternalUrl(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsWebsiteInternalUrl" with null url.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsWebsiteInternalUrlNullTest()
        {
            //Arrange
            const string url = null;

            //Act
            var actual = DocumentUtility.IsWebsiteInternalUrl(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsWebsiteInternalUrl" with external document.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsWebsiteInternalUrlWithExternalUrlTest()
        {
            //Arrange
            const string url = "http://www.internetconsultatie.nl/wetsvoorstelnlqf/reactie/1dfd3df2-5931-43cf-a024-7f14a7d56bba";

            //Act
            var actual = DocumentUtility.IsWebsiteInternalUrl(url);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetDocumentUrl".
        /// Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetDocumentUrlTest()
        {
            //Arrange
            const string id = "84262854";

            //Act
            var actual = DocumentUtility.GetDocumentUrl(id);

            //Assert
            Assert.AreEqual("documents/84262854", actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsValidDocumentMetadata" with null value.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsValidDocumentMetadataWithNullValueTest()
        {
            //Arrange
            const string value = null;
            const bool expected = true;

            //Act
            var actual = DocumentUtility.IsValidDocumentMetadata(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsValidDocumentMetadata".
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsValidDocumentMetadataTest()
        {
            //Arrange
            const string value = "Nederland";
            const bool expected = true;

            //Act
            var actual = DocumentUtility.IsValidDocumentMetadata(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsValidDocumentMetadata" with invalid value.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsValidDocumentMetadataWithInvalidValueTest()
        {
            //Arrange
            const string value = "Onbekend";
            const bool expected = false;

            //Act
            var actual = DocumentUtility.IsValidDocumentMetadata(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsValidDocumentMetadata" with zero.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void IsValidDocumentMetadataWithZeroTest()
        {
            //Arrange
            const string value = "0";
            const bool expected = false;

            //Act
            var actual = DocumentUtility.IsValidDocumentMetadata(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsProtectedContentUrl".
        /// Expectation: Result should be true. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [TestMethod]
        public void IsDigibiebUrlTest()
        {
            //Arrange
            const string url = "http://test.legalintelligence.com/documents/digibieb/Kluwer/OverH.J.Doedens";

            //Act
            var actual = DocumentUtility.IsProtectedContentUrl(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: When document type is source and to get the permalink of the given source but null or empty display code is passed.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetSourcePermalinkNullOrEmptyTest()
        {
            //Act
            var actual = DocumentUtility.GetSourcePermalink(string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When document type is source and to get the permalink of the given source with display code passed.
        /// Expectation: Result should not be null and return the permalink url.
        ///</summary>
        [TestMethod]
        public void GetSourcePermalinkTest()
        {
            //Arrange
            var sourceId = "source-134";

            //Act
            var actual = DocumentUtility.GetSourcePermalink(sourceId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("permalink?sourceId=source-134", actual);
        }

        /// <summary>
        /// Scenario: To get the url of the note but passes null or empty as UUID.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetDossierNoteUrlNullUuidTest()
        {
            //Arrange
            const string subSiteCode = "LI";

            //Act
            var actual = DocumentUtility.GetDossierNoteUrl(null, subSiteCode);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: To get the url of the note.
        /// Expectation: Result should not be null and returns url of the note.
        ///</summary>
        [TestMethod]
        public void GetDossierNoteUrlTest()
        {
            //Arrange
            const string noteUuid = "c0dadae1-cd28-4e89-b49d-06d6362db170";
            const string subSiteCode = "LI";

            //Act
            var actual = DocumentUtility.GetDossierNoteUrl(noteUuid, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("https://localhost/LIWeb/Permalink.aspx?dnid=c0dadae1-cd28-4e89-b49d-06d6362db170", actual);
        }

        /// <summary>
        /// Scenario: Test GetJurisdiction with null.
        /// Expectation: Result should be empty string.
        ///</summary>
        [TestMethod]
        public void GetJurisdictionNullTest()
        {
            //Act
            var actual = DocumentUtility.GetJurisdiction(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test verified document catalog url.
        /// Expectation: Result should be true.
        ///</summary>
        [TestMethod]
        public void IsCatalogUrlTest()
        {
            //Arrange
            const string url = "http://test.legalintelligence.com/catalogs/";

            //Act
            var actual = DocumentUtility.IsProtectedContentUrl(url);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsCatalogContentUrl" method with null value.
        /// Expectation: Result should be false.
        ///</summary>
        [TestMethod]
        public void IsCatalogUrlWithNullValueTest()
        {
            //Act
            var actual = DocumentUtility.IsCatalogContentUrl(null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test GetJurisdiction.
        /// Expectation: Result should be Nederland.
        ///</summary>
        [TestMethod]
        public void GetJurisdictionTest()
        {
            //Arrange 
            var jurisdictionHf = new List<string>
            {
                "0|010_Nederland",
                "1|010_Nederland|010_Rechtspraak",
                "2|010_Nederland|010_Rechtspraak|250_Eerste aanleg - enkelvoudig"
            };
            const string expectedValue = "Nederland";

            //Act
            var actual = DocumentUtility.GetJurisdiction(jurisdictionHf);

            //Assert
            Assert.AreEqual(expectedValue, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentType with null.
        /// Expectation: Result should be empty string.
        ///</summary>
        [TestMethod]
        public void GetDocumentTypeNullTest()
        {
            //Act
            var actual = DocumentUtility.GetDocumentType(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentType.
        /// Expectation: Result should be Rechtspraak.
        ///</summary>
        [TestMethod]
        public void GetDocumentTypeTest()
        {
            //Arrange 
            var jurisdictionHf = new List<string>
            {
                "0|010_Nederland",
                "1|010_Nederland|010_Rechtspraak",
                "2|010_Nederland|010_Rechtspraak|250_Eerste aanleg - enkelvoudig"
            };
            const string expectedValue = "Rechtspraak";

            //Act
            var actual = DocumentUtility.GetDocumentType(jurisdictionHf);

            //Assert
            Assert.AreEqual(expectedValue, actual);
        }

        /// <summary>
        /// Scenario: Test method "IsShowSecondaryTitle" determines whether to show secondary title when summary text and secondary title same.
        /// Expectation: Returns false.
        /// </summary>
        [TestMethod]
        public void IsShowSecondaryTitleFalseTest()
        {
            //Arrange
            const string secondaryTitle = "Aanneming van werk. Schadevordering i.v.m. gestelde gebreken. Opleverdatum. Bespreking van diverse gestelde gebreken in relatie tot tijdigheid klacht, tekortkoming en ingebrekestelling. Hoewel schadestaatprocedure is gevorderd, acht het hof het in beginsel wenselijk de schade zelf te begroten.Rolverwijzing. - Art. 6:89 BW, art. 7:750 BW.";
            const string summary = "Aanneming van werk. Schadevordering i.v.m. gestelde gebreken. Opleverdatum. Bespreking van diverse gestelde gebreken in relatie tot tijdigheid klacht, tekortkoming en ingebrekestelling. Hoewel schadestaatprocedure is gevorderd, acht het hof het in beginsel wenselijk de schade zelf te begroten.Rolverwijzing.art. 6:89 BW, art. 7:750 BW.";

            //Act
            var actual = DocumentUtility.IsShowSecondaryTitle(secondaryTitle, summary);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method "IsShowSecondaryTitle" determines whether to show secondary title when summary text and secondary title not same.
        /// Expectation: Returns true.
        /// </summary>
        [TestMethod]
        public void IsShowSecondaryTitleTest()
        {
            //Arrange
            const string secondaryTitle = "This method is to test whether summary and secondary title are same if same then returns false otherwise true";
            const string summary = "De Gemeentestem is het bestuursrechtelijk tijdschrift voor de gemeentelijke rechtspraktijk. Naast hoofdartikelen op het terrein van het gemeenterecht, het algemeen bestuursrecht en bestuursprocesrecht, het bijzonder bestuursrecht en het EG-recht, voor zover van belang voor de gedecentraliseerde overheden, publiceert de Gemeentestem actuele jurisprudentie op dit terrein voorzien van grondige noten.";

            //Act
            var actual = DocumentUtility.IsShowSecondaryTitle(secondaryTitle, summary);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method "IsShowSecondaryTitle" determines whether to show secondary title when summary text in null.
        /// Expectation: Returns response as false.
        /// </summary>
        [TestMethod]
        public void IsShowSecondaryTitleTestForCaseSensitive()
        {
            //Arrange
            const string secondaryTitle = "Bewijslast";
            const string summaryText = "bewijslast";

            //Act
            var actual = DocumentUtility.IsShowSecondaryTitle(secondaryTitle, summaryText);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method "IsShowSecondaryTitle" determines whether to show secondary title when summary text in null.
        /// Expectation: Returns true.
        /// </summary>
        [TestMethod]
        public void IsShowSecondaryTitleTestForNullSummaryText()
        {
            //Arrange
            const string secondaryTitle = "Bewijslast, Bewijslast";

            //Act
            var actual = DocumentUtility.IsShowSecondaryTitle(secondaryTitle, null);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method "IsShowSecondaryTitle" determines whether to show secondary title when secondary title in null.
        /// Expectation: Returns false.
        /// </summary>
        [TestMethod]
        public void IsShowSecondaryTitleTestForNullSecondaryTitle()
        {
            //Arrange
            const string summary = "Bewijslast, Bewijslast";

            //Act
            var actual = DocumentUtility.IsShowSecondaryTitle(null, summary);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method for showing secondary title with null value.
        /// Expectation: Returns false.
        /// </summary>
        [TestMethod]
        public void IsShowSecondaryTitleTestForNullValue()
        {
            //Act
            var actual = DocumentUtility.IsShowSecondaryTitle(null, null);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method "IsLocalFile" with null.
        /// Expectation: Returns false.
        /// </summary>
        [TestMethod]
        public void IsLocalFileWithNullTest()
        {
            //Act
            var actual = DocumentUtility.IsLocalFile(null);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method "IsLocalFile" with file://.
        /// Expectation: Returns true.
        /// </summary>
        [TestMethod]
        public void IsLocalFileWithLocalFileTest()
        {
            //Arrange
            const string url = "file:///C:/Users/a/Desktop/lic.txt";

            //Act
            var actual = DocumentUtility.IsLocalFile(url);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method "IsLocalFile" with URL.
        /// Expectation: Returns false.
        /// </summary>
        [TestMethod]
        public void IsLocalFileWithUrlTest()
        {
            //Arrange
            const string url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBZWB:2013:8307";

            //Act
            var actual = DocumentUtility.IsLocalFile(url);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method "GetExtension" with null.
        /// Expectation: Returns empty string.
        /// </summary>
        [TestMethod]
        public void GetExtensionWithNullTest()
        {
            //Act
            var actual = DocumentUtility.GetExtension(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method "GetExtension" with extension less URL.
        /// Expectation: Returns empty string.
        /// </summary>
        [TestMethod]
        public void GetExtensionWithExtensionLessUrlTest()
        {
            //Arrange
            const string url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBZWB:2013:8307";

            //Act
            var actual = DocumentUtility.GetExtension(url);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method "GetExtension" with PDF extension.
        /// Expectation: Returns pdf.
        /// </summary>
        [TestMethod]
        public void GetExtensionWithPdfExtensionTest()
        {
            //Arrange
            const string url = "https://www.acm.nl/sites/default/files/old_publication/bijlagen/10290_dupliek-edutel-xms-18-10-2011.pdf";

            //Act
            var actual = DocumentUtility.GetExtension(url);

            //Assert
            Assert.AreEqual("pdf", actual);
        }

        /// <summary>
        /// Scenario: Test method "GetExtension" with invalid path.
        /// Expectation: Returns empty string.
        /// </summary>
        [TestMethod]
        public void GetExtensionWithInvalidPathTest()
        {
            //Arrange
            const string url = "test";

            //Act
            var actual = DocumentUtility.GetExtension(url);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method "GetContentType" with null.
        /// Expectation: Returns empty string.
        /// </summary>
        [TestMethod]
        public void GetContentTypeWithNullTest()
        {
            //Act
            var actual = DocumentUtility.GetContentType(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method "GetContentType" with Exact match.
        /// Expectation: Returns application/pdf.
        /// </summary>
        [TestMethod]
        public void GetContentTypeWithExactMatchTest()
        {
            //Arrange
            const string contentType = "application/pdf";

            //Act
            var actual = DocumentUtility.GetContentType(contentType);
            
            //Assert
            Assert.AreEqual(ContentType.Pdf, actual);
        }

        /// <summary>
        /// Scenario: Test method "GetContentType" with partial match.
        /// Expectation: Returns text/html.
        /// </summary>
        [TestMethod]
        public void GetContentTypeWithPartialMatchTest()
        {
            //Arrange
            const string contentType = "text/html;charset=utf-8";

            //Act
            var actual = DocumentUtility.GetContentType(contentType);

            //Assert
            Assert.AreEqual(ContentType.Html, actual);
        }

        #endregion
    }
}
