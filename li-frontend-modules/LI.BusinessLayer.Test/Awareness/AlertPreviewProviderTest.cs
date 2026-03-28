using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.SubSite;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert Preview Provider Test Class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertPreviewProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertPreviewProvider _target;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock alert tag management
        /// </summary>
        private Mock<IAlertTagManagement> _mockAlertTagManagement;

        /// <summary>
        /// The mock custom filter provider
        /// </summary>
        private Mock<ICustomFilterProvider> _mockCustomFilterProvider;

        /// <summary>
        /// The mock search information parser factory
        /// </summary>
        private Mock<ISearchInfoParserFactory> _mockSearchInfoParserFactory;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock site information repository
        /// </summary>
        private Mock<ISiteInformationRepository> _mockSiteInformationRepository;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock share alert dept repository
        /// </summary>
        private Mock<IShareAlertDeptRepository> _mockShareAlertDeptRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock alert preview unit of work
        /// </summary>
        private IAlertPreviewUnitOfWork _mockAlertPreviewUnitOfWork;

        /// <summary>
        /// The mock awareness last send date provider
        /// </summary>
        private Mock<IAwarenessLastSendDateProvider> _mockAwarenessLastSendDateProvider;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>

        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _mockAlertTagManagement = new Mock<IAlertTagManagement>();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockCustomFilterProvider = new Mock<ICustomFilterProvider>();
            _mockSearchInfoParserFactory = new Mock<ISearchInfoParserFactory>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockSiteInformationRepository = new Mock<ISiteInformationRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockShareAlertDeptRepository = new Mock<IShareAlertDeptRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAwarenessLastSendDateProvider = new Mock<IAwarenessLastSendDateProvider>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockAlertPreviewUnitOfWork = new AlertPreviewUnitOfWork(_mockAlertRepository.Object, _mockAppUserRoleRepository.Object, _mockSiteInformationRepository.Object, _mockAwarenessSentRepository.Object, _mockSharedAlertRepository.Object, _mockCompanyRepository.Object, _mockShareAlertDeptRepository.Object, _mockAppUserRepository.Object);
            _target = new AlertPreviewProvider(subSiteCode, _mockAwarenessSentProvider.Object, _mockAlertPreviewUnitOfWork, _mockAlertAuthorization.Object, _mockAlertTagManagement.Object, _mockCustomFilterProvider.Object, _mockSearchInfoParserFactory.Object, _mockAwarenessLastSendDateProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: This test case is verifying unauthorized access of alert preview request.   
        /// Expectation: Expected response status should be no-access.  
        ///</summary>
        [TestMethod]
        public void GetAlertPreviewTest()
        {
            //Arrange
            var request = new AlertPreviewRequest
            {
                IsReportPreview = true,
                PreviewRequestedBy = 4,
                CompanyId = 7
            };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockAlertRepository.Setup(x => x.GetCompanyIdByAlert(It.IsAny<int>())).Returns(2);

            //Act
            var actual = _target.GetAlertPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);

        }

        /// <summary>
        /// Scenario: This test case is verifying unauthorized access of alert preview request.   
        /// Expectation: Expected response status should be no-access. 
        ///</summary>
        [TestMethod]
        public void GetAlertPreviewUnauthorizedTest()
        {
            //Arrange
            var request = new AlertPreviewRequest
            {
                IsReportPreview = false,
                PreviewRequestedBy = null,
                CompanyId = 1,
                UserId = 1
            };

            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetAlertPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);

        }

        /// <summary>
        /// Scenario: This test method is verifying alert preview of basic search.   
        /// Expectation: Expected response status should be successful and response should also contain meta details of basic search alert.  
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAlertPreviewBasicSearchTest()
        {
            //Arrange
            var searchInfoParser = new Mock<ISearchInfoParser>();
            var request = new AlertPreviewRequest
            {
                IsReportPreview = true,
                PreviewRequestedBy = 1,
                CompanyId = 1,
                UserId = 1
            };
            var tags = new AlertTagResponse
            {
                Status = ResponseStatus.Success,
                Name = "Alert-Recht-1-Basic"
            };
            var awarenessSentResponse = new AwarenessSentResponse
            {
                TotalAwarenessSent = 1
            };
            awarenessSentResponse.SentAlerts.AddRange(new List<SentAlert> {new SentAlert
            {
                ViewId = Guid.NewGuid().ToString(),Count = 5,TimeSent = new DateTime(2021,01,02)
            }});
            tags.Tags.AddRange(new List<AlertTags> { new AlertTags { Id = 1, Name = "Tag-1", IsSelected = true }, new AlertTags { Id = 2, Name = "Tag-2", IsSelected = true }, new AlertTags { Id = 3, Name = "Tag-3" } });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertPreviewInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(BasicPreview);
            _mockAwarenessLastSendDateProvider.Setup(x => x.GetLastSendDateFromSolr(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(new List<AwarenessLastSendDate>());
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(Guid.NewGuid().ToString);
            _mockSearchInfoParserFactory.Setup(x => x.GetSearchInfoParser(It.IsAny<string>())).Returns(searchInfoParser.Object);
            searchInfoParser.Setup(x => x.Parse(It.IsAny<Model.BusinessModel.Awareness.AlertSearchInformation>(), It.IsAny<AlertDataRowToObjectModel>())).Returns(new AlertMetadata { SearchType = SearchType.Basic, SearchText = "Recht", Breadcrumb = "Alle resultaten > Type kamerstuk: Koninklijke boodschap" });
            _mockSharedAlertRepository.Setup(x => x.HasRightToChangeOwnerAccess(It.IsAny<int>())).Returns(true);
            _mockAlertTagManagement.Setup(x => x.GetAlertTags(It.IsAny<int>(), It.IsAny<int>())).Returns(tags);
            _mockAwarenessSentProvider.Setup(x => x.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(awarenessSentResponse);

            //Act
            var actual = _target.GetAlertPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(SearchType.Basic, actual.SearchType);
            Assert.AreEqual(3, actual.AlertInfo.Count);
            Assert.AreEqual("Tag-1, Tag-2", actual.Tags);
        }

        /// <summary>
        /// Scenario: This test method is verifying alert preview of basic search.   
        /// Expectation: Expected response status should be successful and response should also contain meta details of basic search alert.  
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAlertPreviewShredUserBasicSearchTest()
        {
            //Arrange
            var searchInfoParser = new Mock<ISearchInfoParser>();
            var request = new AlertPreviewRequest
            {
                IsReportPreview = false,
                PreviewRequestedBy = 1,
                CompanyId = 1,
                UserId = 1
            };
            var tags = new AlertTagResponse
            {
                Status = ResponseStatus.Success,
                Name = "Alert-Recht-1-Basic"
            };
            var awarenessSentResponse = new AwarenessSentResponse
            {
                TotalAwarenessSent = 1
            };
            awarenessSentResponse.SentAlerts.AddRange(new List<SentAlert> {new SentAlert
            {
                ViewId = Guid.NewGuid().ToString(),Count = 5,TimeSent = new DateTime(2021,01,02)
            }});
            tags.Tags.AddRange(new List<AlertTags> { new AlertTags { Id = 1, Name = "Tag-1" }, new AlertTags { Id = 2, Name = "Tag-2" } });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertPreviewInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(BasicAlertShared);
            _mockAwarenessLastSendDateProvider.Setup(x => x.GetLastSendDateFromSolr(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(new List<AwarenessLastSendDate>());
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(Guid.NewGuid().ToString);
            _mockSearchInfoParserFactory.Setup(x => x.GetSearchInfoParser(It.IsAny<string>())).Returns(searchInfoParser.Object);
            searchInfoParser.Setup(x => x.Parse(It.IsAny<Model.BusinessModel.Awareness.AlertSearchInformation>(), It.IsAny<AlertDataRowToObjectModel>())).Returns(new AlertMetadata { SearchType = SearchType.Basic, SearchText = "Recht", Breadcrumb = "Alle resultaten > Type kamerstuk: Koninklijke boodschap" });
            _mockSharedAlertRepository.Setup(x => x.HasRightToChangeOwnerAccess(It.IsAny<int>())).Returns(true);
            _mockAlertTagManagement.Setup(x => x.GetAlertTags(It.IsAny<int>(), It.IsAny<int>())).Returns(tags);
            _mockAwarenessSentProvider.Setup(x => x.GetAlertsSentDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(awarenessSentResponse);

            //Act
            var actual = _target.GetAlertPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(SearchType.Basic, actual.SearchType);
            Assert.AreEqual(3, actual.AlertInfo.Count);
        }

        /// <summary>
        /// Scenario: This test method is verifying alert preview of comprehensive search.   
        /// Expectation: Expected response status should be successful and response should also contain meta details of comprehensive search alert.  
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAlertPreviewOfComprehensiveSearchTest()
        {
            //Arrange
            var searchInfoParser = new Mock<ISearchInfoParser>();
            var request = new AlertPreviewRequest
            {
                IsReportPreview = false,
                PreviewRequestedBy = 1,
                CompanyId = 1,
                UserId = 1
            };
            var tags = new AlertTagResponse
            {
                Status = ResponseStatus.Success,
                Name = "Cs-Alert"
            };
            tags.Tags.AddRange(new List<AlertTags> { new AlertTags { Id = 1, Name = "Tag-1" }, new AlertTags { Id = 2, Name = "Tag-2" } });
            var alertMetadata = new AlertMetadata { SearchType = SearchType.Comprehensive, SearchText = "Recht", Breadcrumb = "Alle resultaten > -Europa/Rechtspraak > Advies", TitleText = "India", NotText = "rd", IsShowMessage = true, ComprehensiveSearchBreadcrumb = "{\"Filters\":[\"Jurisdiction_HF:1|015_Europa|010_Rechtspraak\"]}", Author = "van" };
            alertMetadata.AdvanceFilters.Add("Tijdschriften");
            alertMetadata.AdvanceFilters.Add("Naslagwerken");
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertPreviewInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(ComprehensivesPreview);
            _mockAwarenessLastSendDateProvider.Setup(x => x.GetLastSendDateFromSolr(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(new List<AwarenessLastSendDate>() { new AwarenessLastSendDate() { AwarenessId = 1, LastSendDate = new DateTime(2000, 01, 01) } });
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(Guid.NewGuid().ToString);
            _mockSearchInfoParserFactory.Setup(x => x.GetSearchInfoParser(It.IsAny<string>())).Returns(searchInfoParser.Object);
            searchInfoParser.Setup(x => x.Parse(It.IsAny<Model.BusinessModel.Awareness.AlertSearchInformation>(), It.IsAny<AlertDataRowToObjectModel>())).Returns(alertMetadata);
            _mockSharedAlertRepository.Setup(x => x.HasRightToChangeOwnerAccess(It.IsAny<int>())).Returns(true);
            _mockAlertTagManagement.Setup(x => x.GetAlertTags(It.IsAny<int>(), It.IsAny<int>())).Returns(tags);
            _mockAppUserRepository.Setup(x => x.GetDepartment(It.IsAny<int>())).Returns(new List<string> { DepartmentType.NoDepartmentv2, "IT", "Accounts", "Help Desk", "Admin" });
            _mockShareAlertDeptRepository.Setup(x => x.GetSharedAlertDepartments(It.IsAny<int>())).Returns(
                new List<ShareAlertDepartmentDTO>
                {
                    new ShareAlertDepartmentDTO {DepartmentName = "IT", CompanyId = 1, SharingType = AlertSharingType.Departments},
                    new ShareAlertDepartmentDTO {DepartmentName = DepartmentType.NoDepartmentv2, CompanyId = 1, SharingType = AlertSharingType.Departments},
                    new ShareAlertDepartmentDTO {DepartmentName = "Others", CompanyId = 1, SharingType = AlertSharingType.Departments},
                    new ShareAlertDepartmentDTO {DepartmentName = "Finance", CompanyId = 1, SharingType = AlertSharingType.Users},
                    new ShareAlertDepartmentDTO {DepartmentName = "Accounts", CompanyId = 2, SharingType = AlertSharingType.Users},
                    new ShareAlertDepartmentDTO {DepartmentName = "Admin", CompanyId = 3, SharingType = AlertSharingType.Users}
                });

            //Act
            var actual = _target.GetAlertPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(SearchType.Comprehensive, actual.SearchType);
            Assert.AreEqual(7, actual.AlertInfo.Count);
            Assert.AreEqual(3, actual.SharedUsers.Count);
        }

        /// <summary>
        /// Scenario: This test method is verifying alert preview of dossier search.   
        /// Expectation: Expected response status should be successful and response should also contain meta details of dossier search alert.  
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAlertPreviewOfDossierSearchTest()
        {
            //Arrange
            var searchInfoParser = new Mock<ISearchInfoParser>();
            var request = new AlertPreviewRequest
            {
                IsReportPreview = false,
                PreviewRequestedBy = 1,
                CompanyId = 1,
                UserId = 1
            };
            var alertMetadata = new AlertMetadata { DossierName = "Source-Dossier", SearchType = SearchType.Dossier, Breadcrumb = "All dossiers > Source-Dossier" };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertPreviewInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(DossierPreview);
            _mockAwarenessLastSendDateProvider.Setup(x => x.GetLastSendDateFromSolr(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(new List<AwarenessLastSendDate>());
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(Guid.NewGuid().ToString);
            _mockSearchInfoParserFactory.Setup(x => x.GetSearchInfoParser(It.IsAny<string>())).Returns(searchInfoParser.Object);
            searchInfoParser.Setup(x => x.Parse(It.IsAny<Model.BusinessModel.Awareness.AlertSearchInformation>(), It.IsAny<AlertDataRowToObjectModel>())).Returns(alertMetadata);
            _mockSharedAlertRepository.Setup(x => x.HasRightToChangeOwnerAccess(It.IsAny<int>())).Returns(true);
            _mockAlertTagManagement.Setup(x => x.GetAlertTags(It.IsAny<int>(), It.IsAny<int>())).Returns(new AlertTagResponse { Status = ResponseStatus.Success });

            //Act
            var actual = _target.GetAlertPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(SearchType.Dossier, actual.SearchType);
            Assert.AreEqual(3, actual.AlertInfo.Count);
        }

        /// <summary>
        /// Scenario: This test method is verifying alert preview of sources [Bron].   
        /// Expectation: Expected response status should be successful and response should also contain meta details of sources [Bron] alert.  
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAlertPreviewOfSourcesTest()
        {
            //Arrange
            var searchInfoParser = new Mock<ISearchInfoParser>();
            var request = new AlertPreviewRequest
            {
                IsReportPreview = false,
                PreviewRequestedBy = 1,
                CompanyId = 1,
                UserId = 1
            };
            var alertMetadata = new AlertMetadata { SearchType = SearchType.DocumentBrowserWithBron, Sources = { "Wetten.nl" } };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertPreviewInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(SourcePreview);
            _mockAwarenessLastSendDateProvider.Setup(x => x.GetLastSendDateFromSolr(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(new List<AwarenessLastSendDate>());
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewIdForAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(Guid.NewGuid().ToString);
            _mockSearchInfoParserFactory.Setup(x => x.GetSearchInfoParser(It.IsAny<string>())).Returns(searchInfoParser.Object);
            searchInfoParser.Setup(x => x.Parse(It.IsAny<Model.BusinessModel.Awareness.AlertSearchInformation>(), It.IsAny<AlertDataRowToObjectModel>())).Returns(alertMetadata);
            _mockSharedAlertRepository.Setup(x => x.HasRightToChangeOwnerAccess(It.IsAny<int>())).Returns(true);
            _mockAlertTagManagement.Setup(x => x.GetAlertTags(It.IsAny<int>(), It.IsAny<int>())).Returns(new AlertTagResponse { Status = ResponseStatus.Success });

            //Act
            var actual = _target.GetAlertPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(SearchType.DocumentBrowserWithBron, actual.SearchType);
            Assert.AreEqual(2, actual.AlertInfo.Count);
            Assert.AreEqual("Wetten.nl", actual.AlertInfo[AlertPreviewInformation.Sources].ElementAt(0));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alerts information for preview structure.
        /// </summary>
        /// <returns>
        /// Returns data set structure
        /// </returns>
        private static DataTable AlertsInformationForPreviewStructure()
        {
            var table = new DataTable
            {
                Locale = CultureInfo.InvariantCulture
            };
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("DateCreated", typeof(DateTime));
            table.Columns.Add("DateModified", typeof(DateTime));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("Frequency", typeof(string));
            table.Columns.Add("SendAlertEmail", typeof(bool));
            table.Columns.Add("AlertsSent", typeof(int));
            table.Columns.Add("SearchType", typeof(string));
            table.Columns.Add("isSeparateCC", typeof(bool));
            table.Columns.Add("SearchInfo", typeof(string));
            table.Columns.Add("NoAlertToOwner", typeof(bool));
            table.Columns.Add("TypeID", typeof(int));
            table.Columns.Add("CompanyAccessRights", typeof(string));
            table.Columns.Add("Owner", typeof(string));
            table.Columns.Add("TotalUserShared", typeof(int));
            table.Columns.Add("TotalDeptShared", typeof(int));
            table.Columns.Add("EmailText", typeof(string));
            table.Columns.Add("ToMeSharedAsUser", typeof(string));
            table.Columns.Add("ToMeSharedAsDept", typeof(string));
            table.Columns.Add("SiteCode", typeof(string));
            table.Columns.Add("SiteName", typeof(string));
            table.Columns.Add("LastAlertSendDate", typeof(DateTime));
            return table;
        }

        /// <summary>
        /// Gets the alerts information of basic search.
        /// </summary>
        /// <returns>Returns basic search details</returns>
        private static DataSet BasicPreview()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.CurrentCulture
            };
            var table = AlertsInformationForPreviewStructure();
            table.TableName = "Alert-Preview-Structure";
            var row = table.NewRow();
            row["Name"] = "Alert-Recht-1-Basic";
            row["Remarks"] = "SendAlertEmail db field is set off for this email";
            row["DateCreated"] = new DateTime(2021, 01, 01);
            row["DateModified"] = DBNull.Value;
            row["UserID"] = 1;
            row["Frequency"] = "D";
            row["SendAlertEmail"] = false;
            row["AlertsSent"] = 8;
            row["SearchType"] = SearchType.Basic;
            row["isSeparateCC"] = false;
            row["SearchInfo"] = "<all><searchtext><![CDATA[Recht]]></searchtext><SortBy>RELEVANCE_DESC</SortBy><BreadCrumb><![CDATA[Alle resultaten > Type kamerstuk: Koninklijke boodschap]]></BreadCrumb></all>";
            row["NoAlertToOwner"] = false;
            row["TypeID"] = "2501";
            row["CompanyAccessRights"] = DBNull.Value;
            row["Owner"] = "Amit Gupta (Nintec)";
            row["TotalUserShared"] = 0;
            row["TotalDeptShared"] = 0;
            row["EmailText"] = "nee";
            row["ToMeSharedAsUser"] = SharingAccessType.Write;
            row["ToMeSharedAsDept"] = null;
            row["SiteCode"] = "LI";
            row["SiteName"] = "Legal Intelligence";
            row["LastAlertSendDate"] = new DateTime(2021, 01, 02);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }


        /// <summary>
        /// Basics the alert shared.
        /// </summary>
        /// <returns></returns>
        private static DataSet BasicAlertShared()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.CurrentCulture
            };
            var table = AlertsInformationForPreviewStructure();
            table.TableName = "Alert-Preview-Structure";
            var row = table.NewRow();
            row["Name"] = "Alert-Recht-1-Basic";
            row["Remarks"] = "SendAlertEmail db field is set off for this email";
            row["DateCreated"] = new DateTime(2021, 01, 01);
            row["DateModified"] = DBNull.Value;
            row["UserID"] = 2;
            row["Frequency"] = "D";
            row["SendAlertEmail"] = true;
            row["AlertsSent"] = 8;
            row["SearchType"] = SearchType.Basic;
            row["isSeparateCC"] = false;
            row["SearchInfo"] = "<all><searchtext><![CDATA[Recht]]></searchtext><SortBy>RELEVANCE_DESC</SortBy><BreadCrumb><![CDATA[Alle resultaten > Type kamerstuk: Koninklijke boodschap]]></BreadCrumb></all>";
            row["NoAlertToOwner"] = false;
            row["TypeID"] = "2502";
            row["CompanyAccessRights"] = DBNull.Value;
            row["Owner"] = "Amit Gupta (Nintec)";
            row["TotalUserShared"] = 1;
            row["TotalDeptShared"] = 0;
            row["EmailText"] = "nee";
            row["ToMeSharedAsUser"] = SharingAccessType.Write;
            row["ToMeSharedAsDept"] = null;
            row["SiteCode"] = "LI";
            row["SiteName"] = "Legal Intelligence";
            row["LastAlertSendDate"] = new DateTime(2021, 01, 02);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }


        /// <summary>
        /// Comprehensives the preview.
        /// </summary>
        /// <returns>returns comprehensive search details</returns>
        private static DataSet ComprehensivesPreview()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.CurrentCulture
            };
            var table = AlertsInformationForPreviewStructure();
            table.TableName = "Table1";
            var row = table.NewRow();
            row["Name"] = "Alert-2";
            row["Remarks"] = "SendAlertEmail db field is set off for this email";
            row["DateCreated"] = new DateTime(2021, 01, 01);
            row["DateModified"] = DBNull.Value;
            row["UserID"] = 1;
            row["Frequency"] = "D";
            row["SendAlertEmail"] = true;
            row["AlertsSent"] = 1;
            row["SearchType"] = SearchType.Comprehensive;
            row["isSeparateCC"] = false;
            row["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[Recht]]></searchtext><DatumPublicatie>PublicationDate</DatumPublicatie><CSToDateChecked>1</CSToDateChecked><CSFromDate>01-01-2003</CSFromDate><CSToDate>23-12-2009</CSToDate><Nottext><![CDATA[rd]]></Nottext><TitleText><![CDATA[India]]></TitleText><CSAuthorText><![CDATA[van]]></CSAuthorText><IsExtended>True</IsExtended><SortBy>RELEVANCE_DESC</SortBy><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:1|015_Europa|010_Rechtspraak\"]}]]]></CSBreadcrumb><BreadCrumb><![CDATA[Alle resultaten > -Europa/Rechtspraak > Advies]]></BreadCrumb></ComprehensiveSearch></all>";
            row["NoAlertToOwner"] = false;
            row["TypeID"] = "2502";
            row["CompanyAccessRights"] = DBNull.Value;
            row["Owner"] = "MS Admin";
            row["TotalUserShared"] = 0;
            row["TotalDeptShared"] = 0;
            row["EmailText"] = "Ja";
            row["ToMeSharedAsUser"] = null;
            row["ToMeSharedAsDept"] = null;
            row["SiteCode"] = "LI";
            row["SiteName"] = "Legal Intelligence";
            row["LastAlertSendDate"] = DBNull.Value;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Dossiers the preview.
        /// </summary>
        /// <returns>Returns dossier search details</returns>
        private static DataSet DossierPreview()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.CurrentCulture
            };
            var table = AlertsInformationForPreviewStructure();
            table.TableName = "Table1";
            var row = table.NewRow();
            row["Name"] = "Source-Dossier";
            row["Remarks"] = "";
            row["DateCreated"] = new DateTime(2021, 01, 01);
            row["DateModified"] = DBNull.Value;
            row["UserID"] = 1;
            row["Frequency"] = "D";
            row["SendAlertEmail"] = true;
            row["AlertsSent"] = 1;
            row["SearchType"] = SearchType.Dossier;
            row["isSeparateCC"] = false;
            row["SearchInfo"] = "<all><DossierID>8697</DossierID><BreadCrumb><![CDATA[All dossiers > Source-Dossier]]></BreadCrumb></all>";
            row["NoAlertToOwner"] = false;
            row["TypeID"] = "2501";
            row["CompanyAccessRights"] = DBNull.Value;
            row["Owner"] = "MS Admin";
            row["TotalUserShared"] = 0;
            row["TotalDeptShared"] = 0;
            row["EmailText"] = "Ja";
            row["ToMeSharedAsUser"] = null;
            row["ToMeSharedAsDept"] = null;
            row["SiteCode"] = "LI";
            row["SiteName"] = "Legal Intelligence";
            row["LastAlertSendDate"] = new DateTime(2021, 01, 02);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Sources the preview.
        /// </summary>
        /// <returns>Returns source search alert details</returns>
        private static DataSet SourcePreview()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.CurrentCulture
            };
            var table = AlertsInformationForPreviewStructure();
            table.TableName = "Table1";
            var row = table.NewRow();
            row["Name"] = "Alert-Wetten.nl";
            row["Remarks"] = "";
            row["DateCreated"] = new DateTime(2021, 01, 01);
            row["DateModified"] = DBNull.Value;
            row["UserID"] = 1;
            row["Frequency"] = "D";
            row["SendAlertEmail"] = true;
            row["AlertsSent"] = 1;
            row["SearchType"] = SearchType.DocumentBrowserWithBron;
            row["isSeparateCC"] = false;
            row["SearchInfo"] = "<all><PBSelectedNodes><![CDATA[200]]></PBSelectedNodes><PBBron><![CDATA[ñwetten.nlñ]]></PBBron></all>";
            row["NoAlertToOwner"] = false;
            row["TypeID"] = "2501";
            row["CompanyAccessRights"] = DBNull.Value;
            row["Owner"] = "MS Admin";
            row["TotalUserShared"] = 0;
            row["TotalDeptShared"] = 0;
            row["EmailText"] = "Ja";
            row["ToMeSharedAsUser"] = null;
            row["ToMeSharedAsDept"] = null;
            row["SiteCode"] = "LI";
            row["SiteName"] = "Legal Intelligence";
            row["LastAlertSendDate"] = new DateTime(2021, 01, 02);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        #endregion
    }
}