using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Sso saml management test class
    /// </summary>
    [TestClass]
    public class SsoSamlManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISsoSamlManagement _target;

        /// <summary>
        /// The mock company sso saml data repository
        /// </summary>
        private Mock<ICompanySsoSamlDataRepository> _mockCompanySsoSamlDataRepository;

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
            _mockCompanySsoSamlDataRepository = new Mock<ICompanySsoSamlDataRepository>();
            _mockCompanySsoSamlDataRepository.SetupAllProperties();
            _target = new SsoSamlManagement(SubSiteCode.LegalIntelligence, _mockCompanySsoSamlDataRepository.Object)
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
        /// Scenario: Tests save sso saml data in db when update the data.
        /// Expectation: Returns success if data successfully updated in db.
        /// </summary>
        [TestMethod]
        public void SaveWhenUpdateTest()
        {
            //Arrange
            var saveSsoSamlRequest = new SaveSsoSamlRequest
            {
                SsoId = 1,
                CompanyId = 3,
                Ids = new Collection<int> {5, 2, 6},
                SsoSamlDetails = new Collection<CompanySsoSamlData>
                {
                    new CompanySsoSamlData {Id = 286, ParameterName = "CompSSOID", ParameterValue = "{CompanySSOID}"},
                    new CompanySsoSamlData {Id = 249, ParameterName = "search data", ParameterValue = "{sdk}"},
                    new CompanySsoSamlData {Id = 0, ParameterName = "new data", ParameterValue = "{sdk}"}
                }
            };
            _mockCompanySsoSamlDataRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<List<long>>()));
            _mockCompanySsoSamlDataRepository.Setup(x => x.IsSsoSamlExists(It.IsAny<int>())).Returns(true);
            _mockCompanySsoSamlDataRepository.Setup(x => x.Update(It.IsAny<CompanySSOSAMLData>()));
            _mockCompanySsoSamlDataRepository.Setup(x => x.Add(It.IsAny<CompanySSOSAMLData>()));

            //Act
            var actual = _target.Save(saveSsoSamlRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockCompanySsoSamlDataRepository.Verify(x => x.Add(It.IsAny<CompanySSOSAMLData>()), Times.Once);
            _mockCompanySsoSamlDataRepository.Verify(x => x.Update(It.IsAny<CompanySSOSAMLData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Tests save sso saml data in db when add the data.
        /// Expectation: Returns success if data successfully inserted in db.
        /// </summary>
        [TestMethod]
        public void SaveWhenInsertTest()
        {
            //Arrange
            var saveSsoSaml = new SaveSsoSamlRequest
            {
                SsoId = 11,
                CompanyId = 34,
                Ids = new Collection<int> { 5, 2, 6 },
                SsoSamlDetails = new Collection<CompanySsoSamlData>
                    {
                        new CompanySsoSamlData { ParameterName = "CompSSOID",ParameterValue = "{CompanySSOID}"},
                        new CompanySsoSamlData { ParameterName = "search data",ParameterValue = "{sdk}"},
                    }
            };
            _mockCompanySsoSamlDataRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<List<long>>()));
            _mockCompanySsoSamlDataRepository.Setup(x => x.IsSsoSamlExists(It.IsAny<int>())).Returns(false);
            _mockCompanySsoSamlDataRepository.Setup(x => x.Add(It.IsAny<CompanySSOSAMLData>()));

            //Act
            var actual = _target.Save(saveSsoSaml);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockCompanySsoSamlDataRepository.Verify(x => x.Add(It.IsAny<CompanySSOSAMLData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Tests sso saml data save in db with invalid data.
        /// Expectation: Returns invalid when data is invalid to save in db.
        /// </summary>
        [TestMethod]
        public void SaveInvalidTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
            _mockCompanySsoSamlDataRepository.Verify(x => x.Update(It.IsAny<CompanySSOSAMLData>()), Times.Never);
            _mockCompanySsoSamlDataRepository.Verify(x => x.Add(It.IsAny<CompanySSOSAMLData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Tests the saml parameter value.
        /// Expectation: Returns true if saml parameter value for Appuser table is as per the critearea.
        /// </summary>
        [TestMethod]
        public void IsValidSamlParameterForAppUserTest()
        {
            //Arrange
            const bool isValid = true;
            const string tableName = "AppUser";
            const string propertyName = "Email";

            //Act
            var actual = _target.IsValidSamlParameter(tableName, propertyName);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(isValid, actual);
        }

        /// <summary>
        /// Scenario: Tests the saml parameter value.
        /// Expectation: Returns true if saml parameter value for company table is as per the critearea.
        /// </summary>
        [TestMethod]
        public void IsValidSamlParameterForCompanyTest()
        {
            //Arrange
            const bool isValid = true;
            const string tableName = "Company";
            const string propertyName = "Name";

            //Act
            var actual = _target.IsValidSamlParameter(tableName, propertyName);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(isValid, actual);
        }

        /// <summary>
        /// Scenario: Tests the saml parameter value when parameter value is invalid.
        /// Expectation: Returns false if saml parameter value for company table is not as per the critearea.
        /// </summary>
        [TestMethod]
        public void IsValidSamlParameterForCompanyWithInvalidDataTest()
        {
            //Arrange
            const bool isValid = false;
            const string tableName = "Company";
            const string propertyName = "NameComp";

            //Act
            var actual = _target.IsValidSamlParameter(tableName, propertyName);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(isValid, actual);
        }

        #endregion

    }
}
