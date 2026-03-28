using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.AlertsSelector.Test.Common
{
    /// <summary>
    /// Test data class
    /// </summary>
    public static class TestData
    {
        #region Common Properties

        /// <summary>
        /// Gets the search result documents.
        /// </summary>
        /// <value>
        /// The search result documents.
        /// </value>
        public static ICollection<Model.BusinessModel.SearchV2.Document> SearchResultDocuments
        {
            get
            {
                return new List<Model.BusinessModel.SearchV2.Document> {
                    new Model.BusinessModel.SearchV2.Document { Id = "7675130",Timestamp = new DateTime(2014,09,04,06,26,30)}, new Model.BusinessModel.SearchV2.Document { Id = "7650291",Timestamp = new DateTime(2014,09,04,06,26,31) },
                    new Model.BusinessModel.SearchV2.Document { Id = "7668685" ,Timestamp = new DateTime(2015,09,04,06,26,32)}, new Model.BusinessModel.SearchV2.Document { Id = "7663982" ,Timestamp = new DateTime(2015,08,04,06,26,33)},
                    new Model.BusinessModel.SearchV2.Document { Id = "7664221",Timestamp = new DateTime(2014,07,04,06,26,34)}
                };
            }
        }

        /// <summary>
        /// Gets the duplicate documents.
        /// </summary>
        /// <value>
        /// The duplicate documents.
        /// </value>
        public static ICollection<Model.BusinessModel.SearchV2.Document> DuplicateDocuments
        {
            get
            {
                return new List<Model.BusinessModel.SearchV2.Document> {
                    new Model.BusinessModel.SearchV2.Document { Id = "7675130" ,Timestamp = new DateTime(2014,09,04,06,26,30)}, new Model.BusinessModel.SearchV2.Document { Id = "7650291" ,Timestamp = new DateTime(2014,09,04,06,26,31)},
                };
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
        /// Gets the sites.
        /// </summary>
        /// <value>
        /// The sites.
        /// </value>
        public static List<Model.BusinessModel.SubSite.SubSiteInformation> Sites
        {
            get
            {
                var sites = new List<Model.BusinessModel.SubSite.SubSiteInformation>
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
                                Id = 2,
                                Name = "Tax Intelligence",
                                Code = "TI",
                                DefaultTheme = "TaxIntelligence",
                                IsDefault = false
                            },
                        new Model.BusinessModel.SubSite.SubSiteInformation
                            {
                                Id = 3,
                                Name = "PublicIntelligence",
                                Code = "PI",
                                DefaultTheme = "PublicIntelligence",
                                IsDefault = false
                            }
                    };
                return sites;
            }
        }

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public static Model.BusinessModel.SubSite.SubSiteInformation SubSiteInformation
        {
            get
            {
                var siteInfo = new Model.BusinessModel.SubSite.SubSiteInformation
                {
                    Id = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        #endregion

        #region BasicSearch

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
                    SearchType = Core.Common.Constants.SearchType.Basic,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = new List<string> { "Source:(\"AB\" OR \"Eerste Kamer \\- Stenografische Verslagen\" OR \"NTFR\" OR \"Overheid.nl\" OR \"Parlando\" OR \"Pensioen Actief\" OR \"Rijksoverheid.nl\" OR \"Statengeneraaldigitaal.nl\" OR \"VN\")" },
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new AlertSearchInformation { SearchText = "recht", SortBy = "score", Breadcrumb = "Alle resultaten > Persoonlijke filters : only meta filter > 2010-heden, 2000-2009, 1990-1999, 1980-1989, <1980, AB, Eerste Kamer - Stenografische Verslagen, NTFR, Overheid.nl, Parlando, Pensioen Actief, Rijksoverheid.nl, Statengeneraaldigitaal.nl, VN" },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null
                };
                return alertInfo;
            }
        }

        #endregion

        #region DossierSearch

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
                var dossierInfo = new Alert
                {
                    AlertId = 8569,
                    UserId = 113885,
                    Name = "Collection-Alert-1",
                    CompanyId = 545,
                    DateCreated = new DateTime(2010, 01, 01, 11, 56, 27),
                    Email = "user2@Reg-Comp-1.comx",
                    SearchType = Core.Common.Constants.SearchType.Dossier,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = null,
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new AlertSearchInformation { Breadcrumb = "Alle dossiers > Collection-1", DossierId = 2612 },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                };
                return dossierInfo;
            }

        }

        #endregion

        #region SourceSearch

        /// <summary>
        /// Gets the source search information.
        /// </summary>
        /// <value>
        /// The source search information.
        /// </value>
        public static Alert SourceSearchInfo
        {
            get
            {
                var alertInfo = new Alert
                {
                    AlertId = 7429,
                    UserId = 114907,
                    Name = "Alert-20122014-MVC-1",
                    CompanyId = 2,
                    DateCreated = new DateTime(2014, 12, 20, 16, 21, 43),
                    Email = "manish.solanki@abc.com",
                    SearchType = Core.Common.Constants.SearchType.DocumentBrowserWithBron,
                    IsExternalPreSelectionProfileUsed = false,
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new AlertSearchInformation { SourceSelectedNodes = "1" },
                    CopyTo = string.Empty,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null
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
                    SearchType = Core.Common.Constants.SearchType.CurrentContent,
                    IsExternalPreSelectionProfileUsed = false,
                    FilterQueriesItem = null,
                    PastPreSelectionProfileData = string.Empty,
                    SearchInfo = new AlertSearchInformation { PublicationId = "1045", SortBy = "SearchNumber desc" },
                    CopyTo = null,
                    NoAlertToOwner = false,
                    CriteriaModifiedOn = null,
                    DateModified = null
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the alert for process.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchInfo">The search information.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns alert data
        /// </returns>
        public static DataTable GetAlertForProcess(int userId, string searchInfo, string searchType)
        {
            var alert = new DataTable { TableName = "Alert", Locale = CultureInfo.InvariantCulture };
            alert.Columns.Add("ID", typeof(int));
            alert.Columns.Add("UserId", typeof(int));
            alert.Columns.Add("Name", typeof(string));
            alert.Columns.Add("Email", typeof(string));
            alert.Columns.Add("SearchInfo", typeof(string));
            alert.Columns.Add("SearchType", typeof(string));
            alert.Columns.Add("IsExtendedSearch", typeof(bool));
            alert.Columns.Add("SearchFilter", typeof(string));
            alert.Columns.Add("FilterQueries", typeof(string));
            alert.Columns.Add("CopyTo", typeof(string));
            alert.Columns.Add("remarks", typeof(string));
            alert.Columns.Add("CompID", typeof(int));
            alert.Columns.Add("PastPreselectionProfileData", typeof(string));
            alert.Columns.Add("IsExternalPreSelectionProfileUsed", typeof(bool));
            alert.Columns.Add("NoAlertToOwner", typeof(bool));
            alert.Columns.Add("Frequency", typeof(string));
            alert.Columns.Add("Active", typeof(bool));
            alert.Columns.Add("DateCreated", typeof(DateTime));
            alert.Columns.Add("SaveDate", typeof(DateTime));
            alert.Columns.Add("LastSearchDate", typeof(DateTime));
            alert.Columns.Add("DateModified", typeof(DateTime));
            alert.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
            alert.Rows.Add(1, userId, "Alert-1", "amit.gupta@gatewaynintec.com",
                               searchInfo,
                               searchType, false, "Source:(\"Overheid.nl\" OR \"Recht.nl\" OR \"Accountantspraktijk\")", "<filterqueries></filterqueries>", "hardik.kasundra@gatewaynintec.com", "Tested", 2, "Tested", true, false, "N", true,
                               "2014-12-27 15:26:26.000", "2014-12-27 15:26:26.000", "2014-12-27 15:26:26.000", "2014-12-27 15:26:26.000", "2014-12-27 15:26:26.000");
            return alert;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the nullable search information.
        /// </summary>
        /// <returns>
        /// Returns alert data where searchinfo is nullable
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static DataTable GetNullableSearchInfo()
        {
            var alert = new DataTable { TableName = "Alert", Locale = CultureInfo.InvariantCulture };
            alert.Columns.Add("ID", typeof(string));
            alert.Columns.Add("Name", typeof(string));
            alert.Columns.Add("Email", typeof(string));
            alert.Columns.Add("SearchInfo", typeof(string));
            alert.Columns.Add("SearchType", typeof(string));
            alert.Rows.Add(1, "Alert-1", "amit.gupta@gatewaynintec.com", null, Core.Common.Constants.SearchType.Basic);
            return alert;
        }

        /// <summary>
        /// Gets the alert.
        /// </summary>
        /// <returns>
        /// Returns alert data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static DataTable GetAlert()
        {
            var alert = new DataTable { TableName = "Alert", Locale = CultureInfo.InvariantCulture };
            alert.Columns.Add("ID", typeof(int));
            alert.Columns.Add("UserID", typeof(int));
            alert.Columns.Add("Name", typeof(string));
            alert.Columns.Add("SearchInfo", typeof(string));
            alert.Columns.Add("FilterQueries", typeof(string));
            alert.Rows.Add(1, 11810, "Test-Alert", "<all><searchtext><![CDATA[groene]]></searchtext><SortBy>score</SortBy></all>", "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query></filterqueries>");
            return alert;
        }

        #endregion
    }
}
