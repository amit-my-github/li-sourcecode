using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Settings
{
    /// <summary>
    /// Feature access provider test class
    /// </summary>
    [TestClass]
    public class FeatureAccessProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFeatureAccessProvider _target;

        /// <summary>
        /// The mock feature repository
        /// </summary>
        private Mock<IFeatureRepository> _mockFeatureRepository;

        /// <summary>
        /// The mock feature user access repository
        /// </summary>
        private Mock<IFeatureUserAccessRepository> _mockFeatureUserAccessRepository;

        /// <summary>
        /// The mock feature role access repository
        /// </summary>
        private Mock<IFeatureRoleAccessRepository> _mockFeatureRoleAccessRepository;

        /// <summary>
        /// The mock application userrole repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockFeatureRepository = new Mock<IFeatureRepository>();
            _mockFeatureUserAccessRepository = new Mock<IFeatureUserAccessRepository>();
            _mockFeatureRoleAccessRepository = new Mock<IFeatureRoleAccessRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockFeatureRepository.SetupAllProperties();
            _target = new FeatureAccessProvider(SubSiteCode.LegalIntelligence, _mockFeatureRepository.Object, _mockFeatureUserAccessRepository.Object, _mockFeatureRoleAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockAppUserRepository.Object)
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test IsEnable method when userId is zero
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void IsEnableFeatureWithZeroUserIdTest()
        {
            //Arrange
            const int userId = 0;
            const string featureCode = "TEST";

            //Act
            var actual = _target.IsEnable(userId, featureCode);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test IsEnable method when feature code is empty
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void IsEnableFeatureWithEmptyFeatureCodeTest()
        {
            //Arrange
            const int userId = 1;
            var featureCode = string.Empty;
            
            //Act
            var actual = _target.IsEnable(userId, featureCode);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test IsEnable method when feature enabled on particular role
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void IsEnableFeatureOnRoleTest()
        {
            //Arrange
            const int userId = 1;
            const string featureCode = "TEST";
            _mockFeatureRepository.Setup(x => x.GetFeatureByCode(It.IsAny<string>())).Returns(Feature);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(263);
            _mockFeatureUserAccessRepository.Setup(x => x.HasAccess(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockFeatureRoleAccessRepository.Setup(x => x.GetRolesByCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator });

            //Act
            var actual = _target.IsEnable(userId, featureCode);

            //Assert
            Assert.IsTrue(actual);
        }
        
        /// <summary>
        /// Scenario: Test IsEnable method when feature enabled on user 
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void IsEnableFeatureWhenCompanyOrUserHasAccessTest()
        {
            //Arrange
            const int userId = 1;
            const string featureCode = "TEST";
            _mockFeatureRepository.Setup(x => x.GetFeatureByCode(It.IsAny<string>())).Returns(Feature);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(263);
            _mockFeatureUserAccessRepository.Setup(x => x.HasAccess(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsEnable(userId, featureCode);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test IsEnable method when feature not accessible
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void IsEnableFeatureForNoAccessTest()
        {
            //Arrange
            const int userId = 1;
            const string featureCode = "TEST";
            _mockFeatureRepository.Setup(x => x.GetFeatureByCode(It.IsAny<string>())).Returns((Feature)null);
            _mockFeatureUserAccessRepository.Setup(x => x.HasAccess(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsEnable(userId, featureCode);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test IsEnable method when feature enabled for All Users
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void IsEnableTest()
        {
            //Arrange
            const int userId = 1;
            const string featureCode = "TEST";
            _mockFeatureRepository.Setup(x => x.GetFeatureByCode(It.IsAny<string>())).Returns(new Feature
            {
                Code = "TEST",
                Name = "Test",
                DateModified = DateTime.Now,
                IsEnabled = true,
                ModifiedBy = 1,
                Remarks = "Feature for Test",
                ActivateForAllUsers = true
            });
            
            //Act
            var actual = _target.IsEnable(userId, featureCode);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test IsFeatureEnableForAllUsers method when feature enabled for All Users
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void IsEnableForAllUsersTest()
        {
            //Arrange
            const string featureCode = "TEST";
            _mockFeatureRepository.Setup(x => x.IsFeatureEnableForAllUsers(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.IsFeatureEnableForAllUsers(featureCode);

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the feature.
        /// </summary>
        /// <value>
        /// The feature.
        /// </value>
        private static Feature Feature => new Feature
        {
            Code = "TEST",
            Name = "New test",
            DateModified = DateTime.Now,
            IsEnabled = true,
            ModifiedBy = 1,
            Remarks = "Feature for test"
        };
        
        #endregion
    }
}