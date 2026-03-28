using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Source;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Exclude public source access management test class.
    /// </summary>
    [TestClass]
    public class ExcludePublicSourceAccessManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExcludePublicSourceAccessManagement _target;

        /// <summary>
        /// The excluded public source unit of work
        /// </summary>
        private IExcludedPublicSourceUnitOfWork _excludedPublicSourceUnitOfWork;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock excluded public source repository
        /// </summary>
        private Mock<IExcludedPublicSourceRepository> _mockExcludedPublicSourceRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock access rights profile repository
        /// </summary>
        private Mock<IAccessRightsProfileRepository> _mockAccessRightsProfileRepository;

        /// <summary>
        /// The mock access rights profile detail repository
        /// </summary>
        private Mock<IAccessRightsProfileDetailRepository> _mockAccessRightsProfileDetailRepository;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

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
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockExcludedPublicSourceRepository = new Mock<IExcludedPublicSourceRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessRightsProfileRepository = new Mock<IAccessRightsProfileRepository>();
            _mockAccessRightsProfileDetailRepository = new Mock<IAccessRightsProfileDetailRepository>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _excludedPublicSourceUnitOfWork = new ExcludedPublicSourceUnitOfWork(_mockPublicationTitleRepository.Object, _mockExcludedPublicSourceRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object);
            _target = new ExcludePublicSourceAccessManagement(SubSiteCode.LegalIntelligence, _excludedPublicSourceUnitOfWork, _mockAccessCodeCache.Object)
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
        /// Scenario: Tests to get exclude public source accesses data.
        /// Expectation: Returns exclude public source access data.
        /// </summary>
        [TestMethod]
        public void GetExcludePublicSourcesAccessesWithProfileTest()
        {
            //Arrange
            _mockPublicationTitleRepository.Setup(x => x.GetPublicSources(It.IsAny<int>(), It.IsAny<int>())).Returns(ExcludedPublicSourceDataSet);
            _mockAccessRightsProfileDetailRepository.Setup(x => x.GetPublicationTitleIdsByProfileId(It.IsAny<int>())).Returns(PublicationTitleIds);

            //Act
            var actual = _target.GetExcludePublicSourcesAccesses(1, 1, 155);

            //Assert
            Assert.IsNotNull(actual);
            var excludePublicSourceAccess = (List<ExcludePublicSourceAccess>)actual;
            Assert.AreEqual(7, excludePublicSourceAccess[0].PublisherId);
            Assert.AreEqual("BJU", excludePublicSourceAccess[0].PublisherName);
            var excludePublicSourceAccessDetails = (List<ExcludePublicSourceAccessDetail>)excludePublicSourceAccess[0].ExcludePublicSourceAccessDetails;
            Assert.AreEqual(true, excludePublicSourceAccessDetails[0].IsExcluded);
            Assert.AreEqual(2451, excludePublicSourceAccessDetails[0].TitleId);
            Assert.AreEqual("ARBAC - Academie voor Arbeidsrecht", excludePublicSourceAccessDetails[0].TitleName);
            _mockExcludedPublicSourceRepository.Verify(x => x.GetExcludedPublicSources(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Tests to get exclude public source accesses data.
        /// Expectation: Returns exclude public source access data.
        /// </summary>
        [TestMethod]
        public void GetExcludePublicSourcesAccessesWithoutProfileTest()
        {
            //Arrange
            _mockPublicationTitleRepository.Setup(x => x.GetPublicSources(It.IsAny<int>(), It.IsAny<int>())).Returns(ExcludedPublicSourceDataSet);
            _mockExcludedPublicSourceRepository.Setup(x => x.GetExcludedPublicSources(It.IsAny<int>(), It.IsAny<int>())).Returns(PublicationTitleIds);

            //Act
            var actual = _target.GetExcludePublicSourcesAccesses(1, 1, null);

            //Assert
            Assert.IsNotNull(actual);
            var excludePublicSourceAccess = (List<ExcludePublicSourceAccess>)actual;
            Assert.AreEqual(7, excludePublicSourceAccess[0].PublisherId);
            Assert.AreEqual("BJU", excludePublicSourceAccess[0].PublisherName);
            var excludePublicSourceAccessDetails = (List<ExcludePublicSourceAccessDetail>)excludePublicSourceAccess[0].ExcludePublicSourceAccessDetails;
            Assert.AreEqual(true, excludePublicSourceAccessDetails[0].IsExcluded);
            Assert.AreEqual(2451, excludePublicSourceAccessDetails[0].TitleId);
            Assert.AreEqual("ARBAC - Academie voor Arbeidsrecht", excludePublicSourceAccessDetails[0].TitleName);
            _mockAccessRightsProfileDetailRepository.Verify(x => x.GetPublicationTitleIdsByProfileId(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get sub site access list by companyid.
        /// Expectation: Return should not null.
        /// </summary>
        [TestMethod]
        public void GetSubSiteAccessByCompanyIdTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessList);

            //Act
            var actual = _target.GetSubSiteAccessByCompanyId(526);

            //Assert
            Assert.IsNotNull(actual);
            var subSiteInformation = (List<Model.BusinessModel.SubSite.SubSiteInformation>)actual;
            Assert.AreEqual(1, subSiteInformation[0].Id);
            Assert.AreEqual("LI", subSiteInformation[0].Name);
        }

        /// <summary>
        /// Scenario: Test method to get access right profiles for public sources.
        /// Expectation: Return should not null.
        /// </summary>
        [TestMethod]
        public void GetAccessRightsProfileForPublicSourcesTest()
        {
            //Arrange
            _mockAccessRightsProfileRepository.Setup(x => x.GetAccessRightsProfileForPublicSources(It.IsAny<int>())).Returns(AccessRightsProfileForPublicSources);

            //Act
            var actual = _target.GetAccessRightsProfileForPublicSources(1);

            //Assert
            Assert.IsNotNull(actual);
            var accessRightProfile = (List<AccessRightProfile>)actual;
            Assert.AreEqual(1, accessRightProfile[0].Id);
            Assert.AreEqual("testtest", accessRightProfile[0].Name);
        }

        /// <summary>
        /// Scenario: Test method to get access right profiles for public sources.
        /// Expectation: Return should not null.
        /// </summary>
        [TestMethod]
        public void GetAccessRightsProfileForPublicSourcesNullTest()
        {
            //Arrange
            _mockAccessRightsProfileRepository.Setup(x => x.GetAccessRightsProfileForPublicSources(It.IsAny<int>())).Returns(NullAccessRightsProfileForPublicSources);

            //Act
            var actual = _target.GetAccessRightsProfileForPublicSources(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Tests to save method with request data.
        /// Expectation: Save method should call repository method from business and returns success response.
        /// </summary>
        [TestMethod]
        public void SaveWithPublicationTitleIdsTest()
        {
            //Arrange 
            var excludePublicSourceAccessRequest = new ExcludePublicSourceAccessRequest
            {
                SubSiteId = 1,
                CompanyId = 1,
                PublicationTitleIds = new Collection<int>
                    {
                        2451,
                        2526
                    }
            };
            const string expectedStatus = ResponseStatus.Success;
            _mockExcludedPublicSourceRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockExcludedPublicSourceRepository.Setup(x => x.Add(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();


            //Act
            var actual = _target.Save(excludePublicSourceAccessRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockExcludedPublicSourceRepository.Verify();
            _mockAccessCodeCache.Verify();
        }


        /// <summary>
        /// Scenario: Tests to save method with request data.
        /// Expectation: Save method should call repository method from business and returns success response.
        /// </summary>
        [TestMethod]
        public void SaveWithoutPublicationTitleIdsTest()
        {
            //Arrange 
            var excludePublicSourceAccessRequest = new ExcludePublicSourceAccessRequest
            {
                SubSiteId = 1,
                CompanyId = 1,
                PublicationTitleIds = null
            };
            const string expectedStatus = ResponseStatus.Success;
            _mockExcludedPublicSourceRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();


            //Act
            var actual = _target.Save(excludePublicSourceAccessRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockExcludedPublicSourceRepository.Verify();
            _mockAccessCodeCache.Verify();
            _mockExcludedPublicSourceRepository.Verify();
            _mockExcludedPublicSourceRepository.Verify(x => x.Add(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Tests to save method with null request.
        /// Expectation: Result should not null and not found.
        /// </summary>
        [TestMethod]
        public void SaveWithNullRequestTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the excluded public source data.
        /// </summary>
        /// <value>
        /// The excluded public source data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable ExcludedPublicSourceData
        {
            get
            {
                var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("DisplayCode", typeof(string));
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("PublisherName", typeof(string));
                dataTable.Columns.Add("PublisherId", typeof(int));
                dataTable.Columns.Add("Id", typeof(int));

                var dataRow = dataTable.NewRow();
                dataRow["DisplayCode"] = "ARBAC";
                dataRow["Name"] = "Academie voor Arbeidsrecht";
                dataRow["PublisherName"] = "BJU";
                dataRow["PublisherId"] = 7;
                dataRow["Id"] = 2451;
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["DisplayCode"] = "Beleidsonderzoek Online";
                dataRow["Name"] = "Beleidsonderzoek Online";
                dataRow["PublisherName"] = "BJU";
                dataRow["PublisherId"] = 7;
                dataRow["Id"] = 2526;
                dataTable.Rows.Add(dataRow);

                return dataTable;
            }
        }

        /// <summary>
        /// Gets the excluded public source data set.
        /// </summary>
        /// <value>
        /// The excluded public source data set.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet ExcludedPublicSourceDataSet
        {
            get
            {
                var response = new DataSet("ExcludedPublicSource") { Locale = CultureInfo.InvariantCulture };
                var excludedPublicSourceTable = ExcludedPublicSourceData;
                response.Tables.Add(excludedPublicSourceTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publication title ids.
        /// </summary>
        /// <value>
        /// The publication title ids.
        /// </value>
        private static ICollection<int> PublicationTitleIds
        {
            get
            {
                return new Collection<int>
                    {
                        2451,
                        2526
                    };
            }
        }

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <value>
        /// The company site access information.
        /// </value>
        private static List<CompanySiteAccessDTO> CompanySiteAccessList
        {
            get
            {
                return new List<CompanySiteAccessDTO>
                {
                    new CompanySiteAccessDTO { ID = 1, SiteID =1, SiteName = "LI"},
                    new CompanySiteAccessDTO { ID = 2, SiteID =1, SiteName = "PI"}
                    
                    
                };
            }
        }

        /// <summary>
        /// Gets the access rights profile for public sources.
        /// </summary>
        /// <value>
        /// The access rights profile for public sources.
        /// </value>
        private static ICollection<AccessRightsProfile> AccessRightsProfileForPublicSources
        {
            get
            {
                return new Collection<AccessRightsProfile>
                    {
                        new AccessRightsProfile
                            {
                                ID = 1,
                                SiteID = 1,
                                ProfileName = "testtest",
                                ProfileType = "p",
                                PublisherID = null
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the null access rights profile for public sources.
        /// </summary>
        /// <value>
        /// The null access rights profile for public sources.
        /// </value>
        private static ICollection<AccessRightsProfile> NullAccessRightsProfileForPublicSources
        {
            get
            {
                return null;
            }
        }

        #endregion
    }
}
