using LI.BusinessLayer.Language;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.Source;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using PublicationTitle = LI.Model.BusinessModel.Source.PublicationTitle;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Public source management test class
    /// </summary>
    [TestClass]
    public class PublicSourceManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublicSourceManagement _target;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock public sources access repository
        /// </summary>
        private Mock<IPublicSourcesAccessRepository> _mockPublicSourcesAccessRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock language list provider
        /// </summary>
        private Mock<ILanguageListProvider> _mockLanguageListProvider;

        /// <summary>
        /// The mock public sources language access repository
        /// </summary>
        private Mock<IPublicSourcesLanguageAccessRepository> _mockPublicSourcesLanguageAccessRepository;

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
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockPublicSourcesAccessRepository = new Mock<IPublicSourcesAccessRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLanguageListProvider = new Mock<ILanguageListProvider>();
            _mockPublicSourcesLanguageAccessRepository = new Mock<IPublicSourcesLanguageAccessRepository>();
            _target = new PublicSourceManagement(SubSiteCode.LegalIntelligence, _mockPublicationTitleRepository.Object, _mockPublicSourcesAccessRepository.Object, _mockSubSiteInformation.Object, _mockLanguageListProvider.Object, _mockPublicSourcesLanguageAccessRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: test to get public source details.
        /// Expectation: returns public source data with mapping with sub-site.
        /// </summary>
        [TestMethod]
        public void GetNullPublicSourceDetailsTest()
        {
            //Arrange
            _mockPublicationTitleRepository.Setup(x => x.GetAllPublicSourcesData()).Returns(EmptyPublicSourceDataSet);

            //Act
            var actual = _target.GetPublicSourceDetails();

            //Assert
            Assert.IsNull(actual);
            _mockPublicSourcesAccessRepository.Verify(x => x.GetPublicSourcesMappingData(), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetAllSubSites(), Times.Never);
        }

        /// <summary>
        /// Scenario: test to get public source details.
        /// Expectation: returns public source data with mapping with sub-site.
        /// </summary>
        [TestMethod]
        public void GetPublicSourceDetailsTest()
        {
            //Arrange
            _mockPublicationTitleRepository.Setup(x => x.GetAllPublicSourcesData()).Returns(PublicSourceDataSet);
            _mockPublicSourcesAccessRepository.Setup(x => x.GetPublicSourcesMappingData()).Returns(PublicSourceMappingData);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSiteInformation);
            _mockLanguageListProvider.Setup(x => x.GetLanguageList()).Returns(new List<LanguageDetail> { new LanguageDetail { CultureCode = CultureCode.DutchNetherlands, Id = 1, Name = "Dutch-Netherlands" } });

            //Act
            var actual = _target.GetPublicSourceDetails();

            //Assert
            Assert.IsNotNull(actual);
            var publicSourceDetails = (List<PublicSourceDetails>)actual;
            var publicationTitles = (List<PublicationTitle>)publicSourceDetails[0].PublicationTitles;
            var subSites = ((List<SubSiteMapper>)((List<PublicationTitle>)publicSourceDetails[0].PublicationTitles)[0].SubSites)[0];
            Assert.AreEqual(8, publicSourceDetails[0].PublisherId);
            Assert.AreEqual("Berghauser Pont", publicSourceDetails[0].PublisherName);
            Assert.AreEqual(731, publicationTitles[0].Id);
            Assert.AreEqual("HelloBackoffice", publicationTitles[0].Name);
            Assert.AreEqual(1, subSites.SubSiteId);
            Assert.AreEqual("TI", subSites.SubSiteCode);
            Assert.AreEqual(false, subSites.IsMapped);
        }

        /// <summary>
        /// Scenario: Test SavePublicSourceMapping method with public source mapping data.
        /// Expectation: SavePublicSourceMapping should call repository method from business and returns success response.
        /// </summary>
        [TestMethod]
        public void SavePublicSourceMappingTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            _mockPublicSourcesAccessRepository.Setup(x => x.GetPublicSourcesMappingData()).Returns(PublicSourceMappingData);
            _mockPublicSourcesAccessRepository.Setup(x => x.Add(It.IsAny<List<PublicSourcesAccess>>())).Verifiable();
            _mockPublicSourcesAccessRepository.Setup(x => x.Delete(It.IsAny<List<PublicSourcesAccess>>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSiteInformation);
            _mockPublicationTitleRepository.Setup(x => x.GetAllPublicSourcesData()).Returns(PublicSourceDataSet);
            _mockPublicSourcesLanguageAccessRepository.Setup(x => x.GetPublicSourcesLanguagesMappingData()).Returns(PublicSourceLanguageMappingData);
            _mockPublicSourcesLanguageAccessRepository.Setup(x => x.Add(It.IsAny<List<PublicSourcesLanguageAccess>>())).Verifiable();
            _mockPublicSourcesLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<ICollection<PublicSourcesLanguageAccess>>())).Verifiable();

            //Act
            var actual = _target.SavePublicSourceMapping(AddPublicSourceDetails);

            //Assert
            _mockPublicSourcesAccessRepository.Verify();
            Assert.AreEqual(expectedStatus, actual);
            _mockPublicSourcesLanguageAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<PublicSourcesLanguageAccess>>()), Times.Once);
            _mockPublicSourcesLanguageAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<PublicSourcesLanguageAccess>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test SavePublicSourceMapping method with public source mapping data.
        /// Expectation: SavePublicSourceMapping should call repository method from business and returns success response.
        /// </summary>
        [TestMethod]
        public void SavePublicSourceMappingWithUnauthorizedPublicationIdTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockPublicationTitleRepository.Setup(x => x.GetAllPublicSourcesData()).Returns(PublicSourceDataSet);


            //Act
            var actual = _target.SavePublicSourceMapping(UnauthorisePublicationIdAddPublicSourceDetails);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockPublicSourcesAccessRepository.Verify(x => x.GetPublicSourcesMappingData(), Times.Never);
            _mockPublicSourcesAccessRepository.Verify(x => x.Add(It.IsAny<List<PublicSourcesAccess>>()), Times.Never);
            _mockPublicSourcesAccessRepository.Verify(x => x.Delete(It.IsAny<List<PublicSourcesAccess>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test SavePublicSourceMapping method with public source mapping data.
        /// Expectation: SavePublicSourceMapping should call repository method from business and returns success response.
        /// </summary>
        [TestMethod]
        public void SavePublicSourceMappingNoAccessWithUnauthorizedSubSiteIdTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockPublicationTitleRepository.Setup(x => x.GetAllPublicSourcesData()).Returns(PublicSourceDataSet);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSiteInformation);

            //Act
            var actual = _target.SavePublicSourceMapping(UnauthoriseSubsiteIdAddPublicSourceDetails);

            //Assert
            SavePublicSourceMappingCommonAsserts(actual, expectedStatus);
        }

        /// <summary>
        /// Scenario: Test SavePublicSourceMapping method with public source mapping data.
        /// Expectation: SavePublicSourceMapping should call repository method from business and returns fail response.
        /// </summary>
        [TestMethod]
        public void SavePublicSourceMappingWithNullRequestDataTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Failure;

            //Act
            var actual = _target.SavePublicSourceMapping(null);

            //Assert
            SavePublicSourceMappingCommonAsserts(actual, expectedStatus);
        }

        /// <summary>
        /// Scenario: Test SavePublicSourceMapping method with public source mapping data.
        /// Expectation: SavePublicSourceMapping should call repository method from business and returns success response.
        /// </summary>
        [TestMethod]
        public void SavePublicSourceMappingWithNullPublicSourceMappingDataTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            _mockPublicSourcesAccessRepository.Setup(x => x.GetPublicSourcesMappingData()).Returns(NullPublicSourceMappingData);
            _mockPublicSourcesAccessRepository.Setup(x => x.Add(It.IsAny<List<PublicSourcesAccess>>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(SubSiteInformation);
            _mockPublicationTitleRepository.Setup(x => x.GetAllPublicSourcesData()).Returns(PublicSourceDataSet);
            _mockPublicSourcesLanguageAccessRepository.Setup(x => x.GetPublicSourcesLanguagesMappingData()).Returns(PublicSourceLanguageMappingData);
            _mockPublicSourcesLanguageAccessRepository.Setup(x => x.Add(It.IsAny<List<PublicSourcesLanguageAccess>>())).Verifiable();
            _mockPublicSourcesLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<ICollection<PublicSourcesLanguageAccess>>())).Verifiable();

            //Act
            var actual = _target.SavePublicSourceMapping(AddPublicSourceDetails);

            //Assert
            _mockPublicSourcesAccessRepository.Verify();
            Assert.AreEqual(expectedStatus, actual);
            _mockPublicSourcesLanguageAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<PublicSourcesLanguageAccess>>()), Times.Once);
            _mockPublicSourcesLanguageAccessRepository.Verify(x => x.Delete(It.IsAny<ICollection<PublicSourcesLanguageAccess>>()), Times.Once);
        }

        /// <summary>
        /// Saves the public source mapping common asserts.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="expectedStatus">The expected status.</param>
        private void SavePublicSourceMappingCommonAsserts(string actual, string expectedStatus)
        {
            Assert.AreEqual(expectedStatus, actual);
            _mockPublicSourcesAccessRepository.Verify(x => x.GetPublicSourcesMappingData(), Times.Never);
            _mockPublicSourcesAccessRepository.Verify(x => x.Add(It.IsAny<List<PublicSourcesAccess>>()), Times.Never);
            _mockPublicSourcesAccessRepository.Verify(x => x.Delete(It.IsAny<List<PublicSourcesAccess>>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the empty public source data table.
        /// </summary>
        /// <value>
        /// The empty public source data table.
        /// </value>
        private static DataTable EmptyPublicSourceDataTable
        {
            get
            {
                var selectedData = new DataTable("PublicSource") { Locale = CultureInfo.InvariantCulture };
                selectedData.Clear();
                selectedData.Columns.Add("DisplayCode", typeof(string));
                selectedData.Columns.Add("Name", typeof(string));
                selectedData.Columns.Add("PublisherName", typeof(string));
                selectedData.Columns.Add("PublisherId", typeof(int));
                selectedData.Columns.Add("Id", typeof(int));
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the empty public source data set.
        /// </summary>
        /// <value>
        /// The empty public source data set.
        /// </value>
        private static DataSet EmptyPublicSourceDataSet
        {
            get
            {
                var response = new DataSet("PublicSource") { Locale = CultureInfo.InvariantCulture };
                var publicSourceDetailTable = EmptyPublicSourceDataTable;
                response.Tables.Add(publicSourceDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the public source data table.
        /// </summary>
        /// <value>
        /// The public source data table.
        /// </value>
        private static DataTable PublicSourceDataTable
        {
            get
            {
                var selectedData = new DataTable("PublicSource") { Locale = CultureInfo.InvariantCulture };
                selectedData.Clear();
                selectedData.Columns.Add("DisplayCode", typeof(string));
                selectedData.Columns.Add("Name", typeof(string));
                selectedData.Columns.Add("PublisherName", typeof(string));
                selectedData.Columns.Add("PublisherId", typeof(int));
                selectedData.Columns.Add("Id", typeof(int));
                var dataRow = selectedData.NewRow();
                dataRow["DisplayCode"] = "HelloBackoffice";
                dataRow["Name"] = "HelloBackoffice";
                dataRow["PublisherName"] = "Berghauser Pont";
                dataRow["PublisherId"] = 8;
                dataRow["Id"] = 731;
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["DisplayCode"] = "ARBAC";
                dataRow["Name"] = "Academie voor Arbeidsrecht";
                dataRow["PublisherName"] = "BJU";
                dataRow["PublisherId"] = 7;
                dataRow["Id"] = 2451;
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the public source data set.
        /// </summary>
        /// <value>
        /// The public source data set.
        /// </value>
        private static DataSet PublicSourceDataSet
        {
            get
            {
                var response = new DataSet("PublicSource") { Locale = CultureInfo.InvariantCulture };
                var publicSourceDetailTable = PublicSourceDataTable;
                response.Tables.Add(publicSourceDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the public source mapping data.
        /// </summary>
        /// <value>
        /// The public source mapping data.
        /// </value>
        public static ICollection<PublicSourcesAccess> PublicSourceMappingData => new List<PublicSourcesAccess>
        {
            new PublicSourcesAccess
            {
                ID = 1,
                SiteID = 1,
                PubTitleID = 8
            },
            new PublicSourcesAccess
            {
                ID = 1,
                SiteID = 2,
                PubTitleID = 8
            },
            new PublicSourcesAccess
            {
                ID = 1,
                SiteID = 2,
                PubTitleID = 2451
            }
        };

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public static List<Model.BusinessModel.SubSite.SubSiteInformation> SubSiteInformation => new List<Model.BusinessModel.SubSite.SubSiteInformation>
        {
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 1,
                Code = "TI"
            },
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 2,
                Code = "PI"
            },
            new Model.BusinessModel.SubSite.SubSiteInformation
            {
                Id = 3,
                Code = "LI"
            }
        };

        /// <summary>
        /// Gets the add public source details.
        /// </summary>
        /// <value>
        /// The add public source details.
        /// </value>
        private static List<PublicSourceDetails> AddPublicSourceDetails =>
            new List<PublicSourceDetails>
            {
                new PublicSourceDetails
                {
                    PublisherId = 8,
                    PublisherName = "Berghauser Pont",
                    PublicationTitles = new List<PublicationTitle>
                    {
                        new PublicationTitle
                        {
                            Id = 731,
                            Name = "HelloBackoffice",
                            SubSites = new List<SubSiteMapper>
                            {
                                new SubSiteMapper
                                {
                                    SubSiteId = 1,
                                    SubSiteCode = "TI",
                                    IsMapped = true
                                },
                                new SubSiteMapper
                                {
                                    SubSiteId = 2,
                                    SubSiteCode = "PI",
                                    IsMapped = true
                                }
                            },
                            Languages = new List<LanguageMapping>
                            {
                                new LanguageMapping
                                {
                                    LanguageId = 1,
                                    LanguageCode = CultureCode.DutchNetherlands,
                                    IsMapped = true
                                }
                            }
                        }
                    }
                },
                new PublicSourceDetails
                {
                    PublisherId = 8,
                    PublisherName = "BJU",
                    PublicationTitles = new List<PublicationTitle>
                    {
                        new PublicationTitle
                        {
                            Id = 2451,
                            Name = "ARBAC - Academie voor Arbeidsrecht",
                            SubSites = new List<SubSiteMapper>
                            {
                                new SubSiteMapper
                                {
                                    SubSiteId = 1,
                                    SubSiteCode = "TI",
                                    IsMapped = true
                                },
                                new SubSiteMapper
                                {
                                    SubSiteId = 2,
                                    SubSiteCode = "PI",
                                    IsMapped = false
                                }
                            },
                            Languages = new List<LanguageMapping>
                            {
                                new LanguageMapping
                                {
                                    LanguageId = 3,
                                    LanguageCode = CultureCode.FrenchBelgium,
                                    IsMapped = true
                                },
                                new LanguageMapping
                                {
                                    LanguageId = 1,
                                    LanguageCode = CultureCode.DutchNetherlands,
                                    IsMapped = false
                                }
                            }
                        }
                    }
                }

            };

        /// <summary>
        /// Gets the unauthorise publication identifier add public source details.
        /// </summary>
        /// <value>
        /// The unauthorise publication identifier add public source details.
        /// </value>
        private static List<PublicSourceDetails> UnauthorisePublicationIdAddPublicSourceDetails
        {
            get
            {
                return new List<PublicSourceDetails>
                    {
                        new PublicSourceDetails
                            {
                                PublisherId = 8,
                                PublisherName = "Berghauser Pont",
                                PublicationTitles = new List<PublicationTitle>
                                    {
                                        new PublicationTitle
                                            {
                                                Id = 7315,
                                                Name = "HelloBackoffice",
                                                SubSites = new List<SubSiteMapper>
                                                    {
                                                        new SubSiteMapper
                                                            {
                                                                SubSiteId = 1,
                                                                SubSiteCode = "TI",
                                                                IsMapped = false
                                                            },
                                                        new SubSiteMapper
                                                            {
                                                                SubSiteId = 2,
                                                                SubSiteCode = "PI",
                                                                IsMapped = false
                                                            }
                                                    }
                                            }
                                    }
                            },
                        new PublicSourceDetails
                            {
                                PublisherId = 8,
                                PublisherName = "BJU",
                                PublicationTitles = new List<PublicationTitle>
                                    {
                                        new PublicationTitle
                                            {
                                                Id = 2451,
                                                Name = "ARBAC - Academie voor Arbeidsrecht",
                                                SubSites = new List<SubSiteMapper>
                                                    {
                                                        new SubSiteMapper
                                                            {
                                                                SubSiteId = 1,
                                                                SubSiteCode = "TI",
                                                                IsMapped = false
                                                            },
                                                        new SubSiteMapper
                                                            {
                                                                SubSiteId = 2,
                                                                SubSiteCode = "PI",
                                                                IsMapped = true
                                                            }
                                                    }
                                            }
                                    }
                            }

                    };
            }
        }

        /// <summary>
        /// Gets the unauthorise subsite identifier add public source details.
        /// </summary>
        /// <value>
        /// The unauthorise subsite identifier add public source details.
        /// </value>
        private static List<PublicSourceDetails> UnauthoriseSubsiteIdAddPublicSourceDetails
        {
            get
            {
                return new List<PublicSourceDetails>
                    {
                        new PublicSourceDetails
                            {
                                PublisherId = 8,
                                PublisherName = "Berghauser Pont",
                                PublicationTitles = new List<PublicationTitle>
                                    {
                                        new PublicationTitle
                                            {
                                                Id = 731,
                                                Name = "HelloBackoffice",
                                                SubSites = new List<SubSiteMapper>
                                                    {
                                                        new SubSiteMapper
                                                            {
                                                                SubSiteId = 5,
                                                                SubSiteCode = "TI",
                                                                IsMapped = false
                                                            },
                                                        new SubSiteMapper
                                                            {
                                                                SubSiteId = 2,
                                                                SubSiteCode = "PI",
                                                                IsMapped = false
                                                            }
                                                    }
                                            }
                                    }
                            },
                        new PublicSourceDetails
                            {
                                PublisherId = 8,
                                PublisherName = "BJU",
                                PublicationTitles = new List<PublicationTitle>
                                    {
                                        new PublicationTitle
                                            {
                                                Id = 2451,
                                                Name = "ARBAC - Academie voor Arbeidsrecht",
                                                SubSites = new List<SubSiteMapper>
                                                    {
                                                        new SubSiteMapper
                                                            {
                                                                SubSiteId = 1,
                                                                SubSiteCode = "TI",
                                                                IsMapped = false
                                                            },
                                                        new SubSiteMapper
                                                            {
                                                                SubSiteId = 2,
                                                                SubSiteCode = "PI",
                                                                IsMapped = true
                                                            }
                                                    }
                                            }
                                    }
                            }

                    };
            }
        }

        /// <summary>
        /// Gets the null public source mapping data.
        /// </summary>
        /// <value>
        /// The null public source mapping data.
        /// </value>
        public static ICollection<PublicSourcesAccess> NullPublicSourceMappingData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the public source language mapping data.
        /// </summary>
        /// <value>
        /// The public source language mapping data.
        /// </value>
        public static ICollection<PublicSourcesLanguageAccess> PublicSourceLanguageMappingData =>
            new List<PublicSourcesLanguageAccess>
            {
                new PublicSourcesLanguageAccess
                {
                    LanguageId = 1,
                    Id = 22,
                    PublicationTitleId = 2451
                },
                new PublicSourcesLanguageAccess
                {
                    LanguageId = 2,
                    Id = 25,
                    PublicationTitleId = 35
                }
            };

        #endregion
    }
}
