using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.General;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Digibieb
{

    /// <summary>
    /// Digibieb book license extender test class
    /// </summary>
    [TestClass]
    public class DigibiebBookLicenseExtenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebBookLicenseExtender _target;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock book reading lock repository
        /// </summary>
        private Mock<IBookReadingLockRepository> _mockBookReadingLockRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock library access rights manager
        /// </summary>
        private Mock<ILibraryAccessRightsManager> _mockLibraryAccessRightsManager;

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The _mock authorizer
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock mail sender
        /// </summary>
        private Mock<IDigibiebMailSender> _mockMailSender;

        /// <summary>
        /// The mock knowhow customer integration repository
        /// </summary>
        private Mock<IKnowhowCustomerIntegrationRepository> _mockKnowhowCustomerIntegrationRepository;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;

        #endregion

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockLibraryAccessRightsManager = new Mock<ILibraryAccessRightsManager>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockMailSender = new Mock<IDigibiebMailSender>();
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _digibiebUnitOfWork = new DigibiebUnitOfWork(_mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockPublisherRepository.Object, _mockLibraryCreditRepository.Object, _mockBookContractRepository.Object);
            _target = new DigibiebBookLicenseExtender(SubSiteCode.LegalIntelligence, _digibiebUnitOfWork, _mockAuthorizer.Object, _mockMailSender.Object, MockSolrSearcher.Object, _mockLibraryAccessRightsManager.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method is verifying a book purchase flow.
        /// Expectation: Response should be successful.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PurchasedBookTest()
        {
            //Arrange
            DigibiebBookEmail bookEmail = null;
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Returns(AccessRightResponseStatus.Success).Callback<SaveCompanyAccessRightRequest>(r =>
            {
                r.IsSendMail = true;
                r.CreditUsed = 10;
            });
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            requestData.EmailTemplateData = new EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)},
            });
            requestData.AccessCodeIds.AddRange(new List<int> { 3957, 136, 143 });
            requestData.AccessCodes.AddRange(CompanyAcessCodes);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebBookDocument).Returns(DigibiebDocument);
            _mockMailSender.Setup(x => x.SendMailtoCustomer(It.IsAny<string>(), It.IsAny<DigibiebBookEmail>(), It.IsAny<EmailTemplate>(), It.IsAny<string>())).Callback((string email, DigibiebBookEmail digibiebBook, EmailTemplate emailTemplate, string publisherName) => bookEmail = digibiebBook);

            //Act
            var actual = _target.Extend(requestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(bookEmail);
            Assert.AreEqual(1, bookEmail.License);
            Assert.AreEqual(50, bookEmail.BookPrice);
            Assert.AreEqual(50, bookEmail.TotalAmount);
            Assert.AreEqual(10, bookEmail.CreditUsed);
            Assert.AreEqual(40, bookEmail.NetAmount);
        }

        /// <summary>
        /// Scenario: Test method is verifying extended license value. 
        /// Expectation: Extended license value should be greater than zero.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExtendLicenseTest()
        {
            //Arrange
            var licenseValue = 0;
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Returns(AccessRightResponseStatus.Success);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Returns(AccessRightResponseStatus.Success).Callback<SaveCompanyAccessRightRequest>(r => r.IsSendMail = true);
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("testUser@test.comx");
            _mockCompanyRepository.Setup(x => x.GetPrimaryContactInformation(It.IsAny<int>())).Returns(new CompanyDTO { Name = "Company-x", ConPerName = "User-1", Postcode = "302084", PhoneNo = "98756548", City = "UO" });
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetPublisherInfo(It.IsAny<string>())).Returns(PublisherInfo);
            requestData.EmailTemplateData = new EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder1() };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957,  License = 5, Price = new decimal(50.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 10, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)},
            });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebBookDocument).Returns(DigibiebDocument);
            _mockMailSender.Setup(x => x.SendMailtoCustomer(It.IsAny<string>(), It.IsAny<DigibiebBookEmail>(), It.IsAny<EmailTemplate>(), It.IsAny<string>())).Callback((string email, DigibiebBookEmail digibiebBook, EmailTemplate emailTemplate, string publisherName) => licenseValue = digibiebBook.License);
            requestData.AccessCodeIds.AddRange(new List<int> { 3957 });
            requestData.AccessCodes.AddRange(CompanyAcessCodes);

            //Act
            var actual = _target.Extend(requestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(10, licenseValue);
        }

        /// <summary>
        /// Scenario: Test method is validating book price. 
        /// Expectation: Expected response should be equal to noaccess.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ValidateBookPriceTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            requestData.EmailTemplateData = new EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder1() };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957,  License = 5, Price = new decimal(50.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 10, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)},
            });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookPrice);
            requestData.AccessCodeIds.AddRange(new List<int> { 3957 });
            requestData.AccessCodes.AddRange(CompanyAcessCodes);

            //Act
            var actual = _target.Extend(requestData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method for verifying unauthorize access when purchasing book. 
        /// Expectation: Expected response should be no access or access denied.
        ///</summary>
        [TestMethod]
        public void AuthorizeAccessTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.BookLicenses.AddRange(new List<BookLicense> { new BookLicense { License = 1, SourceId = 12345 } });
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess> { new DigibiebBookAccess { AccessCodeId = 3957, Price = new decimal(45.00), Publisher = "Kluwer", License = 0, Source = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend", Title = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend", Reference = "A-Ref-123456" } });
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            requestData.AccessCodes.AddRange(CompanyAcessCodes);

            //Act 
            var actual = _target.Extend(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is validating subsite access during purchasing book. 
        /// Expectation: Expected response should be equal to noaccess.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ValidateSubSiteTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.BookLicenses.AddRange(new List<BookLicense> { new BookLicense { License = 1, SourceId = 12345 } });
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess> { new DigibiebBookAccess { AccessCodeId = 3957, Price = new decimal(45.00), Publisher = "Kluwer", License = 0, SourceId = 12345, Source = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend", Title = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend", Reference = "A-Ref-123456" } });
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SingleSubSiteAccess);
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(requestData.CompanyId, 12345)).Returns(BookPurchasedDetails.Clone());
            requestData.AccessCodes.AddRange(CompanyAcessCodes);

            //Act 
            var actual = _target.Extend(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual, "Response status is not equal");

        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company acess codes.
        /// </summary>
        /// <value>
        /// The company acess codes.
        /// </value>
        private static List<CompanyAccessCode> CompanyAcessCodes
        {
            get
            {
                return new List<CompanyAccessCode>
                {
                    new CompanyAccessCode {Id = 3957, CompanyId = 615, SubSiteId = 1, HasAccessToAll = true, IsExcluded = false, PublicationTitleName = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend", PublisherName = "Kluwer"},
                    new CompanyAccessCode {Id = 3957, CompanyId = 615, SubSiteId = 2, HasAccessToAll = true, IsExcluded = false, PublicationTitleName = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend", PublisherName = "Kluwer"},
                    new CompanyAccessCode {Id = 3957, CompanyId = 615, SubSiteId = 3, HasAccessToAll = true, IsExcluded = false, PublicationTitleName = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend", PublisherName = "Kluwer"}
                };
            }
        }

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <value>
        /// The multiple sub site access.
        /// </value>
        private static DataSet SingleSubSiteAccess
        {
            get
            {
                var subSiteInformation = new DataSet("SubSiteInformation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var subSite = new DataTable("SubSite")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                subSite.Clear();
                subSite.Columns.Add("Code", typeof(string));
                subSite.Columns.Add("SiteID", typeof(int));
                var subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "LI";
                subSiteDataRow["SiteID"] = 1;
                subSite.Rows.Add(subSiteDataRow);
                subSiteInformation.Tables.Add(subSite);
                return subSiteInformation;
            }
        }

        /// <summary>
        /// Gets the multiple sub site access.
        /// </summary>
        /// <value>
        /// The multiple sub site access.
        /// </value>
        private static DataSet MultipleSubSiteAccess
        {
            get
            {
                var subSiteInformation = new DataSet("SubSiteInformation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var subSite = new DataTable("SubSite")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                subSite.Clear();
                subSite.Columns.Add("Code", typeof(string));
                subSite.Columns.Add("SiteID", typeof(int));
                var subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "LI";
                subSiteDataRow["SiteID"] = 1;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "PI";
                subSiteDataRow["SiteID"] = 3;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "TI";
                subSiteDataRow["SiteID"] = 2;
                subSite.Rows.Add(subSiteDataRow);
                subSiteInformation.Tables.Add(subSite);
                return subSiteInformation;
            }
        }

        /// <summary>
        /// Gets the book purchased details.
        /// </summary>
        /// <value>
        /// The book purchased details.
        /// </value>
        private static DataSet BookPurchasedDetails
        {
            get
            {
                var purchaseDetails = new DataSet("PurchasedDetails")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var purchasedBookCount = new DataTable("PurchasedDetailsTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                purchasedBookCount.Clear();
                purchasedBookCount.Columns.Add("SourceId", typeof(int));
                purchasedBookCount.Columns.Add("Price", typeof(decimal));
                purchasedBookCount.Columns.Add("PurchasedDate", typeof(DateTime));
                purchasedBookCount.Columns.Add("License", typeof(int));
                purchasedBookCount.Columns.Add("AddedFrom", typeof(string));
                purchasedBookCount.Columns.Add("Reference", typeof(string));
                var dataRow = purchasedBookCount.NewRow();
                dataRow["SourceId"] = 12345;
                dataRow["Price"] = 100.00;
                dataRow["PurchasedDate"] = DateTime.Now.AddDays(-90);
                dataRow["License"] = 3;
                dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
                dataRow["Reference"] = string.Empty;
                purchasedBookCount.Rows.Add(dataRow);
                purchaseDetails.Tables.Add(purchasedBookCount);
                return purchaseDetails;
            }
        }

        /// <summary>
        /// Emails the template Global placeholder.
        /// </summary>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        private static Dictionary<string, string> EmailTemplateGlobalPlaceholder()
        {
            var globalPlaceholders = new Dictionary<string, string>
            {
                {Placeholder.GlobalLoggedInUserEmail, "GlobalPlaceholders 1"},
                {Placeholder.GlobalBasicImagePath, "GlobalPlaceholders 2"}
            };
            return globalPlaceholders;
        }

        /// <summary>
        /// Emails the template global placeholder1.
        /// </summary>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        private static Dictionary<string, string> EmailTemplateGlobalPlaceholder1()
        {
            var globalPlaceholders = new Dictionary<string, string>
            {
                {Placeholder.GlobalLoggedInUserEmail, string.Empty},
                {Placeholder.GlobalBasicImagePath, "GlobalPlaceholders 2"}
            };
            return globalPlaceholders;
        }

        /// <summary>
        /// Gets the digibieb document.
        /// </summary>
        /// <value>
        /// The digibieb document.
        /// </value>
        private static SolrResult DigibiebDocument
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.Authors,new [] { "Broek van den, J.H.G.","Dresden, M.J." } ),
                                new DocumentField(SearchIndex.IsbnIssn,  "9789013150995"),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.BookPrice, 50.0f)
                            }
                        }
                    }
                };

            }
        }

        /// <summary>
        /// Gets the digibieb book document.
        /// </summary>
        /// <value>
        /// The digibieb book document.
        /// </value>
        private static SolrResult DigibiebBookDocument
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.BookPrice, 50.0f)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the book price.
        /// </summary>
        /// <value>
        /// The book price.
        /// </value>
        private static SolrResult BookPrice
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.BookPrice, 150.0f)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the publisher information.
        /// </summary>
        /// <value>
        /// The publisher information.
        /// </value>
        private static DataSet PublisherInfo
        {
            get
            {
                var salesReport = new DataSet("Publisher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable("Piblsiher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("BillingEmailAddress", typeof(string));
                dataTable.Columns.Add("BillingMethod", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["BillingEmailAddress"] = "publisher@li.comx";
                dataRow["BillingMethod"] = KnowhowBillingMethodType.Direct;
                dataTable.Rows.Add(dataRow);
                salesReport.Tables.Add(dataTable);
                return salesReport;
            }
        }

        #endregion

    }
}