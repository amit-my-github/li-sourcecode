using LI.AlertsSender.Common;
using LI.AlertsSender.Email;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.AlertsSender.Test.Email
{
    /// <summary>
    /// Non combined email constructor test class
    /// </summary>
    [TestClass]
    public class NonCombinedEmailConstructorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private NonCombinedEmailGenerator _target;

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
            _target = new NonCombinedEmailGenerator
            {
                SubSiteInformation = MockSubSiteInformation.Object,
                AlertSenderDocumentProvider = MockAlertSenderDocumentProvider.Object,
                DossierPermalink = MockDossierPermalink.Object,
                EmailHeader = MockEmailHeader.Object
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: This test method is for verifying HTML context of an email.
        /// Expectation: Email content should be same. 
        ///</summary>
        [TestMethod]
        public void ConstructNonCombinedEmailTest()
        {
            //Arrange
            var combinedAlertsDetails = new EmailBuilderParameters { AlertInfo = Common.TestData.BasicSearchInfo, UserInfo = Common.TestData.AppUserInfo };
            combinedAlertsDetails.ResultDocuments.AddRange(Common.TestData.ResultDocumentsForNonCombinedProcess);
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDossierNoteUuids(It.IsAny<List<long>>())).Returns(NoteUuids);

            //Act
            var actualEmailContent = _target.ConstructHtmlFromDocuments(combinedAlertsDetails, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualEmailContent);
            Assert.AreEqual(8, actualEmailContent.Count);
        }

        /// <summary>
        /// Scenario: This test method is for verifying HTML context of an email when total result mismatch with total documents.
        /// Expectation: Email content should be same. 
        ///</summary>
        [TestMethod]
        public void ConstructNonCombinedEmailWhenTotalResultMismatchTest()
        {
            //Arrange
            var combinedAlertsDetails = new EmailBuilderParameters { AlertInfo = Common.TestData.BasicSearchInfo, UserInfo = Common.TestData.AppUserInfo, TotalResult = 7 };
            combinedAlertsDetails.ResultDocuments.AddRange(Common.TestData.ResultDocumentsForNonCombinedProcess);
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDossierNoteUuids(It.IsAny<List<long>>())).Returns(NoteUuids);

            //Act
            var actualEmailContent = _target.ConstructHtmlFromDocuments(combinedAlertsDetails, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualEmailContent);
            Assert.AreEqual(8, actualEmailContent.Count);
            Assert.AreEqual("7 results found (6 results)", actualEmailContent[Placeholder.TotalResult]);
        }

        /// <summary>
        /// Scenario: This test method is for verifying HTML context of an email when single document.
        /// Expectation: Email content should be same. 
        ///</summary>
        [TestMethod]
        public void ConstructNonCombinedEmailWithSingleDocumentTest()
        {
            //Arrange
            var combinedAlertsDetails = new EmailBuilderParameters { AlertInfo = Common.TestData.BasicSearchInfo, UserInfo = Common.TestData.AppUserInfo, TotalResult = 1 };
            combinedAlertsDetails.ResultDocuments.Add(Common.TestData.ResultDocumentsForNonCombinedProcess.First());
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDossierNoteUuids(It.IsAny<List<long>>())).Returns(NoteUuids);

            //Act
            var actualEmailContent = _target.ConstructHtmlFromDocuments(combinedAlertsDetails, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualEmailContent);
            Assert.AreEqual(8, actualEmailContent.Count);
            Assert.AreEqual("1 result found", actualEmailContent[Placeholder.TotalResult]);
        }

        /// <summary>
        /// Scenario: This test method is for verifying HTML context of an email when frequency is weekly.
        /// Expectation: Email content should be same. 
        ///</summary>
        [TestMethod]
        public void ConstructNonCombinedEmailWeeklyTest()
        {
            //Arrange
            var combinedAlertsDetails = new EmailBuilderParameters { AlertInfo = BasicSearchInfoWeeklyAlert, UserInfo = Common.TestData.AppUserInfo };
            combinedAlertsDetails.ResultDocuments.AddRange(Common.TestData.ResultDocumentsForNonCombinedProcess);
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDossierNoteUuids(It.IsAny<List<long>>())).Returns(NoteUuids);

            //Act
            var actualEmailContent = _target.ConstructHtmlFromDocuments(combinedAlertsDetails, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualEmailContent);
            Assert.AreEqual(8, actualEmailContent.Count);
            Assert.AreEqual("Weekly alert", actualEmailContent[Placeholder.AlertFrequency]);
        }

        /// <summary>
        /// Scenario: This test method is for verifying HTML context of an email when no frequency set.
        /// Expectation: Email content should be same. 
        ///</summary>
        [TestMethod]
        public void ConstructNonCombinedEmailWithoutAlertFrequencyTest()
        {
            //Arrange
            var combinedAlertsDetails = new EmailBuilderParameters { AlertInfo = BasicSearchInfoWithoutFrequency, UserInfo = Common.TestData.AppUserInfo };
            combinedAlertsDetails.ResultDocuments.AddRange(Common.TestData.ResultDocumentsForNonCombinedProcess);
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDossierNoteUuids(It.IsAny<List<long>>())).Returns(NoteUuids);

            //Act
            var actualEmailContent = _target.ConstructHtmlFromDocuments(combinedAlertsDetails, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualEmailContent);
            Assert.AreEqual(8, actualEmailContent.Count);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actualEmailContent[Placeholder.AlertFrequency]));
        }

        /// <summary>
        /// Scenario: This test method is for verifying HTML context of dossier type alert email.
        /// Expectation: Email content should be same. 
        ///</summary>
        [TestMethod]
        public void ConstructNonCombinedEmailForDossierAlertTest()
        {
            //Arrange            
            var nonCombinedAlertsDetails = new EmailBuilderParameters { AlertInfo = DossierSearchInfo, UserInfo = Common.TestData.AppUserInfo };
            var documents = DossierResultDocument;
            var dossierSearchInformationForAttachedNotes = new DossierSearchInformation();
            dossierSearchInformationForAttachedNotes.AttachedNotes.Add(new DossierNote { Id = 2, Subtitle = "This is attach not sub-title" });
            documents.Last().DossierSearchInformation = dossierSearchInformationForAttachedNotes;
            nonCombinedAlertsDetails.ResultDocuments.AddRange(documents);
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDossierNoteUuids(It.IsAny<List<long>>())).Returns(NoteUuids);
            MockDossierPermalink.SetupSequence(x => x.GetDossierNotePermalink(It.IsAny<string>())).Returns(@"https://localhost/LIWeb/permalink?dnid=b421793e-5e5a-4d66-9afc-84d727b883dc").Returns(@"https://localhost/LIWeb/permalink?dnid=63fbdf15-8d59-441a-b17b-a8d4976d72d7");
            MockAlertSenderDocumentProvider.Setup(x => x.GetSubDossierName(It.IsAny<long>())).Returns("Sub-Dossier-1");
            string expectedResultBody = GetDossierAlertResultContent();

            //Act
            var actualEmailContent = _target.ConstructHtmlFromDocuments(nonCombinedAlertsDetails, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualEmailContent);
            Assert.AreEqual(8, actualEmailContent.Count);
            Assert.AreEqual(expectedResultBody, actualEmailContent[Placeholder.Results]);
        }

        /// <summary>
        /// Scenario: This test method is for verifying HTML context of an email.
        /// Expectation: Email content should be same. 
        ///</summary>
        [TestMethod]
        public void ConstructNonCombinedEmailTestForLibraryAlert()
        {
            //Arrange
            var combinedAlertsDetails = new EmailBuilderParameters { AlertInfo = LibraryAlertInfo, UserInfo = AppUserInfo };
            combinedAlertsDetails.ResultDocuments.AddRange(ResultDocumentsForNonCombinedProcess);
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            MockAlertSenderDocumentProvider.Setup(x => x.GetDossierNoteUuids(It.IsAny<List<long>>())).Returns(NoteUuids);

            //Act
            var actualEmailContent = _target.ConstructHtmlFromDocuments(combinedAlertsDetails, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualEmailContent);
            Assert.AreEqual(8, actualEmailContent.Count);
        }

        /// <summary>
        /// Scenario: This test method is for verifying HTML context of an email.
        /// Expectation: Email content should be same. 
        ///</summary>
        [TestMethod]
        public void ConstructNonCombinedEmailSourceAndCatalogAlertTest()
        {
            //Arrange
            var emailBuilderParameters = new EmailBuilderParameters { AlertInfo = SourceAndCatalogAlertInfo, UserInfo = AppUserInfo };
            emailBuilderParameters.ResultDocuments.AddRange(SourceAndCatalogResultDocuments);
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            var expectedResultHtmlContent = @"<tr><td><table><thead></thead><tbody><tr><td align=""left"" valign=""top""><img src=""https://localhost/LIWeb/thumbnail?id=8132542&amp;docType=SOURCE"" style=""float:left;overflow: hidden;max-width:70px;"" width=""65"" height=""85""></td><td align=""left"" valign=""top"" width=""1px""><span></span></td><td align=""left"" valign=""top""><h3 style=""margin:0px""><a href=""https://localhost/LIWeb/&amp;alertId=1"" style=""font-size:12px;font-family:Arial, Helvetica, sans-serif;color:#333333;text-decoration:none;font-weight:bold"">Bron: Loonheffingen - druk: 16 - 2022</a></h3><p style=""font-size:12px;font-family:Arial, Helvetica, sans-serif;color:#333333;line-height:20px;margin:0px""><span>Boeken - Wolters Kluwer - Jentink, L.C.E.; Taouil, K.; Verploegh, H.C.; Douma, S.C.W.; Heithuis, E.J.W.; Smit, D.S.; Smit de, R.C.</span></p></td></tr></tbody></table></td></tr><tr><td style=""height:20px;font-size:0px;line-height:0px;valign:top""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr><tr><td><table><thead></thead><tbody><tr><td align=""left"" valign=""top""><img src=""https://localhost/LIWeb/thumbnail?isbn=9898989898&amp;docType=SOURCE"" style=""float:left;overflow: hidden;max-width:70px;"" width=""65"" height=""85""></td><td align=""left"" valign=""top"" width=""1px""><span></span></td><td align=""left"" valign=""top""><h3 style=""margin:0px""><a href=""https://localhost/LIWeb/&amp;alertId=1"" style=""font-size:12px;font-family:Arial, Helvetica, sans-serif;color:#333333;text-decoration:none;font-weight:bold"">Bron: </a></h3><p style=""font-size:12px;font-family:Arial, Helvetica, sans-serif;color:#333333;line-height:20px;margin:0px""><span>Boeken - Wolters Kluwer - Elzinga, D.J.</span></p></td></tr></tbody></table></td></tr><tr><td style=""height:20px;font-size:0px;line-height:0px;valign:top""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr><tr><td><table><thead></thead><tbody><tr><td align=""left"" valign=""top""><img src=""https://localhost/LIWeb/thumbnail?id=8132543&amp;docType=CATALOG"" style=""float:left;overflow: hidden;max-width:70px;"" width=""65"" height=""85""></td><td align=""left"" valign=""top"" width=""1px""><span></span></td><td align=""left"" valign=""top""><h3 style=""margin:0px""><a href=""https://localhost/LIWeb/&amp;alertId=1"" style=""font-size:12px;font-family:Arial, Helvetica, sans-serif;color:#333333;text-decoration:none;font-weight:bold""></a></h3><p style=""font-size:12px;font-family:Arial, Helvetica, sans-serif;color:#333333;line-height:20px;margin:0px""><span>Boeken, Intern - BJu - Schwenzer, I.</span></p></td></tr></tbody></table></td></tr><tr><td style=""height:20px;font-size:0px;line-height:0px;valign:top""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr>";

            //Act
            var actualTemplatePlaceholder = _target.ConstructHtmlFromDocuments(emailBuilderParameters, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actualTemplatePlaceholder);
            Assert.AreEqual(8, actualTemplatePlaceholder.Count);
            Assert.IsTrue(actualTemplatePlaceholder.Any(x => string.Equals(Placeholder.Results, x.Key, StringComparison.Ordinal)));
            Assert.AreEqual(expectedResultHtmlContent, actualTemplatePlaceholder[Placeholder.Results]);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the collection of note UUID.
        /// </summary>
        /// <value>
        /// The collection of note UUID.
        /// </value>
        private static Dictionary<long, string> NoteUuids
        {
            get
            {
                var response = new Dictionary<long, string>
                {
                    {1,"b421793e-5e5a-4d66-9afc-84d727b883dc"},
                    {2,"63fbdf15-8d59-441a-b17b-a8d4976d72d7"}
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the library alert information.
        /// </summary>
        /// <value>
        /// The library alert information.
        /// </value>
        private static Alert LibraryAlertInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 1,
                    UserId = 1,
                    Name = "LibraryAlert-Test",
                    CompanyId = 2,
                    DateCreated = new DateTime(2021, 3, 3, 16, 21, 04),
                    Email = "test@user.comx",
                    SearchType = SearchType.Library,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation(),
                    IsExternalPreSelectionProfileUsed = false,
                    PastPreSelectionProfileData = string.Empty,
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = "D",
                    SiteId = 1
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the source and catalog alert information.
        /// </summary>
        /// <value>
        /// The source and catalog alert information.
        /// </value>
        private static Alert SourceAndCatalogAlertInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 1,
                    UserId = 1,
                    Name = "Source-And-Catalog-Alert-Test",
                    CompanyId = 2,
                    DateCreated = new DateTime(2021, 3, 3, 16, 21, 04),
                    Email = "test@user.comx",
                    SearchType = SearchType.SourceAndCatalog,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation(),
                    IsExternalPreSelectionProfileUsed = false,
                    PastPreSelectionProfileData = string.Empty,
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = "D",
                    SiteId = 1
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        private static AppUserDTO AppUserInfo
        {
            get
            {
                var appUserInfo = new AppUserDTO
                {
                    UserID = 11810,
                    FullName = "Yesha Shah",
                    Email = "test@user.comx",
                    CompID = 1
                };
                return appUserInfo;
            }
        }

        /// <summary>
        /// Gets the search result documents.
        /// </summary>
        /// <value>
        /// The search result documents.
        /// </value>
        private static List<Model.BusinessModel.SearchV2.Document> ResultDocumentsForNonCombinedProcess => new List<Model.BusinessModel.SearchV2.Document>
        {
            new Model.BusinessModel.SearchV2.Document {Id = "1", Title = "Handboek Handel met voorwetenschap - druk: 1 - 2018", Authors = new List<string>{"Lamp, R.M.I., Nelemans, M., Hart 't, F.M.A., Busch, D., Serière de, V.P.G."}, Isbn = "9789013150803", Publisher = "Kluwer", BookPrice = 99, Summary = "Handel in voorwetenschap is verboden - maar waarom eigenlijk? Wat is de exacte definitie van het begrip ‘voorwetenschap’? Wanneer wordt ‘gebruik’ gemaakt van voorwetenschap? Wat is precies ‘eigen voorwetenschap’? En onder welke omstandigheden mag voo[...]", Sources = new List<string>{"Handboek Handel met voorwetenschap - druk: 1 - 2018"} },
            new Model.BusinessModel.SearchV2.Document {Id = "2", Title = "De door de Ondernemingskamer benoemde tijdelijk beheerder van aandelen - druk: 1 - 2020", Authors = new List<string>{"Emden van, E.L.A."}, Isbn = "9789493199125", Publisher = "Ars Aequi", BookPrice = 19, Summary = "De Ondernemingskamer van het hof Amsterdam kan een tijdelijk Beheerder van aandelen benoemen. Veel aspecten van deze rechtsfiguur zijn nog niet geheel duidelijk, omdat de wet noch de jurisprudentie hierover voldoende uitsluitsel geeft. Dit boek beoog[...]", Sources = new List<string>{ "De door de Ondernemingskamer benoemde tijdelijk beheerder van aandelen - druk: 1 - 2020" } }
        };

        /// <summary>
        /// Gets the search result documents.
        /// </summary>
        /// <value>
        /// The search result documents.
        /// </value>
        private static List<Model.BusinessModel.SearchV2.Document> SourceAndCatalogResultDocuments => new List<Model.BusinessModel.SearchV2.Document>
        {
            new Model.BusinessModel.SearchV2.Document { Id = "8132542", DisplayTitle = "Loonheffingen - druk: 16 - 2022", DisplaySubtitle = "Boeken - Wolters Kluwer - Jentink, L.C.E.; Taouil, K.; Verploegh, H.C.; Douma, S.C.W.; Heithuis, E.J.W.; Smit, D.S.; Smit de, R.C.", ResultDocumentType = ResultDocumentType.Source },
            new Model.BusinessModel.SearchV2.Document { Id = "8132543", Isbn = "9898989898", Title = "Naar nieuwe vormen van decentraal bestuur - druk: 1 - 2022", DisplaySubtitle = "Boeken - Wolters Kluwer - Elzinga, D.J.", ResultDocumentType = ResultDocumentType.Source },
            new Model.BusinessModel.SearchV2.Document { Id = "8132543", Title = "Catalog - LI Bibliotheekcatalogus Legal Intelligence", DisplaySubtitle = "Boeken, Intern - BJu - Schwenzer, I.", ResultDocumentType = ResultDocumentType.Catalog }
        };

        /// <summary>
        /// Gets the content of the dossier alert result.
        /// </summary>
        /// <returns>Return dossier alert result content</returns>
        private static string GetDossierAlertResultContent()
        {
            return @"<tr><td valign=""top"" width=""5%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left;font-weight:bold"">1</td><td valign=""top"" width=""95%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left""><a href=""https://localhost/LIWeb/permalink?dnid=b421793e-5e5a-4d66-9afc-84d727b883dc"" style=""font-size:12px;color:#333333;text-decoration:none;font-weight:bold""></a><br>Wet - Veiligheid en Justitie - 15-7-2003 - Wetten.nl - Wet toezicht en geschillenbeslechting collectieve beheersorganisaties auteurs- en naburige rechten<br></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr><tr><td valign=""top"" width=""5%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left;font-weight:bold"">2</td><td valign=""top"" width=""95%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left""><a href=""https://localhost/LIWeb/&amp;alertId=7586"" style=""font-size:12px;color:#333333;text-decoration:none;font-weight:bold""></a><br>Frequentiebeleid; Brief regering; Antwoorden op vragen commissie inzake laagvermogen middengolf, overdracht hoogvermogen middengolf 1008 en herverdeling kavel B05 (FM Randstad) - (Onopgemaakt)<br></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr><tr><td valign=""top"" width=""5%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left;font-weight:bold"">3</td><td valign=""top"" width=""95%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left""><a href=""https://localhost/LIWeb/&amp;alertId=7586"" style=""font-size:12px;color:#333333;text-decoration:none;font-weight:bold""></a><br>Onvoorwaardelijk ontslag medewerkster belastingdienst na onjuiste aanvulling aangiften IH over een reeks van jaren door echtgenoot; van eiseres wordt geen fiscale kennis verlangd maar wel een hoge graad van zorgvuldigheid; eiseres had zich over aangiften kunnen laten in formeren; geen sprake geweest van alledaagse financi&#235;le (en fiscale) transacties; beroep ongegrond.<br></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr><tr><td valign=""top"" width=""5%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left;font-weight:bold"">4</td><td valign=""top"" width=""95%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left""><a href=""https://localhost/LIWeb/&amp;alertId=7586"" style=""font-size:12px;color:#333333;text-decoration:none;font-weight:bold""></a><br>Algemene regels inzake het elektronisch verkeer in het publieke domein en inzake de generieke digitale infrastructuur (Wet digitale overheid); Verslag (initiatief)wetsvoorstel (nader); Nader verslag - (Onopgemaakt)<br></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr><tr><td valign=""top"" width=""5%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left;font-weight:bold"">5</td><td valign=""top"" width=""95%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left""><a href=""https://localhost/LIWeb/&amp;alertId=7586"" style=""font-size:12px;color:#333333;text-decoration:none;font-weight:bold"">Bron: Loonheffingen - druk: 16 - 2022</a><br>Boeken - Wolters Kluwer - Jentink, L.C.E.; Taouil, K.; Verploegh, H.C.; Douma, S.C.W.; Heithuis, E.J.W.; Smit, D.S.; Smit de, R.C.<br></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr><tr><td valign=""top"" width=""5%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left;font-weight:bold"">6</td><td valign=""top"" width=""95%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left""><a href=""https://localhost/LIWeb/&amp;alertId=7586"" style=""font-size:12px;color:#333333;text-decoration:none;font-weight:bold""></a><br>Vaststelling van de begrotingsstaten van Koninkrijksrelaties (IV) en het BES-fonds (H) voor het jaar 2019; Brief regering; Planningsbrief 2019 - (Onopgemaakt)<br></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr><tr><td valign=""top"" width=""5%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left;font-weight:bold"">7</td><td valign=""top"" width=""95%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;color:#333333;text-align:left""><a href=""https://localhost/LIWeb/&amp;alertId=7586"" style=""font-size:12px;color:#333333;text-decoration:none;font-weight:bold""></a><br>Uitgavenummer - ARO/2019/000005 - 20190625 - Tijdschriften - Kluwer<br><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0""><thead></thead><tbody><tr><td valign=""top"" width=""5%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;text-align:left;color:#333333""></td><td valign=""top"" width=""95%"" style=""font-family:Arial, Helvetica, sans-serif;font-size:12px;line-height:19px;text-align:left;color:#333333;padding-bottom:10px""><a href=""https://localhost/LIWeb/permalink?dnid=63fbdf15-8d59-441a-b17b-a8d4976d72d7"" style=""font-size:12px;color:#333333;text-decoration:none;font-weight:bold;target:_blank""></a><br>This is attach not sub-title</td></tr></tbody></table></td></tr><tr><td valign=""top"" height=""20"" style=""height:20px;font-size:0;line-height:0""><img src=""https://localhost/LIWeb/Content/Images/spacer.gif"" align=""top"" width=""1"" height=""20"" alt="""" border=""0"" style=""display:block""></td></tr>";
        }

        /// <summary>
        /// Gets the search result documents.
        /// </summary>
        /// <value>
        /// The search result documents.
        /// </value>
        private static List<Model.BusinessModel.SearchV2.Document> DossierResultDocument => new List<Model.BusinessModel.SearchV2.Document>
        {
            new Model.BusinessModel.SearchV2.Document {Id = "7675130", Title = "Wet toezicht en geschillenbeslechting collectieve beheersorganisaties auteurs- en naburige rechten - Bijlage [Vervallen per 26-11-2016]", DisplaySubtitle = "Wet - Veiligheid en Justitie - 15-7-2003 - Wetten.nl - Wet toezicht en geschillenbeslechting collectieve beheersorganisaties auteurs- en naburige rechten", DossierSearchInformation = new DossierSearchInformation { NoteId = 1 }},
            new Model.BusinessModel.SearchV2.Document {Id = "7650291", Title = "24095, nr. 460 - Kamerstukken - Brief - Tweede Kamer - 24-1-2019", DisplaySubtitle = "Frequentiebeleid; Brief regering; Antwoorden op vragen commissie inzake laagvermogen middengolf, overdracht hoogvermogen middengolf 1008 en herverdeling kavel B05 (FM Randstad) - (Onopgemaakt)"},
            new Model.BusinessModel.SearchV2.Document {Id = "7668685", Title = "ECLI:NL:RBOVE:2019:316 - Rechtbank Overijssel - 30-1-2019", DisplaySubtitle = "Onvoorwaardelijk ontslag medewerkster belastingdienst na onjuiste aanvulling aangiften IH over een reeks van jaren door echtgenoot; van eiseres wordt geen fiscale kennis verlangd maar wel een hoge graad van zorgvuldigheid; eiseres had zich over aangiften kunnen laten in formeren; geen sprake geweest van alledaagse financiële (en fiscale) transacties; beroep ongegrond."},
            new Model.BusinessModel.SearchV2.Document {Id = "7663982", Title = "34972, nr. 8 - Kamerstukken - Verslag - Tweede Kamer - 6-2-2019", DisplaySubtitle = "Algemene regels inzake het elektronisch verkeer in het publieke domein en inzake de generieke digitale infrastructuur (Wet digitale overheid); Verslag (initiatief)wetsvoorstel (nader); Nader verslag - (Onopgemaakt)"},
            new Model.BusinessModel.SearchV2.Document { Id = "8132542", DisplayTitle = "Loonheffingen - druk: 16 - 2022", DisplaySubtitle = "Boeken - Wolters Kluwer - Jentink, L.C.E.; Taouil, K.; Verploegh, H.C.; Douma, S.C.W.; Heithuis, E.J.W.; Smit, D.S.; Smit de, R.C.", ResultDocumentType = ResultDocumentType.Source },
            new Model.BusinessModel.SearchV2.Document {Id = "7664221", Title = "35000-IV, nr. 38 - Kamerstukken - Brief - Tweede Kamer - 5-2-2019", DisplaySubtitle = "Vaststelling van de begrotingsstaten van Koninkrijksrelaties (IV) en het BES-fonds (H) voor het jaar 2019; Brief regering; Planningsbrief 2019 - (Onopgemaakt)"},
            new Model.BusinessModel.SearchV2.Document {Id = "7664221", Title = "Actuele Rechtspraak Ondernemingspraktijk (ARO)", DisplaySubtitle = "Uitgavenummer - ARO/2019/000005 - 20190625 - Tijdschriften - Kluwer", DocumentType = DossierDocumentType.Source}
        };

        /// <summary>
        /// Gets the dossier search information.
        /// </summary>
        /// <value>
        /// The dossier search information.
        /// </value>
        private static Alert DossierSearchInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 7586,
                    UserId = 11810,
                    Name = "Alert-MVC-DR-WithSubDossier",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 12, 27, 15, 27, 2),
                    Email = "amit.gupta@gatewaynintec.com",
                    SearchType = SearchType.Dossier,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { DossierId = 538, Breadcrumb = "Alle resultaten > Nederland/Rechtspraak", SubDossierId = 223 },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = SubSiteCode.LegalIntelligence,
                    Frequency = "N"
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the basic search information weekly alert.
        /// </summary>
        /// <value>
        /// The basic search information weekly alert.
        /// </value>
        private static Alert BasicSearchInfoWeeklyAlert
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 7423,
                    UserId = 11810,
                    Name = "Alert-20122014-MVC-1",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 12, 20, 16, 21, 43),
                    Email = "amit.gupta@gatewaynintec.com",
                    SearchType = SearchType.Basic,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "Source:(\"AB\" OR \"Eerste Kamer \\- Stenografische Verslagen\" OR \"NTFR\" OR \"Overheid.nl\" OR \"Parlando\" OR \"Pensioen Actief\" OR \"Rijksoverheid.nl\" OR \"Statengeneraaldigitaal.nl\" OR \"VN\")" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { SearchText = "recht", SortBy = "score", Breadcrumb = "Alle resultaten > Persoonlijke filters : only meta filter > 2010-heden, 2000-2009, 1990-1999, 1980-1989, <1980, AB, Eerste Kamer - Stenografische Verslagen, NTFR, Overheid.nl, Parlando, Pensioen Actief, Rijksoverheid.nl, Statengeneraaldigitaal.nl, VN" },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = AlertFrequency.Weekly,
                    SiteId = 1
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the basic search information without any alert frequency.
        /// </summary>
        /// <value>
        /// The basic search information without any alert frequency.
        /// </value>
        private static Alert BasicSearchInfoWithoutFrequency
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 7423,
                    UserId = 11810,
                    Name = "Alert-20122014-MVC-1",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 12, 20, 16, 21, 43),
                    Email = "amit.gupta@gatewaynintec.com",
                    SearchType = SearchType.Basic,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "Source:(\"AB\" OR \"Eerste Kamer \\- Stenografische Verslagen\" OR \"NTFR\" OR \"Overheid.nl\" OR \"Parlando\" OR \"Pensioen Actief\" OR \"Rijksoverheid.nl\" OR \"Statengeneraaldigitaal.nl\" OR \"VN\")" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new Model.BusinessModel.Awareness.AlertSearchInformation { SearchText = "recht", SortBy = "score", Breadcrumb = "Alle resultaten > Persoonlijke filters : only meta filter > 2010-heden, 2000-2009, 1990-1999, 1980-1989, <1980, AB, Eerste Kamer - Stenografische Verslagen, NTFR, Overheid.nl, Parlando, Pensioen Actief, Rijksoverheid.nl, Statengeneraaldigitaal.nl, VN" },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    SiteId = 1
                };
                return alertInfo;
            }
        }

        #endregion
    }
}
