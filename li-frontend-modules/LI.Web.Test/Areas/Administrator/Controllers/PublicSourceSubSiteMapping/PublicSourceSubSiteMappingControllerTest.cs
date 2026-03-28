using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Source;
using LI.Web.Areas.Administrator.Controllers.PublicSourceSubSiteMapping;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.PublicSourceSubSiteMapping
{
    /// <summary>
    /// Public source controller test class
    /// </summary>
    [TestClass]
    public class PublicSourceSubSiteMappingControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private PublicSourceSubSiteMappingController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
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
            _target = new PublicSourceSubSiteMappingController
            {
                PublicSourceManagementService = MockPublicSourceManagementServiceProxy
            };
            InitializeController(_target);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test Index action to get data and return view.
        /// Expectation: Result should not be null and return viewresult with model data.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockPublicSourceManagementServiceProxy.Expect(x => x.GetPublicSourceDetails()).Return(PublicSourceDetails).IgnoreArguments();

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            IndexCommonAsserts(actual);
        }

        /// <summary>
        /// Scenario: Test Index action to get data and return view.
        /// Expectation: Result should not be null and return viewresult with model data.
        /// </summary>
        [TestMethod]
        public void IndexNoDataFoundTest()
        {
            //Arrange
            MockPublicSourceManagementServiceProxy.Expect(x => x.GetPublicSourceDetails()).Return(NullPublicSourceDetails).IgnoreArguments();

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PublicSourceSubSiteMappingViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(TextResources.AdminPublicSourceSubSiteMappingNoDataFound, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.IsNull(viewModel.PublicSourceDetailsViewModels);
        }

        /// <summary>
        /// Scenario: Test Index method action to save data.
        /// Expectation: Result should not be null and return viewresult with model data.
        /// </summary>
        [TestMethod]
        public void IndexSaveBadRequestTest()
        {
            // Act
            var actual = _target.Index(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index method action to save data.
        /// Expectation: Result should not be null and return viewresult with model data.
        /// </summary>
        [TestMethod]
        public void IndexEditSuccessTest()
        {
            //Arrange
            var publicSourceDetails = new List<PublicSourceDetails>();
            MockPublicSourceManagementServiceProxy.Expect(x => x.SavePublicSourceMapping(publicSourceDetails)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.Index(PublicSourceDetailViewModel) as ViewResult;

            //Assert
            IndexCommonAsserts(actual);
            Assert.AreEqual(MessageType.Success, ExpectedPublicSourceDetailViewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index method action to save data.
        /// Expectation: Result should not be null and return viewresult with model data.
        /// </summary>
        [TestMethod]
        public void IndexEditFailedTest()
        {
            //Arrange
            var publicSourceDetails = new List<PublicSourceDetails>();
            MockPublicSourceManagementServiceProxy.Expect(x => x.SavePublicSourceMapping(publicSourceDetails)).Return(ResponseStatus.Failure).IgnoreArguments();

            // Act
            var actual = _target.Index(PublicSourceDetailViewModel) as ViewResult;

            //Assert
            IndexCommonAsserts(actual);
            Assert.AreEqual(MessageType.Error, ExpectedFailPublicSourceDetailViewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index method action to save data.
        /// Expectation: Result should not be null and return viewresult with model data.
        /// </summary>
        [TestMethod]
        public void IndexEditNoAccessTest()
        {
            //Arrange
            var publicSourceDetails = new List<PublicSourceDetails>();
            MockPublicSourceManagementServiceProxy.Expect(x => x.SavePublicSourceMapping(publicSourceDetails)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            // Act
            var actual = _target.Index(PublicSourceDetailViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PublicSourceSubSiteMappingViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(8, viewModel.PublicSourceDetailsViewModels[0].PublisherId);
            Assert.AreEqual("Berghauser Pont", viewModel.PublicSourceDetailsViewModels[0].PublisherName);
            Assert.AreEqual(731, viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].Id);
            Assert.AreEqual("HelloBackoffice", viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].Name);
            Assert.AreEqual(1, viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].SubSites[0].SubSiteId);
            Assert.AreEqual("TI", viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].SubSites[0].SubSiteCode);
            Assert.AreEqual(false, viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].SubSites[0].IsMapped);
            Assert.AreEqual(MessageType.Warning, ExpectedNoAccessPublicSourceDetailViewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Indexes the common asserts.
        /// </summary>
        /// <param name="actual">The actual.</param>
        private static void IndexCommonAsserts(ViewResultBase actual)
        {
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as PublicSourceSubSiteMappingViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(8, viewModel.PublicSourceDetailsViewModels[0].PublisherId);
            Assert.AreEqual("Berghauser Pont", viewModel.PublicSourceDetailsViewModels[0].PublisherName);
            Assert.AreEqual(731, viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].Id);
            Assert.AreEqual("HelloBackoffice", viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].Name);
            Assert.AreEqual(1, viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].SubSites[0].SubSiteId);
            Assert.AreEqual("TI", viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].SubSites[0].SubSiteCode);
            Assert.AreEqual(false, viewModel.PublicSourceDetailsViewModels[0].PublicationTitles[0].SubSites[0].IsMapped);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the public source details.
        /// </summary>
        /// <value>
        /// The public source details.
        /// </value>
        private static List<PublicSourceDetails> PublicSourceDetails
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
        /// Gets the null public source details.
        /// </summary>
        /// <value>
        /// The null public source details.
        /// </value>
        private static List<PublicSourceDetails> NullPublicSourceDetails
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the public source detail view model.
        /// </summary>
        /// <value>
        /// The public source detail view model.
        /// </value>
        private static PublicSourceSubSiteMappingViewModel PublicSourceDetailViewModel
        {
            get
            {
                return new PublicSourceSubSiteMappingViewModel
                {
                    PublicSourceDetailsViewModels = new List<PublicSourceDetailsViewModel>
                            {
                                new PublicSourceDetailsViewModel
                                    {
                                        PublisherId = 8,
                                        PublisherName = "Berghauser Pont",
                                        PublicationTitles = new List<PublicationTitleViewModel>
                                            {
                                                new PublicationTitleViewModel
                                                    {
                                                        Id = 731,
                                                        Name = "HelloBackoffice",
                                                        SubSites = new List<SubSiteMapperViewModel>
                                                            {
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 1,
                                                                        SubSiteCode = "TI",
                                                                        IsMapped = false
                                                                    },
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 2,
                                                                        SubSiteCode = "PI",
                                                                        IsMapped = false
                                                                    }
                                                            }
                                                    }
                                            }

                                    },
                                new PublicSourceDetailsViewModel
                                    {
                                        PublisherId = 8,
                                        PublisherName = "BJU",
                                        PublicationTitles = new List<PublicationTitleViewModel>
                                            {
                                                new PublicationTitleViewModel
                                                    {
                                                        Id = 2451,
                                                        Name = "ARBAC - Academie voor Arbeidsrecht",
                                                        SubSites = new List<SubSiteMapperViewModel>
                                                            {
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 1,
                                                                        SubSiteCode = "TI",
                                                                        IsMapped = false
                                                                    },
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 2,
                                                                        SubSiteCode = "PI",
                                                                        IsMapped = true
                                                                    }
                                                            }
                                                    }
                                            }

                                    }
                            }
                };
            }
        }

        /// <summary>
        /// Gets the expected public source detail view model.
        /// </summary>
        /// <value>
        /// The expected public source detail view model.
        /// </value>
        private static PublicSourceSubSiteMappingViewModel ExpectedPublicSourceDetailViewModel
        {
            get
            {
                return new PublicSourceSubSiteMappingViewModel
                {
                    PublicSourceDetailsViewModels = new List<PublicSourceDetailsViewModel>
                            {
                                new PublicSourceDetailsViewModel
                                    {
                                        PublisherId = 8,
                                        PublisherName = "Berghauser Pont",
                                        PublicationTitles = new List<PublicationTitleViewModel>
                                            {
                                                new PublicationTitleViewModel
                                                    {
                                                        Id = 731,
                                                        Name = "HelloBackoffice",
                                                        SubSites = new List<SubSiteMapperViewModel>
                                                            {
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 1,
                                                                        SubSiteCode = "TI",
                                                                        IsMapped = false
                                                                    },
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 2,
                                                                        SubSiteCode = "PI",
                                                                        IsMapped = false
                                                                    }
                                                            }
                                                    }
                                            }

                                    },
                                new PublicSourceDetailsViewModel
                                    {
                                        PublisherId = 8,
                                        PublisherName = "BJU",
                                        PublicationTitles = new List<PublicationTitleViewModel>
                                            {
                                                new PublicationTitleViewModel
                                                    {
                                                        Id = 2451,
                                                        Name = "ARBAC - Academie voor Arbeidsrecht",
                                                        SubSites = new List<SubSiteMapperViewModel>
                                                            {
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 1,
                                                                        SubSiteCode = "TI",
                                                                        IsMapped = false
                                                                    },
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 2,
                                                                        SubSiteCode = "PI",
                                                                        IsMapped = true
                                                                    }
                                                            }
                                                    }
                                            }

                                    }
                            },
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Success
                    }
                };
            }
        }

        /// <summary>
        /// Gets the expected fail public source detail view model.
        /// </summary>
        /// <value>
        /// The expected fail public source detail view model.
        /// </value>
        private static PublicSourceSubSiteMappingViewModel ExpectedFailPublicSourceDetailViewModel
        {
            get
            {
                return new PublicSourceSubSiteMappingViewModel
                {
                    PublicSourceDetailsViewModels = new List<PublicSourceDetailsViewModel>
                            {
                                new PublicSourceDetailsViewModel
                                    {
                                        PublisherId = 8,
                                        PublisherName = "Berghauser Pont",
                                        PublicationTitles = new List<PublicationTitleViewModel>
                                            {
                                                new PublicationTitleViewModel
                                                    {
                                                        Id = 731,
                                                        Name = "HelloBackoffice",
                                                        SubSites = new List<SubSiteMapperViewModel>
                                                            {
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 1,
                                                                        SubSiteCode = "TI",
                                                                        IsMapped = false
                                                                    },
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 2,
                                                                        SubSiteCode = "PI",
                                                                        IsMapped = false
                                                                    }
                                                            }
                                                    }
                                            }

                                    },
                                new PublicSourceDetailsViewModel
                                    {
                                        PublisherId = 8,
                                        PublisherName = "BJU",
                                        PublicationTitles = new List<PublicationTitleViewModel>
                                            {
                                                new PublicationTitleViewModel
                                                    {
                                                        Id = 2451,
                                                        Name = "ARBAC - Academie voor Arbeidsrecht",
                                                        SubSites = new List<SubSiteMapperViewModel>
                                                            {
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 1,
                                                                        SubSiteCode = "TI",
                                                                        IsMapped = false
                                                                    },
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 2,
                                                                        SubSiteCode = "PI",
                                                                        IsMapped = true
                                                                    }
                                                            }
                                                    }
                                            }

                                    }
                            },
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Error
                    }
                };
            }


        }

        /// <summary>
        /// Gets the expected no access public source detail view model.
        /// </summary>
        /// <value>
        /// The expected no access public source detail view model.
        /// </value>
        private static PublicSourceSubSiteMappingViewModel ExpectedNoAccessPublicSourceDetailViewModel
        {
            get
            {
                return new PublicSourceSubSiteMappingViewModel
                {
                    PublicSourceDetailsViewModels = new List<PublicSourceDetailsViewModel>
                            {
                                new PublicSourceDetailsViewModel
                                    {
                                        PublisherId = 8,
                                        PublisherName = "Berghauser Pont",
                                        PublicationTitles = new List<PublicationTitleViewModel>
                                            {
                                                new PublicationTitleViewModel
                                                    {
                                                        Id = 731,
                                                        Name = "HelloBackoffice",
                                                        SubSites = new List<SubSiteMapperViewModel>
                                                            {
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 1,
                                                                        SubSiteCode = "TI",
                                                                        IsMapped = false
                                                                    },
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 2,
                                                                        SubSiteCode = "PI",
                                                                        IsMapped = false
                                                                    }
                                                            }
                                                    }
                                            }

                                    },
                                new PublicSourceDetailsViewModel
                                    {
                                        PublisherId = 8,
                                        PublisherName = "BJU",
                                        PublicationTitles = new List<PublicationTitleViewModel>
                                            {
                                                new PublicationTitleViewModel
                                                    {
                                                        Id = 2451,
                                                        Name = "ARBAC - Academie voor Arbeidsrecht",
                                                        SubSites = new List<SubSiteMapperViewModel>
                                                            {
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 1,
                                                                        SubSiteCode = "TI",
                                                                        IsMapped = false
                                                                    },
                                                                new SubSiteMapperViewModel
                                                                    {
                                                                        SubSiteId = 2,
                                                                        SubSiteCode = "PI",
                                                                        IsMapped = true
                                                                    }
                                                            }
                                                    }
                                            }

                                    }
                            },
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Warning
                    }
                };
            }
        }

        #endregion
    }
}
