using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Source;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Source
{
    /// <summary>
    /// Excluded public source access controller test class
    /// </summary>
    [TestClass]
    public class ExcludePublicSourceAccessControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private ExcludePublicSourceAccessController _target;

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
            _target = new ExcludePublicSourceAccessController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                ExcludePublicSourceAccessManagementService = MockExcludePublicSourceAccessManagementServiceProxy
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
        /// Scenario: Test ExternalCustomFiltersAccessRights action.
        /// Expectation: Result should not be null and return viewresult with model data.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockExcludePublicSourceAccessManagementServiceProxy.Expect(x => x.GetSubSiteAccessByCompanyId(526)).Return(TestData.SubSiteInformationList).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(1)).Return("Test").IgnoreArguments();

            // Act
            var actual = _target.Index(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ExcludePublicSourceViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(1, viewModel.CompanyId);
            Assert.AreEqual("Test", viewModel.CompanyName);
            var subSiteAccessViewModels = (List<SubSiteInformation>)viewModel.SubSiteAccessViewModels;
            Assert.AreEqual(1, subSiteAccessViewModels[0].Id);
            Assert.AreEqual(false, subSiteAccessViewModels[0].IsDefault);
        }

        /// <summary>
        /// Scenario: Test to get access rights profile for public source with subsite id.
        /// Expectation: Returns access right profiles as expected response.
        /// </summary>
        [TestMethod]
        public void GetAccessRightsProfileForPublicSourcesTest()
        {
            //Arrange
            MockExcludePublicSourceAccessManagementServiceProxy.Expect(x => x.GetAccessRightsProfileForPublicSources(1)).Return(AccessRightProfiles);

            //Act
            var actual = _target.GetAccessRightsProfileForPublicSources(1);

            //Assert
            Assert.IsNotNull(actual);
            var model = (List<AccessRightProfile>)actual.Data;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model[1].Id);
            Assert.AreEqual("test", model[1].Name);

        }

        /// <summary>
        /// Scenario: Test to get access rights profile for public source with subsite id.
        /// Expectation: Returns count 1  if returned data is null.
        /// </summary>
        [TestMethod]
        public void GetAccessRightsProfileForPublicSourcesForNullDataTest()
        {
            //Arrange
            MockExcludePublicSourceAccessManagementServiceProxy.Expect(x => x.GetAccessRightsProfileForPublicSources(1)).Return(null);

            //Act
            var actual = _target.GetAccessRightsProfileForPublicSources(1);

            //Assert 
            Assert.IsNotNull(actual);
            var model = (List<AccessRightProfile>)actual.Data;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.Count);
        }
        /// <summary>
        /// Scenario: Test to get excluded public source access data.
        /// Expectation: Returns excluded public source access data as expected response.
        /// </summary>
        [TestMethod]
        public void GetExcludePublicSourcesAccessesTest()
        {
            //Arrange
            MockExcludePublicSourceAccessManagementServiceProxy.Expect(x => x.GetExcludePublicSourcesAccesses(1, 1, 1)).Return(ExcludePublicSourceAccesses);

            //Act
            var actual = _target.GetExcludePublicSourcesAccesses(1, 1, 1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "result should not be null");
            var jsonToken = actual.Parse();
            var excludePublicSourceAccessViewModel = jsonToken.GetObject<List<ExcludePublicSourceAccessViewModel>>("response");
            Assert.IsNotNull(excludePublicSourceAccessViewModel);
            Assert.AreEqual(1, excludePublicSourceAccessViewModel[0].PublisherId);
            Assert.AreEqual("New", excludePublicSourceAccessViewModel[0].PublisherName);
            var excludePublicSourcesAccessDetailViewModel = (List<ExcludePublicSourcesAccessDetailViewModel>)excludePublicSourceAccessViewModel[0].ExcludePublicSourceAccessDetailViewModels;
            Assert.AreEqual(1, excludePublicSourcesAccessDetailViewModel[0].TitleId);
            Assert.AreEqual("test", excludePublicSourcesAccessDetailViewModel[0].TitleName);
            Assert.AreEqual(true, excludePublicSourcesAccessDetailViewModel[0].IsExcluded);
        }

        /// <summary>
        /// Scenario: Test to save action method with exclude public source access request data.
        /// Expectation: Return success status code in response.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            var excludePublicSourceAccessRequest = new ExcludePublicSourceAccessRequest
            {
                SubSiteId = 1,
                CompanyId = 1,
                PublicationTitleIds = new Collection<int>
                    {
                        1,
                        2
                    }
            };
            MockExcludePublicSourceAccessManagementServiceProxy.Expect(x => x.Save(excludePublicSourceAccessRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(1, excludePublicSourceAccessRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Data);
        }

        /// <summary>
        /// Scenario: Test to load add access right profile action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadAddAccessRightProfileLightBoxTest()
        {
            //Arrange
            MockExcludePublicSourceAccessManagementServiceProxy.Expect(x => x.GetAccessRightsProfileForPublicSources(1)).Return(AccessRightProfiles).IgnoreArguments();

            // Act
            var actual = _target.LoadAddAccessRightsProfileLightBox(AccessRightProfileViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as AccessRightProfileViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(4, viewModel.Id);
            var selectListItem = (List<SelectListItem>)viewModel.Profiles;
            Assert.AreEqual("1", selectListItem[1].Value);
            Assert.AreEqual("test", selectListItem[1].Text);
        }

        /// <summary>
        /// Scenario: Test to load add access right profile action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadAddAccessRightProfileLightBoxBadRequestTest()
        {
            //Arrange
            MockExcludePublicSourceAccessManagementServiceProxy.Expect(x => x.GetAccessRightsProfileForPublicSources(1)).Return(AccessRightProfiles).IgnoreArguments();

            // Act
            var actual = _target.LoadAddAccessRightsProfileLightBox(AccessRightProfileViewModelNullSubSite) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the access right profiles.
        /// </summary>
        /// <value>
        /// The access right profiles.
        /// </value>
        private static ICollection<AccessRightProfile> AccessRightProfiles
        {
            get
            {
                return new Collection<AccessRightProfile>
                    {
                        new AccessRightProfile
                            {
                                Id = 1,
                                Name = "test"
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the exclude public source accesses.
        /// </summary>
        /// <value>
        /// The exclude public source accesses.
        /// </value>
        private static ICollection<ExcludePublicSourceAccess> ExcludePublicSourceAccesses
        {
            get
            {
                return new Collection<ExcludePublicSourceAccess>
                    {
                        new ExcludePublicSourceAccess
                            {
                                PublisherId = 1,
                                PublisherName = "New",
                                ExcludePublicSourceAccessDetails = new Collection<ExcludePublicSourceAccessDetail>
                                    {
                                        new ExcludePublicSourceAccessDetail
                                            {
                                                IsExcluded = true,
                                                TitleId = 1,
                                                TitleName = "test"
                                            }
                                    }
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the access right profile view model.
        /// </summary>
        /// <value>
        /// The access right profile view model.
        /// </value>
        private static AccessRightProfileViewModel AccessRightProfileViewModel
        {
            get
            {
                return new AccessRightProfileViewModel
                {
                    Id = 4,
                    Name = "abcd",
                    AccessRightProfileDetailViewModel = AccessRightProfileDetailViewModels,
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the access right profile view model null sub site.
        /// </summary>
        /// <value>
        /// The access right profile view model null sub site.
        /// </value>
        private static AccessRightProfileViewModel AccessRightProfileViewModelNullSubSite
        {
            get
            {
                return new AccessRightProfileViewModel
                {
                    Id = 4,
                    Name = "abcd",
                    AccessRightProfileDetailViewModel = AccessRightProfileDetailViewModels,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the access right profile detail view models.
        /// </summary>
        /// <value>
        /// The access right profile detail view models.
        /// </value>
        private static List<AccessRightProfileDetailViewModel> AccessRightProfileDetailViewModels
        {
            get
            {
                return new List<AccessRightProfileDetailViewModel>
                {
                  new AccessRightProfileDetailViewModel{AccessCodePublicationTitleId = 6,IsAccessToAllUsers = false,IsExcluded = false},
                  new AccessRightProfileDetailViewModel{AccessCodePublicationTitleId = 8,IsAccessToAllUsers = false,IsExcluded = true}
                };
            }
        }

        #endregion
    }
}
