using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateProcessor _target;

        /// <summary>
        /// The homepage template repository mock
        /// </summary>
        private Mock<IHomepageTemplateRepository> _mockHomepageTemplateRepository;

        /// <summary>
        /// The homepage template widget processor mock
        /// </summary>
        private Mock<IHomepageTemplateWidgetProcessor> _mockHomepageTemplateWidgetProcessor;

        /// <summary>
        /// The homepage template user processor mock
        /// </summary>
        private Mock<IHomepageTemplateUserProcessor> _mockHomepageTemplateUserProcessor;

        /// <summary>
        /// The homepage template user rss mock
        /// </summary>
        private Mock<IHomepageTemplateRssProcessor> _mockHomepageTemplateRssProcessor;

        /// <summary>
        /// The homepage template user custom link mock
        /// </summary>
        private Mock<IHomepageTemplateCustomLinkProcessor> _mockHomepageTemplateCustomLinkProcessor;

        /// <summary>
        /// The mock homepage template widget limit validation
        /// </summary>
        private Mock<IHomepageTemplateWidgetLimitValidation> _mockHomepageTemplateWidgetLimitValidation;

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
            _mockHomepageTemplateRepository = new Mock<IHomepageTemplateRepository>();
            _mockHomepageTemplateRepository.SetupAllProperties();
            _mockHomepageTemplateWidgetProcessor = new Mock<IHomepageTemplateWidgetProcessor>();
            _mockHomepageTemplateWidgetProcessor.SetupAllProperties();
            _mockHomepageTemplateUserProcessor = new Mock<IHomepageTemplateUserProcessor>();
            _mockHomepageTemplateUserProcessor.SetupAllProperties();
            _mockHomepageTemplateRssProcessor = new Mock<IHomepageTemplateRssProcessor>();
            _mockHomepageTemplateRssProcessor.SetupAllProperties();
            _mockHomepageTemplateCustomLinkProcessor = new Mock<IHomepageTemplateCustomLinkProcessor>();
            _mockHomepageTemplateCustomLinkProcessor.SetupAllProperties();
            _mockHomepageTemplateWidgetLimitValidation = new Mock<IHomepageTemplateWidgetLimitValidation>();
            _mockHomepageTemplateWidgetLimitValidation.SetupAllProperties();
            _target = new HomepageTemplateProcessor(SubSiteCode.LegalIntelligence, _mockHomepageTemplateRepository.Object, _mockHomepageTemplateWidgetProcessor.Object, _mockHomepageTemplateUserProcessor.Object, _mockHomepageTemplateRssProcessor.Object, _mockHomepageTemplateCustomLinkProcessor.Object, _mockHomepageTemplateWidgetLimitValidation.Object)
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

        #region Test Data

        /// <summary>
        /// Gets the homepage template with group sharing.
        /// </summary>
        /// <value>
        /// The homepage template with group sharing.
        /// </value>
        private static DataSet HomepageTemplateWithGroupSharing
        {
            get
            {
                var response = new DataSet("HomepageTemplateMain") { Locale = CultureInfo.InvariantCulture };
                var homepageTemplate = new DataTable("HomepageTemplateSub") { Locale = CultureInfo.InvariantCulture };
                homepageTemplate.Columns.Add("HomepageTemplateId");
                homepageTemplate.Columns.Add("Priority");
                homepageTemplate.Rows.Add(13, 1);
                response.Tables.Add(homepageTemplate);
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage template dto with individual sharing.
        /// </summary>
        /// <value>
        /// The homepage template dto with individual sharing.
        /// </value>
        private static HomepageTemplateDTO HomepageTemplateDtoWithIndividualSharing
        {
            get
            {
                var homepageTemplateDto = new HomepageTemplateDTO
                {
                    Id = 13,
                    TemplateName = "Group And Individual Sharing Templage",
                    SharingType = 2502,
                    CompanyId = 2
                };
                return homepageTemplateDto;
            }
        }

        /// <summary>
        /// Gets the individual sharing user identifier list.
        /// </summary>
        /// <value>
        /// The individual sharing user identifier list.
        /// </value>
        private static List<int> IndividualSharingUserIdList
        {
            get
            {
                var response = new List<int>
                    {
                        11741,
                        1,
                        2,
                        11109
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage template dto with company sharing.
        /// </summary>
        /// <value>
        /// The homepage template dto with company sharing.
        /// </value>
        private static HomepageTemplateDTO HomepageTemplateDtoWithCompanySharing
        {
            get
            {
                var homepageTemplateDto = new HomepageTemplateDTO
                {
                    Id = 14,
                    TemplateName = "Company Sharing Templage",
                    SharingType = 2504,
                    CompanyId = 2
                };
                return homepageTemplateDto;
            }
        }

        /// <summary>
        /// Gets the homepage template with company sharing.
        /// </summary>
        /// <value>
        /// The homepage template with company sharing.
        /// </value>
        private static DataSet HomepageTemplateWithCompanySharing
        {
            get
            {
                var response = new DataSet("HomepageTemplateMain") { Locale = CultureInfo.InvariantCulture };
                var homepageTemplate = new DataTable("HomepageTemplateSub") { Locale = CultureInfo.InvariantCulture };
                homepageTemplate.Columns.Add("HomepageTemplateId");
                homepageTemplate.Columns.Add("Priority");
                homepageTemplate.Rows.Add(14, 3);
                response.Tables.Add(homepageTemplate);
                return response;
            }
        }

        /// <summary>
        /// Gets the company sharing user identifier list.
        /// </summary>
        /// <value>
        /// The company sharing user identifier list.
        /// </value>
        private static List<int> CompanySharingUserIdList
        {
            get
            {
                var response = new List<int>
                    {
                        182,
                        1457,
                        2214,
                        14985
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the newly create user identifier list.
        /// </summary>
        /// <value>
        /// The newly create user identifier list.
        /// </value>
        private static List<int> NewlyCreateUserIdList
        {
            get
            {
                var response = new List<int>
                    {
                        11741,
                        1,
                        2,
                        11109,
                        14985
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage template priority.
        /// </summary>
        /// <value>
        /// The homepage template priority.
        /// </value>
        private static DataSet HomepageTemplatePriority
        {
            get
            {
                var response = new DataSet("HomepageTemplateMain") { Locale = CultureInfo.InvariantCulture };
                var homepageTemplate = new DataTable("HomepageTemplateSub") { Locale = CultureInfo.InvariantCulture };
                homepageTemplate.Columns.Add("Priority");
                var dataRow = homepageTemplate.NewRow();
                dataRow["Priority"] = 1;
                homepageTemplate.Rows.Add(dataRow);
                response.Tables.Add(homepageTemplate);
                return response;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: User creates one template with doffrent layout and apply changes button in personal home page admin.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesLayoutTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithIndividualSharing);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(IndividualSharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateLayoutChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int companyId = 2;

            //Act
            _target.ApplyHomepageTemplateChanges(companyId, null, HomepageTemplateScope.Layout);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }

        /// <summary>
        /// Scenario: User creates one template with group sharing and clicks on apply changes button in personal home page admin.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesWithGroupSharingTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithIndividualSharing);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(IndividualSharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateWidgetChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int companyId = 2;

            //Act
            _target.ApplyHomepageTemplateChanges(companyId, null, HomepageTemplateScope.Item);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }

        /// <summary>
        /// Applies the homepage template changes with layout test.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesWithLayoutTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithIndividualSharing);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(IndividualSharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateLayoutChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int companyId = 2;

            //Act
            _target.ApplyHomepageTemplateChanges(companyId, null, HomepageTemplateScope.Layout);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }

        /// <summary>
        /// Scenario: User creates one template with company sharing and clicks on apply changes button in personal home page admin.
        /// Expectation: Template data should be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesWithCompanySharingTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateWithCompanySharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithCompanySharing);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanySharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateWidgetChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int companyId = 2;

            //Act
            _target.ApplyHomepageTemplateChanges(companyId, null, HomepageTemplateScope.Item);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }

        /// <summary>
        /// Scenario: User created in without any department and template is shared with individual level in which this user does not exist.
        /// Expectation: Template data should not be apply to related user.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesWithNewlyAddedUserIdListTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithIndividualSharing).Verifiable();
            const int companyId = 2;

            //Act
            _target.ApplyHomepageTemplateChanges(companyId, NewlyCreateUserIdList, HomepageTemplateScope.Item);

            //Assert
            _mockHomepageTemplateRepository.Verify();
        }

        /// <summary>
        /// Scenario: User created in without any department and template is shared with individual level in which this user does not exist.
        /// Expectation: Template data should be apply to related user.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesWithCompanyLevelSharingAndNewlyAddedUserIdListTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateWithCompanySharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithIndividualSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithCompanySharing);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanySharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateWidgetChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int companyId = 2;

            //Act
            _target.ApplyHomepageTemplateChanges(companyId, NewlyCreateUserIdList, HomepageTemplateScope.Item);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }

        /// <summary>
        /// Scenario: User does not creates any template and clicks on apply changes button in personal home page admin.
        /// Expectation: Template data should not be apply.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesWithoutDefaultTemplateCreationTest()
        {
            //Arrange
            const int companyId = 2;

            //Act
            var actual = _target.ApplyHomepageTemplateChanges(companyId, null, HomepageTemplateScope.Layout);

            // Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: User creates one template with company sharing without add any user and clicks on apply changes button in personal home page admin.
        /// Expectation: Template data should not be apply to related tables.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesWithoutUsersTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateWithCompanySharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithCompanySharing);
            const int companyId = 2;

            //Act
            var actual = _target.ApplyHomepageTemplateChanges(companyId, null, HomepageTemplateScope.Layout);

            // Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Apply changes with layout and data item changes.
        /// Expectation: Template data should be apply to related layout and data tables.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateChangesWithTemplateAndDataChangesTest()
        {
            //Arrange 
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateWithCompanySharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithCompanySharing);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanySharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateWidgetChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            const int companyId = 2;

            //Act
            _target.ApplyHomepageTemplateChanges(companyId, null, HomepageTemplateScope.LayoutAndItem);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }

        /// <summary>
        /// Scenario: Apply changes with layout and data item changes.
        /// Expectation: Template data should be apply to related layout and data tables.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateLayoutTest()
        {
            //Arrange
            const int companyId = 2;
            const int templateId = 14;
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithCompanySharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetPriority(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplatePriority);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(IndividualSharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateWidgetChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateLayoutChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.AdminApplyHomepageTemplateChanges(companyId, templateId, HomepageTemplateScope.LayoutAndItem);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }
        
        /// <summary>
        /// Applies the homepage template layout with company sharing test.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateLayoutWithItemTest()
        {
            //Arrange
            const int companyId = 2;
            const int templateId = 14;
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithCompanySharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetPriority(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplatePriority);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanySharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateWidgetChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.AdminApplyHomepageTemplateChanges(companyId, templateId, HomepageTemplateScope.Item);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }

        /// <summary>
        /// Applies the homepage template layout with company sharing test.
        /// </summary>
        [TestMethod]
        public void ApplyHomepageTemplateLayoutWithLayoutTest()
        {
            //Arrange
            const int companyId = 2;
            const int templateId = 14;
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplateDtoWithCompanySharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetPriority(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(HomepageTemplatePriority);
            _mockHomepageTemplateUserProcessor.Setup(x => x.GetUserIdList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanySharingUserIdList);
            _mockHomepageTemplateWidgetProcessor.Setup(x => x.ApplyHomepageTemplateLayoutChanges(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.AdminApplyHomepageTemplateChanges(companyId, templateId, HomepageTemplateScope.Layout);

            //Assert
            _mockHomepageTemplateWidgetProcessor.Verify();
        }

        #endregion
    }
}//ApplyHomepageTemplateChangesWithCompanySharingTest
