using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Digibieb
{

    /// <summary>
    /// Library Book Mismatch Finder Test Class
    /// </summary>
    [TestClass]
    public class LibraryBookMismatchFinderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookMismatchFinder _target;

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

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private IDigibiebUnitOfWork _digibiebUnitOfWork;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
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
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _digibiebUnitOfWork = new DigibiebUnitOfWork(_mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockPublisherRepository.Object, _mockLibraryCreditRepository.Object, _mockBookContractRepository.Object);
            _target = new LibraryBookMismatchFinder(SubSiteCode.LegalIntelligence, _digibiebUnitOfWork, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Method is verifying missing access code
        /// from database.
        /// Expectation: Expected result should contain missing library access codes. 
        /// </summary>
        [TestMethod]
        public void GetMissingCodeFromDatabaseTest()
        {
            //Assert
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 3 }).Returns(AllLibraryBooksSourceAndAccessCode);
            _mockAccessCodeRepository.Setup(x => x.GetAllLibraryAccessCodes()).Returns(new List<string>
            {
                "DIGIBIEB_1", "DIGIBIEB_2"
            });

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("z", actual.ElementAt(0).BookTitle);
            Assert.AreEqual("DIGIBIEB_3", actual.ElementAt(0).AccessCode);
            Assert.AreEqual(string.Empty, actual.ElementAt(0).Company);
            Assert.AreEqual("BJu", actual.ElementAt(0).Publisher);
            Assert.AreEqual("9789462908284", actual.ElementAt(0).Isbn);
            Assert.AreEqual("Toegangscode ontbreekt in database", actual.ElementAt(0).Status);
        }

        /// <summary>
        /// Scenario: Method is verifying invalid book license.   
        /// Expectation: Expected result should contain items. 
        /// </summary>
        [TestMethod]
        public void InvalidLicenseExistTest()
        {
            //Assert
            _mockBookLicenseRepository.Setup(x => x.GetInvalidBookLicense()).Returns(new List<BookLicenseDTO>
                {
                    new BookLicenseDTO
                    {
                        SourceId = 1, CompanyName = "xyz"
                    },
                    new BookLicenseDTO
                    {
                        SourceId = 2, CompanyName = "abc"
                    }
                }
            );
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookAccessCodes);
            _mockAccessCodeRepository.Setup(x => x.GetAllLibraryAccessCodes()).Returns(new List<string>
            {
                "DIGIBIEB_1","DIGIBIEB_2"
            });

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("x", actual.ElementAt(0).BookTitle);
            Assert.AreEqual("DIGIBIEB_1", actual.ElementAt(0).AccessCode);
            Assert.AreEqual("xyz", actual.ElementAt(0).Company);
            Assert.AreEqual("Kluwer", actual.ElementAt(0).Publisher);
            Assert.AreEqual("9789031205684", actual.ElementAt(0).Isbn);
            Assert.AreEqual("Ongeldige licentie", actual.ElementAt(0).Status);
            Assert.AreEqual("y", actual.ElementAt(1).BookTitle);
            Assert.AreEqual("DIGIBIEB_2", actual.ElementAt(1).AccessCode);
            Assert.AreEqual("abc", actual.ElementAt(1).Company);
            Assert.AreEqual("BJu", actual.ElementAt(1).Publisher);
            Assert.AreEqual("9789462907232", actual.ElementAt(1).Isbn);
            Assert.AreEqual("Ongeldige licentie", actual.ElementAt(1).Status);
        }

        /// <summary>
        /// Scenario: Method is verifying invalid book license
        /// when no invalid book license exist in db.
        /// Expectation: Expected result should not contain any items. 
        /// </summary>
        [TestMethod]
        public void NoInvalidLicenseExistTest()
        {
            //Assert
            _mockBookLicenseRepository.Setup(x => x.GetInvalidBookLicense()).Returns(new List<BookLicenseDTO>());

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Method is verifying the call of GetMissingCodeFromSolr.
        /// Expectation: Expected result should contain missing
        /// books which is not available in solr. 
        /// </summary>
        [TestMethod]
        public void GetMissingCodeFromSolrTest()
        {
            //Assert

            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 3 }).Returns(AllLibraryBooksSourceAndAccessCode);
            _mockCompanyAccessRepository.Setup(x => x.GetAllAssignedLibraryBookAccessCodes()).Returns(new List<AccessCodesDTO>
            {
               new AccessCodesDTO{AccessCode1 ="DIGIBIEB_4",CompanyName = "xyz"}
            });

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("DIGIBIEB_4", actual.ElementAt(0).AccessCode);
            Assert.AreEqual("xyz", actual.ElementAt(0).Company);
            Assert.AreEqual("Boek ontbreekt in Solr", actual.ElementAt(0).Status);
        }



        /// <summary>
        /// Scenario: Method is verifying the call of MissingBookLicenseEntry.
        /// Expectation: Expected result should contain missing
        /// entries from Book license tables. 
        /// </summary>
        [TestMethod]
        public void GetMissingBookLicenseEntryTest()
        {
            //Assert
            var solrResult = new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.SourceId,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("1", 1),
                            new KeyValuePair<string, int>("2", 1),
                            new KeyValuePair<string, int>("3", 1),
                            new KeyValuePair<string, int>("4", 1),
                            new KeyValuePair<string, int>("5", 1)
                        }
                    }
                }
            };
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 3 }).Returns(AllLibraryBooksSourceAndAccessCode).Returns(solrResult).Returns(MissingLibraryBook);
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccesses(It.IsAny<int>())).Returns(new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_1", CompanyName = "xyz", CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_2", CompanyName = "xyz", CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_3", CompanyName = "xyz", CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_4", CompanyName = "xyz", CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_5", CompanyName = "xyz", CompID = 1}
            });
            _mockBookLicenseRepository.Setup(x => x.GetBookLicensesSourceIds(It.IsAny<int>())).Returns(new List<int>()
            {
                1,2,3,4
            });
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAllottedCompanyIds()).Returns(new List<int> { 1 });

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("xyz", actual.ElementAt(0).Company);
            Assert.AreEqual("y", actual.ElementAt(0).BookTitle);
            Assert.AreEqual("BJu", actual.ElementAt(0).Publisher);
            Assert.AreEqual("9789462907232", actual.ElementAt(0).Isbn);
            Assert.AreEqual("Invoer van boeklicentie ontbreekt", actual.ElementAt(0).Status);
        }

        /// <summary>
        /// Scenario: This test method is verifying the missing access code of entitlement document from database. 
        /// Expectation: Expected result should contain missing entitelment access code. 
        /// </summary>
        [TestMethod]
        public void EntitlementAccessCodeMissingFromDatabaseTest()
        {
            //Assert
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 4 }).Returns(EntitlelmentDocuments);
            _mockAccessCodeRepository.Setup(x => x.GetAllLibraryAccessCodes()).Returns(new List<string>
            {
               "DIGIBIEB_1" ,"DIGIBIEB_2", "DIGIBIEB_3"
            });

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("Source-x", actual.ElementAt(0).BookTitle);
            Assert.AreEqual("DIGIBIEB_4", actual.ElementAt(0).AccessCode);
            Assert.AreEqual("Toegangscode ontbreekt in database", actual.ElementAt(0).Status);
        }

        /// <summary>
        /// Scenario: This test method is verifying the purchased book missing from solr. 
        /// Expectation: Expected result should contain missing book details. 
        /// </summary>
        [TestMethod]
        public void EntitlementSourceMissingFromSolrTest()
        {
            //Assert
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 3 }).Returns(BjuEntitlementDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAllAssignedLibraryBookAccessCodes()).Returns(new List<AccessCodesDTO>
            {
               new AccessCodesDTO{AccessCode1 ="DIGIBIEB_1",CompanyName = "xyz"},
               new AccessCodesDTO{AccessCode1 ="DIGIBIEB_2",CompanyName = "xyz"},
               new AccessCodesDTO{AccessCode1 ="DIGIBIEB_3",CompanyName = "xyz"},
               new AccessCodesDTO{AccessCode1 ="DIGIBIEB_4",CompanyName = "xyz"},
            });

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("DIGIBIEB_4", actual.ElementAt(0).AccessCode);
            Assert.AreEqual("xyz", actual.ElementAt(0).Company);
            Assert.AreEqual("Boek ontbreekt in Solr", actual.ElementAt(0).Status);
        }

        #endregion

        #region Test Data


        /// <summary>
        /// Gets the entitlelment documents.
        /// </summary>
        /// <value>
        /// The entitlelment documents.
        /// </value>
        private static SolrResult EntitlelmentDocuments
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 4,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_1","DIGIBIEBCOLL_BJU_BP_BAS"}),
                                new DocumentField(SearchIndex.Source, new[] {"x"})
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_2"}),
                                new DocumentField(SearchIndex.Source, new[] {"y"})
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_3"}),
                                new DocumentField(SearchIndex.Source, new[] {"z"})
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_4","DIGIBIEBCOLL_BJU_BP_BAS"}),
                                new DocumentField(SearchIndex.Source, new[] {"Source-x"})
                            }
                        },
                    }
                };
            }
        }


        /// <summary>
        /// Gets the bju entitlement documents.
        /// </summary>
        /// <value>
        /// The bju entitlement documents.
        /// </value>
        private static SolrResult BjuEntitlementDocuments
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_1","DIGIBIEBCOLL_BJU_BP_BAS"}),
                                new DocumentField(SearchIndex.Source, new[] {"x"}),
                                new DocumentField(SearchIndex.SourceId, 1)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_2","DIGIBIEBCOLL_BJU_BP_VBR"}),
                                new DocumentField(SearchIndex.Source, new[] {"y"}),
                                new DocumentField(SearchIndex.SourceId, 2)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_3","DIGIBIEBCOLL_BJU_BP_BEL"}),
                                new DocumentField(SearchIndex.Source, new[] {"z"}),
                                new DocumentField(SearchIndex.SourceId, 3)
                            }
                        }
                    }
                };
            }
        }


        /// <summary>
        /// Gets all library books source and access code.
        /// </summary>
        /// <value>
        /// All library books source and access code.
        /// </value>
        private static SolrResult AllLibraryBooksSourceAndAccessCode
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_1"}),
                                new DocumentField(SearchIndex.Source, new[] {"x"}),
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.IsbnIssn, "9789031205684"),
                                new DocumentField(SearchIndex.SourceId, 1)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_2"}),
                                new DocumentField(SearchIndex.Source, new[] {"y"}),
                                new DocumentField(SearchIndex.Publisher, "BJu"),
                                new DocumentField(SearchIndex.IsbnIssn, "9789462907232"),
                                new DocumentField(SearchIndex.SourceId, 2)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_3"}),
                                new DocumentField(SearchIndex.Source, new[] {"z"}),
                                new DocumentField(SearchIndex.Publisher, "BJu"),
                                new DocumentField(SearchIndex.IsbnIssn, "9789462908284"),
                                new DocumentField(SearchIndex.SourceId, 3)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the digibieb access documents.
        /// </summary>
        /// <value>
        /// The digibieb access documents.
        /// </value>
        private static SolrResult BookAccessCodes
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_1"}),
                                new DocumentField(SearchIndex.Source, new[] {"x"}),
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.IsbnIssn, "9789031205684"),
                                new DocumentField(SearchIndex.SourceId, 1)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_2"}),
                                new DocumentField(SearchIndex.Source, new[] {"y"}),
                                new DocumentField(SearchIndex.Publisher, "BJu"),
                                new DocumentField(SearchIndex.IsbnIssn, "9789462907232"),
                                new DocumentField(SearchIndex.SourceId, 2)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the missing library book.
        /// </summary>
        /// <value>
        /// The missing library book.
        /// </value>
        private static SolrResult MissingLibraryBook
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
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_2"}),
                                new DocumentField(SearchIndex.Source, new[] {"y"}),
                                new DocumentField(SearchIndex.Publisher, "BJu"),
                                new DocumentField(SearchIndex.IsbnIssn, "9789462907232"),
                                new DocumentField(SearchIndex.SourceId, 5)
                            }
                        }
                    }
                };
            }
        }


        #endregion
    }
}
