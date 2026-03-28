using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessCode
{
    /// <summary>
    /// Internal knowhow access code provider test class
    /// </summary>
    [TestClass]
    public class InternalKnowhowAccessCodeProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInternalKnowhowAccessCodeProvider _target;

        /// <summary>
        /// The mock internal knowhow access configuration reader
        /// </summary>
        private Mock<IInternalKnowhowAccessConfigReader> _mockInternalKnowhowAccessConfigReader;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock application user extra data repository
        /// </summary>
        private Mock<IAppUserExtraDataRepository> _mockAppUserExtraDataRepository;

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
            _mockInternalKnowhowAccessConfigReader = new Mock<IInternalKnowhowAccessConfigReader>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserExtraDataRepository = new Mock<IAppUserExtraDataRepository>();
            _target = new InternalKnowhowAccessCodeProvider(SubSiteCode.LegalIntelligence, _mockInternalKnowhowAccessConfigReader.Object, new AccessCodeUnitOfWork(_mockAccessCodeRepository.Object, null, null, null, _mockAppUserRepository.Object, _mockAppUserExtraDataRepository.Object, null, null, null))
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

        #region Methods

        /// <summary>
        /// Scenario: Test "GetAccessCodes" method when company access code not exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWhenCompanyAccessCodeNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            const bool fetchAllSubSiteCode = false;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns((ICollection<string>)null);

            //Act
            var actual = _target.GetAccessCodes(companyId, null, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodes" method when config not exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWhenConfigNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            const bool fetchAllSubSiteCode = false;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns(new List<string> { "Internal_1", "Internal_2" });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns((InternalKnowhowAccessCache)null);

            //Act
            var actual = _target.GetAccessCodes(companyId, null, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodes" for company
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesForCompanyTest()
        {
            //Arrange
            const int companyId = 2;
            const bool fetchAllSubSiteCode = false;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns(new List<string> { "Internal_1", "Internal_2", "Internal_3" });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());

            //Act
            var actual = _target.GetAccessCodes(companyId, null, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Internal_2", actual.ElementAt(0));
            Assert.AreEqual("Internal_3", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodes" method for company with all subsite
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesForCompanyWithAllSubSiteTest()
        {
            //Arrange
            const int companyId = 2;
            const bool fetchAllSubSiteCode = true;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns(new List<string> { "Internal_1", "Internal_2" });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());

            //Act
            var actual = _target.GetAccessCodes(companyId, null, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Internal_1", actual.ElementAt(0));
            Assert.AreEqual("Internal_2", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodes" for user
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesForUserTest()
        {
            //Arrange
            const int companyId = 2;
            int? userId = 11109;
            const bool fetchAllSubSiteCode = false;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns(new List<string> { "Internal_1", "Internal_2", "Internal_3" });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user1@li.com", FunctionArea = "Coding", FullName = "User1" });
            _mockAppUserExtraDataRepository.Setup(x => x.GetUserExtraData(It.IsAny<int>())).Returns(new List<AppUser_ExtraData> {new AppUser_ExtraData {FieldName = "Field1", FieldValue = "PM"}, new AppUser_ExtraData {FieldName = "Field2", FieldValue = "TL"}});

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Internal_2", actual.ElementAt(0));
            Assert.AreEqual("Internal_3", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodes" for user with all subsite
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesForUserWithAllSubSiteTest()
        {
            //Arrange
            const int companyId = 2;
            int? userId = 11109;
            const bool fetchAllSubSiteCode = true;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns(new List<string> { "Internal_1", "Internal_2", "Internal_3" });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user1@li.com", Department = "IT", FunctionArea = ".NET", FullName = "User1" });
            _mockAppUserExtraDataRepository.Setup(x => x.GetUserExtraData(It.IsAny<int>())).Returns(new List<AppUser_ExtraData> { new AppUser_ExtraData { FieldName = "Field1", FieldValue = "PM" }, new AppUser_ExtraData { FieldName = "Field2", FieldValue = "TL" } });

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("Internal_1", actual.ElementAt(0));
            Assert.AreEqual("Internal_2", actual.ElementAt(1));
            Assert.AreEqual("Internal_3", actual.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodes" for user with all subsite
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesForUserWithAllSubSiteNoUserInformationMatchTest()
        {
            //Arrange
            const int companyId = 2;
            int? userId = 11109;
            const bool fetchAllSubSiteCode = true;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns(new List<string> { "Internal_1", "Internal_2", "Internal_3" });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user1@li.com", FullName = "User1" });
            _mockAppUserExtraDataRepository.Setup(x => x.GetUserExtraData(It.IsAny<int>())).Returns((List<AppUser_ExtraData>)null);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("Internal_1", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodes" for user with all subsite and email match
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesForUserWithAllSubSiteAndEmailMatchTest()
        {
            //Arrange
            const int companyId = 2;
            int? userId = 11109;
            const bool fetchAllSubSiteCode = true;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns(new List<string> { "Internal_1", "Internal_2", "Internal_3" });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user10@li.com", FullName = "User1" });
            _mockAppUserExtraDataRepository.Setup(x => x.GetUserExtraData(It.IsAny<int>())).Returns((List<AppUser_ExtraData>)null);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Internal_1", actual.ElementAt(0));
            Assert.AreEqual("Internal_2", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodes" for user with all subsite and fullname match
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesForUserWithAllSubSiteAndFullNameMatchTest()
        {
            //Arrange
            const int companyId = 2;
            int? userId = 11109;
            const bool fetchAllSubSiteCode = true;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodes(It.IsAny<int>())).Returns(new List<string> { "Internal_1", "Internal_2", "Internal_3" });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user1@li.com", FullName = "userx" });
            _mockAppUserExtraDataRepository.Setup(x => x.GetUserExtraData(It.IsAny<int>())).Returns((List<AppUser_ExtraData>)null);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Internal_1", actual.ElementAt(0));
            Assert.AreEqual("Internal_2", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesWithSubSite" method when company access code not exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWithSubSiteWhenCompanyAccessCodeNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodeData(It.IsAny<int>())).Returns((List<AccessCodesDTO>)null);

            //Act
            var actual = _target.GetAccessCodesWithSubSite(companyId, null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesWithSubSite" method when config not exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWithSubSiteWhenConfigNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodeData(It.IsAny<int>())).Returns(new List<AccessCodesDTO> { new AccessCodesDTO { AccessCode1 = "Internal_1", AccessCodeID = 1 }, new AccessCodesDTO { AccessCode1 = "Internal_2", AccessCodeID = 2 } });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns((InternalKnowhowAccessCache)null);

            //Act
            var actual = _target.GetAccessCodesWithSubSite(companyId, null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesWithSubSite" for company
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWithSubSiteForCompanyTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodeData(It.IsAny<int>())).Returns(new List<AccessCodesDTO> { new AccessCodesDTO { AccessCode1 = "Internal_1", AccessCodeID = 1 }, new AccessCodesDTO { AccessCode1 = "Internal_2", AccessCodeID = 2 } });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());

            //Act
            var actual = _target.GetAccessCodesWithSubSite(companyId, null);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual[1].Count);
            Assert.AreEqual(1, actual[2].Count);
            Assert.AreEqual("PI", ((List<string>)actual[1])[0]);
            Assert.AreEqual("TI", ((List<string>)actual[1])[1]);
            Assert.AreEqual(InternalKnowhowAccessAllowType.All, ((List<string>)actual[2])[0]);
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesWithSubSite" for user
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWithSubSiteForUserTest()
        {
            //Arrange
            const int companyId = 2;
            int? userId = 11109;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodeData(It.IsAny<int>())).Returns(new List<AccessCodesDTO> { new AccessCodesDTO { AccessCode1 = "Internal_1", AccessCodeID = 1 }, new AccessCodesDTO { AccessCode1 = "Internal_2", AccessCodeID = 2 }, new AccessCodesDTO { AccessCode1 = "Internal_3", AccessCodeID = 3 } });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user1@li.com", FunctionArea = "Coding", FullName = "User1" });
            _mockAppUserExtraDataRepository.Setup(x => x.GetUserExtraData(It.IsAny<int>())).Returns(new List<AppUser_ExtraData> { new AppUser_ExtraData { FieldName = "Field1", FieldValue = "PM" }, new AppUser_ExtraData { FieldName = "Field2", FieldValue = "TL" } });

            //Act
            var actual = _target.GetAccessCodesWithSubSite(companyId, userId);

            //Assert
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(2, actual[1].Count);
            Assert.AreEqual(1, actual[2].Count);
            Assert.AreEqual(1, actual[3].Count);
            Assert.AreEqual("PI", ((List<string>)actual[1])[0]);
            Assert.AreEqual("TI", ((List<string>)actual[1])[1]);
            Assert.AreEqual(InternalKnowhowAccessAllowType.All, ((List<string>)actual[2])[0]);
            Assert.AreEqual("LI", ((List<string>)actual[3])[0]);
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesWithSubSite" for user with no match
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWithSubSiteWithNoMatchTest()
        {
            //Arrange
            const int companyId = 2;
            int? userId = 11109;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodeData(It.IsAny<int>())).Returns(new List<AccessCodesDTO> { new AccessCodesDTO { AccessCode1 = "Internal_2", AccessCodeID = 2 } });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfiguration());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user2@li.com" });
            _mockAppUserExtraDataRepository.Setup(x => x.GetUserExtraData(It.IsAny<int>())).Returns(new List<AppUser_ExtraData> { new AppUser_ExtraData { FieldName = "Field1", FieldValue = "PM" }, new AppUser_ExtraData { FieldName = "Field2", FieldValue = "TL" } });

            //Act
            var actual = _target.GetAccessCodesWithSubSite(companyId, userId);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesWithSubSite" for user with multiple subsite
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWithSubSiteForUserWithMultipleSubSiteTest()
        {
            //Arrange
            const int companyId = 2;
            int? userId = 11109;
            _mockAccessCodeRepository.Setup(x => x.GetCompanyAccessCodeData(It.IsAny<int>())).Returns(new List<AccessCodesDTO> { new AccessCodesDTO { AccessCode1 = "Internal_1", AccessCodeID = 1 }, new AccessCodesDTO { AccessCode1 = "Internal_2", AccessCodeID = 2 }, new AccessCodesDTO { AccessCode1 = "Internal_3", AccessCodeID = 3 } });
            _mockInternalKnowhowAccessConfigReader.Setup(x => x.GetConfiguration(It.IsAny<int>())).Returns(GetConfigurationWithRestrictedAllowType());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user10@li.com", FunctionArea = "Coding", FullName = "User1" });
            _mockAppUserExtraDataRepository.Setup(x => x.GetUserExtraData(It.IsAny<int>())).Returns(new List<AppUser_ExtraData> { new AppUser_ExtraData { FieldName = "Field1", FieldValue = "PM" }, new AppUser_ExtraData { FieldName = "Field2", FieldValue = "TL" } });

            //Act
            var actual = _target.GetAccessCodesWithSubSite(companyId, userId);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(3, actual[1].Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <returns>
        /// Returns Internal knowhow access data
        /// </returns>
        private static InternalKnowhowAccessCache GetConfiguration()
        {
            return new InternalKnowhowAccessCache
                {
                    CompanyId = 2,
                    CompanyName = "Legal Intelligence",
                    AccessCodes = new List<InternalKnowhowAccessCode>
                        {
                            new InternalKnowhowAccessCode
                                {
                                    AccessCode = "Internal_1",
                                    AllowType = "all",
                                    AllowFilters = new List<InternalKnowhowAccessFilter>(),
                                    SubSiteCodes = new List<string> {"PI", "TI"}
                                },
                            new InternalKnowhowAccessCode
                                {
                                    AccessCode = "Internal_2",
                                    AllowType = "restricted",
                                    AllowFilters = new List<InternalKnowhowAccessFilter>
                                        {
                                            new InternalKnowhowAccessFilter {Attribute = "Department", Value = "IT"},
                                            new InternalKnowhowAccessFilter {Attribute = "Department", Value = "Tech"},
                                            new InternalKnowhowAccessFilter {Attribute = "FunctionArea", Value = "Coding"},
                                            new InternalKnowhowAccessFilter {Attribute = "Email", Value = "user10@li.com"},
                                            new InternalKnowhowAccessFilter {Attribute = "FullName", Value = "userx"}
                                        }
                                },
                            new InternalKnowhowAccessCode
                                {
                                    AccessCode = "Internal_3",
                                    AllowType = "restricted",
                                    AllowFilters = new List<InternalKnowhowAccessFilter>
                                        {
                                            new InternalKnowhowAccessFilter {Attribute = "Field1", Value = "PM"}
                                        },
                                    SubSiteCodes = new List<string> {"LI"}
                                }
                        }
                };
        }

        /// <summary>
        /// Gets the type of the configuration with restricted allow.
        /// </summary>
        /// <returns>Returns Internal knowhow access data</returns>
        private static InternalKnowhowAccessCache GetConfigurationWithRestrictedAllowType()
        {
            return new InternalKnowhowAccessCache
                {
                    CompanyId = 2,
                    CompanyName = "Legal Intelligence",
                    AccessCodes = new List<InternalKnowhowAccessCode>
                        {
                            new InternalKnowhowAccessCode
                                {
                                    AccessCode = "Internal_1",
                                    AllowType = "restricted",
                                    AllowFilters = new List<InternalKnowhowAccessFilter>
                                        {
                                            new InternalKnowhowAccessFilter {Attribute = "Email", Value = "user10@li.com"}
                                        },
                                    SubSiteCodes = new List<string> {"PI", "TI"}
                                },
                            new InternalKnowhowAccessCode
                                {
                                    AccessCode = "Internal_1",
                                    AllowType = "restricted",
                                    AllowFilters = new List<InternalKnowhowAccessFilter>
                                        {
                                            new InternalKnowhowAccessFilter {Attribute = "FunctionArea", Value = "Coding"}
                                        },
                                    SubSiteCodes = new List<string> {"LI"}
                                }
                        }
                };
        }

        #endregion
    }
}
