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
    /// Publisher sso management test class
    /// </summary>
    [TestClass]
    public class PublisherSsoManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherSsoManagement _target;

        /// <summary>
        /// The mock company sso repository
        /// </summary>
        private Mock<ICompanySsoRepository> _mockCompanySsoRepository;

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
            _mockCompanySsoRepository = new Mock<ICompanySsoRepository>();
            _mockCompanySsoRepository.SetupAllProperties();
            _mockCompanySsoSamlDataRepository = new Mock<ICompanySsoSamlDataRepository>();
            _mockCompanySsoSamlDataRepository.SetupAllProperties();
            _target = new PublisherSsoManagement(SubSiteCode.LegalIntelligence, _mockCompanySsoRepository.Object, _mockCompanySsoSamlDataRepository.Object)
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
        /// Scenario: Tests publisher sso details successfully inserted in db.
        /// Expectation: Returns response as success when data saved successfully in db.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.Add(new Collection<CompanySSO> {
                    new CompanySSO {SessionRequestVariable = "xc", SSOID = 1, CompanyID = 1},
                    new CompanySSO {SessionRequestVariable = "x2c", SSOID = 2, CompanyID = 1}}, 1));
            _mockCompanySsoSamlDataRepository.Setup(x => x.Delete(It.IsAny<int>(), new Collection<long> { 1, 2, 4 }));
            var savePublisherSsoRequest = new SavePublisherSsoRequest { CompanyId = 1, SsoIdsToDelete = new Collection<long> { 1, 2, 4 }, PublisherSsoDetails = PublisherSso };

            //Act
            var actual = _target.Save(savePublisherSsoRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }
        /// <summary>
        /// Scenario: Tests publisher jwt sso already exists in other company.
        /// Expectation: Returns response as success when already exists in other company successfully.
        /// </summary>
        [TestMethod]
        public void JwtSsoAlreadyExistOtherCompanyTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.Add(new Collection<CompanySSO> {
                    new CompanySSO {SessionRequestVariable = "1,namw", SSOID = 118, CompanyID = 762},
                    new CompanySSO {SessionRequestVariable = "LI1,name", SSOID = 500, CompanyID = 762}}, 762));
            _mockCompanySsoRepository.Setup(x => x.GetJwtSsoDetail(It.IsAny<List<long>>())).Returns(new List<long> {500});
            _mockCompanySsoRepository.Setup(x => x.GetSessionJwtRequestVariables()).Returns(new List<string> { "LI1"});
            var savePublisherSsoRequest = new SavePublisherSsoRequest { CompanyId = 762, PublisherSsoDetails = PublisherJwtSso };

            //Act
            var actual = _target.Save(savePublisherSsoRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
        }
        /// <summary>
        /// Scenario: Tests publisher jwt sso with other sso company.
        /// Expectation: Returns response as success when insert data successfully.
        /// </summary>
        [TestMethod]
        public void JwtWithOtherSsoCompanyTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.Add(new Collection<CompanySSO> {
                    new CompanySSO {SessionRequestVariable = "1,namw", SSOID = 118, CompanyID = 762},
                    new CompanySSO {SessionRequestVariable = "LIP,name", SSOID = 500, CompanyID = 1}}, 762));
            _mockCompanySsoRepository.Setup(x => x.GetJwtSsoDetail(It.IsAny<List<long>>())).Returns(new List<long> { 500 });
            _mockCompanySsoRepository.Setup(x => x.GetSessionJwtRequestVariables()).Returns(new Collection<string> { "118", "500" });
            var savePublisherSsoRequest = new SavePublisherSsoRequest { CompanyId = 2, PublisherSsoDetails = PublisherSso };

            //Act
            var actual = _target.Save(savePublisherSsoRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }
        /// <summary>
        /// Scenario: Tests save publisher sso details with invalid data.
        /// Expectation: Returns response as invalid when invalid data for save.
        /// </summary>
        [TestMethod]
        public void SaveWithInvalidCompanyIdTest()
        {
             //Arrange
            var savePublisherSsoRequest = new SavePublisherSsoRequest {CompanyId = -1, SsoIdsToDelete = new Collection<long> {123, 278, 492}, PublisherSsoDetails = PublisherSso};

            //Act
            var actual = _target.Save(savePublisherSsoRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Tests save for null request.
        /// Expectation: Returns response as invalid when invalid data for save.
        /// </summary>
        [TestMethod]
        public void SaveWithNullRequestTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publisher sso.
        /// </summary>
        /// <value>
        /// The publisher sso.
        /// </value>
        public static ICollection<PublisherSso> PublisherSso
        {
            get
            {
                var companySso = new Collection<PublisherSso> 
                {
                    new PublisherSso {SessionRequestVariable = "xc",SsoId = 1}, 
                    new PublisherSso {SessionRequestVariable = "x2c",SsoId = 2}
                };
                return companySso;
            }
        }
        /// <summary>
        /// Gets the publisher PublisherJwtSso.
        /// </summary>
        /// <value>
        /// The publisher PublisherJwtSso.
        /// </value>
        public static ICollection<PublisherSso> PublisherJwtSso
        {
            get
            {
                var companySso = new Collection<PublisherSso>
                {
                    new PublisherSso {SessionRequestVariable = "1,namw",SsoId = 118},
                    new PublisherSso {SessionRequestVariable = "LI1,Legal",SsoId = 500}
                };
                return companySso;
            }
        }

        #endregion
    }
}
