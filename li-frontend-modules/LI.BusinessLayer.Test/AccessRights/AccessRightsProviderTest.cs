using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Access rights provider test class
    /// </summary>
    [TestClass]
    public class AccessRightsProviderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The mock company access rights provider
        /// </summary>
        private Mock<ICompanyAccessRightsProvider> _mockCompanyAccessRightsProvider;

        /// <summary>
        /// The mock user access rights provider
        /// </summary>
        private Mock<IUserAccessRightsProvider> _mockUserAccessRightsProvider;

        /// <summary>
        /// The target
        /// </summary>
        private IAccessRightsProvider _target;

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
            _mockCompanyAccessRightsProvider = new Mock<ICompanyAccessRightsProvider>();
            _mockUserAccessRightsProvider = new Mock<IUserAccessRightsProvider>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AccessRightsProvider(subSiteCode, _mockCompanyAccessRightsProvider.Object, _mockUserAccessRightsProvider.Object)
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
        /// Scenario: Test method for verifying publishers list for specific company. 
        /// Expectation: Expected publisher details should be same. 
        ///</summary>
        [TestMethod]
        public void GetPublishersByCompanyTest()
        {
            //Arrange
            const int companyId = 615;
            _mockCompanyAccessRightsProvider.Setup(x => x.GetPublishers(It.IsAny<int>())).Returns(PublishersByCompany);

            //Act
            var actual = _target.GetPublishersByCompany(companyId);

            //Assert
            Assert.IsNotNull(actual);
            var publishers = (List<AccessRightPublisher>)actual;
            Assert.AreEqual("--", publishers[0].Name, "Publisher name is not equal");
            Assert.AreEqual(true, publishers[0].IsActive, "Publisher is not active");
            Assert.AreEqual(504, publishers[0].AccessCount, "Access is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable list. 
        /// Expectation: Publisher list should be null.
        ///</summary>
        [TestMethod]
        public void GetPublishersByUserNullTest()
        {
            //Arrange
            _mockUserAccessRightsProvider.Setup(x => x.GetPublishers(It.IsAny<int>(), It.IsAny<int>())).Returns((ICollection<AccessRightPublisher>)null);

            //Act
            var actual = _target.GetPublishersByUser(It.IsAny<int>(), It.IsAny<int>());

            //Assert
            Assert.IsNull(actual, "Publishers not null");
        }

        /// <summary>
        /// Scenario: Test method for verifying publisher list based for specific user.
        /// Expectation: Expected publisher list should be same.
        ///</summary>
        [TestMethod]
        public void GetPublishersByUserTest()
        {
            //Arrange
            _mockUserAccessRightsProvider.Setup(x => x.GetPublishers(It.IsAny<int>(), It.IsAny<int>())).Returns(PublishersByUser);

            //Act
            var actual = _target.GetPublishersByUser(It.IsAny<int>(), It.IsAny<int>());

            //Assert
            Assert.IsNotNull(actual);
            var publishers = (List<AccessRightPublisher>)actual;
            Assert.AreEqual("Ars Aequi", publishers[0].Name, "Publisher name is not equal");
            Assert.AreEqual("PARTIAL", publishers[0].AccessStatus, "Publisher access status is not equal");
            Assert.AreEqual(true, publishers[0].IsActive, "Publisher is not active");
            Assert.AreEqual(3, publishers[0].AccessCount, "Access Count is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code list based on publisherId for specific company.
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesByPublisherForCompanyTest()
        {
            //Arrange
            _mockCompanyAccessRightsProvider.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(CompanyAcessCodesData);

            //Act
            var actual = _target.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), null, It.IsAny<string>());

            //Assert
            Assert.IsNotNull(actual);
            var publishers = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual("ARS_AAK", publishers[0].Code, "Access code name is not equal");
            Assert.AreEqual("ARS_AA", publishers[1].Code, "Access code name is not equal");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", publishers[2].Code, "Access code name is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code list based on publisherId for specific user.
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesByPublisherForUserTest()
        {
            //Arrange
            _mockUserAccessRightsProvider.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(UserAcessCodesData);

            //Act
            var actual = _target.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual("ARS_AAK", accessCodes[0].Code, "Access code name is not equal");
            Assert.AreEqual("ARS_AA", accessCodes[1].Code, "Access code name is not equal");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", accessCodes[2].Code, "Access code name is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying profile for particular publisher.
        /// Expectation: Expected profile list should be same
        ///</summary>
        [TestMethod]
        public void GetProfilesByPublisherTest()
        {
            //Arrange
            _mockCompanyAccessRightsProvider.Setup(x => x.GetProfilesByPublisher(It.IsAny<int>())).Returns(AccessRightProfileData);

            //Act
            var actual = _target.GetProfilesByPublisher(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(actual);
            var profiles = (List<AccessRightProfile>)actual;
            Assert.AreEqual("BJU-1", profiles[0].Name, "Profile name is not equal");
            Assert.AreEqual("BJU-2", profiles[1].Name, "Profile name is not equal");
            Assert.AreEqual("BJU-3", profiles[2].Name, "Profile name is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying deviated access code.
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [TestMethod]
        public void UserDeviationAccessCodesTest()
        {
            //Arrange
            _mockCompanyAccessRightsProvider.Setup(x => x.UserDeviationAccessCodes(It.IsAny<List<int>>())).Returns(AccessCodes);

            //Act
            var actual = _target.UserDeviationAccessCodes(It.IsAny<List<int>>());

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<string>)actual;
            Assert.AreEqual("ARS_AAK", accessCodes[0], "AccessCode name is not equal");
            Assert.AreEqual("ARS_AA", accessCodes[1], "AccessCode name is not equal");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", accessCodes[2], "AccessCode name is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code for particular company.
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [TestMethod]
        public void GetCompanyAccessRightsDataByCompanyTest()
        {
            //Arrange
            _mockCompanyAccessRightsProvider.Setup(x => x.GetCompanyAccessRightsDataByCompany(It.IsAny<int>())).Returns(CompanyAccessData);

            //Act
            var actual = _target.GetCompanyAccessRightsDataByCompany(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<CompanyAccessCode>)actual;
            Assert.AreEqual(1, accessCodes[0].SubSiteId, "Sub Site Id name is not equal");
            Assert.AreEqual(2, accessCodes[1].SubSiteId, "Sub Site Id name is not equal");
            Assert.AreEqual(3, accessCodes[2].SubSiteId, "Sub Site Id name is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable list.
        /// Expectation: Profile details list should be null.
        ///</summary>
        [TestMethod]
        public void AccessRightProfilesNullTest()
        {
            //Arrange
            _mockCompanyAccessRightsProvider.Setup(x => x.AccessRightProfiles(It.IsAny<ICollection<int>>())).Returns((ICollection<AccessRightProfileDetail>)null);

            //Act
            var actual = _target.AccessRightProfiles(It.IsAny<List<int>>());

            //Assert
            Assert.IsNull(actual, "Profile details not null");
        }

        /// <summary>
        /// Scenario: Test method for verifying profile details.
        /// Expectation: Profile details list should not be null.
        ///</summary>
        [TestMethod]
        public void AccessRightProfilesTest()
        {
            //Arrange
            _mockCompanyAccessRightsProvider.Setup(x => x.AccessRightProfiles(It.IsAny<ICollection<int>>())).Returns(ProfileDetails);

            //Act
            var actual = _target.AccessRightProfiles(It.IsAny<List<int>>());

            //Assert
            Assert.IsNotNull(actual, "Access rights profile details is null");
            var accessRightProfileDetails = (List<AccessRightProfileDetail>)actual;
            Assert.AreEqual(3, accessRightProfileDetails.Count, "Profile count is not same");
            Assert.AreEqual(1733, accessRightProfileDetails[0].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(true, accessRightProfileDetails[0].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(false, accessRightProfileDetails[0].IsExcluded, "Exclude access is not same");
            Assert.AreEqual(130, accessRightProfileDetails[1].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(false, accessRightProfileDetails[1].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(true, accessRightProfileDetails[1].IsExcluded, "Exclude access is not same");
            Assert.AreEqual(137, accessRightProfileDetails[2].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(false, accessRightProfileDetails[2].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(false, accessRightProfileDetails[2].IsExcluded, "Exclude access is not same");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <value>
        /// The publishers by company.
        /// </value>
        private static ICollection<AccessRightPublisher> PublishersByCompany
        {
            get
            {
                return new List<AccessRightPublisher>
                {
                    new AccessRightPublisher {Id = 0,Name = "--",AccessStatus = "NAN",IsContractDefined = false,InvoicingMethod = string.Empty,Remark = string.Empty,IsActive = true,AccessCount = 504,SubSiteCount = 3},
                    new AccessRightPublisher {Id = 3,Name = "Ars Aequi",AccessStatus = "NAN",IsContractDefined = false,InvoicingMethod = string.Empty,Remark = string.Empty,IsActive = true,AccessCount = 3,SubSiteCount = 3},
                    new AccessRightPublisher {Id = 48,Name = "Dirkzwager",AccessStatus = "NAN",IsContractDefined = true,InvoicingMethod = string.Empty,Remark = string.Empty,IsActive = false,AccessCount = 70,SubSiteCount = 3}
                };
            }
        }

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <value>
        /// The publishers by user.
        /// </value>
        private static ICollection<AccessRightPublisher> PublishersByUser
        {
            get
            {
                return new List<AccessRightPublisher>
                {
                    new AccessRightPublisher {Id = 3,Name = "Ars Aequi",AccessStatus = "PARTIAL",IsContractDefined = false,InvoicingMethod = string.Empty,Remark = string.Empty,IsActive = true,AccessCount = 3,SubSiteCount = 3},
                };
            }
        }

        /// <summary>
        /// Gets the company access rights data.
        /// </summary>
        /// <value>
        /// The company access rights data.
        /// </value>
        private static ICollection<CompanyAccessCode> CompanyAccessData
        {
            get
            {
                return new List<CompanyAccessCode>
                {
                    new CompanyAccessCode {Id = 135,SubSiteId = 1},
                    new CompanyAccessCode {Id = 135,SubSiteId = 2},
                    new CompanyAccessCode {Id = 135,SubSiteId = 3},
                };
            }
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        private static ICollection<string> AccessCodes
        {
            get
            {
                return new List<string>
                {
                    "ARS_AAK","ARS_AA","ARS_JPB_MediaEnInfo"
                };
            }
        }

        /// <summary>
        /// Gets the access right profile data.
        /// </summary>
        /// <value>
        /// The access right profile data.
        /// </value>
        private static ICollection<AccessRightProfile> AccessRightProfileData
        {
            get
            {
                return new List<AccessRightProfile>
                {
                    new AccessRightProfile {Id = 1,Name = "BJU-1"},
                    new AccessRightProfile {Id = 2,Name = "BJU-2"},
                    new AccessRightProfile {Id = 3,Name = "BJU-3"},
                };
            }
        }

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <value>
        /// The publishers by user.
        /// </value>
        private static List<Model.BusinessModel.AccessRights.AccessCode> CompanyAcessCodesData
        {
            get
            {
                return new List<Model.BusinessModel.AccessRights.AccessCode>
                {
                    new Model.BusinessModel.AccessRights.AccessCode 
                    {
                        Id = 135,Code = "ARS_AAK",HasAccess = true,HasAccessToAll = true,IsExcluded = false,ContractStartDate = new DateTime(2016,07,30),ContractEndDate =new DateTime(2016,07,30) ,
                        Sources  =  new List<AccessRightSource> 
                        { 
                            new AccessRightSource
                            {
                                Name = "Ars Aequi KwartaalSignaal",DisplayCode = "AAK" ,Description = "Driemaandelijks verschijnt bij het Ars Aequi Maandblad de bijlage Katern", IsActive = true
                            },
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess { SubSiteCode = "LI",HasAccess = true,IsDefault = true,SubSiteId = 1},
                            new SubSiteAccess { SubSiteCode = "PI",HasAccess = true,IsDefault = true,SubSiteId = 3},
                            new SubSiteAccess { SubSiteCode = "TI",HasAccess = true,IsDefault = true,SubSiteId = 2} 
                        }
                    },
                    new Model.BusinessModel.AccessRights.AccessCode 
                    {
                        Id = 136,Code = "ARS_AA",HasAccess = false,HasAccessToAll = false,IsExcluded = false,ContractStartDate = new DateTime(2016,07,30),ContractEndDate =new DateTime(2016,07,30) ,
                        Sources  =  new List<AccessRightSource> 
                        { 
                            new AccessRightSource { Name = "Ars Aequi Maandblad",DisplayCode = "AA" ,Description = "Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie", IsActive = true },
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess { SubSiteCode = "LI",HasAccess = false,IsDefault = true,SubSiteId = 1},
                            new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = true,SubSiteId = 3},
                            new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = true,SubSiteId = 2} 
                        }
                    },
                    new Model.BusinessModel.AccessRights.AccessCode 
                    {
                        Id = 143,Code = "ARS_JPB_MediaEnInfo",HasAccess = false,HasAccessToAll = false,IsExcluded = false,ContractStartDate = new DateTime(2016,07,30),ContractEndDate =new DateTime(2016,07,30) ,
                        Sources  =  new List<AccessRightSource> 
                        { 
                            new AccessRightSource { Name = "Juris. Media- en Informatierecht",DisplayCode = "Jurisprudentie Media- en Informatierecht" ,Description = "De belangrijkste rechterlijke uitspraken op gebied van Media- en informatierecht (ISBN 90-6916-592-9)", IsActive = true },
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess { SubSiteCode = "LI",HasAccess = false,IsDefault = true,SubSiteId = 1},
                            new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = true,SubSiteId = 3},
                            new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = true,SubSiteId = 2} 
                        }
                        
                    },
                };
            }
        }

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <value>
        /// The publishers by user.
        /// </value>
        private static List<Model.BusinessModel.AccessRights.AccessCode> UserAcessCodesData
        {
            get
            {
                return new List<Model.BusinessModel.AccessRights.AccessCode>
                {
                    new Model.BusinessModel.AccessRights.AccessCode 
                    {
                        Id = 135,Code = "ARS_AAK",HasAccess = true,ContractStartDate = new DateTime(2016,07,30),ContractEndDate =new DateTime(2016,07,30) ,
                        Sources  =  new List<AccessRightSource> 
                        { 
                            new AccessRightSource { Name = "Ars Aequi KwartaalSignaal",DisplayCode = "AAK" ,Description = "Driemaandelijks verschijnt bij het Ars Aequi Maandblad de bijlage Katern", IsActive = true },
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess { SubSiteCode = "LI",HasAccess = true,IsDefault = true,SubSiteId = 1},
                            new SubSiteAccess { SubSiteCode = "PI",HasAccess = true,IsDefault = true,SubSiteId = 3},
                            new SubSiteAccess { SubSiteCode = "TI",HasAccess = true,IsDefault = true,SubSiteId = 2} 
                        }
                    },
                    new Model.BusinessModel.AccessRights.AccessCode 
                    {
                        Id = 136,Code = "ARS_AA",HasAccess = false,ContractStartDate = new DateTime(2016,07,30),ContractEndDate =new DateTime(2016,07,30) ,
                        Sources  =  new List<AccessRightSource> 
                        { 
                            new AccessRightSource { Name = "Ars Aequi Maandblad",DisplayCode = "AA" ,Description = "Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie", IsActive = true },
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess { SubSiteCode = "LI",HasAccess = false,IsDefault = true,SubSiteId = 1},
                            new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = true,SubSiteId = 3},
                            new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = true,SubSiteId = 2} 
                        }
                    },
                    new Model.BusinessModel.AccessRights.AccessCode 
                    {
                        Id = 143,Code = "ARS_JPB_MediaEnInfo",HasAccess = false,ContractStartDate = new DateTime(2016,07,30),ContractEndDate =new DateTime(2016,07,30) ,
                        Sources  =  new List<AccessRightSource> 
                        { 
                            new AccessRightSource { Name = "Juris. Media- en Informatierecht",DisplayCode = "Jurisprudentie Media- en Informatierecht" ,Description = "De belangrijkste rechterlijke uitspraken op gebied van Media- en informatierecht (ISBN 90-6916-592-9)", IsActive = true },
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess { SubSiteCode = "LI",HasAccess = false,IsDefault = true,SubSiteId = 1},
                            new SubSiteAccess { SubSiteCode = "PI",HasAccess = false,IsDefault = true,SubSiteId = 3},
                            new SubSiteAccess { SubSiteCode = "TI",HasAccess = false,IsDefault = true,SubSiteId = 2} 
                        }
                    },
                };
            }
        }

        /// <summary>
        /// Gets the profile details.
        /// </summary>
        /// <value>
        /// The profile details.
        /// </value>
        private static ICollection<AccessRightProfileDetail> ProfileDetails
        {
            get
            {
                return new List<AccessRightProfileDetail>
                {
                    new AccessRightProfileDetail {ProfileId = 26,AccessCodeId = 1733,IsAccessToAllUsers = true,IsExcluded = false},
                    new AccessRightProfileDetail {ProfileId = 27,AccessCodeId = 130,IsAccessToAllUsers = false,IsExcluded = true},
                    new AccessRightProfileDetail {ProfileId = 39,AccessCodeId = 137,IsAccessToAllUsers = false,IsExcluded = false}
                };
            }
        }

        #endregion
    }
}