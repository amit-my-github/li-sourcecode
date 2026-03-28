using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using LI.Web.Areas.Administrator.Controllers.PaidAccessCodeSubSiteMapping;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.PaidAccessCodeSubSiteMapping
{

    /// <summary>
    /// Paid access code sub site mapping controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PaidAccessCodeSubSiteMappingControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private PaidAccessCodeSubSiteMappingController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new PaidAccessCodeSubSiteMappingController
            {
                AccessCodeSubSiteMappingManagementService = MockAccessCodeSubSiteMappingManagementServiceProxy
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
        /// Scenario: Test index action method.
        /// Expectation: Result should not be null and return viewresult with model data.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AccessCodeSubSiteMappingViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(3, viewModel.FilterOptions.Count);
            Assert.AreEqual(AccessCodeSubSiteMappingFilterOptions.Publisher, viewModel.DefaultFilterOption);
        }

        /// <summary>
        /// Scenario: Test auto complete publisher list
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompletePublisherList()
        {
            //Arrange
            string query = string.Empty;
            string filterOption = AccessCodeSubSiteMappingFilterOptions.Publisher;
            MockAccessCodeSubSiteMappingManagementServiceProxy.Expect(x => x.GetPublisherNameForAutoComplete(query)).Return(AutoCompletePublisherData).IgnoreArguments();

            // Act
            var actual = _target.AutoCompleteList(query, filterOption) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test auto complete title list
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompleteTitleList()
        {
            //Arrange
            string query = string.Empty;
            string filterOption = AccessCodeSubSiteMappingFilterOptions.Title;
            MockAccessCodeSubSiteMappingManagementServiceProxy.Expect(x => x.GetPublisherNameForAutoComplete(query)).Return(AutoCompleteTitleData).IgnoreArguments();

            // Act
            var actual = _target.AutoCompleteList(query, filterOption) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test auto complete access code list
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompleteAccessCodeList()
        {
            //Arrange
            string query = string.Empty;
            string filterOption = AccessCodeSubSiteMappingFilterOptions.AccessCode;
            MockAccessCodeSubSiteMappingManagementServiceProxy.Expect(x => x.GetPublisherNameForAutoComplete(query)).Return(AutoCompleteAccessCodeData).IgnoreArguments();

            // Act
            var actual = _target.AutoCompleteList(query, filterOption) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test to get paid access code sub-site mapping data.
        /// Expectation: Returns paid access code sub-site mapping data as expected response.
        /// </summary>
        [TestMethod]
        public void GetPaidAccessCodeSubSiteMappingDataTest()
        {
            //Arrange
            MockAccessCodeSubSiteMappingManagementServiceProxy.Expect(x => x.GetPaidAccessCodeSubSiteMappingDetails(string.Empty, string.Empty)).Return(AccessCodeSubSiteMappingDetails);

            //Act
            var actual = _target.GetPaidAccessCodeSubSiteMappingData(string.Empty, string.Empty) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var jsonToken = actual.Parse();
            var accessCodeSubSiteMappingDetailViewModel = jsonToken.GetObject<List<AccessCodeSubSiteMappingDetailViewModel>>("response");
            Assert.IsNotNull(accessCodeSubSiteMappingDetailViewModel);
            Assert.AreEqual(1, accessCodeSubSiteMappingDetailViewModel[0].PublisherId);
            Assert.AreEqual("test", accessCodeSubSiteMappingDetailViewModel[0].PublisherName);
            var accessCodeDetailViewModels = (List<AccessCodeDetailViewModel>)accessCodeSubSiteMappingDetailViewModel[0].AccessCodeDetailViewModels;
            Assert.IsNotNull(accessCodeDetailViewModels);
            Assert.AreEqual("A", accessCodeDetailViewModels[0].Title);
            Assert.AreEqual("C1", accessCodeDetailViewModels[0].Code);
            Assert.AreEqual(100, accessCodeDetailViewModels[0].Id);
            Assert.AreEqual("B", accessCodeDetailViewModels[1].Title);
            Assert.AreEqual("C2", accessCodeDetailViewModels[1].Code);
            Assert.AreEqual(200, accessCodeDetailViewModels[1].Id);
            var subSites = (List<SubSiteMapperViewModel>)accessCodeDetailViewModels[0].SubSites;
            Assert.IsNotNull(subSites);
            Assert.AreEqual("LI", subSites[0].SubSiteCode);
            Assert.AreEqual(1, subSites[0].SubSiteId);
            Assert.AreEqual(true, subSites[0].IsMapped);
            Assert.AreEqual("PI", subSites[1].SubSiteCode);
            Assert.AreEqual(2, subSites[1].SubSiteId);
            Assert.AreEqual(false, subSites[1].IsMapped);
            var subSitesSecond = (List<SubSiteMapperViewModel>)accessCodeDetailViewModels[1].SubSites;
            Assert.IsNotNull(subSitesSecond);
            Assert.AreEqual("LI", subSitesSecond[0].SubSiteCode);
            Assert.AreEqual(1, subSitesSecond[0].SubSiteId);
            Assert.AreEqual(true, subSitesSecond[0].IsMapped);
            Assert.AreEqual("PI", subSitesSecond[1].SubSiteCode);
            Assert.AreEqual(2, subSitesSecond[1].SubSiteId);
            Assert.AreEqual(false, subSitesSecond[1].IsMapped);
            Assert.AreEqual(2, accessCodeSubSiteMappingDetailViewModel[1].PublisherId);
            Assert.AreEqual("xyz", accessCodeSubSiteMappingDetailViewModel[1].PublisherName);
            var accessCodeDetailViewModelsSecond = (List<AccessCodeDetailViewModel>)accessCodeSubSiteMappingDetailViewModel[1].AccessCodeDetailViewModels;
            Assert.IsNotNull(accessCodeDetailViewModelsSecond);
            Assert.AreEqual("C", accessCodeDetailViewModelsSecond[0].Title);
            Assert.AreEqual("C3", accessCodeDetailViewModelsSecond[0].Code);
            Assert.AreEqual(300, accessCodeDetailViewModelsSecond[0].Id);
            Assert.AreEqual("D", accessCodeDetailViewModelsSecond[1].Title);
            Assert.AreEqual("C4", accessCodeDetailViewModelsSecond[1].Code);
            Assert.AreEqual(400, accessCodeDetailViewModelsSecond[1].Id);
            var subSitesThird = (List<SubSiteMapperViewModel>)accessCodeDetailViewModelsSecond[0].SubSites;
            Assert.IsNotNull(subSites);
            Assert.AreEqual("LI", subSitesThird[0].SubSiteCode);
            Assert.AreEqual(1, subSitesThird[0].SubSiteId);
            Assert.AreEqual(false, subSitesThird[0].IsMapped);
            Assert.AreEqual("PI", subSitesThird[1].SubSiteCode);
            Assert.AreEqual(2, subSitesThird[1].SubSiteId);
            Assert.AreEqual(true, subSitesThird[1].IsMapped);
            var subSitesFourth = (List<SubSiteMapperViewModel>)accessCodeDetailViewModelsSecond[1].SubSites;
            Assert.IsNotNull(subSitesFourth);
            Assert.AreEqual("LI", subSitesFourth[0].SubSiteCode);
            Assert.AreEqual(1, subSitesFourth[0].SubSiteId);
            Assert.AreEqual(false, subSitesFourth[0].IsMapped);
            Assert.AreEqual("PI", subSitesFourth[1].SubSiteCode);
            Assert.AreEqual(2, subSitesFourth[1].SubSiteId);
            Assert.AreEqual(true, subSitesFourth[1].IsMapped);
        }

        /// <summary>
        /// Scenario: Test to save action method with access code sub-site mapping request data.
        /// Expectation: Return success status code in response.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var accessCodeSubSiteMappingRequestViewModel = new AccessCodeSubSiteMappingRequestViewModel
            {
                FilterOption = string.Empty,
                LoggedInUserId = 1,
                FilterText = string.Empty,
                AccessCodeSubSiteMappingRequestDetailViewModels = new List<AccessCodeSubSiteMappingRequestDetailViewModel>
                {
                    new AccessCodeSubSiteMappingRequestDetailViewModel
                    {
                        IsMapped = true,
                        SubSiteId = 1,
                        AccessCodeId = 100
                    },
                    new AccessCodeSubSiteMappingRequestDetailViewModel
                    {
                        IsMapped = false,
                        SubSiteId = 2,
                        AccessCodeId = 200
                    }
                }
            };
            var accessCodeSubSiteMappingRequest = new AccessCodeSubSiteMappingRequest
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
                        SubSiteId = 2,
                        AccessCodeId = 200
                    }
                }
            };
            MockAccessCodeSubSiteMappingManagementServiceProxy.Expect(x => x.Save(accessCodeSubSiteMappingRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(accessCodeSubSiteMappingRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Data);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the automatic complete publisher data.
        /// </summary>
        /// <value>
        /// The automatic complete publisher data.
        /// </value>
        private static List<string> AutoCompletePublisherData
        {
            get
            {
                return new List<string>
                    {
                        "Publisher1",
                        "Publisher2"
                    };
            }
        }

        /// <summary>
        /// Gets the automatic complete title data.
        /// </summary>
        /// <value>
        /// The automatic complete title data.
        /// </value>
        private static List<string> AutoCompleteTitleData
        {
            get
            {
                return new List<string>
                    {
                        "Title1",
                        "Title2"
                    };
            }
        }

        /// <summary>
        /// Gets the automatic complete access code data.
        /// </summary>
        /// <value>
        /// The automatic complete access code data.
        /// </value>
        private static List<string> AutoCompleteAccessCodeData
        {
            get
            {
                return new List<string>
                    {
                        "Code1",
                        "Code2"
                    };
            }
        }

        /// <summary>
        /// Gets the access code sub site mapping details.
        /// </summary>
        /// <value>
        /// The access code sub site mapping details.
        /// </value>
        private static ICollection<AccessCodeSubSiteMappingDetail> AccessCodeSubSiteMappingDetails
        {
            get
            {
                return new List<AccessCodeSubSiteMappingDetail>
                {
                    new AccessCodeSubSiteMappingDetail
                    {
                        PublisherId = 1,
                        PublisherName = "test",
                        AccessCodeDetails = new List<AccessCodeDetail>
                        {
                            new AccessCodeDetail
                            {
                                Title = "A",
                                Code = "C1",
                                Id = 100,
                                SubSites = new List<SubSiteMapper>
                                {
                                    new SubSiteMapper
                                    {
                                        SubSiteId = 1,
                                        IsMapped = true,
                                        SubSiteCode = "LI"
                                    },
                                    new SubSiteMapper
                                    {
                                        SubSiteId = 2,
                                        IsMapped = false,
                                        SubSiteCode = "PI"
                                    }
                                }
                            },
                            new AccessCodeDetail
                            {
                                Title = "B",
                                Code = "C2",
                                Id = 200,
                                SubSites = new List<SubSiteMapper>
                                {
                                    new SubSiteMapper
                                    {
                                        SubSiteId = 1,
                                        IsMapped = true,
                                        SubSiteCode = "LI"
                                    },
                                    new SubSiteMapper
                                    {
                                        SubSiteId = 2,
                                        IsMapped = false,
                                        SubSiteCode = "PI"
                                    }
                                }
                            }

                        }
                    },
                    new AccessCodeSubSiteMappingDetail
                    {
                        PublisherId = 2,
                        PublisherName = "xyz",
                        AccessCodeDetails = new List<AccessCodeDetail>
                        {
                            new AccessCodeDetail
                            {
                                Title = "C",
                                Code = "C3",
                                Id = 300,
                                SubSites = new List<SubSiteMapper>
                                {
                                    new SubSiteMapper
                                    {
                                        SubSiteId = 1,
                                        IsMapped = false,
                                        SubSiteCode = "LI"
                                    },
                                    new SubSiteMapper
                                    {
                                        SubSiteId = 2,
                                        IsMapped = true,
                                        SubSiteCode = "PI"
                                    }
                                }
                            },
                            new AccessCodeDetail
                            {
                                Title = "D",
                                Code = "C4",
                                Id = 400,
                                SubSites = new List<SubSiteMapper>
                                {
                                    new SubSiteMapper
                                    {
                                        SubSiteId = 1,
                                        IsMapped = false,
                                        SubSiteCode = "LI"
                                    },
                                    new SubSiteMapper
                                    {
                                        SubSiteId = 2,
                                        IsMapped = true,
                                        SubSiteCode = "PI"
                                    }
                                }
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
