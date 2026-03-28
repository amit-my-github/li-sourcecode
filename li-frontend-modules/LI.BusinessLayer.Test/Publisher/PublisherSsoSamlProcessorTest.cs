using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publisher sso saml processor test class
    /// </summary>
    [TestClass]
    public class PublisherSsoSamlProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherSsoSamlProcessor _target;

        /// <summary>
        /// The mock sso saml data repository
        /// </summary>
        private Mock<ISsoSamlDataRepository> _mockSsoSamlDataRepository;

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
            _mockSsoSamlDataRepository = new Mock<ISsoSamlDataRepository>();
            _mockSsoSamlDataRepository.SetupAllProperties();
            _mockCompanySsoSamlDataRepository = new Mock<ICompanySsoSamlDataRepository>();
            _mockCompanySsoSamlDataRepository.SetupAllProperties();
            _target = new PublisherSsoSamlProcessor(LI.Core.Common.Constants.SubSiteCode.LegalIntelligence, _mockSsoSamlDataRepository.Object, _mockCompanySsoSamlDataRepository.Object);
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
        /// Scenario: tests publisher sso delete successfully from db with valid sso id.
        /// Expectation: sso deleted from db.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockSsoSamlDataRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();

            //Act
            _target.Delete(1);

            //Assert
            _mockSsoSamlDataRepository.Verify();

        }

        /// <summary>
        /// Scenario: tests publisher sso data save in db.
        /// Expectation: sso data successfully save in db.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            _mockSsoSamlDataRepository.Setup(x => x.Add(It.IsAny<List<SSOSAMLData>>())).Verifiable();

            //Act
            _target.Save(SsoSmal);

            //Assert
            _mockSsoSamlDataRepository.Verify();
        }

        /// <summary>
        /// Scenario: tests affacted company list for entered saml data.
        /// Expectation: returns affected company list.
        /// </summary>
        [TestMethod]
        public void GetAffectedCompaniesListTest()
        {
            //Arrange
            _mockCompanySsoSamlDataRepository.Setup(x => x.GetAffectedCompaniesList(It.IsAny<long>())).Returns(CompanySsoSamlData);

            //Act
            var actual = _target.GetAffectedCompaniesList(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(CompanySsoSamlData.Count,actual.Count);
        }

        /// <summary>
        /// Scenario: test publisher sso detail fetch from db for selected sso id.
        /// Expectation: returns publisher sso data for selected sso.
        /// </summary>
        [TestMethod]
        public void GetSsoSamlBySsoIdTest()
        {
            //Arrange
            _mockSsoSamlDataRepository.Setup(x => x.GetSsoSamlBySsoId(It.IsAny<long>())).Returns(SsoSmalData);

            //Act
            var actual = _target.GetSsoSamlBySsoId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SsoSmalData.Count, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the sso smal data.
        /// </summary>
        /// <value>
        /// The sso smal data.
        /// </value>
        private static List<SSOSAMLData> SsoSmalData
        {
            get
            {
                return new List<SSOSAMLData>
                        {
                            new SSOSAMLData {ID = 1,ParamName = "username",ParamValue ="{$dbfield.appuser.fullname}",SSOID = 1},
                            new SSOSAMLData {ID = 2,ParamName = "user",ParamValue ="{$dbfield.appuser.fullname}",SSOID = 1},
                        };
            }
        }

        /// <summary>
        /// Gets the sso smal data.
        /// </summary>
        /// <value>
        /// The sso smal data.
        /// </value>
        private static List<SsoSamlData> SsoSmal
        {
            get
            {
                return new List<SsoSamlData>
                        {
                            new SsoSamlData {Id = 1,ParameterName = "username",ParameterValue = "{$dbfield.appuser.fullname}"},
                            new SsoSamlData {Id = 2,ParameterName = "user",ParameterValue = "{$dbfield.appuser.fullname}"},
                        };
            }

        }


        /// <summary>
        /// Gets the company sso saml data.
        /// </summary>
        /// <value>
        /// The company sso saml data.
        /// </value>
        private static List<string> CompanySsoSamlData
        {
            get
            {
                var list = new List<string> { "company1", "company2" };
                return list;
            }
        }

        #endregion
    }
}