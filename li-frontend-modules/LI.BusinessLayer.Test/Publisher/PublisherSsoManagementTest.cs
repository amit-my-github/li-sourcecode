using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Publisher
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
        private IPublisherSsoManagement _target;

        /// <summary>
        /// The mock sso detail repository
        /// </summary>
        private Mock<ISsoDetailRepository> _mockSsoDetailRepository;

        /// <summary>
        /// The mock publisher sso dependency remover
        /// </summary>
        private Mock<IPublisherSsoDependencyRemover> _mockPublisherSsoDependencyRemover;

        /// <summary>
        /// The mock publisher sso url prefix repository
        /// </summary>
        private Mock<IPublisherSsoUrlPrefixRepository> _mockPublisherSsoUrlPrefixRepository;

        /// <summary>
        /// The mock sso smal data repository
        /// </summary>
        private Mock<IPublisherSsoSamlProcessor> _mockPublisherSsoSamlProcessor;

        /// <summary>
        /// The publisher sso management unit of work
        /// </summary>
        private IPublisherSsoManagementUnitOfWork _publisherSsoManagementUnitOfWork;

        /// <summary>
        /// The mock publisher sso cache
        /// </summary>
        private Mock<IPublisherSsoCache> _mockPublisherSsoCache;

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
            _mockSsoDetailRepository = new Mock<ISsoDetailRepository>();
            _mockPublisherSsoDependencyRemover = new Mock<IPublisherSsoDependencyRemover>();
            _mockPublisherSsoUrlPrefixRepository = new Mock<IPublisherSsoUrlPrefixRepository>();
            _mockPublisherSsoSamlProcessor = new Mock<IPublisherSsoSamlProcessor>();
            _mockSsoDetailRepository.SetupAllProperties();
            _mockPublisherSsoDependencyRemover.SetupAllProperties();
            _mockPublisherSsoUrlPrefixRepository.SetupAllProperties();
            _mockPublisherSsoSamlProcessor.SetupAllProperties();
            _mockPublisherSsoCache = new Mock<IPublisherSsoCache>();
            _mockPublisherSsoCache.SetupAllProperties();
            _publisherSsoManagementUnitOfWork = new PublisherSsoManagementUnitOfWork(_mockSsoDetailRepository.Object, _mockPublisherSsoUrlPrefixRepository.Object);
            _target = new PublisherSsoManagement(SubSiteCode.LegalIntelligence, _publisherSsoManagementUnitOfWork, _mockPublisherSsoCache.Object, _mockPublisherSsoDependencyRemover.Object, _mockPublisherSsoSamlProcessor.Object)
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
        /// Scenario: test publisher sso delete successfully for selected sso.
        /// Expectation: Return success as status and data will be deleted from database.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockPublisherSsoDependencyRemover.Setup(x => x.RemovePublisherSsoById(It.IsAny<long>())).Verifiable();
            _mockSsoDetailRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.Delete(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: test publisher sso delete successfully for invalid sso id.
        /// Expectation: Return data not found as status.
        /// </summary>
        [TestMethod]
        public void DeleteWithInvalidSsoIdTest()
        {
            //Arrange
            _mockPublisherSsoDependencyRemover.Setup(x => x.RemovePublisherSsoById(0)).Verifiable();
            _mockSsoDetailRepository.Setup(x => x.Delete(0)).Verifiable();

            //Act
            var actual = _target.Delete(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: test publisher sso detail fetch from db for selected sso id.
        /// Expectation: returns publisher sso data for selected sso.
        /// </summary>
        [TestMethod]
        public void GetPublisherSsoTest()
        {
            //Arrange

            _mockSsoDetailRepository.Setup(x => x.GetPublisherSsoById(It.IsAny<long>())).Returns(SsoDetail);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.GetSsoUrlPrefixBySsoId(It.IsAny<long>())).Returns(SsoUrlPrefixDtoData);
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetSsoSamlBySsoId(It.IsAny<long>())).Returns(SsoSmalData);

            //Act
            var actual = _target.GetPublisherSso(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SsoUrlPrefixDtoData.Count, actual.UrlPrefixes.Count);
            Assert.AreEqual(SsoSmalData.Count, actual.SsoSamlDetail.Count);
        }

        /// <summary>
        /// Scenario: test publisher sso detail fetch from db for JWT BJU sso id.
        /// Expectation: returns publisher sso data for JWT BJU sso.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void GetPublisherSsoWithJwtBjuProtocolTest()
        {
            //Arrange
            _mockSsoDetailRepository.Setup(x => x.GetPublisherSsoById(It.IsAny<long>())).Returns(SsoDetailOfJwtBju);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.GetSsoUrlPrefixBySsoId(It.IsAny<long>())).Returns(SsoUrlPrefixDtoDataOfJwtBju);

            //Act
            var actual = _target.GetPublisherSso(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Jwt-Secret-Key", actual.JwtSecret);
            Assert.AreEqual(SsoUrlPrefixDtoDataOfJwtBju.Count, actual.UrlPrefixes.Count);
        }

        /// <summary>
        /// Scenario: User clicks on save button in publisher sso detail view.
        /// Expectation:response status should be success and save publisher sso in db.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>()));
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Add(SsoUrlPrefixDtoData)).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Save(It.IsAny<List<SsoSamlData>>())).Verifiable();
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(SsoUrlPrefixDtoData));

            //Act
            var actual = _target.Save(PublisherSso);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test is verifying a case when publisher name is already exist.
        /// Expectation:response status should be already exist.
        /// </summary>
        [TestMethod]
        public void SaveUrlPrefixExistTest()
        {
            //Arrange
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(It.IsAny<List<PublisherSSOURLPrefix>>())).Returns(true);
            _mockPublisherSsoCache.Setup(x => x.Expire());
            _mockSsoDetailRepository.Setup(x => x.IsPublisherSsoExist(It.IsAny<string>())).Returns(false);
            var publisherSso = PublisherSso;
            publisherSso.Id = null;

            //Act
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual.Status, "Response status is not same");
        }

        /// <summary>
        /// Scenario: Test is verifying a case when url prefix is already exist.
        /// Expectation:response status should be already exist.
        /// </summary>
        [TestMethod]
        public void SaveUrlPrefixExistUpdateTest()
        {
            //Arrange
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(It.IsAny<List<PublisherSSOURLPrefix>>())).Returns(true);
            _mockPublisherSsoCache.Setup(x => x.Expire());
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(It.IsAny<long>())).Returns(new List<string>());
            var publisherSso = PublisherSso;
            publisherSso.Id = 1;
            publisherSso.IsSamlUpdated = true;

            //Act
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual.Status, "Response status is not same");
        }

        /// <summary>
        /// Scenario: User clicks on save button in publisher sso detail view for saml protocol and while saml data updated.
        /// Expectation: response status should be success and also return affacted companies to save publisher sso in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForSamlUpdated()
        {
            //Arrange
            var publisherSso = PublisherSso;
            publisherSso.Protocol = PublisherSsoRequestProtocol.Saml;
            publisherSso.IsSamlUpdated = true;
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(It.IsAny<long>())).Returns(Companies);

            //Act
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreNotEqual(null, actual.Companies);
            Assert.AreEqual(Companies.Count, actual.Companies.Count);
            _mockPublisherSsoSamlProcessor.Verify(x => x.Delete(It.IsAny<long>()), Times.Never);
            _mockPublisherSsoSamlProcessor.Verify(x => x.Save(It.IsAny<List<SsoSamlData>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: User add a new record for publisher sso.
        /// Expectation:response status should be success and save publisher sso in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForSsoCreate()
        {
            //Arrange
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(It.IsAny<long>())).Returns(Companies);

            //Act
            var publisherSso = PublisherSso;
            publisherSso.Id = null;
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Companies);
        }

        /// <summary>
        /// Scenario: User add a record for publisher sso thats already exists in db.
        /// Expectation:response status should be already exists for particular sso and data is not save in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForSsoAlreadyExists()
        {
            //Arrange
            _mockSsoDetailRepository.Setup(x => x.IsPublisherSsoExist(SsoDetail.Name)).Returns(true);

            //Act
            var publisherSso = PublisherSso;
            publisherSso.Id = null;
            publisherSso.Name = SsoDetail.Name;
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual.Status);
        }

        /// <summary>
        /// Scenario: User clicks on save button in publisher sso detail view after changing protocol saml to other (http get / http post / soap).
        /// Expectation: successfully save publisher sso in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForSamlUpdatedNotForSaml()
        {
            //Arrange
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>()));
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Add(SsoUrlPrefixDtoData)).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Save(It.IsAny<List<SsoSamlData>>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(0)).Returns(null as List<string>);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(SsoUrlPrefixDtoData));

            //Act
            var publisherSso = PublisherSso;
            publisherSso.Protocol = PublisherSsoRequestProtocol.HttpGet;
            publisherSso.IsSamlUpdated = true;
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Companies);

        }

        /// <summary>
        /// Scenario: Adding new Saml publisher sso setting.
        /// Expectation: edited data will be save in database successfully.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForAddingNewSaml()
        {
            //Arrange
            var publisherSso = PublisherSso;
            publisherSso.Id = null;
            publisherSso.Protocol = PublisherSsoRequestProtocol.Saml;
            var actualSsoSamlItems = new List<SSOSAMLData>();
            _mockSsoDetailRepository.Setup(x => x.IsPublisherSsoExist(It.IsAny<string>())).Verifiable();
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(It.IsAny<List<PublisherSSOURLPrefix>>()));
            _mockSsoDetailRepository.Setup(x => x.Add(It.IsAny<SSODetail>())).Callback((SSODetail ssoDetails) =>
            {
                if (ssoDetails != null && ssoDetails.SSOSAMLDatas.Count > 0)
                {
                    actualSsoSamlItems.AddRange(ssoDetails.SSOSAMLDatas);
                }
            });

            //Act
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Companies);
            Assert.IsTrue(actualSsoSamlItems.All(x => x.SSOID > 0));
            _mockSsoDetailRepository.Verify(x => x.Add(It.IsAny<SSODetail>()), Times.Once);
            _mockPublisherSsoSamlProcessor.Verify(x => x.Delete(It.IsAny<long>()), Times.Never);
            _mockPublisherSsoSamlProcessor.Verify(x => x.Save(It.IsAny<List<SsoSamlData>>()), Times.Never);
            _mockPublisherSsoUrlPrefixRepository.Verify();
        }

        /// <summary>
        /// Scenario: for edit operation user clicks on save button in publisher sso detail view after changing protocol as saml.
        /// Expectation: edited data will be save in database successfully.
        /// </summary>
        [TestMethod]
        public void SaveTestForUpdateExistingSamlPublisherWithBasicInformationAndNotSamlDataTest()
        {
            //Arrange
            var publisherSso = PublisherSso;
            publisherSso.Protocol = PublisherSsoRequestProtocol.Saml;
            publisherSso.IsSamlUpdated = false;
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>()));
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Add(It.IsAny<List<PublisherSSOURLPrefix>>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(0)).Returns(null as List<string>);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(It.IsAny<List<PublisherSSOURLPrefix>>()));

            //Act
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Companies);
            _mockPublisherSsoSamlProcessor.Verify(x => x.Delete(It.IsAny<long>()), Times.Never);
            _mockPublisherSsoSamlProcessor.Verify(x => x.Save(It.IsAny<List<SsoSamlData>>()), Times.Never);
            _mockPublisherSsoUrlPrefixRepository.Verify();
        }

        /// <summary>
        /// Scenario: for edit operation user clicks on save button in publisher sso detail view after changing protocol as saml and while saml data updated.
        /// Expectation: edited data will be save in database successfully.
        /// </summary>
        [TestMethod]
        public void SaveTestForSamlUpdatedNotForSamlUpdated()
        {
            //Arrange
            var publisherSso = PublisherSso;
            publisherSso.Protocol = PublisherSsoRequestProtocol.Saml;
            publisherSso.IsSamlUpdated = true;
            var newSsoSamlData = new List<SsoSamlData>();
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>()));
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Add(It.IsAny<List<PublisherSSOURLPrefix>>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Save(It.IsAny<List<SsoSamlData>>())).Callback((ICollection<SsoSamlData> ssoSamlData) =>
            {
                newSsoSamlData.AddRange(ssoSamlData);
            });
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(0)).Returns(null as List<string>);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(It.IsAny<List<PublisherSSOURLPrefix>>()));

            //Act
            var actual = _target.Save(publisherSso);

            //Assert
            _mockPublisherSsoUrlPrefixRepository.Verify();
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Companies);
            Assert.IsTrue(newSsoSamlData.All(x => x.Id > 0));
            _mockPublisherSsoSamlProcessor.Verify(x => x.Delete(It.IsAny<long>()), Times.Once);
            _mockPublisherSsoSamlProcessor.Verify(x => x.Save(It.IsAny<List<SsoSamlData>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: for edit operation  user clicks on save button in publisher sso detail view after edit data and changing protocol as soap.
        /// Expectation: edited data will be save in database successfully.
        /// </summary>
        [TestMethod]
        public void SaveTestForSoap()
        {
            //Arrange
            var publisherSso = PublisherSso;
            publisherSso.Protocol = PublisherSsoRequestProtocol.Soap;
            publisherSso.IsSamlUpdated = false;
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>()));
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Add(It.IsAny<List<PublisherSSOURLPrefix>>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(0)).Returns(null as List<string>);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(It.IsAny<List<PublisherSSOURLPrefix>>()));

            //Act
            var actual = _target.Save(publisherSso);

            //Assert
            _mockPublisherSsoUrlPrefixRepository.Verify();
            _mockPublisherSsoSamlProcessor.Verify();
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Companies);
        }

        /// <summary>
        /// Scenario: for edit operation  user clicks on save button in publisher sso detail view after edit data and changing method as oauth password grant for SDU.
        /// Expectation: successfully save publisher sso in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [TestMethod]
        public void SaveTestForOAuthPasswordGrantSdu()
        {
            //Arrange
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>()));
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Add(SsoUrlPrefixDtoData)).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Save(It.IsAny<List<SsoSamlData>>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(0)).Returns(null as List<string>);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(SsoUrlPrefixDtoData));

            //Act
            var publisherSso = PublisherSso;
            publisherSso.Protocol = PublisherSsoRequestProtocol.OAuthPasswordGrantSdu;
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Companies);
        }

        /// <summary>
        /// Scenario: When user select JWT BJU protocol based SSO and update with required information.
        /// Expectation: successfully save publisher sso in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void SaveTestForJwtBju()
        {
            //Arrange
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Add(SsoUrlPrefixDtoData)).Verifiable();
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(SsoUrlPrefixDtoData));

            //Act
            var actual = _target.Save(PublisherSsoForJwtBju);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: for edit operation  user clicks on save button in publisher sso detail view after edit data and changing method as oauth password grant for BJU.
        /// Expectation: successfully save publisher sso in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void SaveTestForOAuthPasswordGrantBju()
        {
            //Arrange
            var publisherSso = PublisherSso;
            publisherSso.Id = 1;
            publisherSso.Protocol = PublisherSsoRequestProtocol.OAuthPasswordGrantBju;
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>()));
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Add(SsoUrlPrefixDtoData)).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.Save(It.IsAny<List<SsoSamlData>>())).Verifiable();
            _mockPublisherSsoSamlProcessor.Setup(x => x.GetAffectedCompaniesList(0)).Returns(null as List<string>);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.IsUrlPrefixExist(SsoUrlPrefixDtoData));

            //Act
            var actual = _target.Save(publisherSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Companies);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the sso detail.
        /// </summary>
        /// <value>
        /// The sso detail.
        /// </value>
        private static SSODetail SsoDetail
        {
            get
            {
                return new SSODetail
                {
                    ID = 1,
                    Name = "Berghauser Pont",
                    Enabled = true,
                    SessionRequestURL = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                    Protocol = PublisherSsoRequestProtocol.HttpGet,
                    SessionRequestSessionID = "lisid",
                    SOAPFunctionName = "a",
                    SOAPFunctionParams = "",
                    SOAPProxyClassFilePath = "",
                    SOAPProxyClassType = "",
                    SOAPUseMTOM = true,
                    SOAPFunctionValue = "",
                    URLParameters = "",
                    AgentConfigFilePath = "",
                    ExtraUrlParameters = "",
                    SSOSAMLDatas = new List<SSOSAMLData>
                        {
                            new SSOSAMLData
                                {
                                    ID = 1,ParamName = "liuser",ParamValue = "{LI User}"
                                }
                        },
                    PublisherSSOURLPrefixes = new List<PublisherSSOURLPrefix>
                        {
                            new PublisherSSOURLPrefix
                                {
                                    ID = 1,DocURLPrefix = "ewrwrwer34"
                                }
                        },
                    CompanySSOSAMLDatas = new List<CompanySSOSAMLData>
                        {
                            new CompanySSOSAMLData
                                {
                                    ID = 1,ParamName = "username",ParamValue ="{$dbfield.appuser.fullname}",SSOID = 1
                                }
                        }


                };
            }

        }

        /// <summary>
        /// Gets the sso detail of JWT BJU.
        /// </summary>
        /// <value>
        /// The sso detail of JWT BJU.
        /// </value>
        private static SSODetail SsoDetailOfJwtBju => new SSODetail
        {
            ID = 1,
            Name = "JWT BJU publisher",
            Enabled = true,
            Protocol = PublisherSsoRequestProtocol.JwtBju,
            SessionRequestSessionID = "jwt",
            ExtraUrlParameters = "ex=1",
            PublisherSSOURLPrefixes = new List<PublisherSSOURLPrefix>
                        {
                            new PublisherSSOURLPrefix { ID = 1, DocURLPrefix = "https://boeken.rechtsgebieden.boomportaal.nl/publicaties/" }
                        },
            JWTSecret = "tRKo5HJ7jZ5ocx0Ptqx7Ig==",
            JWTIssuer = "GatewayGroup"
        };

        /// <summary>
        /// Gets the sso URL prefix data.
        /// </summary>
        /// <value>
        /// The sso URL prefix data.
        /// </value>
        private static List<PublisherSSOURLPrefix> SsoUrlPrefixDtoData => new List<PublisherSSOURLPrefix>
        {
            new PublisherSSOURLPrefix {ID = 1 ,DocURLPrefix = "localhost",SSOID = 1},
            new PublisherSSOURLPrefix {ID = 2 ,DocURLPrefix = "localhost",SSOID = 1},
        };
        
        /// <summary>
        /// Gets the sso URL prefix dto data of JWT BJU.
        /// </summary>
        /// <value>
        /// The sso URL prefix dto data of JWT BJU.
        /// </value>
        private static List<PublisherSSOURLPrefix> SsoUrlPrefixDtoDataOfJwtBju => new List<PublisherSSOURLPrefix>
        {
            new PublisherSSOURLPrefix {ID = 1, DocURLPrefix = "https://boeken.rechtsgebieden.boomportaal.nl/publicaties/", SSOID = 1}
        };

        /// <summary>
        /// Gets the sso smal data.
        /// </summary>
        /// <value>
        /// The sso smal data.
        /// </value>
        private static List<SSOSAMLData> SsoSmalData => new List<SSOSAMLData>
        {
            new SSOSAMLData {ID = 1,ParamName = "username",ParamValue ="{$dbfield.appuser.fullname}",SSOID = 1},
        };

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        private static List<string> Companies => new List<string> { "company1", "company2" };

        /// <summary>
        /// Gets the publisher sso.
        /// </summary>
        /// <value>
        /// The publisher sso.
        /// </value>
        private static PublisherSso PublisherSso => new PublisherSso
        {
            Id = 1,
            IsSamlUpdated = false,
            Name = "Berghauser Pont",
            Enabled = true,
            SessionRequestUrl = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
            Protocol = PublisherSsoRequestProtocol.HttpGet,
            SessionRequestId = "lisid",
            SoapFunctionName = "a",
            SoapFunctionParameters = "",
            SoapProxyClassFilePath = "",
            SoapProxyClassType = "",
            UseMtom = true,
            SoapFunctionValue = "",
            UrlParameters = "",
            AgentConfigFilePath = "",
            ExtraUrlParameter = "",
            SsoSamlDetail = new List<SsoSamlData>
            {
                new SsoSamlData
                {
                    Id = 1,ParameterName = "liuser",ParameterValue = "{LI User}"
                }
            },
            UrlPrefixes = new List<PublisherSsoUrlPrefix>
            {
                new PublisherSsoUrlPrefix
                {
                    Id = 1,
                    UrlPrefix = "ewrwrwer34"
                }
            }

        };

        /// <summary>
        /// Gets the publisher sso for JWT bju.
        /// </summary>
        /// <value>
        /// The publisher sso for JWT bju.
        /// </value>
        private static PublisherSso PublisherSsoForJwtBju => new PublisherSso
        {
            Id = 1,
            Name = "JWT BJU publisher",
            Enabled = true,
            Protocol = PublisherSsoRequestProtocol.JwtBju,
            SessionRequestId = "jwt",
            ExtraUrlParameter = "ex=1",
            UrlPrefixes = new List<PublisherSsoUrlPrefix>
            {
                new PublisherSsoUrlPrefix
                {
                    Id = 1,
                    UrlPrefix = "https://boeken.rechtsgebieden.boomportaal.nl/publicaties/"
                }
            },
            JwtSecret = "tRKo5HJ7jZ5ocx0Ptqx7Ig==",
            JwtIssuer = "GatewayGroup"
        };

        #endregion

    }
}
