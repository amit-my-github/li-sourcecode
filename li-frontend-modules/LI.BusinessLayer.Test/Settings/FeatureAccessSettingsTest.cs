using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Settings;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Settings
{
    /// <summary>
    /// Feature access settings test
    /// </summary>
    [TestClass]
    public class FeatureAccessSettingsTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFeatureAccessSettings _target;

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
            _mockFeatureRepository.SetupAllProperties();
            _target = new FeatureAccessSettings(SubSiteCode.LegalIntelligence, _mockFeatureRepository.Object, _mockFeatureUserAccessRepository.Object, _mockFeatureRoleAccessRepository.Object)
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
        /// Scenario: When user Load the features list
        /// Expectation: Result should not be null and must contain list of features must be shown if data contain in database
        /// </summary>
        [TestMethod]
        public void GetFeaturesNotNullTest()
        {
            //Arrange
            _mockFeatureRepository.Setup(x => x.GetFeatures()).Returns(Features);

            //Act
            var actual = _target.GetFeatures();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(Features.Count, actual.Count);
            Assert.AreEqual(Features.ElementAt(0).Code, actual.ElementAt(0).FeatureCode);
            Assert.AreEqual(Features.ElementAt(0).Name, actual.ElementAt(0).FeatureName);
            Assert.AreEqual(Features.ElementAt(0).IsEnabled, actual.ElementAt(0).IsEnabled);
            Assert.AreEqual(Features.ElementAt(0).Remarks, actual.ElementAt(0).Remarks);
        }

        /// <summary>
        /// Scenario: When user Load the features list
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetFeaturesNullTest()
        {
            //Arrange
            _mockFeatureRepository.Setup(x => x.GetFeatures()).Returns((ICollection<Data.Entity.Feature>)null);

            //Act
            var actual = _target.GetFeatures();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When user wants to edit the feature access and after edit, user request to save data
        /// Expectation: Result should not be null and must return Success status
        /// </summary>
        [TestMethod]
        public void SaveFeatureAccessSuccessTest()
        {
            //Arrange
            _mockFeatureRepository.Setup(x => x.SaveFeatureAccess(It.IsAny<Data.Entity.Feature>())).Verifiable();

            //Act
            var actual = _target.SaveFeatureAccess(FeatureAccessSettingsContent);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user wants to edit the feature access but passes the null as parameter
        /// Expectation: Result should not be null and return Invalid status
        /// </summary>
        [TestMethod]
        public void SaveFeatureAccessInvalidTest()
        {
            //Act
            var actual = _target.SaveFeatureAccess(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: When Click on the company toggle button
        /// Expectation: Result should be list of companies which have access to given feature id and feature id exist
        /// </summary>
        [TestMethod]
        public void GetCompaniesByFeatureIdNotNullTest()
        {
            //Arrange
            const long featureId = 1;
            _mockFeatureUserAccessRepository.Setup(x => x.GetCompaniesByFeatureId(It.IsAny<long>())).Returns(FeatureAccessCompanies);

            //Act
            var actual = _target.GetCompaniesByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(FeatureAccessCompanies.Count, actual.Count);
            Assert.AreEqual(FeatureAccessCompanies.ElementAt(0).CompanyId, actual.ElementAt(0).CompanyId);
            Assert.AreEqual(FeatureAccessCompanies.ElementAt(0).CompanyName, actual.ElementAt(0).CompanyName);
        }

        /// <summary>
        /// Scenario: When Click on the company toggle button
        /// Expectation: Result should be null when no company have access to given feature id or feature id doesnot exist
        /// </summary>
        [TestMethod]
        public void GetCompaniesByFeatureIdNullTest()
        {
            //Arrange
            const long featureId = 1;
            _mockFeatureUserAccessRepository.Setup(x => x.GetCompaniesByFeatureId(It.IsAny<long>())).Returns((ICollection<FeatureUserAccessDTO>)null);

            //Act
            var actual = _target.GetCompaniesByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When Click on the company toggle button
        /// Expectation: Result should be empty list when feature id is zero
        /// </summary>
        [TestMethod]
        public void GetCompaniesByFeatureIdWithZeroFeatureIdTest()
        {
            //Arrange
            const long featureId = 0;

            //Act
            var actual = _target.GetCompaniesByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When Click on the user toggle button
        /// Expectation: Result should be list of users which have access to given feature id and feature id exist
        /// </summary>
        [TestMethod]
        public void GetUsersByFeatureIdNotNullTest()
        {
            //Arrange
            const long featureId = 1;
            _mockFeatureUserAccessRepository.Setup(x => x.GetUsersByFeatureId(It.IsAny<long>())).Returns(FeatureAccessUsers);

            //Act
            var actual = _target.GetUsersByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(FeatureAccessUsers.Count, actual.Count);
            Assert.AreEqual(FeatureAccessUsers.ElementAt(0).CompanyId, actual.ElementAt(0).CompanyId);
            Assert.AreEqual(FeatureAccessUsers.ElementAt(0).CompanyName, actual.ElementAt(0).CompanyName);
            Assert.AreEqual(FeatureAccessUsers.ElementAt(0).Id, actual.ElementAt(0).Id);
            Assert.AreEqual(FeatureAccessUsers.ElementAt(0).UserName, actual.ElementAt(0).UserName);
        }

        /// <summary>
        /// Scenario: When Click on the user toggle button
        /// Expectation: Result should be null when no user have access to given feature id or feature id doesnot exist
        /// </summary>
        [TestMethod]
        public void GetUsersByFeatureIdNullTest()
        {
            //Arrange
            const long featureId = 1;
            _mockFeatureUserAccessRepository.Setup(x => x.GetUsersByFeatureId(It.IsAny<long>())).Returns((ICollection<FeatureUserAccessDTO>)null);

            //Act
            var actual = _target.GetUsersByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When Click on the user toggle button
        /// Expectation: Result should be empty list when feature id is zero
        /// </summary>
        [TestMethod]
        public void GetUsersByFeatureIdWithZeroFeatureIdTest()
        {
            //Arrange
            const long featureId = 0;

            //Act
            var actual = _target.GetUsersByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When Click on the roles toggle button
        /// Expectation: Result should be list of roles which have access to given feature id and feature id exist
        /// </summary>
        [TestMethod]
        public void GetRolesByFeatureIdNotNullTest()
        {
            //Arrange
            const long featureId = 1;
            _mockFeatureRoleAccessRepository.Setup(x => x.GetRolesByFeatureId(It.IsAny<long>())).Returns(FeatureAccessRoles);

            //Act
            var actual = _target.GetRolesByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(FeatureAccessRoles.Count, actual.Count);
            Assert.AreEqual(FeatureAccessRoles.ElementAt(0).CompanyId, actual.ElementAt(0).CompanyId);
            Assert.AreEqual(FeatureAccessRoles.ElementAt(0).CompanyName, actual.ElementAt(0).CompanyName);
            Assert.AreEqual(FeatureAccessRoles.ElementAt(0).Role, actual.ElementAt(0).Code);
            Assert.AreEqual(FeatureAccessRoles.ElementAt(0).RoleName, actual.ElementAt(0).Role);
        }

        /// <summary>
        /// Scenario: When Click on the user toggle button
        /// Expectation: Result should be null when no user have access to given feature id or feature id doesnot exist
        /// </summary>
        [TestMethod]
        public void GetRolesByFeatureIdNullTest()
        {
            //Arrange
            const long featureId = 99;
            _mockFeatureRoleAccessRepository.Setup(x => x.GetRolesByFeatureId(It.IsAny<long>())).Returns((ICollection<FeatureRoleAccessDTO>)null);

            //Act
            var actual = _target.GetRolesByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When Click on the roles toggle button
        /// Expectation: Result should be empty list when feature id is zero
        /// </summary>
        [TestMethod]
        public void GetRolesByFeatureIdWithZeroFeatureIdTest()
        {
            //Arrange
            const long featureId = 0;

            //Act
            var actual = _target.GetRolesByFeatureId(featureId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When user click for delete the company from feature access with valid feature company access id
        /// Expectation: Result should be true when feature access id found and deleted
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessForCompanySuccessTest()
        {
            //Arrange
            const long featureId = 1;
            const string type = FeatureAccessWidget.Company;
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureAccessCompanyOrUser(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.DeleteFeatureAccess(featureId, type);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user click for delete the company from feature access with not valid feature company access id
        /// Expectation: Result should not be null and return Not found
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessForCompanyFailTest()
        {
            //Arrange
            const long featureId = 99;
            const string type = FeatureAccessWidget.Company;
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureAccessCompanyOrUser(It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.DeleteFeatureAccess(featureId, type);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: When user click for delete the user from feature access with valid feature user access id
        /// Expectation: Result should be true when feature access id found and deleted
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessForUserSuccessTest()
        {
            //Arrange
            const long featureId = 1;
            const string type = FeatureAccessWidget.User;
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureAccessCompanyOrUser(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.DeleteFeatureAccess(featureId, type);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user click for delete the user from feature access with no valid feature user access id
        /// Expectation: Result should be not null when feature access id not found and or error occur
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessForUserFailTest()
        {
            //Arrange
            const long featureId = 999;
            const string type = FeatureAccessWidget.User;
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureAccessCompanyOrUser(It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.DeleteFeatureAccess(featureId, type);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: When user click for delete the role from feature access with valid feature user access id
        /// Expectation: Result should not be null and return true when feature access id found and deleted
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessForRoleSuccessTest()
        {
            //Arrange
            const long featureId = 1;
            const string type = FeatureAccessWidget.Role;
            _mockFeatureRoleAccessRepository.Setup(x => x.DeleteFeatureAccessRole(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.DeleteFeatureAccess(featureId, type);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user click for delete the role from feature access with no valid feature user access id
        /// Expectation: Result should not be null and return true when feature access id not found and or error occur
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessForRolesFailTest()
        {
            //Arrange
            const long featureId = 991;
            const string type = FeatureAccessWidget.Role;
            _mockFeatureRoleAccessRepository.Setup(x => x.DeleteFeatureAccessRole(It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.DeleteFeatureAccess(featureId, type);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: When want to delete the feature with zero feature id but type (User,Company or Role) is given
        /// Expectation: Result should not be null and returns Invalid
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessWithZeroFeatureIdTest()
        {
            //Arrange
            const long featureId = 0;
            const string type = FeatureAccessWidget.Role;

            //Act
            var actual = _target.DeleteFeatureAccess(featureId, type);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: When want to delete the feature with valid feature id but type (User,Company or Role) is not given
        /// Expectation: Result should not be null and returns Invalid
        /// </summary>
        [TestMethod]
        public void DeleteFeatureAccessWithNullTypeTest()
        {
            //Arrange
            const long featureId = 55;
            const string type = null;

            //Act
            var actual = _target.DeleteFeatureAccess(featureId, type);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: When user want to save the feature role access and same data already exist w.r.t RoleCode,CompanyId and FeatureId
        /// Expectation: Result should not be null and return Already Exist
        /// </summary>
        [TestMethod]
        public void SaveFeatureRoleAccessAlreadyExistTest()
        {
            //Arrange
            _mockFeatureRoleAccessRepository.Setup(x => x.CheckFeatureRoleAccessAlreadyExist(It.IsAny<long>(), It.IsAny<int?>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.SaveFeatureRoleAccess(FeatureRoleAccessData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
            _mockFeatureRoleAccessRepository.Verify(x => x.SaveFeatureRoleAccess(It.IsAny<Data.Entity.FeatureRoleAccess>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to save the feature role access and data saved successfully
        /// Expectation: Result should not be null and return Success
        /// </summary>
        [TestMethod]
        public void SaveFeatureRoleAccessSuccessTest()
        {
            //Arrange
            var featureRoleAccessData = new FeatureRoleAccessData { Role = UserRole.LegalIntelligenceAdministrator, CompanyId = 5, Id = 1, CreatedDate = DateTime.MaxValue, LogOnUserId = 1 };
            _mockFeatureRoleAccessRepository.Setup(x => x.CheckFeatureRoleAccessAlreadyExist(It.IsAny<long>(), It.IsAny<int?>(), It.IsAny<string>())).Returns(false);
            _mockFeatureRoleAccessRepository.Setup(x => x.SaveFeatureRoleAccess(It.IsAny<Data.Entity.FeatureRoleAccess>())).Verifiable();

            //Act
            var actual = _target.SaveFeatureRoleAccess(featureRoleAccessData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreNotEqual(ResponseStatus.AlreadyExist, actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockFeatureRoleAccessRepository.Verify(x => x.SaveFeatureRoleAccess(It.IsAny<Data.Entity.FeatureRoleAccess>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to save the feature role access with null
        /// Expectation: Result should not be null and return Invalid
        /// </summary>
        [TestMethod]
        public void SaveFeatureRoleAccessInvalidTest()
        {
            //Act
            var actual = _target.SaveFeatureRoleAccess(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
            _mockFeatureRoleAccessRepository.Verify(x => x.SaveFeatureRoleAccess(It.IsAny<Data.Entity.FeatureRoleAccess>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user click for save the company from feature access
        /// Expectation: Result should not be null and return success when feature access add successfully in database
        /// </summary>
        [TestMethod]
        public void SaveFeatureUserAccessTest()
        {
            //Arrange
            _mockFeatureUserAccessRepository.Setup(x => x.SaveFeatureUserAccess(It.IsAny<Data.Entity.FeatureUserAccess>())).Verifiable();
            _mockFeatureUserAccessRepository.Setup(x => x.GetCompaniesByFeatureIdAndCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<FeatureUserAccessDTO>());
            _mockFeatureUserAccessRepository.Setup(x => x.GetUsersByFeatureIdAndUserId(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<FeatureUserAccessDTO>());

            //Act
            var actual = _target.SaveFeatureUserAccess(FeatureUserAccess);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user click for Save the company from feature access
        /// Expectation: Result should not be null and return already exist when feature access of company is already accessed
        /// </summary>
        [TestMethod]
        public void SaveFeatureUserAccessCompanyAlreadyAccessTest()
        {
            //Arrange
            _mockFeatureUserAccessRepository.Setup(x => x.GetCompaniesByFeatureIdAndCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(FeatureAccessCompanies);

            //Act
            var actual = _target.SaveFeatureUserAccess(FeatureUserAccess);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
        }

        /// <summary>
        /// Scenario: When user click for Save the user from feature access
        /// Expectation: Result should not be null and return already exist when feature access of user is already accessed
        /// </summary>
        [TestMethod]
        public void SaveFeatureUserAccessUserAlreadyAccessTest()
        {
            //Arrange
            _mockFeatureUserAccessRepository.Setup(x => x.GetUsersByFeatureIdAndUserId(It.IsAny<long>(), It.IsAny<int>())).Returns(FeatureAccessUsers);
            _mockFeatureUserAccessRepository.Setup(x => x.GetCompaniesByFeatureIdAndCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<FeatureUserAccessDTO>());

            //Act
            var actual = _target.SaveFeatureUserAccess(FeatureUserAccess);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
        }

        /// <summary>
        /// Scenario: When user click for Add the user from feature access
        /// Expectation: Return in error when feature access given is null
        /// </summary>
        [TestMethod]
        public void SaveFeatureUserAccessInvalidDataTest()
        {
            //Act
            var actual = _target.SaveFeatureUserAccess(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: When user click for save the company from feature access
        /// Expectation: Result should not be null and return success when feature access added successfully in database
        /// </summary>
        [TestMethod]
        public void SaveFeatureCompanyAccessTest()
        {
            //Arrange
            _mockFeatureUserAccessRepository.Setup(x => x.SaveFeatureUserAccess(It.IsAny<Data.Entity.FeatureUserAccess>())).Verifiable();
            _mockFeatureUserAccessRepository.Setup(x => x.GetCompaniesByFeatureIdAndCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<FeatureUserAccessDTO>());
            _mockFeatureUserAccessRepository.Setup(x => x.GetUsersByFeatureIdAndCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<FeatureUserAccessDTO>());

            //Act
            var actual = _target.SaveFeatureCompanyAccess(FeatureCompanyAccess);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user click for Save the company from feature access
        /// Expectation: Result should not be null and return already exsit when feature access of user'scompany is already accessed
        /// </summary>
        [TestMethod]
        public void SaveFeatureCompanyAccessCompanyAlreadyAccessTest()
        {
            //Arrange
            _mockFeatureUserAccessRepository.Setup(x => x.GetCompaniesByFeatureIdAndCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(FeatureAccessCompanies);

            //Act
            var actual = _target.SaveFeatureCompanyAccess(FeatureCompanyAccess);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
        }

        /// <summary>
        /// Scenario: When user click for Save the company from feature access
        /// Expectation: Result should not be null and return success when feature access some company's user are already accessed
        /// </summary>
        [TestMethod]
        public void SaveFeatureCompanyAccessUserAlreadyAccessTest()
        {
            //Arrange
            _mockFeatureUserAccessRepository.Setup(x => x.GetUsersByFeatureIdAndCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(FeatureAccessUsers);
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureAccessCompanyOrUser(It.IsAny<long>())).Returns(true);
            _mockFeatureUserAccessRepository.Setup(x => x.GetCompaniesByFeatureIdAndCompanyId(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<FeatureUserAccessDTO>());
            _mockFeatureUserAccessRepository.Setup(x => x.SaveFeatureUserAccess(It.IsAny<Data.Entity.FeatureUserAccess>())).Verifiable();

            //Act
            var actual = _target.SaveFeatureCompanyAccess(FeatureCompanyAccess);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user click for Add the user from feature access
        /// Expectation: Result should not be null and return In Error status
        /// </summary>
        [TestMethod]
        public void SaveFeatureCompanyAccessInvalidDataTest()
        {
            //Act
            var actual = _target.SaveFeatureCompanyAccess(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the feature list.
        /// </summary>
        /// <value>
        /// The feature list.
        /// </value>
        private static ICollection<Data.Entity.Feature> Features
        {
            get
            {
                return new List<Data.Entity.Feature>
                {
                    new Data.Entity.Feature {Code = "F1", Name = "Feature 1", DateModified = DateTime.Now, IsEnabled = true, ModifiedBy = 1, Remarks = "This is feature 1"},
                    new Data.Entity.Feature {Code = "F2", Name = "Feature 2", DateModified = DateTime.Now, IsEnabled = false, ModifiedBy = 2, Remarks = "This is feature 2"},
                    new Data.Entity.Feature {Code = "F3", Name = "Feature 3", DateModified = DateTime.Now, IsEnabled = false, ModifiedBy = 1, Remarks = "This is feature 3"},
                    new Data.Entity.Feature {Code = "F4", Name = "Feature 4", DateModified = DateTime.Now, IsEnabled = true, ModifiedBy = 1, Remarks = "This is feature 4"},
                    new Data.Entity.Feature {Code = "F5", Name = "Feature 5", DateModified = DateTime.Now, IsEnabled = false, ModifiedBy = 2, Remarks = "This is feature 5"}
                };
            }
        }

        /// <summary>
        /// Gets or sets the content of the feature access settings.
        /// </summary>
        /// <value>
        /// The content of the feature access settings.
        /// </value>
        private static FeatureAccessSettingData FeatureAccessSettingsContent
        {
            get { return new FeatureAccessSettingData { Id = 1, FeatureCode = "F1", Feature = "Feature 1", IsEnabled = false, ModifiedBy = 1, ModifiedOn = DateTime.Now, Remarks = "This is feature 1" }; }
        }

        /// <summary>
        /// Gets the feature access companies.
        /// </summary>
        /// <value>
        /// The feature access companies.
        /// </value>
        private static ICollection<FeatureUserAccessDTO> FeatureAccessCompanies
        {
            get
            {
                return new List<FeatureUserAccessDTO>
                {
                    new FeatureUserAccessDTO {CompanyId = 1, CompanyName = "Microsoft Corporation"},
                    new FeatureUserAccessDTO {CompanyId = 2, CompanyName = "Test Company"},
                    new FeatureUserAccessDTO {CompanyId = 3, CompanyName = "Sagar Test Company"},
                    new FeatureUserAccessDTO {CompanyId = 4, CompanyName = "Mahindra Major System B"}
                };
            }
        }

        /// <summary>
        /// Gets the feature access users list.
        /// </summary>
        /// <value>
        /// The feature access users list.
        /// </value>
        private static ICollection<FeatureUserAccessDTO> FeatureAccessUsers
        {
            get
            {
                return new List<FeatureUserAccessDTO>
                {
                    new FeatureUserAccessDTO {CompanyId = 1, CompanyName = "Microsoft Corporation", UserId = 1, UserName = "Ronit"},
                    new FeatureUserAccessDTO {CompanyId = 2, CompanyName = "Test Company", UserId = 2, UserName = "Rahul"},
                    new FeatureUserAccessDTO {CompanyId = 3, CompanyName = "Sagar Test Company", UserId = 3, UserName = "Amit"},
                    new FeatureUserAccessDTO {CompanyId = 4, CompanyName = "Mahindra Major System B", UserId = 4, UserName = "Hardik"}
                };
            }
        }

        /// <summary>
        /// Gets the feature access roles list.
        /// </summary>
        /// <value>
        /// The feature access roles list.
        /// </value>
        private static ICollection<FeatureRoleAccessDTO> FeatureAccessRoles
        {
            get
            {
                return new List<FeatureRoleAccessDTO>
                {
                    new FeatureRoleAccessDTO {CompanyId = 1, CompanyName = "Microsoft Corporation", Role = UserRole.LegalIntelligenceDeveloper, RoleName = "LI developer"},
                    new FeatureRoleAccessDTO {CompanyId = 2, CompanyName = "Test Company", Role = UserRole.InternalContentAdministrator, RoleName = "Internal content administrator"},
                    new FeatureRoleAccessDTO {CompanyId = 4, CompanyName = "Mahindra Major System B", Role = UserRole.CompanyAdministrator, RoleName = "Company administrator"}
                };
            }
        }

        /// <summary>
        /// Gets the feature role access data.
        /// </summary>
        /// <value>
        /// The feature role access data.
        /// </value>
        private static FeatureRoleAccessData FeatureRoleAccessData
        {
            get { return new FeatureRoleAccessData { Role = UserRole.LegalIntelligenceAdministrator, CompanyId = 1, Id = 1, CreatedDate = DateTime.MaxValue, LogOnUserId = 1 }; }
        }

        /// <summary>
        /// Gets the feature user access.
        /// </summary>
        /// <value>
        /// The feature user access.
        /// </value>
        private static FeatureUserAccessData FeatureUserAccess
        {
            get
            {
                return new FeatureUserAccessData()
                {
                    CompanyId = 1,
                    UserId = 1,
                    Id = 1,
                    LogOnUserId = 1
                };
            }
        }

        /// <summary>
        /// Gets the feature company access.
        /// </summary>
        /// <value>
        /// The feature company access.
        /// </value>
        private static FeatureCompanyAccessData FeatureCompanyAccess
        {
            get
            {
                return new FeatureCompanyAccessData()
                {
                    CompanyId = 1,
                    Id = 1,
                    LogOnUserId = 1
                };
            }
        }

        #endregion
    }
}
