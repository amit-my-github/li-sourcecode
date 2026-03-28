using LI.BusinessLayer.Library;
using LI.BusinessLayer.Library.Request;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library catalog XML generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryCatalogXmlGeneratorTest : TestBase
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
        /// Scenario: Test Generates method.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange
            var request = new LibraryCatalogUploadRequest
            {
                CatalogId = 11,
                CompanyId =2,
                UserId = 111,
                CompanyName = "LI",
                UserEmail = "li@li.comx",
                Action = LibraryCatalogOperation.Add,
                AccessCode = "LICATALOG_2_NW",
                UniqueId = "08d3ddbf-eac5-4e2e-946e-bc061ef0d42e",
                Title = "Fiscaal Memo juli 2019",
                DocumentType = "Boek",
                PublicationDate = new DateTime(2019,12,30),
                Url = "https://test.legalintelligence.com/catalogs/11",
                Edition = "1",
                Isbn = "9789013154931",
                Publisher = "Kluwer",
                Summary = "This is test.",
                SeriesName = "Fiscaal Series",
                PublicationNumber = "P01001",
                IssueYear = 2020,
                SearchTerms = "Tjeenk Willink; Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950",
                FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf",
                BookCode = "101; 102"
            };
            request.Authors.Add("drs. T. de Bondt");
            request.Keywords.Add("Fiscaal");
            request.LawAreas.AddRange(new List<string> { "Belastingrecht", "Arbeidsrecht" });
            request.Topics.Add("BTW");
            const string expected = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Records><Record><UploadBatchID><![CDATA[11]]></UploadBatchID><CompanyID><![CDATA[2]]></CompanyID><UserID><![CDATA[111]]></UserID><CompanyName><![CDATA[LI]]></CompanyName><UserEmail><![CDATA[li@li.comx]]></UserEmail><Action><![CDATA[add]]></Action><AccessCode><![CDATA[LICATALOG_2_NW]]></AccessCode><UUID><![CDATA[08d3ddbf-eac5-4e2e-946e-bc061ef0d42e]]></UUID><Title><![CDATA[Fiscaal Memo juli 2019]]></Title><DocumentType><![CDATA[Boek]]></DocumentType><SourceType><![CDATA[INTERNAL]]></SourceType><PublicationDate><![CDATA[20191230]]></PublicationDate><EnactmentDate /><URL><![CDATA[https://test.legalintelligence.com/catalogs/11]]></URL><Authors><Author><![CDATA[drs. T. de Bondt]]></Author></Authors><Edition><![CDATA[1]]></Edition><ISBN><![CDATA[9789013154931]]></ISBN><Publisher><![CDATA[Kluwer]]></Publisher><Summary><![CDATA[This is test.]]></Summary><Serie><![CDATA[Fiscaal Series]]></Serie><IssueYear><![CDATA[2020]]></IssueYear><PublicationNumber><![CDATA[P01001]]></PublicationNumber><Keywords><Keyword><![CDATA[Fiscaal]]></Keyword></Keywords><LawAreas><LawArea><![CDATA[Belastingrecht]]></LawArea><LawArea><![CDATA[Arbeidsrecht]]></LawArea></LawAreas><Topics><Topic><![CDATA[BTW]]></Topic></Topics><SearchTerms><![CDATA[Tjeenk Willink; Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950]]></SearchTerms><FileLocation><![CDATA[https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf]]></FileLocation><BookCode><![CDATA[101; 102]]></BookCode></Record></Records></Batch>";

            //Act
            var actual = LibraryCatalogXmlGenerator.Generate(request);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Generates method with document id.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GenerateWithDocumentIdTest()
        {
            //Arrange
            var request = new LibraryCatalogUploadRequest
            {
                CatalogId = 11,
                CompanyId = 2,
                UserId = 111,
                CompanyName = "LI",
                UserEmail = "li@li.comx",
                Action = LibraryCatalogOperation.Update,
                AccessCode = "LICATALOG_2_NW",
                DocumentId = "435363543",
                UniqueId = "08d3ddbf-eac5-4e2e-946e-bc061ef0d42e",
                Title = "Fiscaal Memo juli 2019",
                DocumentType = "Boek",
                PublicationDate = new DateTime(2019, 12, 30),
                Url = "https://test.legalintelligence.com/catalogs/11",
                Publisher = "Kluwer",
                Summary = "This is test.",
                SeriesName = "Fiscaal Series",
                PublicationNumber = "P01001",
                IssueYear = 2020,
                SearchTerms = "Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950"
            };
            request.Keywords.AddRange(new List<string>{ "Fiscaal" , "Memo"});
            request.LawAreas.AddRange(new List<string> { "Belastingrecht", "Arbeidsrecht" });
            const string expected = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Records><Record><UploadBatchID><![CDATA[11]]></UploadBatchID><CompanyID><![CDATA[2]]></CompanyID><UserID><![CDATA[111]]></UserID><CompanyName><![CDATA[LI]]></CompanyName><UserEmail><![CDATA[li@li.comx]]></UserEmail><Action><![CDATA[update]]></Action><AccessCode><![CDATA[LICATALOG_2_NW]]></AccessCode><UUID><![CDATA[08d3ddbf-eac5-4e2e-946e-bc061ef0d42e]]></UUID><DocumentID><![CDATA[435363543]]></DocumentID><Title><![CDATA[Fiscaal Memo juli 2019]]></Title><DocumentType><![CDATA[Boek]]></DocumentType><SourceType><![CDATA[INTERNAL]]></SourceType><PublicationDate><![CDATA[20191230]]></PublicationDate><EnactmentDate /><URL><![CDATA[https://test.legalintelligence.com/catalogs/11]]></URL><Authors /><Edition /><ISBN /><Publisher><![CDATA[Kluwer]]></Publisher><Summary><![CDATA[This is test.]]></Summary><Serie><![CDATA[Fiscaal Series]]></Serie><IssueYear><![CDATA[2020]]></IssueYear><PublicationNumber><![CDATA[P01001]]></PublicationNumber><Keywords><Keyword><![CDATA[Fiscaal]]></Keyword><Keyword><![CDATA[Memo]]></Keyword></Keywords><LawAreas><LawArea><![CDATA[Belastingrecht]]></LawArea><LawArea><![CDATA[Arbeidsrecht]]></LawArea></LawAreas><Topics /><SearchTerms><![CDATA[Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950]]></SearchTerms><FileLocation /><BookCode /></Record></Records></Batch>";

            //Act
            var actual = LibraryCatalogXmlGenerator.Generate(request);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Generates method with Series name, issue year, publication number and keywords are null.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GenerateWithNullFieldsTest()
        {
            //Arrange
            var request = new LibraryCatalogUploadRequest
            {
                CatalogId = 11,
                CompanyId = 2,
                UserId = 111,
                CompanyName = "LI",
                UserEmail = "li@li.comx",
                Action = LibraryCatalogOperation.Update,
                AccessCode = "LICATALOG_2_NW",
                DocumentId = "435363543",
                UniqueId = "08d3ddbf-eac5-4e2e-946e-bc061ef0d42e",
                Title = "Fiscaal Memo juli 2019",
                DocumentType = "Boek",
                PublicationDate = new DateTime(2019, 12, 30),
                Url = "https://test.legalintelligence.com/catalogs/11",
                Publisher = "Kluwer",
                Summary = "This is test."
            };
            const string expected = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Batch><Records><Record><UploadBatchID><![CDATA[11]]></UploadBatchID><CompanyID><![CDATA[2]]></CompanyID><UserID><![CDATA[111]]></UserID><CompanyName><![CDATA[LI]]></CompanyName><UserEmail><![CDATA[li@li.comx]]></UserEmail><Action><![CDATA[update]]></Action><AccessCode><![CDATA[LICATALOG_2_NW]]></AccessCode><UUID><![CDATA[08d3ddbf-eac5-4e2e-946e-bc061ef0d42e]]></UUID><DocumentID><![CDATA[435363543]]></DocumentID><Title><![CDATA[Fiscaal Memo juli 2019]]></Title><DocumentType><![CDATA[Boek]]></DocumentType><SourceType><![CDATA[INTERNAL]]></SourceType><PublicationDate><![CDATA[20191230]]></PublicationDate><EnactmentDate /><URL><![CDATA[https://test.legalintelligence.com/catalogs/11]]></URL><Authors /><Edition /><ISBN /><Publisher><![CDATA[Kluwer]]></Publisher><Summary><![CDATA[This is test.]]></Summary><Serie /><IssueYear /><PublicationNumber /><Keywords /><LawAreas /><Topics /><SearchTerms /><FileLocation /><BookCode /></Record></Records></Batch>";

            //Act
            var actual = LibraryCatalogXmlGenerator.Generate(request);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Generates method with null request.
        /// Expectation: Result should be empty string.
        /// </summary>
        [TestMethod]
        public void GenerateWithNullRequestTest()
        {
            //Act
            var actual = LibraryCatalogXmlGenerator.Generate(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        #endregion
    }
}