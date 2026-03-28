using LI.Web.Core.Configuration;
using Rhino.Mocks;

namespace LI.Web.Test.TestConfiguration.Configuration
{
    /// <summary>
    /// Application setting class
    /// </summary>
    public static class AppSetting
    {
        #region Methods

        /// <summary>
        /// Gets the mock.
        /// </summary>
        /// <returns>
        /// Returns application setting manager mock object
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static LI.Configuration.Web.IAppSettingManager GetMock()
        {
            var mockAppSettingManager = MockRepository.GenerateMock<LI.Configuration.Web.IAppSettingManager>();
            AppSettingManager.SetAppSettingManager(mockAppSettingManager);
            SetDefaultSetting(mockAppSettingManager);
            return mockAppSettingManager;
        }

        /// <summary>
        /// Sets the default setting.
        /// </summary>
        /// <param name="mockAppSettingManager">The mock application setting manager.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static void SetDefaultSetting(LI.Configuration.Web.IAppSettingManager mockAppSettingManager)
        {
            mockAppSettingManager.Expect(x => x.GetKeyInternal("WebsiteBaseAddress", "")).Return("https://localhost/LIWeb/");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("ViewLogToken", "")).Return("test");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SubSiteCodeForUrlRouting", "")).Return("(TI|PI)");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SelfServiceActivationLinkValidityPeriod", 7)).Return(7);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("InErrorResource", "")).Return("{WebBaseUrl}/AppError?type=ssologinerror");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("PingFederateSpUrl", "")).Return("{PfBaseUrl}");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("AgentConfigFile", "")).Return("{AgentConfigFile}");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("UpdateUserActivityAfterMinutes", 15)).Return(15);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("ExpiryCacheToken", "")).Return("test");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("MaxDossOverviewRemarksLen", 200)).Return(200);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("IncreaseCharMaxLengthBy", 4)).Return(4);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("PingFederateIdPBaseUrl", "")).Return("https://192.168.0.242:9031");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SourcePreviewTitleMaxLength", 20)).Return(20);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("AlertPreviewSharedInfoMaxLength", 20)).Return(20);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("UnsafeCharacters", string.Empty)).Return(">|<");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("DocumentPreviewSummaryLength1", 200)).Return(200);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SocialLinkedinPostURL", "")).Return(@"http://www.linkedin.com/shareArticle?mini=true;url={url}&amp;title={text}");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SocialTwitterPostURL", "")).Return(@"https://twitter.com/intent/tweet?url={url};text={text}");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SocialFacebookPostURL", "")).Return(@"https://www.facebook.com/dialog/feed?app_id=369765153071433;link={url};description={text};redirect_uri=https%3a%2f%2flocalhost%2fLIWeb%2faccesstoken%2ffacebookfeedback");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SocialLinkedinTextMaxLen", "")).Return("242");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SocialTwitterTextMaxLen", "")).Return("115");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("SocialFacebookTextMaxLen", "")).Return("500");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("InputValidationRegex", string.Empty)).Return("<(a|script|iframe)[^<]*>");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("MaxYearForReporting", 11)).Return(11);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("CrabUrlUnsafeCharacters", string.Empty)).Return(@"/:&:?:\");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("DossierAndTagDisplayLength", 25)).Return(25);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("DossierAndTagDisplayLinkLimit", 3)).Return(3);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("AnnotationEnabled", false)).Return(true);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("DateFields", string.Empty)).Return("DatePublication,DateEnactment,DateAdd,PublicationDateYear,IssueYear,PublicationYearGroup");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("PdftronPassword", string.Empty)).Return("test");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("LibraryBookContentUploadPath", string.Empty)).Return(@"D:\MISC\LibraryBookContent\");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("CatalogDocumentTypes", string.Empty)).Return("Blogs#Boeken#Commentaar#Modellen#Naslagwerken#Nieuwsbrieven#Overheidspublicaties#Tijdschriften#Tools#Websites");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("CatalogMaterialTypes", string.Empty)).Return("Advies / brief#Adreslijst#Boek#Brochure#Cursusmateriaal#CD Rom#Bundel#Dissertatie of Proefschrift#e-boek#Woordenboek#Website#Jaarverslag#Jurisprudentie#Kantoororganisatie#Rede#Literatuur / juridisch artikel#Losbladige#Memo / diverse info#Nieuwsbrief#Krant#Overeenkomst, model#Overeenkomst, voorbeeld#Tijdschrift#Pre advies#Processtuk, model#Processtuk, voorbeeld#Rolreglement / wetgeving / formulier#Naslagwerk#Syllabus#Scriptie#Jaarboek");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("LibraryCatalogCoverImagePath", string.Empty)).Return(@"D:\MISC\LibraryCatalogCoverImage\");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("ForceHttps", false)).Return(true);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("LibraryCatalogMaterialValuesToDisableCheckInCheckout", string.Empty)).Return("Losbladige#Krant#Tijdschrift#Loose-leaf#Newspaper#Periodical");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("LibraryCatalogPlaceValuesToDisableCheckInCheckout", string.Empty)).Return("Digital#Digitaal");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("InfoPanelValues", string.Empty)).Return("nl-NL@OTHERS:1#nl-NL@SEARCH:2#nl-NL@PERSONALHOMEPAGE:3#nl-NL@SOURCES:4#nl-NL@ALERT:5#nl-NL@DOSSIERS:6#nl-NL@TECHNICAL:7#nl-NL@ADMIN:8#nl-NL@COMPREHENSIVESEARCH:9#en-US@OTHERS:10#en-US@SEARCH:11#en-US@PERSONALHOMEPAGE:12#en-US@SOURCES:13#en-US@ALERT:14#en-US@DOSSIERS:15#en-US@TECHNICAL:16#en-US@ADMIN:17#en-US@COMPREHENSIVESEARCH:18");
            mockAppSettingManager.Expect(x => x.GetKeyInternal("CitationExtractionMaximumFileSize", 5)).Return(5);
            mockAppSettingManager.Expect(x => x.GetKeyInternal("HighlightFromEmailEnabled", false)).Return(true);

        }

        #endregion
    }
}
