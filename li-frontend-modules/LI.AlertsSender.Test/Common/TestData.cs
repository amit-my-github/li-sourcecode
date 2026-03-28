using LI.AlertsSender.Common;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.AlertsSender.Test.Common
{
    /// <summary>
    /// Test data class
    /// </summary>
    public static class TestData
    {

        /// <summary>
        /// Gets the site details.
        /// </summary>
        /// <value>
        /// The site details.
        /// </value>
        public static List<Model.BusinessModel.SubSite.SubSiteInformation> SiteDetails
        {
            get
            {
                var siteInformation = new List<Model.BusinessModel.SubSite.SubSiteInformation>
                    {
                        new Model.BusinessModel.SubSite.SubSiteInformation
                            {
                                Id = 1,
                                Name = "Legal Intelligence",
                                Code = "LI",
                                DefaultTheme = "Red",
                                IsDefault = true
                            },
                        new Model.BusinessModel.SubSite.SubSiteInformation
                            {
                                Id = 1,
                                Name = "Legal Intelligence",
                                Code = "LI",
                                DefaultTheme = "Red",
                                IsDefault = true
                            },
                        new Model.BusinessModel.SubSite.SubSiteInformation
                            {
                                Id = 1,
                                Name = "Legal Intelligence",
                                Code = "LI",
                                DefaultTheme = "Red",
                                IsDefault = true
                            }
                    };
                return siteInformation;
            }
        }

        /// <summary>
        /// Gets the basic search information.
        /// </summary>
        /// <value>
        /// The basic search information.
        /// </value>
        public static Alert BasicSearchInfo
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
                    SearchInfo = new AlertSearchInformation { SearchText = "recht", SortBy = "score", Breadcrumb = "Alle resultaten > Persoonlijke filters : only meta filter > 2010-heden, 2000-2009, 1990-1999, 1980-1989, <1980, AB, Eerste Kamer - Stenografische Verslagen, NTFR, Overheid.nl, Parlando, Pensioen Actief, Rijksoverheid.nl, Statengeneraaldigitaal.nl, VN" },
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
        public static SiteInformationDTO SiteInformation
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        public static AppUserDTO AppUserInfo
        {
            get
            {
                var appUserInfo = new AppUserDTO
                {
                    UserID = 11810,
                    FullName = "Amit Gupta",
                    Email = "amit.gupta@gatewaynintec.com",
                    CompID = 2,
                };
                return appUserInfo;
            }
        }

        /// <summary>
        /// Gets the combined alert.
        /// </summary>
        /// <value>
        /// The combined alert.
        /// </value>
        public static List<CombinedAlertInfo> CombinedAlertItems
        {
            get
            {
                var combinedAlertInfo = new List<CombinedAlertInfo>
                    {
                        new CombinedAlertInfo
                            {
                                UserId = 11810,
                                UserName = "Amit Gupta",
                                EmailAddress ="amit.gupta@gatewaynintec.com",
                                AlertId=7501,
                                AlertName ="A1-Dossier-MVC",
                                AlertType ="N",
                                SearchType =SearchType.Dossier,
                                NumberOfResults =1,
                                IsSeparateCc =false,
                                Remarks =string.Empty,
                                NoAlertToOwner=false,
                                Source ="Blog - Dirkzwager Legal knowledge portal",
                                SubSiteId = 1,
                                IssueNumber = string.Empty,
                                SubSiteCode = SubSiteCode.LegalIntelligence
                            },
                            new CombinedAlertInfo
                            {
                                UserId = 11062,
                                UserName = "hardik",
                                EmailAddress ="hardik.kasundra@gatewaynintec.com",
                                AlertId=5726,
                                AlertName ="test-perbron-alert",
                                AlertType ="N",
                                SearchType =SearchType.DocumentBrowserWithBron,
                                NumberOfResults =5,
                                IsSeparateCc =false,
                                Remarks =string.Empty,
                                NoAlertToOwner=false,
                                Source ="Europese Unie",
                                SubSiteId = 1,
                                IssueNumber = string.Empty,
                                SubSiteCode =SubSiteCode.LegalIntelligence
                            },
                             new CombinedAlertInfo
                            {
                                UserId = 11062,
                                UserName = "hardik",
                                EmailAddress ="hardik.kasundra@gatewaynintec.com",
                                AlertId=8124,
                                AlertName ="nieuw attendering",
                                AlertType ="N",
                                SearchType =SearchType.Dossier,
                                NumberOfResults =5,
                                IsSeparateCc =true,
                                Remarks ="Dossier Alert",
                                NoAlertToOwner=false,
                                Source ="Overheid.nl",
                                SubSiteId = 1,
                                IssueNumber = string.Empty,
                                SubSiteCode =SubSiteCode.LegalIntelligence
                            },
                             new CombinedAlertInfo
                            {
                                UserId = 11062,
                                UserName = "hardik",
                                EmailAddress ="hardik.kasundra@gatewaynintec.com",
                                AlertId=8124,
                                AlertName ="alert pb multiple source",
                                AlertType ="N",
                                SearchType =SearchType.DocumentBrowserWithBron,
                                NumberOfResults =5,
                                IsSeparateCc =true,
                                Remarks ="DocumentBrowserWithBron",
                                NoAlertToOwner=false,
                                Source ="Overheid.nl",
                                SubSiteId = 1,
                                IssueNumber = string.Empty,
                                SubSiteCode =SubSiteCode.LegalIntelligence
                            }
                    };
                return combinedAlertInfo;
            }
        }

        /// <summary>
        /// Gets the search result documents.
        /// </summary>
        /// <value>
        /// The search result documents.
        /// </value>
        public static List<Model.BusinessModel.SearchV2.Document> SearchResultDocuments => new List<Model.BusinessModel.SearchV2.Document> {
            new Model.BusinessModel.SearchV2.Document { Id = "7675130" },
            new Model.BusinessModel.SearchV2.Document { Id = "7650291" },
            new Model.BusinessModel.SearchV2.Document { Id = "7668685" },
            new Model.BusinessModel.SearchV2.Document { Id = "7663982" },
            new Model.BusinessModel.SearchV2.Document { Id = "7664221"}
        };

        /// <summary>
        /// Gets the dossier search information.
        /// </summary>
        /// <value>
        /// The dossier search information.
        /// </value>
        public static Alert DossierSearchInfo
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
                    SearchInfo = new AlertSearchInformation { DossierId = 538, Breadcrumb = "Alle resultaten > Nederland/Rechtspraak" },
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
        /// Gets the source information.
        /// </summary>
        /// <value>
        /// The source information.
        /// </value>
        public static Alert SourceInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 8109,
                    UserId = 11810,
                    Name = "alert pb multiple source",
                    CompanyId = 2,
                    DateCreated = new DateTime(2015, 04, 18, 14, 17, 04),
                    Email = "hardik.kasundra@gatewaynintec.com",
                    SearchType = SearchType.DocumentBrowserWithBron,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = null,
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new AlertSearchInformation { SourceSelectedNodes = "1064" },
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = "N"
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        public static List<PublicationTitleDTO> PublicationTitle
        {
            get
            {
                return new List<PublicationTitleDTO> {
                    new PublicationTitleDTO { Name = "Ned. Jurisprudentie",Displaycode = "NJ"},
                    new PublicationTitleDTO { Name = "BNB" ,Displaycode = "BNB"},
                    new PublicationTitleDTO { Name = "NJ Feitenrechtspraak",Displaycode = "NJF"} ,
                    new PublicationTitleDTO { Name = "Blog - Dirkzwager Legal knowledge portal",Displaycode = "Blog - Dirkzwager Legal knowledge portal"} ,
                    new PublicationTitleDTO { Name = "Overheid.nl",Displaycode = "Overheid.nl"},
                    new PublicationTitleDTO { Name = "Recht.nl",Displaycode = "Recht.nl"},
                    new PublicationTitleDTO { Name = "Rechtspraak.nl",Displaycode = "Rechtspraak.nl"},
                    new PublicationTitleDTO { Name = "SDU Nieuws",Displaycode = "SDU Nieuws"},
                    new PublicationTitleDTO { Name = "Tekst & Commentaar",Displaycode = "Tekst & Commentaar"}
                };
            }
        }

        /// <summary>
        /// Gets the comprehensive search information.
        /// </summary>
        /// <value>
        /// The comprehensive search information.
        /// </value>
        public static Alert ComprehensiveSearchInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 8021,
                    UserId = 11062,
                    Name = "Alert-MVC-CS-SR-3",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 12, 29, 13, 21, 13),
                    Email = "amit.gupta@gatewaynintec.com",
                    SearchType = SearchType.Comprehensive,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = null,
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new AlertSearchInformation { AuthorText = "author", SearchText = "Recht", SortBy = "score", IsExtended = false, NotText = "india", TitleText = "Recht" },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = "D"
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the current content information.
        /// </summary>
        /// <value>
        /// The current content information.
        /// </value>
        public static Alert CurrentContentInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 8103,
                    UserId = 11810,
                    Name = "Alert-CurrentContent",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 01, 01, 11, 07, 41),
                    Email = "hardik.kasundra@gatewaynintec.com",
                    SearchType = SearchType.CurrentContent,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = null,
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new AlertSearchInformation { PublicationId = "1045", SortBy = "SearchNumber desc" },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null,
                    MarkDeleted = false,
                    SiteCode = "LI",
                    Frequency = "D"
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the search result documents.
        /// </summary>
        /// <value>
        /// The search result documents.
        /// </value>
        public static List<Model.BusinessModel.SearchV2.Document> ResultDocumentsForNonCombinedProcess => new List<Model.BusinessModel.SearchV2.Document>
        {
            new Model.BusinessModel.SearchV2.Document {Id = "7675130", Title = "Wet toezicht en geschillenbeslechting collectieve beheersorganisaties auteurs- en naburige rechten - Bijlage [Vervallen per 26-11-2016]", DisplaySubtitle = "Wet - Veiligheid en Justitie - 15-7-2003 - Wetten.nl - Wet toezicht en geschillenbeslechting collectieve beheersorganisaties auteurs- en naburige rechten"},
            new Model.BusinessModel.SearchV2.Document {Id = "7650291", Title = "24095, nr. 460 - Kamerstukken - Brief - Tweede Kamer - 24-1-2019", DisplaySubtitle = "Frequentiebeleid; Brief regering; Antwoorden op vragen commissie inzake laagvermogen middengolf, overdracht hoogvermogen middengolf 1008 en herverdeling kavel B05 (FM Randstad) - (Onopgemaakt)"},
            new Model.BusinessModel.SearchV2.Document {Id = "7668685", Title = "ECLI:NL:RBOVE:2019:316 - Rechtbank Overijssel - 30-1-2019", DisplaySubtitle = "Onvoorwaardelijk ontslag medewerkster belastingdienst na onjuiste aanvulling aangiften IH over een reeks van jaren door echtgenoot; van eiseres wordt geen fiscale kennis verlangd maar wel een hoge graad van zorgvuldigheid; eiseres had zich over aangiften kunnen laten in formeren; geen sprake geweest van alledaagse financiële (en fiscale) transacties; beroep ongegrond."},
            new Model.BusinessModel.SearchV2.Document {Id = "7663982", Title = "34972, nr. 8 - Kamerstukken - Verslag - Tweede Kamer - 6-2-2019", DisplaySubtitle = "Algemene regels inzake het elektronisch verkeer in het publieke domein en inzake de generieke digitale infrastructuur (Wet digitale overheid); Verslag (initiatief)wetsvoorstel (nader); Nader verslag - (Onopgemaakt)"},
            new Model.BusinessModel.SearchV2.Document {Id = "7664221", Title = "35000-IV, nr. 38 - Kamerstukken - Brief - Tweede Kamer - 5-2-2019", DisplaySubtitle = "Vaststelling van de begrotingsstaten van Koninkrijksrelaties (IV) en het BES-fonds (H) voor het jaar 2019; Brief regering; Planningsbrief 2019 - (Onopgemaakt)"},
            new Model.BusinessModel.SearchV2.Document {Id = "7664221", Title = "Actuele Rechtspraak Ondernemingspraktijk (ARO)", DisplaySubtitle = "Uitgavenummer - ARO/2019/000005 - 20190625 - Tijdschriften - Kluwer", DocumentType = DossierDocumentType.Source}
        };
    }
}
