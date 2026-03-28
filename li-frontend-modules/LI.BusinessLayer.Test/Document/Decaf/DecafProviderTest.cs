using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Document.Decaf;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using DecafData = LI.BusinessLayer.Document.Data.DecafData;
using Decision = LI.BusinessLayer.Document.Data.Decision;

namespace LI.BusinessLayer.Test.Document.Decaf
{
    /// <summary>
    /// Decaf provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DecafProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDecafProvider _target;

        /// <summary>
        /// The mock decaf client
        /// </summary>
        private Mock<IDecafClient> _mockDecafClient;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            const string subSiteCode = "LI";
            _mockDecafClient = new Mock<IDecafClient>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new DecafProvider(subSiteCode, _mockDecafClient.Object, _mockPublicationTitlesRepository.Object, MockSolrSearcher.Object, _mockSubSiteInformation.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method .
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDecafInformationTest()
        {
            //Arrange
            var decafRequest = new DecafRequest
            {
                UserId = 115416,
                CompanyId = 832
            };
            decafRequest.DocumentIds.AddRange(new List<string> { "345566", "345587" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPublicationTitlesRepository.Setup(x => x.GetDecafAccessCodeCount(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(4);
            _mockDecafClient.Setup(x => x.GetAccessToken()).Returns("KdyJhbGciOiJSUzIKKjHd1NiIs");
            _mockDecafClient.Setup(x => x.GetInformation(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(DecafResponse);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentDetails);

            //Act
            var actual = _target.GetDecafInformation(decafRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.IsAccessible);
            Assert.AreEqual(2, actual.DecafMetadata.ElementAt(0).Claims.Count);
            Assert.AreEqual(1, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.Count);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Label, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Label);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Outcome);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.ElementAt(0).Label, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.ElementAt(0).Label);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.ElementAt(0).Outcome);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).LegalGrounds.Count, actual.DecafMetadata.ElementAt(0).LegalGrounds.Count);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).Outcome);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).Label, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).Label);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.ElementAt(0).Label, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.ElementAt(0).Label);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.ElementAt(0).Outcome);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(2).Particularities.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(2).Particularities.ElementAt(0).Outcome);
            Assert.AreEqual(DecafInformation.DecafMetadata.ElementAt(2).Particularities.ElementAt(0).Label, actual.DecafMetadata.ElementAt(2).Particularities.ElementAt(0).Label);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method with only legal grounds.
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDecafInformationWithLegalGroundsTest()
        {
            //Arrange
            var decafRequest = new DecafRequest
            {
                UserId = 115416,
                CompanyId = 832
            };
            decafRequest.DocumentIds.AddRange(new List<string> { "345566", "345587" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPublicationTitlesRepository.Setup(x => x.GetDecafAccessCodeCount(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(4);
            _mockDecafClient.Setup(x => x.GetAccessToken()).Returns("KdyJhbGciOiJSUzIKKjHd1NiIs");
            _mockDecafClient.Setup(x => x.GetInformation(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(DecafResponseWithLegalGrounds);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentDetails);

            //Act
            var actual = _target.GetDecafInformation(decafRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.IsAccessible);
            Assert.AreEqual(1, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.Count);
            Assert.AreEqual(DecafInformationWithLegalGrounds.DecafMetadata.ElementAt(0).LegalGrounds.Count, actual.DecafMetadata.ElementAt(0).LegalGrounds.Count);
            Assert.AreEqual(DecafInformationWithLegalGrounds.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).Outcome);
            Assert.AreEqual(DecafInformationWithLegalGrounds.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).Label, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).Label);
            Assert.AreEqual(DecafInformationWithLegalGrounds.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.ElementAt(0).Label, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.ElementAt(0).Label);
            Assert.AreEqual(DecafInformationWithLegalGrounds.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(0).LegalGrounds.ElementAt(0).DecafDetails.ElementAt(0).Outcome);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method with only claims.
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDecafInformationWithClaimsTest()
        {
            //Arrange
            var decafRequest = new DecafRequest
            {
                UserId = 115416,
                CompanyId = 832
            };
            decafRequest.DocumentIds.AddRange(new List<string> { "345566", "345587" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPublicationTitlesRepository.Setup(x => x.GetDecafAccessCodeCount(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(4);
            _mockDecafClient.Setup(x => x.GetAccessToken()).Returns("KdyJhbGciOiJSUzIKKjHd1NiIs");
            _mockDecafClient.Setup(x => x.GetInformation(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(DecafResponseWithClaims);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentDetails);

            //Act
            var actual = _target.GetDecafInformation(decafRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.IsAccessible);
            Assert.AreEqual(2, actual.DecafMetadata.ElementAt(0).Claims.Count);
            Assert.AreEqual(1, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.Count);
            Assert.AreEqual(DecafInformationWithClaims.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Label, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Label);
            Assert.AreEqual(DecafInformationWithClaims.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).Outcome);
            Assert.AreEqual(DecafInformationWithClaims.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.ElementAt(0).Label, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.ElementAt(0).Label);
            Assert.AreEqual(DecafInformationWithClaims.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.ElementAt(0).Outcome, actual.DecafMetadata.ElementAt(0).Claims.ElementAt(0).DecafDetails.ElementAt(0).Outcome);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method for no data.
        /// Expectation: Result should be null and match all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDecafInformationForNoDataTest()
        {
            //Arrange
            var decafRequest = new DecafRequest
            {
                UserId = 115416,
                CompanyId = 832
            };
            decafRequest.DocumentIds.AddRange(new List<string> { "345566", "345587" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPublicationTitlesRepository.Setup(x => x.GetDecafAccessCodeCount(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(4);
            _mockDecafClient.Setup(x => x.GetAccessToken()).Returns("KdyJhbGciOiJSUzIKKjHd1NiIs");
            _mockDecafClient.Setup(x => x.GetInformation(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(new DecafResponse());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentDetails);

            //Act
            var actual = _target.GetDecafInformation(decafRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.IsAccessible);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method when token is not generated.
        /// Expectation: Result should be null and match all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDecafInformationWhenTokenNotGeneratedTest()
        {
            //Arrange
            var decafRequest = new DecafRequest
            {
                UserId = 115416,
                CompanyId = 832
            };
            decafRequest.DocumentIds.AddRange(new List<string> { "345566", "345587" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPublicationTitlesRepository.Setup(x => x.GetDecafAccessCodeCount(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(3);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentDetails);
            _mockDecafClient.Setup(x => x.GetAccessToken()).Returns((string)null);

            //Act
            var actual = _target.GetDecafInformation(decafRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.IsAccessible);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockDecafClient.Verify(x => x.GetInformation(It.IsAny<ICollection<string>>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to test get decaf information method when user does not have a access to associated InView source.
        /// Expectation: Result should be null and match all expectations.
        /// </summary>        
        [TestMethod]
        public void GetDecafInformationWhenUserDoesNotHaveAccessToAssociatedInViewSourceTest()
        {
            //Arrange
            var decafRequest = new DecafRequest
            {
                UserId = 115416,
                CompanyId = 832
            };
            decafRequest.DocumentIds.AddRange(new List<string> { "345566", "345587" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPublicationTitlesRepository.Setup(x => x.GetDecafAccessCodeCount(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(0);

            //Act
            var actual = _target.GetDecafInformation(decafRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.IsAccessible);
            _mockDecafClient.Verify(x => x.GetInformation(It.IsAny<ICollection<string>>(), It.IsAny<string>()), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the decaf response.
        /// </summary>
        /// <returns>
        /// Returns the decaf response.
        /// </returns>
        private static DecafResponse DecafResponse()
        {
            return new DecafResponse
            {
                DecafData =
                {
                    new DecafResponseMetadata
                    {
                        Id = "ECLI:NL:GHDHA:2020:154",
                        Claims =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "berekening hoogte van de transitievergoeding"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }
                            }

                        },
                        LegalGrounds =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging"
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    },
                    new DecafResponseMetadata
                    {
                        Id = "ECLI:NL:HR:2018:1045",
                        Claims =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "berekening hoogte van de transitievergoeding"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }

                            }

                        },
                        LegalGrounds =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging"
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    },
                    new DecafResponseMetadata
                    {
                        Id = "ECLI:NL:GHDHA:2020:7051",
                        Claims =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "berekening hoogte van de transitievergoeding"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }

                            }

                        },
                        LegalGrounds =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging"
                                            }
                                        }
                                    }
                                }
                            }
                        },
                        Particularities =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "slapend dienstverband"
                                    }
                                }
                            }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the decaf information.
        /// </summary>
        /// <value>
        /// The decaf information.
        /// </value>
        private static DecafInformation DecafInformation
        {
            get
            {
                var decafInformation = new DecafInformation
                {
                    DecafMetadata =
                    {
                        new DecafMetadata
                        {
                            Claims = {new Model.BusinessModel.Documents.DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt", Outcome = DecafOutcome.Negative}}}},
                            LegalGrounds = {
                                new Model.BusinessModel.Documents.DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)", Outcome = DecafOutcome.Negative}}},
                                new Model.BusinessModel.Documents.DecafData { Label = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)", Outcome = DecafOutcome.Neutral, DecafDetails = {new DecafDetails { Label = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging", Outcome = DecafOutcome.Negative}}}
                            }
                        },
                        new DecafMetadata
                        {
                            Claims = {new Model.BusinessModel.Documents.DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt", Outcome = DecafOutcome.Negative}}}},
                            LegalGrounds = {
                                new Model.BusinessModel.Documents.DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)", Outcome = DecafOutcome.Negative}}},
                                new Model.BusinessModel.Documents.DecafData { Label = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)", Outcome = DecafOutcome.Neutral, DecafDetails = {new DecafDetails { Label = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging", Outcome = DecafOutcome.Negative}}}
                            }
                        },
                        new DecafMetadata
                        {
                            Particularities = {new Model.BusinessModel.Documents.DecafData { Label = "slapend dienstverband", Outcome = DecafOutcome.Neutral }}
                        }
                    }
                };
                return decafInformation;
            }
        }

        /// <summary>
        /// Gets the decaf response with legal grounds.
        /// </summary>
        /// <returns>
        /// Returns the decaf response with legal grounds.
        /// </returns>
        private static DecafResponse DecafResponseWithLegalGrounds()
        {
            return new DecafResponse
            {
                DecafData =
                {
                    new DecafResponseMetadata
                    {
                        Id = "ECLI:NL:GHDHA:2020:154",
                        LegalGrounds =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging"
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    },
                    new DecafResponseMetadata
                    {
                        Id = "ECLI:NL:GHDHA:2020:7051",
                        LegalGrounds =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging"
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the decaf information with legal grounds.
        /// </summary>
        /// <value>
        /// The decaf information with legal grounds.
        /// </value>
        private static DecafInformation DecafInformationWithLegalGrounds
        {
            get
            {
                var decafInformation = new DecafInformation
                {
                    DecafMetadata =
                    {
                        new DecafMetadata
                        {
                            LegalGrounds = {
                                new Model.BusinessModel.Documents.DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)", Outcome = DecafOutcome.Negative}}},
                                new Model.BusinessModel.Documents.DecafData { Label = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)", Outcome = DecafOutcome.Neutral, DecafDetails = {new DecafDetails { Label = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging", Outcome = DecafOutcome.Negative}}}
                            }
                        },
                        new DecafMetadata
                        {
                            LegalGrounds = {
                                new Model.BusinessModel.Documents.DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "het stelsel van de Wwz verzet zich er niet tegen dat de rechter zelf de arbeidsovereenkomst herstelt indien dit is verzocht (ECLI:NL:HR:2019:80/ Stichting Amsta)", Outcome = DecafOutcome.Negative}}},
                                new Model.BusinessModel.Documents.DecafData { Label = "bevoegdheid tot treffen van voorzieningen omtrent de rechtsgevolgen in de periode van onderbreking arbeidsovereenkomst (bij herstel arbeidsovereenkomst)", Outcome = DecafOutcome.Neutral, DecafDetails = {new DecafDetails { Label = "verwijtbaar handelen of nalaten door werknemer als redelijke grond voor opzegging", Outcome = DecafOutcome.Negative}}}
                            }
                        }
                    }
                };
                return decafInformation;
            }
        }

        /// <summary>
        /// Decafs the response with claims.
        /// </summary>
        /// <returns>
        /// Returns Decaf response
        /// </returns>
        private static DecafResponse DecafResponseWithClaims()
        {
            return new DecafResponse
            {
                DecafData =
                {
                    new DecafResponseMetadata
                    {
                        Id ="ECLI:NL:GHDHA:2020:154",
                        Claims =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "berekening hoogte van de transitievergoeding"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }
                            }

                        }
                    },
                    new DecafResponseMetadata
                    {
                        Id ="ECLI:NL:GHDHA:2020:7051",
                        Claims =
                        {
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Positive
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "ontbinding arbeidsovereenkomst"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }
                            },
                            new DecafData
                            {
                                CustomAttributes =
                                {
                                    new CustomMetadata
                                    {
                                        Key = "outcome",
                                        Value = DecafOutcome.Neutral
                                    },
                                    new CustomMetadata
                                    {
                                        Key = "label",
                                        Value = "berekening hoogte van de transitievergoeding"
                                    }
                                },
                                LegalGrounds =
                                {
                                    new Decision
                                    {
                                        CustomAttributes =
                                        {
                                            new CustomMetadata
                                            {
                                                Key = "outcome",
                                                Value = DecafOutcome.Negative
                                            },
                                            new CustomMetadata
                                            {
                                                Key = "label",
                                                Value = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt"
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the decaf information with claims.
        /// </summary>
        /// <value>
        /// The decaf information with claims.
        /// </value>
        private static DecafInformation DecafInformationWithClaims
        {
            get
            {
                var decafInformation = new DecafInformation
                {
                    DecafMetadata =
                    {
                        new DecafMetadata
                        {
                            Claims = {new Model.BusinessModel.Documents.DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt", Outcome = DecafOutcome.Negative}}}}
                        },
                        new DecafMetadata
                        {
                            Claims = {new Model.BusinessModel.Documents.DecafData { Label = "ontbinding arbeidsovereenkomst", Outcome = DecafOutcome.Positive, DecafDetails = {new DecafDetails { Label = "de rechter kan de arbeidsovereenkomst ontbinden, nu aan de voorwaarden voor opzegging wordt voldaan en er geen opzegverbod geldt", Outcome = DecafOutcome.Negative}}}}
                        }
                    }
                };
                return decafInformation;
            }
        }

        /// <summary>
        /// Gets the document details.
        /// </summary>
        /// <value>
        /// The document details.
        /// </value>
        public static SolrResult DocumentDetails => new SolrResult
        {
            NumberFound = 3,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178369"),
                        new DocumentField(SearchIndex.SearchNumbers, new[] {"C36625234", "ECLI:NL:GHDHA:2020:154", "NJ/1998/000660"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178371"),
                        new DocumentField(SearchIndex.SearchNumbers, new[] {"C36625234", "ECLI:NL:HR:2018:1045", "NJ/1998/000660"})
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178372"),
                        new DocumentField(SearchIndex.SearchNumbers, new[] {"C36625234", "ECLI:NL:GHDHA:2020:7051", "NJ/1998/000660"})
                    }
                }
            }
        };

        #endregion

    }
}