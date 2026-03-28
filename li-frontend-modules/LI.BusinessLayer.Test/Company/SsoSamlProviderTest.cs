using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Sso saml provider test class
    /// </summary>
    [TestClass]
    public class SsoSamlProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISsoSamlProvider _target;

        /// <summary>
        /// The mock company sso saml data repository
        /// </summary>
        private Mock<ICompanySsoSamlDataRepository> _mockCompanySsoSamlDataRepository;

        /// <summary>
        /// The mock sso saml data repository
        /// </summary>
        private Mock<ISsoSamlDataRepository> _mockSsoSamlDataRepository;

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
            _mockSsoSamlDataRepository = new Mock<ISsoSamlDataRepository>();
            _mockSsoSamlDataRepository.SetupAllProperties();
            _target = new SsoSamlProvider(SubSiteCode.LegalIntelligence, _mockCompanySsoSamlDataRepository.Object, _mockSsoSamlDataRepository.Object)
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
        /// Scenario: Tests to get company sso saml details from db with valid input.
        /// Expectation: Returns company sso saml details as per input.
        /// </summary>
        [TestMethod]
        public void GetCompanySsoSamlDetailsTest()
        {
            //Arrange
            _mockCompanySsoSamlDataRepository.Setup(x => x.GetSamlDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(new Collection<CompanySSOSAMLData>
                    {
                        new CompanySSOSAMLData {ID = 1,ParamName = "mixed", ParamValue = "{This is literal.....}@{$user.maildomain}"},
                        new CompanySSOSAMLData {ID = 2,ParamName = "guid",  ParamValue = "{$user.guid}" }
                    });

            //Act
            var actual = _target.GetSsoSamlDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Last().Id,"Id is not equal");
            Assert.AreEqual("guid", actual.Last().ParameterName,"Parameter Name is not equal");
            Assert.AreEqual("{$user.guid}", actual.Last().ParameterValue,"Parameter Value is not equal");
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Tests to get  sso saml details from db with valid input when data not present in companyssosamldata.
        /// Expectation: Returns sso saml details as per input.
        /// </summary>
        [TestMethod]
        public void GetSsoSamlDetailsTest()
        {
            //Arrange
            _mockCompanySsoSamlDataRepository.Setup(x => x.GetSamlDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(new Collection<CompanySSOSAMLData>());
            _mockSsoSamlDataRepository.Setup(x => x.GetSsoSamlBySsoId(It.IsAny<long>())).Returns(new Collection<SSOSAMLData>
                {
                    new SSOSAMLData {ID = 1,ParamName = "username",ParamValue ="{$dbfield.appuser.fullname}", SSOID = 1},
                    new SSOSAMLData {ID = 2,ParamName = "useremail",ParamValue ="{$dbfield.appuser.email}", SSOID = 1}
                });

            //Act
            var actual = _target.GetSsoSamlDetails(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.All(x => x.Id == 0));
            Assert.AreEqual("username", actual.First().ParameterName, "Parameter Name is not equal");
            Assert.AreEqual("{$dbfield.appuser.fullname}", actual.First().ParameterValue, "Parameter Value is not equal");
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Tests to get company sso saml details from db with invalid valid input.
        /// Expectation: Returns null when invalid inputs given.
        /// </summary>
        [TestMethod]
        public void GetSsoSamlDetailsInvalidTest()
        {
            //Arrange
            _mockCompanySsoSamlDataRepository.Setup(x => x.GetSamlDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(new Collection<CompanySSOSAMLData>());
            _mockSsoSamlDataRepository.Setup(x => x.GetSsoSamlBySsoId(It.IsAny<long>())).Returns(new Collection<SSOSAMLData>());

            //Act
            var actual = _target.GetSsoSamlDetails(0, 0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Tests to get  sso saml details from db with valid input when data not present in companyssosamldata.
        /// Expectation: Returns sso saml details as per input.
        /// </summary>
        [TestMethod]
        public void GetSsoSamlBySsoIdTest()
        {
            //Arrange
            const long expectedSsoId = 1;
            _mockSsoSamlDataRepository.Setup(x => x.GetSsoSamlBySsoId(It.IsAny<long>())).Returns(new Collection<SSOSAMLData>
            {
                new SSOSAMLData {ID=1, ParamName = "username", ParamValue = "{$dbfield.appuser.fullname}", SSOID = 1},
                new SSOSAMLData {ID=2, ParamName = "useremail", ParamValue = "{$dbfield.appuser.email}", SSOID = 1},
            });

            //Act
            var actual = _target.GetSsoSamlBySsoId(expectedSsoId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.All(x => x.Id == 0));
            Assert.AreEqual("username", actual.First().ParameterName, "Parameter Name is not equal");
            Assert.AreEqual("{$dbfield.appuser.fullname}", actual.First().ParameterValue, "Parameter Value is not equal");
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Tests to get  sso saml details from db with invalid input when data not present in companyssosamldata.
        /// Expectation: Returns null when invalid input is given.
        /// </summary>
        [TestMethod]
        public void GetSsoSamlBySsoIdInvalidTest()
        {
            //Arrange
            _mockSsoSamlDataRepository.Setup(x => x.GetSsoSamlBySsoId(It.IsAny<long>())).Returns(new Collection<SSOSAMLData>());

            //Act
            var actual = _target.GetSsoSamlBySsoId(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.Any());
        }

        #endregion
    }
}
