using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template user processor test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateUserProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateUserProcessor _target;

        /// <summary>
        /// The app user repository mock
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The share homepage template individual repository mock
        /// </summary>
        private Mock<IShareHomepageTemplateIndividualRepository> _mockShareHomepageTemplateIndividualRepository;

        /// <summary>
        /// The share homepage template department repository mock
        /// </summary>
        private Mock<IShareHomepageTemplateDepartmentRepository> _mockShareHomepageTemplateDepartmentRepository;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockShareHomepageTemplateIndividualRepository = new Mock<IShareHomepageTemplateIndividualRepository>();
            _mockShareHomepageTemplateIndividualRepository.SetupAllProperties();
            _mockShareHomepageTemplateDepartmentRepository = new Mock<IShareHomepageTemplateDepartmentRepository>();
            _mockShareHomepageTemplateDepartmentRepository.SetupAllProperties();
            _target = new HomepageTemplateUserProcessor(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockShareHomepageTemplateIndividualRepository.Object, _mockShareHomepageTemplateDepartmentRepository.Object)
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
        /// Gets the user identifier list for individual sharing.
        /// </summary>
        /// <value>
        /// The user identifier list for individual sharing.
        /// </value>
        private static List<int> UserIdListForIndividualSharing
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
        /// Gets the user identifier list for department sharing.
        /// </summary>
        /// <value>
        /// The user identifier list for department sharing.
        /// </value>
        private static ICollection<int> UserIdListForDepartmentSharing
        {
            get
            {
                var response = new List<int>
                    {
                        56,
                        11062
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the department name list.
        /// </summary>
        /// <value>
        /// The department name list.
        /// </value>
        private static List<string> DepartmentNameList
        {
            get
            {
                var response = new List<string>
                    {
                        "LI",
                        "Admin",
                        "Nintec",
                        DepartmentType.NoDepartmentv2.Trim()
                    };
                return response;
            }
        }

        /// <summary>
        /// Gets the user identifier list for company sharing.
        /// </summary>
        /// <value>
        /// The user identifier list for company sharing.
        /// </value>
        private static ICollection<int> UserIdListForCompanySharing
        {
            get
            {
                var response = new List<int>
                    {
                        11510,
                        11521,
                        11531
                    };
                return response;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: User creates wants to create one template with individual user with group sharing option.
        /// Expectation: Individual user list should be return.
        /// </summary>
        [TestMethod]
        public void GetUserIdListForIndividualSharingTest()
        {
            //Arrange
            _mockShareHomepageTemplateIndividualRepository.Setup(x => x.GetSharedHomepageTemplateIndividualUserList(It.IsAny<int>())).Returns(UserIdListForIndividualSharing);
            const int priority = 1;
            const int homepageTemplateId = 15;
            const int companyId = 1;


            //Act
            var actual = _target.GetUserIdList(priority, homepageTemplateId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UserIdListForIndividualSharing.Count, actual.Count);
            Assert.AreEqual(UserIdListForIndividualSharing[1], actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: User creates wants to create one template with department user with group sharing option.
        /// Expectation: Department wise user list should be return.
        /// </summary>
        [TestMethod]
        public void GetUserIdListForDepartmentSharingTest()
        {
            //Arrange
            _mockShareHomepageTemplateDepartmentRepository.Setup(x => x.GetShareHomepageTemplateDepartmentList(It.IsAny<int>())).Returns(DepartmentNameList);
            _mockShareHomepageTemplateDepartmentRepository.Setup(x => x.GetDepartmentWiseUserIdList(It.IsAny<List<string>>(), It.IsAny<bool>(), It.IsAny<int>())).Returns(UserIdListForDepartmentSharing);
            const int priority = 2;
            const int homepageTemplateId = 15;
            const int companyId = 2;


            //Act
            var actual = _target.GetUserIdList(priority, homepageTemplateId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UserIdListForDepartmentSharing.Count, actual.Count);
            Assert.AreEqual(UserIdListForDepartmentSharing.ElementAt(1), actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: User creates wants to create one template with company sharing option.
        /// Expectation: Company wise user list should be return.
        /// </summary>
        [TestMethod]
        public void GetUserIdListForCompanySharingTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetCompanyWiseUserIdList(It.IsAny<int>())).Returns(UserIdListForCompanySharing);
            const int priority = 3;
            const int homepageTemplateId = 15;
            const int companyId = 2;


            //Act
            var actual = _target.GetUserIdList(priority, homepageTemplateId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UserIdListForCompanySharing.Count, actual.Count);
            Assert.AreEqual(UserIdListForCompanySharing.ElementAt(1), actual.ElementAt(1));
        }

        #endregion
    }
}
