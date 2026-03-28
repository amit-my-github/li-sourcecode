using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Access code sub site mapping management test data class
    /// </summary>
    public static class AccessCodeSubSiteMappingManagementTestData
    {

        /// <summary>
        /// Gets the empty access code data set.
        /// </summary>
        /// <value>
        /// The empty access code data set.
        /// </value>
        public static DataSet EmptyAccessCodeDataSet
        {
            get
            {
                var response = new DataSet("AccessCode")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var accessCodeDetailTable = EmptyAccessCodeDataTable;
                response.Tables.Add(accessCodeDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the access code details data set.
        /// </summary>
        /// <value>
        /// The access code details data set.
        /// </value>
        public static DataSet AccessCodeDetailsDataSet
        {
            get
            {
                var response = new DataSet("AccessCodeDetails")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var accessCodeDetailsDetailTable = AccessCodeDetailsDataTable;
                response.Tables.Add(accessCodeDetailsDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the access code sub site mapping data set.
        /// </summary>
        /// <value>
        /// The access code sub site mapping data set.
        /// </value>
        public static DataSet AccessCodeSubSiteMappingDataSet
        {
            get
            {
                var response = new DataSet("AccessCodeSubSiteMapping")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var accessCodeSubSiteMappingDetailTable = AccessCodeSubSiteMappingDataTable;
                response.Tables.Add(accessCodeSubSiteMappingDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public static ICollection<SubSiteInformation> SubSiteInformation
        {
            get
            {
                return new Collection<SubSiteInformation>
                    {
                        new SubSiteInformation
                            {
                                Id = 2,
                                Code = "PI"
                            },
                        new SubSiteInformation
                            {
                                Id = 3,
                                Code = "LI"
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public static ICollection<string> PublisherName
        {
            get
            {
                return new Collection<string>
                {
                    "Kluwer",
                    "Reed Business"
                };
            }
        }

        /// <summary>
        /// Gets the display codes.
        /// </summary>
        /// <value>
        /// The display codes.
        /// </value>
        public static ICollection<string> DisplayCodes
        {
            get
            {
                return new Collection<string>
                {
                    "NJ",
                    "IER"
                };
            }
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public static ICollection<string> AccessCodes
        {
            get
            {
                return new Collection<string>
                {
                    "KLU_Ass",
                    "KLU_ESV",
                    "KLU_NJ_NW"
                };
            }
        }

        /// <summary>
        /// Gets the access code sub site mapping request.
        /// </summary>
        /// <value>
        /// The access code sub site mapping request.
        /// </value>
        public static AccessCodeSubSiteMappingRequest AccessCodeSubSiteMappingRequest
        {
            get
            {
                return new AccessCodeSubSiteMappingRequest
                {
                    FilterOption = string.Empty,
                    LoggedInUserId = 1,
                    FilterText = string.Empty,
                    AccessCodeSubSiteMappingRequestDetails = null
                };
            }
        }

        /// <summary>
        /// Gets the save access code sub site mapping data set.
        /// </summary>
        /// <value>
        /// The save access code sub site mapping data set.
        /// </value>
        public static DataSet SaveAccessCodeSubSiteMappingDataSet
        {
            get
            {
                var response = new DataSet("AccessCodeSubSiteMapping")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var accessCodeSubSiteMappingDetailTable = AccessCodeSubSiteMappingDataTable;
                response.Tables.Add(accessCodeSubSiteMappingDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the save access code sub site mapping request.
        /// </summary>
        /// <value>
        /// The save access code sub site mapping request.
        /// </value>
        public static AccessCodeSubSiteMappingRequest SaveAccessCodeSubSiteMappingRequest
        {
            get
            {
                return new AccessCodeSubSiteMappingRequest
                {
                    FilterOption = string.Empty,
                    LoggedInUserId = 1,
                    FilterText = string.Empty,
                    AccessCodeSubSiteMappingRequestDetails = new List<AccessCodeSubSiteMappingRequestDetail>
                    {
                        new AccessCodeSubSiteMappingRequestDetail
                        {
                            IsMapped = true,
                            SubSiteId = 1,
                            AccessCodeId = 100
                        },
                        new AccessCodeSubSiteMappingRequestDetail
                        {
                            IsMapped = false,
                            SubSiteId = 1,
                            AccessCodeId = 101
                        },
                        new AccessCodeSubSiteMappingRequestDetail
                        {
                            IsMapped = true,
                            SubSiteId = 2,
                            AccessCodeId = 200
                        },
                        new AccessCodeSubSiteMappingRequestDetail
                        {
                            IsMapped = false,
                            SubSiteId = 2,
                            AccessCodeId = 200
                        },
                        new AccessCodeSubSiteMappingRequestDetail
                        {
                            IsMapped = false,
                            SubSiteId = 1,
                            AccessCodeId = 543
                        }

                    }
                };
            }
        }

        /// <summary>
        /// Gets the site access code mappings.
        /// </summary>
        /// <value>
        /// The site access code mappings.
        /// </value>
        public static ICollection<SiteAccessCodeMapping> SiteAccessCodeMappings
        {
            get
            {
                return new Collection<SiteAccessCodeMapping>
                {
                    new SiteAccessCodeMapping
                    {
                        AccessCodeID = 300,
                        SiteID = 1
                    },
                    new SiteAccessCodeMapping
                    {
                        AccessCodeID = 301,
                        SiteID = 1
                    },
                    new SiteAccessCodeMapping
                    {
                        AccessCodeID = 543,
                        SiteID = 1
                    }
                };
            }
        }

        /// <summary>
        /// Gets the company accesses.
        /// </summary>
        /// <value>
        /// The company accesses.
        /// </value>
        public static ICollection<CompanyAccess> CompanyAccesses
        {
            get
            {
                return new Collection<CompanyAccess>
                {
                    new CompanyAccess
                    {
                        AccessCodeID = 400,
                        CompID = 1,
                        SiteID = 1,
                        IsAccessToAllUsers = false,
                        IsExcluded = false,
                        IsInactive = false
                    }
                };
            }
        }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public static ICollection<int> CompanyIds
        {
            get
            {
                return new Collection<int>
                {
                    1,
                    2
                };
            }
        }

        /// <summary>
        /// Gets the access codes data.
        /// </summary>
        /// <value>
        /// The access codes data.
        /// </value>
        public static ICollection<AccessCodesDTO> AccessCodesData
        {
            get
            {
                return new Collection<AccessCodesDTO>
                {
                    new AccessCodesDTO
                    {
                        AccessCodeID = 100,
                        CompID = 1,
                        Count = 2
                    },
                    new AccessCodesDTO
                    {
                        AccessCodeID = 200,
                        CompID = 1,
                        Count = 3
                    },
                    new AccessCodesDTO
                    {
                        AccessCodeID = 543,
                        CompID = 1,
                        Count = 3
                    }
                };
            }
        }

        /// <summary>
        /// Gets the company access details.
        /// </summary>
        /// <value>
        /// The company access details.
        /// </value>
        public static CompanyAccess CompanyAccessDetails
        {
            get
            {
                return new CompanyAccess
                {
                    CompID = 1,
                    AccessCodeID = 201,
                    SiteID = 1,
                    IsInactive = false,
                    IsAccessToAllUsers = true,
                    IsExcluded = true
                };
            }
        }

        /// <summary>
        /// Gets the publication titles data set.
        /// </summary>
        /// <value>
        /// The publication titles data set.
        /// </value>
        public static DataSet PublicationTitlesDataSet
        {
            get
            {
                var response = new DataSet("PublicationTitlesMapping")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitlesMappingDetailTable = PublicationTitlesDataTable;
                response.Tables.Add(publicationTitlesMappingDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the sub site accesses.
        /// </summary>
        /// <value>
        /// The sub site accesses.
        /// </value>
        public static ICollection<string> SubSiteAccesses
        {
            get
            {
                return new Collection<string>
                {
                    "LI",
                    "TI"
                };
            }
        }

        /// <summary>
        /// Gets the user basic information.
        /// </summary>
        /// <value>
        /// The user basic information.
        /// </value>
        public static AppUserDTO UserBasicInformation
        {
            get
            {
                return new AppUserDTO
                {
                    CompID = 1,
                    FullName = "test"
                };
            }
        }

        /// <summary>
        /// Gets the legal intelligence data.
        /// </summary>
        /// <value>
        /// The legal intelligence data.
        /// </value>
        public static SiteInformationDTO LegalIntelligenceData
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
        /// Gets the null site access code mappings.
        /// </summary>
        /// <value>
        /// The null site access code mappings.
        /// </value>
        public static ICollection<SiteAccessCodeMapping> NullSiteAccessCodeMappings
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the empty access code data table.
        /// </summary>
        /// <value>
        /// The empty access code data table.
        /// </value>
        private static DataTable EmptyAccessCodeDataTable
        {
            get
            {
                var selectedData = new DataTable("AccessCode")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Clear();
                selectedData.Columns.Add("AccessCode", typeof(string));
                selectedData.Columns.Add("Title", typeof(string));
                selectedData.Columns.Add("PublisherName", typeof(string));
                selectedData.Columns.Add("AccessCodeId", typeof(int));
                selectedData.Columns.Add("PublisherId", typeof(int));
                selectedData.Columns.Add("DisplayCode", typeof(string));
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the access code details data table.
        /// </summary>
        /// <value>
        /// The access code details data table.
        /// </value>
        private static DataTable AccessCodeDetailsDataTable
        {
            get
            {
                var selectedData = new DataTable("PublicSource")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Clear();
                selectedData.Columns.Add("AccessCode", typeof(string));
                selectedData.Columns.Add("Title", typeof(string));
                selectedData.Columns.Add("PublisherName", typeof(string));
                selectedData.Columns.Add("AccessCodeId", typeof(int));
                selectedData.Columns.Add("PublisherId", typeof(int));
                selectedData.Columns.Add("DisplayCode", typeof(string));
                var dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "KLU_NJ_NW";
                dataRow["Title"] = "Ned. Jurisprudentie";
                dataRow["PublisherName"] = "Kluwer";
                dataRow["AccessCodeId"] = 241;
                dataRow["PublisherId"] = 1;
                dataRow["DisplayCode"] = "NJ";
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "KLU_NJ_NW";
                dataRow["Title"] = "Ned. Jurisprudentie";
                dataRow["PublisherName"] = "Kluwer";
                dataRow["AccessCodeId"] = 241;
                dataRow["PublisherId"] = 10;
                dataRow["DisplayCode"] = "NJ";
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "KLU_IER_NW";
                dataRow["Title"] = "Tijds. Intellectueel Eigendom en Reclamerecht";
                dataRow["PublisherName"] = "Kluwer";
                dataRow["AccessCodeId"] = 543;
                dataRow["PublisherId"] = 1;
                dataRow["DisplayCode"] = "IER";
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "KLU_IER_NW";
                dataRow["Title"] = "IERY";
                dataRow["PublisherName"] = "Kluwer";
                dataRow["AccessCodeId"] = 543;
                dataRow["PublisherId"] = 1;
                dataRow["DisplayCode"] = "IERY";
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "NIBESVV_BEURSBENGEL_NE";
                dataRow["Title"] = null;
                dataRow["PublisherName"] = null;
                dataRow["AccessCodeId"] = 2015;
                dataRow["PublisherId"] = 1;
                dataRow["DisplayCode"] = null;
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "NIBESVV_BEURSBENGEL_NE2";
                dataRow["Title"] = null;
                dataRow["PublisherName"] = "2";
                dataRow["AccessCodeId"] = 2015;
                dataRow["PublisherId"] = 1;
                dataRow["DisplayCode"] = "TEST";
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "NIBESVV_BEURSBENGEL_NE3";
                dataRow["Title"] = "NEW";
                dataRow["PublisherName"] = "1";
                dataRow["AccessCodeId"] = 2015;
                dataRow["PublisherId"] = 1;
                dataRow["DisplayCode"] = null;
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the access code sub site mapping data table.
        /// </summary>
        /// <value>
        /// The access code sub site mapping data table.
        /// </value>
        private static DataTable AccessCodeSubSiteMappingDataTable
        {
            get
            {
                var selectedData = new DataTable("AccessCodeSubSiteMapping")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Clear();
                selectedData.Columns.Add("AccessCodeId", typeof(int));
                selectedData.Columns.Add("SiteId", typeof(int));
                var dataRow = selectedData.NewRow();
                dataRow["AccessCodeId"] = 241;
                dataRow["SiteId"] = 1;
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["AccessCodeId"] = 543;
                dataRow["SiteId"] = 1;
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the publication titles data table.
        /// </summary>
        /// <value>
        /// The publication titles data table.
        /// </value>
        private static DataTable PublicationTitlesDataTable
        {
            get
            {
                var selectedData = new DataTable("PublicationTitlesMapping")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Clear();
                selectedData.Columns.Add("PublicationTitleName", typeof(string));
                selectedData.Columns.Add("PublisherId", typeof(int));
                selectedData.Columns.Add("AccessCode", typeof(string));
                selectedData.Columns.Add("AccessCodeId", typeof(int));
                selectedData.Columns.Add("PublisherName", typeof(string));
                var dataRow = selectedData.NewRow();
                dataRow["PublicationTitleName"] = "Aanhangige wetgeving";
                dataRow["PublisherId"] = 1;
                dataRow["AccessCode"] = "DIV_IBFD";
                dataRow["AccessCodeId"] = 100;
                dataRow["PublisherName"] = "Diversen";
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["PublicationTitleName"] = "Advocatenblad  (scan)";
                dataRow["PublisherId"] = 48;
                dataRow["AccessCode"] = "DZ_SCAN";
                dataRow["AccessCodeId"] = 200;
                dataRow["PublisherName"] = "Dirkzwager";
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["PublicationTitleName"] = "Advocatenblad";
                dataRow["PublisherId"] = 48;
                dataRow["AccessCode"] = "DZ_SCANM";
                dataRow["AccessCodeId"] = 543;
                dataRow["PublisherName"] = "Dirkzwagert";
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

    }
}
