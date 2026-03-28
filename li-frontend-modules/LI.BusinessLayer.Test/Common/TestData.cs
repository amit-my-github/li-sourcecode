using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.HealthCheck;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Common
{
    /// <summary>
    /// Test data class
    /// </summary>
    public static class TestData
    {
        #region Common Properties

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        public static DataRow AlertInfo
        {
            get
            {
                var drRow = GetAlert();
                return drRow.Rows[0];
            }
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        public static SiteInformationDTO LegalIntelligenceSubSite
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
        public static List<SiteInformationDTO> SiteInformation
        {

            get
            {
                var siteInformation = new List<SiteInformationDTO>
                    {
                        new SiteInformationDTO
                            {
                                ID = 1,
                                Name = "Legal Intelligence",
                                Code = "LI",
                                DefaultTheme = "Red",
                                IsDefault = true
                            },
                        new SiteInformationDTO
                            {
                                ID = 2,
                                Name = "Tax Intelligence",
                                Code = "TI",
                                DefaultTheme = "TaxIntelligence",
                                IsDefault = false
                            },
                        new SiteInformationDTO
                            {
                                ID = 3,
                                Name = "Public Intelligence",
                                Code = "PI",
                                DefaultTheme = "PublicIntelligence",
                                IsDefault = false
                            }
                    };
                return siteInformation;
            }
        }

        /// <summary>
        /// Gets the site information details.
        /// </summary>
        /// <value>
        /// The site information details.
        /// </value>
        public static List<SiteInformationDTO> SiteInformationDetails
        {
            get
            {
                var siteInformation = new List<SiteInformationDTO>
                    {
                        new SiteInformationDTO
                            {
                                ID = 1,
                                Name = "Legal Intelligence",
                                Code = "LI",
                                DefaultTheme = "Red",
                                IsDefault = true
                            },
                        new SiteInformationDTO
                            {
                                ID = 2,
                                Name = "Tax Intelligence",
                                Code = "TI",
                                DefaultTheme = "TaxIntelligence",
                                IsDefault = false
                            },
                        new SiteInformationDTO
                            {
                                ID = 3,
                                Name = "Public Intelligence",
                                Code = "PI",
                                DefaultTheme = "PublicIntelligence",
                                IsDefault = false
                            }
                    };
                return siteInformation;
            }
        }

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <value>
        /// The publication titles.
        /// </value>
        public static List<PublicationTitleDTO> PublicationTitles
        {
            get
            {
                var siteInformation = new List<PublicationTitleDTO>
                    {
                        new PublicationTitleDTO
                            {
                                Name = "Ned. Jurisprudentie",
                                Displaycode = "NJ",
                            },

                        new PublicationTitleDTO
                            {
                                Name = "Tijds. Intellectueel Eigendom en Reclamerecht",
                                Displaycode = "IER",

                            },
                        new PublicationTitleDTO
                            {
                                 Name = "NJ Feitenrechtspraak",
                                Displaycode = "NJF",

                            },
                            new PublicationTitleDTO
                            {
                                 Name = "Vakstudie Nieuws",
                                Displaycode = "VN",

                            }
                    };
                return siteInformation;
            }
        }

        /// <summary>
        /// Gets the publication title names.
        /// </summary>
        /// <value>
        /// The publication title names.
        /// </value>
        public static ICollection<string> PublicationTitleNames => new List<string> { "Recht.nl", "Asser (ad) Algemeen deel*", "Asser (ad) Algemeen deel-3", "Asser(ad) Algemeen deel - 2", "Asser (ad) Algemeen deel-1" };

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        #endregion

        #region AutoComplete

        /// <summary>
        /// Gets the user and department automatic complete data set.
        /// </summary>
        /// <value>
        /// The user and department automatic complete data set.
        /// </value>
        public static DataSet UserAndDepartmentAutoCompleteDataSet
        {
            get
            {
                var response = new DataSet("response") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("userDepartmentData") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("Text");
                selectedData.Columns.Add("Type");
                selectedData.Columns.Add("Value");
                selectedData.Columns.Add("Status");
                selectedData.Columns.Add("Email");
                selectedData.Rows.Add("demonstratie", "Department", "demonstratie", "D", "test1@test.com");
                selectedData.Rows.Add("admin", "Department", "admin", "V");
                selectedData.Rows.Add("NINTec", "Department", "NINTec", "V");
                selectedData.Rows.Add("User1", "User", "25", "V", "test4@test.com");
                selectedData.Rows.Add("User2", "User", "26", "V", "test5@test.com");
                selectedData.Rows.Add("User3", "User", "48", "V", "test6@test.com");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the sharing automatic complete data list with geen search text.
        /// </summary>
        /// <value>
        /// The sharing automatic complete data list with geen search text.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.User.SharingAutoCompleteData.set_Text(System.String)")]
        public static List<SharingAutoCompleteData> SharingAutoCompleteDataListWithGeenSearchText
        {
            get
            {
                var response = new List<SharingAutoCompleteData>();
                var sharingAutoCompleteData = new SharingAutoCompleteData
                {
                    Text = DepartmentType.NoDepartmentv2.Trim(),
                    ItemType = SharingTypeFilter.Department,
                    Value = DepartmentType.SearchText
                };
                response.Add(sharingAutoCompleteData);
                return response;
            }
        }

        #endregion

        #region HealthCheck

        /// <summary>
        /// Gets the health status as ill.
        /// </summary>
        /// <value>
        /// The health status as ill.
        /// </value>
        public static HealthStatus HealthStatusAsIll
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Ill,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = Core.Common.Constants.HealthCheck.Database
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = Core.Common.Constants.HealthCheck.Memcached
                        }
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status as dead.
        /// </summary>
        /// <value>
        /// The health status as dead.
        /// </value>
        public static HealthStatus HealthStatusAsDead
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Dead,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = Core.Common.Constants.HealthCheck.Database
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = Core.Common.Constants.HealthCheck.Memcached
                        }
                    }
                };
                return response;
            }
        }

        #endregion

        #region StructureDossier

        /// <summary>
        /// Gets the sub dossier dataset.
        /// </summary>
        /// <value>
        /// The sub dossier dataset.
        /// </value>
        public static DataSet SubDossierDataSet
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("SubDossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("ID");
                selectedData.Columns.Add("SortingPrio");
                selectedData.Columns.Add("HeaderId");
                selectedData.Columns.Add("Level");
                selectedData.Columns.Add("Name");
                selectedData.Rows.Add(52852, 11, 146, 1, "1");
                selectedData.Rows.Add(52854, 12, 443, 2, "1.1");
                selectedData.Rows.Add(52855, 14, 774, 3, "1.1.1");
                selectedData.Rows.Add(52856, 16, 775, 4, "1.1.1.1");
                selectedData.Rows.Add(52852, 21, 246, 1, "2");
                selectedData.Rows.Add(52854, 22, 243, 2, "2.1");
                selectedData.Rows.Add(52855, 24, 274, 3, "2.1.1");
                selectedData.Rows.Add(52856, 26, 275, 4, "2.1.1.1");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the existing dossiers response.
        /// </summary>
        /// <value>
        /// The existing dossiers response.
        /// </value>
        public static ExistingDossiersData ExistingDossiersResponse
        {
            get
            {
                var existingDossierData = new ExistingDossiersData();

                var recentDossiers = new List<ExistingDossiersResponse>
                    {
                        new ExistingDossiersResponse
                            {
                               DossierId = 1984,
                               Name = "dossier 1",
                            },
                        new ExistingDossiersResponse
                            {
                                DossierId = 1985,
                               Name = "dossier 2"
                            },
                        new ExistingDossiersResponse
                            {
                                DossierId = 1986,
                                Name = "dossier 3"
                            },
                        new ExistingDossiersResponse
                            {
                                DossierId = 1987,
                                Name = "dossier 4"
                            },
                        new ExistingDossiersResponse
                            {
                                DossierId = 1988,
                                Name = "dossier 5"
                            }
                    };
                existingDossierData.ExistingRecentDossiers = recentDossiers;
                var otherDossiers = new List<ExistingDossiersResponse>
                    {
                        new ExistingDossiersResponse
                            {
                                DossierId = 1989,
                                Name = "dossier 6"
                            }
                    };
                existingDossierData.ExistingOtherDossiers = otherDossiers;
                return existingDossierData;
            }
        }

        /// <summary>
        /// Gets the existing dossiers.
        /// </summary>
        /// <value>
        /// The existing dossiers.
        /// </value>
        public static DataSet ExistingDossiers
        {
            get
            {
                var existingDossierData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dossierList = new DataTable("DossierList") { Locale = CultureInfo.InvariantCulture };
                dossierList.Columns.Add("ID");
                dossierList.Columns.Add("Name");
                dossierList.Columns.Add("DisplayName");
                dossierList.Columns.Add("LastChangedDate");
                dossierList.Columns.Add("Remarks");
                dossierList.Rows.Add(1984, "dossier 1", "dossier 1", "5/19/2015", "");
                dossierList.Rows.Add(1985, "dossier 2", "dossier 2", "5/18/2015", "");
                dossierList.Rows.Add(1986, "dossier 3", "dossier 3", "5/17/2015", "");
                dossierList.Rows.Add(1987, "dossier 4", "dossier 4", "5/16/2015", "");
                dossierList.Rows.Add(1988, "dossier 5", "dossier 5", "5/15/2015", "");
                dossierList.Rows.Add(1989, "dossier 6", "dossier 6", "5/14/2015", "");
                var subDossierList = new DataTable("SubDossierList") { Locale = CultureInfo.InvariantCulture };
                subDossierList.Columns.Add("DossierId");
                subDossierList.Columns.Add("DossierName");
                subDossierList.Columns.Add("DossierHeaderID");
                subDossierList.Columns.Add("DossierHeaderName");
                subDossierList.Columns.Add("SortingPrio");
                subDossierList.Columns.Add("DossierDocID");
                subDossierList.Columns.Add("Level");
                subDossierList.Columns.Add("Name");
                subDossierList.Rows.Add(1985, "dossier 2", 1675, "h1", 1, 54459, 1);
                subDossierList.Rows.Add(1985, "dossier 2", 1670, "h111", 1, 54455, 3);
                subDossierList.Rows.Add(1985, "dossier 2", 1671, "h1111", 2, 54451, 2);
                subDossierList.Rows.Add(1984, "dossier 1", 1674, "h2", 2, 54458, 1);
                subDossierList.Rows.Add(1984, "dossier 1", 1681, "h4", 3, 54460, 2);
                subDossierList.Rows.Add(1984, "dossier 1", 1689, "h5", 4, 54461, 3);
                subDossierList.Rows.Add(1984, "dossier 1", 1699, "h11", 11, 54487, 4);
                subDossierList.Rows.Add(1984, "dossier 1", 1690, "h12", 11, 54488, 4);
                subDossierList.Rows.Add(1984, "dossier 1", 1698, "h22", 12, 54417, 5);
                subDossierList.Rows.Add(1984, "dossier 1", 1673, "h3", 13, 54445, 1);
                existingDossierData.Tables.Add(dossierList);
                existingDossierData.Tables.Add(subDossierList);
                return existingDossierData;
            }
        }

        /// <summary>
        /// Gets the empty table.
        /// </summary>
        /// <value>
        /// The empty table.
        /// </value>
        public static DataSet EmptyTable
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("SubDossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("ID");
                selectedData.Columns.Add("SortingPrio");
                selectedData.Columns.Add("HeaderId");
                selectedData.Columns.Add("Level");
                selectedData.Columns.Add("Name");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        #endregion

        #region GeneratePdf

        /// <summary>
        /// Gets the logo image.
        /// </summary>
        /// <value>
        /// The logo image.
        /// </value>
        public static CompanyDataDTO LogoImage
        {
            get
            {
                var companyData = new CompanyDataDTO
                {
                    LogoImage = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==")
                };
                return companyData;
            }
        }

        /// <summary>
        /// Gets the logo image null.
        /// </summary>
        /// <value>
        /// The logo image null.
        /// </value>
        public static CompanyDataDTO LogoImageNull
        {
            get
            {
                return new CompanyDataDTO();
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the alert.
        /// </summary>
        /// <returns>
        /// Returns Data for alert
        /// </returns>
        private static DataTable GetAlert()
        {
            var tempAlert = new DataTable { Locale = CultureInfo.InvariantCulture };
            tempAlert.Columns.Add("ID", typeof(int));
            tempAlert.Columns.Add("UserID", typeof(int));
            tempAlert.Columns.Add("SearchInfo", typeof(string));
            tempAlert.Columns.Add("FilterQueries", typeof(string));
            tempAlert.Rows.Add(1, 11810, "<all><searchtext><![CDATA[groene]]></searchtext><SortBy>score</SortBy></all>", "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query></filterqueries>");
            return tempAlert;
        }

        /// <summary>
        /// Gets the json result.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string GetJsonResult(string fileName)
        {
            return TestResourceHelper.GetFileData(fileName);
        }

        #endregion

        #region Newsletter

        /// <summary>
        /// Gets the dossier information with private distribution.
        /// </summary>
        /// <value>
        /// The dossier information with private distribution.
        /// </value>
        public static DossierDTO DossierInfoWithPrivateDistribution
        {
            get
            {
                var response = new DossierDTO
                {
                    Name = "Newsletter 1",
                    NewsletterDistributionListType = SharingTypes.Private
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier information with company distribution.
        /// </summary>
        /// <value>
        /// The dossier information with company distribution.
        /// </value>
        public static DossierDTO DossierInfoWithCompanyDistribution
        {
            get
            {
                var response = new DossierDTO
                {
                    Name = "Newsletter 2",
                    NewsletterDistributionListType = SharingTypes.Company,
                    SubscribeFrom = Convert.ToDateTime("12/12/2018", CultureInfo.InvariantCulture),
                    SubscriptionFrequency = "N"
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier information with group distribution.
        /// </summary>
        /// <value>
        /// The dossier information with group distribution.
        /// </value>
        public static DossierDTO DossierInfoWithGroupDistribution
        {
            get
            {
                var response = new DossierDTO
                {
                    Name = "Newsletter 3",
                    NewsletterDistributionListType = SharingTypes.Group,
                    SubscribeFrom = Convert.ToDateTime("12/12/2018", CultureInfo.InvariantCulture),
                    SubscriptionFrequency = "W"
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the newsletter recipient data.
        /// </summary>
        /// <value>
        /// The newsletter recipient data.
        /// </value>
        public static List<NewsletterRecipientDTO> NewsletterRecipientData
        {
            get
            {
                var response = new List<NewsletterRecipientDTO>
                    {
                        new NewsletterRecipientDTO
                        {
                            UserID = 11741,
                            FullName = "Test User 1"
                        },
                        new NewsletterRecipientDTO
                        {
                            UserID = 12857,
                            FullName = "Test User 2"
                        }
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the newsletter recipient dept data.
        /// </summary>
        /// <value>
        /// The newsletter recipient dept data.
        /// </value>
        public static List<NewsletterRecipientDept> NewsletterRecipientDepartmentData
        {
            get
            {
                var response = new List<NewsletterRecipientDept>
                    {
                        new NewsletterRecipientDept
                            {
                                DepartmentName = "Admin"
                            },
                        new NewsletterRecipientDept
                            {
                                DepartmentName = "IT"
                            },
                        new NewsletterRecipientDept
                        {
                            DepartmentName = DepartmentType.NoDepartmentv2
                        }
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the user distribution.
        /// </summary>
        /// <value>
        /// The user distribution.
        /// </value>
        public static ICollection<UserSharingData> UserDistribution
        {
            get
            {
                var response = new List<UserSharingData>
                {
                    new UserSharingData
                    {
                        ItemType = SharingTypeFilter.Department,
                        Department = "Admin"
                    },
                    new UserSharingData
                    {
                        ItemType = SharingTypeFilter.Department,
                        Department = "IT"
                    },
                    new UserSharingData
                    {
                        ItemType = SharingTypeFilter.Department,
                        Department = DepartmentType.NoDepartmentv2
                    },
                    new UserSharingData
                    {
                        ItemType = SharingTypeFilter.User,
                        UserId = 11741,
                        UserName = "Test User 1"
                    },
                    new UserSharingData
                    {
                        ItemType = SharingTypeFilter.User,
                        UserId = 12857,
                        UserName = "Test User 2"
                    }
                };
                return response;

            }
        }

        /// <summary>
        /// Gets the newsletter distribution with company access request.
        /// </summary>
        /// <value>
        /// The newsletter distribution with company access request.
        /// </value>
        public static NewsletterDistributionRequest NewsletterDistributionWithCompanyAccessRequest
        {
            get
            {
                var response = new NewsletterDistributionRequest
                {
                    NewsletterId = 184,
                    CompanyId = 2,
                    UserId = 11741,
                    DistributionType = SharingTypes.Company,
                    ExternalRecipients = { "Ex1", "Ex2" }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the newsletter distribution with private access request.
        /// </summary>
        /// <value>
        /// The newsletter distribution with private access request.
        /// </value>
        public static NewsletterDistributionRequest NewsletterDistributionWithPrivateAccessRequest
        {
            get
            {
                var response = new NewsletterDistributionRequest
                {
                    NewsletterId = 587,
                    CompanyId = 2,
                    UserId = 11741,
                    DistributionType = SharingTypes.Private
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the newsletter distribution with group access request.
        /// </summary>
        /// <value>
        /// The newsletter distribution with group access request.
        /// </value>
        public static NewsletterDistributionRequest NewsletterDistributionWithGroupAccessRequest
        {
            get
            {
                var response = new NewsletterDistributionRequest
                {
                    NewsletterId = 957,
                    CompanyId = 2,
                    UserId = 11741,
                    DistributionType = SharingTypes.Group
                };
                response.UserDistribution.AddRange(UserDistribution);
                return response;
            }
        }

        #endregion

        #region Share Doosier

        /// <summary>
        /// Gets the shared dossier request as group.
        /// </summary>
        /// <value>
        /// The shared dossier request as group.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestAsGroup
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1414,
                    CompanyId = 2,
                    Email = "test@test.comx",
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsShowOnPublicDossier = false,
                    SharingList = new List<UserSharingData>
                            {
                               new UserSharingData
                                   {
                                       AccessType = SharingAccessType.Read,
                                       Department = "IT",
                                       ItemType = SharingTypeFilter.Department
                                   },
                                new UserSharingData
                                   {
                                       AccessType = SharingAccessType.Write,
                                       Department = "NINTEC",
                                       ItemType = SharingTypeFilter.Department
                                   },
                                   new UserSharingData
                                       {
                                           AccessType = SharingAccessType.Read,
                                           ItemType = SharingTypeFilter.User,
                                           UserId = 12383,
                                           UserName = "Test User 2"
                                       }
                            }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the shared dossier request with read acccess as company.
        /// </summary>
        /// <value>
        /// The shared dossier request with read acccess as company.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestWithReadAccessAsCompany
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1414,
                    CompanyId = 2,
                    Email = "test@test.comx",
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    CompanyAccessType = SharingAccessType.Read
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the shared dossier request with write acccess as company.
        /// </summary>
        /// <value>
        /// The shared dossier request with write acccess as company.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestWithWriteAccessAsCompany
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1414,
                    CompanyId = 2,
                    Email = "test@test.comx",
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    CompanyAccessType = SharingAccessType.Write
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the shared dossier request with no access.
        /// </summary>
        /// <value>
        /// The shared dossier request with no access.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestWithNoAccess
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1414,
                    CompanyId = 2,
                    Email = "test@test.comx",
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Private,
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <value>
        /// The dossier information.
        /// </value>
        public static DossierDTO DossierInfo
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Company,
                    CompanyAccessRights = SharingAccessType.Write,
                    Name = "Jurisprudentie Arbeidsrecht",
                    IsPublic = true
                };
                return responseData;
            }
        }

        /// <summary>
        /// Gets the dossier information with read access as company sharing.
        /// </summary>
        /// <value>
        /// The dossier information with read access as company sharing.
        /// </value>
        public static DossierDTO DossierInfoWithReadAccessAsCompanySharing
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Company,
                    CompanyAccessRights = SharingAccessType.Read,
                    Name = "Jurisprudentie Arbeidsrecht",
                    IsPublic = true
                };
                return responseData;
            }
        }

        /// <summary>
        /// Gets the dossier information with write access as company sharing.
        /// </summary>
        /// <value>
        /// The dossier information with write access as company sharing.
        /// </value>
        public static DossierDTO DossierInfoWithWriteAccessAsCompanySharing
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Company,
                    CompanyAccessRights = SharingAccessType.Write,
                    Name = "Jurisprudentie Arbeidsrecht",
                    IsPublic = true
                };
                return responseData;
            }
        }

        /// <summary>
        /// Gets the dossier information with group sharing.
        /// </summary>
        /// <value>
        /// The dossier information with group sharing.
        /// </value>
        public static DossierDTO DossierInfoWithGroupSharing
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Group,
                    Name = "Jurisprudentie Arbeidsrecht",
                    IsPublic = true
                };
                return responseData;
            }
        }

        /// <summary>
        /// Gets the dossier information as grouplevel sharing.
        /// </summary>
        /// <value>
        /// The dossier information as grouplevel sharing.
        /// </value>
        public static DossierDTO DossierInfoAsGroupLevelSharing
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Group,
                    Name = "Jurisprudentie Arbeidsrecht",
                    IsPublic = false,
                    EnableSharingWithExternalCompany = true
                };
                return responseData;
            }
        }

        /// <summary>
        /// Gets the initial users dataset.
        /// </summary>
        /// <value>
        /// The initial users dataset.
        /// </value>
        public static DataSet InitialUsers
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserId");
                selectedData.Columns.Add("AccessRights");
                selectedData.Columns.Add("OriginalName");
                selectedData.Rows.Add(12383, SharingAccessType.Read, "Test User 2");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared user email.
        /// </summary>
        /// <value>
        /// The shared user email.
        /// </value>
        public static DataSet SharedUserEmail
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Columns.Add("accessrights");
                selectedData.Rows.Add(12383, "2test@test.comx", SharingAccessType.Write);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared department data.
        /// </summary>
        /// <value>
        /// The shared department data.
        /// </value>
        public static DataSet SharedDepartmentData
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("DossierId");
                selectedData.Columns.Add("DepartmentName");
                selectedData.Columns.Add("AccessRights");
                selectedData.Rows.Add(1414, "IT", SharingAccessType.Write);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the private note department.
        /// </summary>
        /// <value>
        /// The private note department.
        /// </value>
        public static DataSet PrivateNoteDepartment
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID");
                selectedData.Rows.Add(1001);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared dossier dto list.
        /// </summary>
        /// <value>
        /// The shared dossier dto list.
        /// </value>
        public static List<SharedDossierDTO> SharedDossiers
        {
            get
            {
                var response = new List<SharedDossierDTO>
                    {
                       new SharedDossierDTO
                           {
                               EmailAddress = "test2@test.comx",
                               AccessRights = SharingAccessType.Write,
                               UserID = 11487
                           },
                        new SharedDossierDTO
                           {
                               EmailAddress = "test3@test.comx",
                               AccessRights = SharingAccessType.Write,
                               UserID = 11478
                           },
                        new SharedDossierDTO
                           {
                               EmailAddress = "test4@test.comx",
                               AccessRights = SharingAccessType.Write,
                               UserID = 11894
                           },
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the company sharing with user list.
        /// </summary>
        /// <value>
        /// The company sharing with user list.
        /// </value>
        public static List<string> CompanySharingWithUserList
        {
            get
            {
                var response = new List<string>
                    {
                        "test2@test.comx",
                        "test3@test.comx",
                        "test4@test.comx"
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the user identifier with priv note list.
        /// </summary>
        /// <value>
        /// The user identifier with priv note list.
        /// </value>
        public static List<int> UserIdWithPrivateNoteList
        {
            get
            {
                var response = new List<int>
                    {
                      12458,  13026
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the shared dossier request as group and individual.
        /// </summary>
        /// <value>
        /// The shared dossier request as group and individual.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestAsGroupAndIndividual
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1414,
                    CompanyId = 2,
                    Email = "test@test.comx",
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsShowOnPublicDossier = false,
                    SharingList = new List<UserSharingData>
                            {
                                new UserSharingData
                                   {
                                       AccessType = SharingAccessType.Write,
                                       Department = "NINTEC",
                                       ItemType = SharingTypeFilter.Department,
                                       IsInvitationAccepted = true
                                   },
                                   new UserSharingData
                                       {
                                           AccessType = SharingAccessType.Read,
                                           ItemType = SharingTypeFilter.User,
                                           UserId = 2001,
                                           UserName = "New Test User",
                                           IsInvitationAccepted = false
                                       }
                            }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the initial individual users.
        /// </summary>
        /// <value>
        /// The initial individual users.
        /// </value>
        public static DataSet InitialIndividualUsers
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserId");
                selectedData.Columns.Add("AccessRights");
                selectedData.Columns.Add("OriginalName");
                selectedData.Rows.Add(1001, SharingAccessType.Read, "user1");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the initial department users.
        /// </summary>
        /// <value>
        /// The initial department users.
        /// </value>
        public static DataSet InitialDepartmentUsers
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserId");
                selectedData.Columns.Add("AccessRights");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(1002, SharingAccessType.Write, "user2@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the initial department user.
        /// </summary>
        /// <value>
        /// The initial department user.
        /// </value>
        public static DataSet InitialDepartmentUser
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserId");
                selectedData.Columns.Add("AccessRights");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(2001, SharingAccessType.Write, "user2@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the initial department user.
        /// </summary>
        /// <value>
        /// The initial department user.
        /// </value>
        public static DataSet RemoveDepartmentUser
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserId");
                selectedData.Columns.Add("AccessRights");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(1001, SharingAccessType.Write, "user2@test.comx");
                selectedData.Rows.Add(5001, SharingAccessType.Write, "user2@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the updated individual user email.
        /// </summary>
        /// <value>
        /// The updated individual user email.
        /// </value>
        public static DataSet UpdatedIndividualUserEmail
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(2001, "newtestuser@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the removed individual user email.
        /// </summary>
        /// <value>
        /// The removed individual user email.
        /// </value>
        public static DataSet RemovedIndividualUserEmail
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(1001, "user1@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the removed user with priv note.
        /// </summary>
        /// <value>
        /// The removed user with priv note.
        /// </value>
        public static DataSet RemovedUserWithPrivateNote
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(2001, "user1@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the remove shared user email dept.
        /// </summary>
        /// <value>
        /// The remove shared user email dept.
        /// </value>
        public static DataSet RemoveSharedUserEmailDepartment
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(1002, "user3@test3.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the remove shared user email dept.
        /// </summary>
        /// <value>
        /// The remove shared user email dept.
        /// </value>
        public static DataSet RemoveSharedUserEmailDepartments
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(1001, "user3@test3.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared dossier request as department sharing.
        /// </summary>
        /// <value>
        /// The shared dossier request as department sharing.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestAsDepartmentSharing
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1950,
                    CompanyId = 2,
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsShowOnPublicDossier = false,
                    SharingList = new List<UserSharingData>
                            {
                                new UserSharingData
                                   {
                                       AccessType = SharingAccessType.Write,
                                       Department = "NINTEC",
                                       ItemType = SharingTypeFilter.Department
                                   }
                            }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the shared dossier request as individual sharing.
        /// </summary>
        /// <value>
        /// The shared dossier request as individual sharing.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestAsIndividualSharing
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1950,
                    CompanyId = 2,
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsShowOnPublicDossier = false,
                    SharingList = new List<UserSharingData>
                            {
                                new UserSharingData
                                   {
                                       AccessType = SharingAccessType.Write,
                                       UserId = 12458,
                                       ItemType = SharingTypeFilter.User
                                   }
                            }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the dossier information for department sharing.
        /// </summary>
        /// <value>
        /// The dossier information for department sharing.
        /// </value>
        public static DossierDTO DossierInfoForDepartmentSharing
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Company,
                    CompanyAccessRights = SharingAccessType.Write,
                    Name = "Jurisprudentie Arbeidsrecht",
                    IsPublic = false
                };
                return responseData;
            }
        }

        /// <summary>
        /// Gets the dossier information for no access.
        /// </summary>
        /// <value>
        /// The dossier information for no access.
        /// </value>
        public static DossierDTO DossierInfoForNoAccess
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Private,
                    Name = "Jurisprudentie Arbeidsrecht",
                    IsPublic = false
                };
                return responseData;
            }
        }

        /// <summary>
        /// Gets the ds company sharing users.
        /// </summary>
        /// <value>
        /// The ds company sharing users.
        /// </value>
        public static DataSet CompanySharingUsers
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(1001, "user1@test.comx");
                selectedData.Rows.Add(1002, "user2@test.comx");
                selectedData.Rows.Add(1003, "user3@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared dossier dto with read access list.
        /// </summary>
        /// <value>
        /// The shared dossier dto with read access list.
        /// </value>
        public static List<SharedDossierDTO> SharedDossierWithReadAccessList
        {
            get
            {
                var response = new List<SharedDossierDTO>
                    {
                       new SharedDossierDTO
                           {
                               EmailAddress = "test2@test.comx",
                               AccessRights = SharingAccessType.Read,
                               UserID = 11487
                           },
                        new SharedDossierDTO
                           {
                               EmailAddress = "test3@test.comx",
                               AccessRights = SharingAccessType.Read,
                               UserID = 11478
                           },
                        new SharedDossierDTO
                           {
                               EmailAddress = "test4@test.comx",
                               AccessRights = SharingAccessType.Read,
                               UserID = 11894
                           },
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the individual shared user email.
        /// </summary>
        /// <value>
        /// The individual shared user email.
        /// </value>
        public static DataSet IndividualSharedUserEmailDataSet
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(12458, "2test@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared dossier request with different department sharing.
        /// </summary>
        /// <value>
        /// The shared dossier request with different department sharing.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestWithDifferentDepartmentSharing
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1950,
                    CompanyId = 2,
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsShowOnPublicDossier = false,
                    SharingList = new List<UserSharingData>
                            {
                                new UserSharingData
                                   {
                                       AccessType = SharingAccessType.Read,
                                       Department = "NINTEC",
                                       ItemType = SharingTypeFilter.Department
                                   }
                            }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the shared dossier request with individual sharing.
        /// </summary>
        /// <value>
        /// The shared dossier request with individual sharing.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestWithIndividualSharing
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1950,
                    CompanyId = 2,
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsShowOnPublicDossier = false,
                    SharingList = new List<UserSharingData>
                            {
                                new UserSharingData
                                   {
                                       AccessType = SharingAccessType.Write,
                                       ItemType = SharingTypeFilter.User,
                                       UserId = 1001,
                                       UserName = "Test User 1"
                                   }
                            }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the dossier information with company sharing.
        /// </summary>
        /// <value>
        /// The dossier information with company sharing.
        /// </value>
        public static DossierDTO DossierInfoWithCompanySharing
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Company,
                    CompanyAccessRights = SharingAccessType.Write,
                    Name = "Jurisprudentie Arbeidsrecht",
                    IsPublic = false,
                };
                return responseData;
            }
        }

        /// <summary>
        /// Gets the shared individual user email.
        /// </summary>
        /// <value>
        /// The shared individual user email.
        /// </value>
        public static DataSet SharedIndividualUserEmail
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(1001, "test1@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the validate users details from shred email list data set.
        /// </summary>
        /// <value>
        /// The validate users details from shred email list data set.
        /// </value>
        public static List<AppUserDTO> ValidateUsersBulkListResponse
        {
            get
            {
                var response = new List<AppUserDTO>
                {
                    new AppUserDTO {FullName = "User1", UserID = 10, Email = "user1@li.comx"},
                    new AppUserDTO {FullName = "User2", UserID = 15, Email = "user2@li.comx"},
                    new AppUserDTO {FullName = "User3", UserID = 20, Email = "user3@li.comx"},
                    new AppUserDTO {FullName = "User4", UserID = 25, Email = "user4@li.comx"},
                    new AppUserDTO {FullName = "User5", UserID = 26, Email = "user5@li.comx"},
                    new AppUserDTO {FullName = "User6", UserID = 48, Email = "user6@li.comx"}
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the individual shared user email.
        /// </summary>
        /// <value>
        /// The individual shared user email.
        /// </value>
        public static DataSet IndividualSharedUserEmailData
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("userid");
                selectedData.Columns.Add("email");
                selectedData.Rows.Add(12459, "2test@test.comx");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared dossier request as group and individual.
        /// </summary>
        /// <value>
        /// The shared dossier request as group and individual.
        /// </value>
        public static SharedDossierRequest SharedDossierRequestAsGroupAndIndividualWithEmptyDepartment
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    DossierId = 1414,
                    CompanyId = 2,
                    Email = "test@test.comx",
                    UserId = 11741,
                    UserName = "test",
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsShowOnPublicDossier = false,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            ItemType = SharingTypeFilter.Department,
                            IsInvitationAccepted = true
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            ItemType = SharingTypeFilter.User,
                            UserId = 2001,
                            UserName = "New Test User",
                            IsInvitationAccepted = false
                        }
                    }
                };
                return requestData;
            }
        }

        #endregion

        #region PersonalHomePage

        /// <summary>
        /// Gets the selected alert list.
        /// </summary>
        /// <value>
        /// The selected alert list.
        /// </value>
        public static List<int> SelectedAlertList
        {
            get
            {
                var response = new List<int>
                    {
                        13026,
                        11810,
                        12610
                    };
                return response;
            }
        }

        #endregion

        #region Solr Shards

        /// <summary>
        /// Gets the solr shards.
        /// </summary>
        /// <value>
        /// The solr shards.
        /// </value>
        public static ICollection<string> SolrShards => new List<string> { "be-solr-x01:8983/solr/Legal", "be-solr-x02:8983/solr/Legal" };

        #endregion
    }

}