using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Content.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Internal content XML generator test class
    /// </summary>    
    [TestClass]
    public class InternalContentXmlGeneratorTest : TestBase
    {
       
        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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

        #region Test Methods

        /// <summary>
        /// Scenario: Generate XML when request is invalid.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GenerateWithInvalidRequestTest()
        {
            //Act
            var actual = InternalContentXmlGenerator.Generate(null);

            //Assert
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual));
        }

        /// <summary>
        /// Scenario: Generate XML from the internal content meta-data with search number relationship.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Content.Data.InternalContentXmlRequest.set_Text(System.String)")]
        [TestMethod]
        public void GenerateWithSearchNumberRelationshipTest()
        {
            //Arrange
            var uniqueId = "6d7657f6-37de-4795-accf-f295536877b6";
            var request = new InternalContentXmlRequest
            {
                CompanyId = 729,
                CompanyName = "MS Company",
                UserId = 114907,
                UserEmailAddress = "manish.solanki@thegatewaycorp.comx",
                Action = CrabActionType.Upload,
                UniqueId = uniqueId,
                Title = "Internal content document",
                DocumentType = "Vaan",
                Topic = "Arbeidsrecht",
                PublicationDate = new DateTime(2023, 04, 19),
                EnactmentDate = new DateTime(2023, 04, 09),
                Text = "This is internal content detail information",
                SearchNumber = "ECLI:NL:HR:2021:1803",
                Institution = "Hogg Raad",
                FileLocation = $"https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/{uniqueId}.pdf"
            };
            request.AccessCode = AccessCodeProvider.GetInternalContentAccessCode(request.CompanyId, SubSiteCode.LegalIntelligence);
            request.Authors.AddRange(new List<string> { "Aa Meijer van der, J.M.", "Acar, V.T.", "Adam, A." });
            request.LawAreas.AddRange(new List<string> { "Algemeen", "Arbeids/Sociaal Recht", "Internationaal Privaatrecht/IPR" });
            request.Keywords.AddRange(new List<string> { "Arbeids", "Sociaal", "Recht" });
            var expectedXmlContent = @"<?xml version=""1.0"" encoding=""utf-8""?><Batch><Record><CompanyID><![CDATA[729]]></CompanyID><UserID><![CDATA[114907]]></UserID><CompanyName><![CDATA[MS Company]]></CompanyName><UserEmail><![CDATA[manish.solanki@thegatewaycorp.comx]]></UserEmail><Action><![CDATA[upload]]></Action><AccessCode><![CDATA[Internal_729_NW]]></AccessCode><UUID><![CDATA[6d7657f6-37de-4795-accf-f295536877b6]]></UUID><DocumentTitle><![CDATA[Internal content document]]></DocumentTitle><DocumentType><![CDATA[Vaan]]></DocumentType><DocumentSubType><![CDATA[Arbeidsrecht]]></DocumentSubType><PublicationDate><![CDATA[20230419]]></PublicationDate><EnactmentDate><![CDATA[20230409]]></EnactmentDate><Authors><Author><![CDATA[Aa Meijer van der, J.M.]]></Author><Author><![CDATA[Acar, V.T.]]></Author><Author><![CDATA[Adam, A.]]></Author></Authors><LawAreas><LawArea><![CDATA[Algemeen]]></LawArea><LawArea><![CDATA[Arbeids/Sociaal Recht]]></LawArea><LawArea><![CDATA[Internationaal Privaatrecht/IPR]]></LawArea></LawAreas><Keywords><Keyword><![CDATA[Arbeids]]></Keyword><Keyword><![CDATA[Sociaal]]></Keyword><Keyword><![CDATA[Recht]]></Keyword></Keywords><SearchTerms><![CDATA[This is internal content detail information]]></SearchTerms><Lawname /><ECLI><![CDATA[ECLI:NL:HR:2021:1803]]></ECLI><IssuingInstitution><![CDATA[Hogg Raad]]></IssuingInstitution><FileLocation><![CDATA[https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/6d7657f6-37de-4795-accf-f295536877b6.pdf]]></FileLocation></Record></Batch>";

            //Act
            var actual = InternalContentXmlGenerator.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedXmlContent, actual);
        }

        /// <summary>
        /// Scenario: Generate XML from the internal content meta-data with law relationship.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Content.Data.InternalContentXmlRequest.set_Text(System.String)")]
        [TestMethod]
        public void GenerateWithLawRelationshipTest()
        {
            //Arrange
            var uniqueId = "c9d7fef8-1d9f-4835-b3ed-40ffc6bae2eb";
            var request = new InternalContentXmlRequest
            {
                CompanyId = 729,
                CompanyName = "MS Company",
                UserId = 114907,
                UserEmailAddress = "manish.solanki@thegatewaycorp.comx",
                Action = CrabActionType.Upload,
                UniqueId = uniqueId,
                Title = "Internal content document",
                DocumentType = "Vaan",
                Topic = "Arbeidsrecht",
                PublicationDate = new DateTime(2023,04,19),
                EnactmentDate = new DateTime(2023, 04, 09),
                Text = "This is internal content detail information",
                LawName = "Regeling aanwijzing rechtspersoon belast met de inning en de verdeling van de vergoeding, ex artikelen 16c Auteurswet en 10, onderdeel e, Wet op de naburige rechten",
                FileLocation = $"https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/{uniqueId}.pdf"
            };
            request.AccessCode = AccessCodeProvider.GetInternalContentAccessCode(request.CompanyId, SubSiteCode.LegalIntelligence);
            request.Authors.AddRange(new List<string> { "Aa Meijer van der, J.M.", "Acar, V.T.", "Adam, A." });
            request.LawAreas.AddRange(new List<string> { "Algemeen", "Arbeids/Sociaal Recht", "Internationaal Privaatrecht/IPR" });
            request.Keywords.AddRange(new List<string> { "Arbeids", "Sociaal", "Recht" });
            var expectedXmlContent = @"<?xml version=""1.0"" encoding=""utf-8""?><Batch><Record><CompanyID><![CDATA[729]]></CompanyID><UserID><![CDATA[114907]]></UserID><CompanyName><![CDATA[MS Company]]></CompanyName><UserEmail><![CDATA[manish.solanki@thegatewaycorp.comx]]></UserEmail><Action><![CDATA[upload]]></Action><AccessCode><![CDATA[Internal_729_NW]]></AccessCode><UUID><![CDATA[c9d7fef8-1d9f-4835-b3ed-40ffc6bae2eb]]></UUID><DocumentTitle><![CDATA[Internal content document]]></DocumentTitle><DocumentType><![CDATA[Vaan]]></DocumentType><DocumentSubType><![CDATA[Arbeidsrecht]]></DocumentSubType><PublicationDate><![CDATA[20230419]]></PublicationDate><EnactmentDate><![CDATA[20230409]]></EnactmentDate><Authors><Author><![CDATA[Aa Meijer van der, J.M.]]></Author><Author><![CDATA[Acar, V.T.]]></Author><Author><![CDATA[Adam, A.]]></Author></Authors><LawAreas><LawArea><![CDATA[Algemeen]]></LawArea><LawArea><![CDATA[Arbeids/Sociaal Recht]]></LawArea><LawArea><![CDATA[Internationaal Privaatrecht/IPR]]></LawArea></LawAreas><Keywords><Keyword><![CDATA[Arbeids]]></Keyword><Keyword><![CDATA[Sociaal]]></Keyword><Keyword><![CDATA[Recht]]></Keyword></Keywords><SearchTerms><![CDATA[This is internal content detail information]]></SearchTerms><Lawname><![CDATA[Regeling aanwijzing rechtspersoon belast met de inning en de verdeling van de vergoeding, ex artikelen 16c Auteurswet en 10, onderdeel e, Wet op de naburige rechten]]></Lawname><ECLI /><IssuingInstitution /><FileLocation><![CDATA[https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/c9d7fef8-1d9f-4835-b3ed-40ffc6bae2eb.pdf]]></FileLocation></Record></Batch>";

            //Act
            var actual = InternalContentXmlGenerator.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedXmlContent, actual);
        }

        /// <summary>
        /// Scenario: Generate XML from the internal content meta-data with search number relationship.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Content.Data.InternalContentXmlRequest.set_Text(System.String)")]
        [TestMethod]
        public void GenerateWhenUpdatePerformedTest()
        {
            //Arrange
            var request = new InternalContentXmlRequest
            {
                CompanyId = 729,
                CompanyName = "MS Company",
                UserId = 114907,
                DocumentId = "1142563",
                UserEmailAddress = "manish.solanki@thegatewaycorp.comx",
                Action = CrabActionType.Update,
                UniqueId = "2d7eefbc-731e-4992-bf96-f18aa5750301",
                Title = "Internal content document",
                DocumentType = "Vaan",
                Topic = "Arbeidsrecht",
                PublicationDate = new DateTime(2023, 04, 19),
                EnactmentDate = new DateTime(2023, 04, 09),
                Text = "This is internal content detail information",
                SearchNumber = "ECLI:NL:HR:2021:1803",
                Institution = "Hogg Raad"
            };
            request.AccessCode = AccessCodeProvider.GetInternalContentAccessCode(request.CompanyId, SubSiteCode.LegalIntelligence);
            request.Authors.AddRange(new List<string> { "Aa Meijer van der, J.M.", "Acar, V.T.", "Adam, A." });
            request.LawAreas.AddRange(new List<string> { "Algemeen", "Arbeids/Sociaal Recht", "Internationaal Privaatrecht/IPR" });
            request.Keywords.AddRange(new List<string> { "Arbeids", "Sociaal", "Recht" });
            var expectedXmlContent = @"<?xml version=""1.0"" encoding=""utf-8""?><Batch><Record><CompanyID><![CDATA[729]]></CompanyID><UserID><![CDATA[114907]]></UserID><CompanyName><![CDATA[MS Company]]></CompanyName><UserEmail><![CDATA[manish.solanki@thegatewaycorp.comx]]></UserEmail><Action><![CDATA[update]]></Action><AccessCode><![CDATA[Internal_729_NW]]></AccessCode><UUID><![CDATA[2d7eefbc-731e-4992-bf96-f18aa5750301]]></UUID><DocumentID><![CDATA[1142563]]></DocumentID><DocumentTitle><![CDATA[Internal content document]]></DocumentTitle><DocumentType><![CDATA[Vaan]]></DocumentType><DocumentSubType><![CDATA[Arbeidsrecht]]></DocumentSubType><PublicationDate><![CDATA[20230419]]></PublicationDate><EnactmentDate><![CDATA[20230409]]></EnactmentDate><Authors><Author><![CDATA[Aa Meijer van der, J.M.]]></Author><Author><![CDATA[Acar, V.T.]]></Author><Author><![CDATA[Adam, A.]]></Author></Authors><LawAreas><LawArea><![CDATA[Algemeen]]></LawArea><LawArea><![CDATA[Arbeids/Sociaal Recht]]></LawArea><LawArea><![CDATA[Internationaal Privaatrecht/IPR]]></LawArea></LawAreas><Keywords><Keyword><![CDATA[Arbeids]]></Keyword><Keyword><![CDATA[Sociaal]]></Keyword><Keyword><![CDATA[Recht]]></Keyword></Keywords><SearchTerms><![CDATA[This is internal content detail information]]></SearchTerms><Lawname /><ECLI><![CDATA[ECLI:NL:HR:2021:1803]]></ECLI><IssuingInstitution><![CDATA[Hogg Raad]]></IssuingInstitution><FileLocation /></Record></Batch>";

            //Act
            var actual = InternalContentXmlGenerator.Generate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedXmlContent, actual);
        }

        #endregion

    }
}
