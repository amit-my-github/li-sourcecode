using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier preview provider test class
    /// </summary>
    [TestClass]
    public class DossierPreviewProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierPreviewProvider _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock share dossier respository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockShareDossierRespository;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockShareDossierRespository = new Mock<ISharedDossierRepository>();
            _target = new DossierPreviewProvider(SubSiteCode.LegalIntelligence, _mockDossierAuthorization.Object, _mockDossierRepository.Object, _mockShareDossierRespository.Object)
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

        #region TestMethods

        /// <summary>
        /// Scenario: When user click on the dossier preview and parameter passed is null
        /// Expectation: Result should not be null and return status as null
        /// </summary>
        [TestMethod]
        public void GetPreviewNullTest()
        {
            //Act
            var actual = _target.GetPreview(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Status);
        }

        /// <summary>
        /// Scenario: When user click on the dossier preview but user is not authorized to access that dossier
        /// Expectation: Result should not be null and return NoAccess as status
        /// </summary>
        [TestMethod]
        public void GetPreviewNoDossierAccessTest()
        {
            //Arrange
            var dossierPreviewRequest = new DossierPreviewRequest
            {
                DossierId = 4245,
                UserId = 114754,
                CompanyId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetPreview(dossierPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: When user click on the dossier preview and dossier is shared at group level
        /// Expectation: Result should not be null and return the dossier information
        /// </summary>
        [TestMethod]
        public void GetPreviewWithGroupSharingTest()
        {
            //Arrange
            var dossierPreviewRequest = new DossierPreviewRequest
            {
                DossierId = 4247,
                UserId = 114754,
                CompanyId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierPreviewInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DossierPreviewInfo);
            _mockDossierRepository.Setup(x => x.CheckSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns(10);
            _mockShareDossierRespository.Setup(x => x.GetSharedUsersCountHavingWriteAccess(It.IsAny<long>())).Returns(2);
            _mockShareDossierRespository.Setup(x => x.GetUserSharedByDepartment(It.IsAny<long>(), It.IsAny<int>())).Returns(SharedUserDepartment);
            _mockDossierRepository.Setup(x => x.GetParentNewsletterIdByDossierId(It.IsAny<long>())).Returns((long?)null);

            //Act
            var actual = _target.GetPreview(dossierPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            var dossierInformation = DossierPreviewInfo.Tables[0].Rows[0];
            Assert.IsNotNull(dossierInformation);
            Assert.AreEqual(dossierInformation.Field<string>("Remarks"), actual.Remarks);
            Assert.AreEqual(dossierInformation.Field<int>("UserId"), actual.DossierUserId);
            Assert.AreEqual(dossierInformation.Field<string>("DossierType"), actual.DossierType);
            Assert.AreEqual(true, actual.ShowChangeOwner);
            Assert.AreEqual(2, actual.SharedUsers.Count);
            Assert.AreEqual(true, actual.ShowTagLink);
            Assert.AreEqual(dossierInformation.Field<int>("TotalUserShared"), actual.TotalUserShared);
            Assert.AreEqual(dossierInformation.Field<int>("TotalDeptShared"), actual.TotalDepartmentShared);
            Assert.AreEqual(dossierInformation.Field<string>("ToMeSharedAsUser"), actual.ToMeSharedAsUser);
            Assert.IsNull(actual.ToMeSharedAsDepartment);
            Assert.AreEqual(dossierInformation.Field<string>("CompanyAccessRights"), actual.CompanyAccessRights);
            Assert.AreEqual(dossierInformation.Field<string>("Owner"), actual.Owner);
            Assert.AreEqual(false, actual.IsExternalDossier);
            Assert.AreEqual(false, actual.ShowPublicDossierLink);
            Assert.AreEqual(true, actual.ShowMoreLink);
            Assert.AreEqual(2, actual.SharedUserCountWithAnotherCompany);
            Assert.AreEqual(false, actual.IsExternalCompanySharing);
            Assert.AreEqual(dossierInformation.Field<long>("ParentNewsletterId"), actual.ParentNewsletterId);
            Assert.AreEqual(dossierInformation.Field<string>("ArchiveOwner"), actual.ArchiveOwner);
        }

        /// <summary>
        /// Scenario: When user click on the dossier preview and dossier is shared at group level
        /// Expectation: Result should not be null and return the dossier information
        /// </summary>
        [TestMethod]
        public void GetPreviewExternalDossierTest()
        {
            //Arrange
            var dossierPreviewRequest = new DossierPreviewRequest
            {
                DossierId = 4250,
                UserId = 114754,
                CompanyId = 2
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierPreviewInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(ExternalDossierPreviewInfo);
            _mockShareDossierRespository.Setup(x => x.GetSharedUsersCountHavingWriteAccess(It.IsAny<long>())).Returns(2);
            _mockShareDossierRespository.Setup(x => x.GetUserSharedByDepartment(It.IsAny<long>(), It.IsAny<int>())).Returns(ExternalDossierSharedUserDepartment);
            _mockDossierRepository.Setup(x => x.CheckSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns(2);
            _mockDossierRepository.Setup(x => x.GetParentNewsletterIdByDossierId(It.IsAny<long>())).Returns((long?)null);

            //Act
            var actual = _target.GetPreview(dossierPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            var dossierInformation = ExternalDossierPreviewInfo.Tables[0].Rows[0];
            Assert.IsNotNull(dossierInformation);
            Assert.AreEqual(dossierInformation.Field<string>("Remarks"), actual.Remarks);
            Assert.AreEqual(dossierInformation.Field<int>("UserId"), actual.DossierUserId);
            Assert.AreEqual(dossierInformation.Field<string>("DossierType"), actual.DossierType);
            Assert.AreEqual(false, actual.ShowChangeOwner);
            Assert.AreEqual(2, actual.SharedUsers.Count);
            Assert.AreEqual(false, actual.ShowTagLink);
            Assert.AreEqual(dossierInformation.Field<int>("TotalUserShared"), actual.TotalUserShared);
            Assert.AreEqual(dossierInformation.Field<int>("TotalDeptShared"), actual.TotalDepartmentShared);
            Assert.AreEqual(dossierInformation.Field<string>("ToMeSharedAsUser"), actual.ToMeSharedAsUser);
            Assert.IsNull(actual.ToMeSharedAsDepartment);
            Assert.AreEqual(dossierInformation.Field<string>("CompanyAccessRights"), actual.CompanyAccessRights);
            Assert.AreEqual(dossierInformation.Field<string>("ExternCompName"), actual.Owner);
            Assert.AreEqual(true, actual.IsExternalDossier);
            Assert.AreEqual(false, actual.ShowPublicDossierLink);
            Assert.AreEqual(false, actual.ShowMoreLink);
            Assert.AreEqual(0, actual.SharedUserCountWithAnotherCompany);
            Assert.AreEqual(true, actual.IsExternalCompanySharing);
            Assert.AreEqual(dossierInformation.Field<long>("ParentNewsletterId"), actual.ParentNewsletterId);
            Assert.AreEqual(dossierInformation.Field<string>("ArchiveOwner"), actual.ArchiveOwner);
        }

        /// <summary>
        /// Scenario: When user click on the dossier preview and dossier is public
        /// Expectation: Result should not be null and return the dossier information
        /// </summary>
        [TestMethod]
        public void GetPreviewOfPublicDossierTest()
        {
            //Arrange
            var dossierPreviewRequest = new DossierPreviewRequest
            {
                DossierId = 4245,
                UserId = 114754,
                CompanyId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierPreviewInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(PublicDossierPreviewInfo);
            _mockDossierRepository.Setup(x => x.CheckSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns(0);
            _mockShareDossierRespository.Setup(x => x.GetSharedUsersCountHavingWriteAccess(It.IsAny<long>())).Returns(2);
            _mockShareDossierRespository.Setup(x => x.GetUserSharedByDepartment(It.IsAny<long>(), It.IsAny<int>())).Returns(SharedUserDepartment);
            _mockDossierRepository.Setup(x => x.GetParentNewsletterIdByDossierId(It.IsAny<long>())).Returns((long?)null);

            //Act
            var actual = _target.GetPreview(dossierPreviewRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            var dossierInformation = PublicDossierPreviewInfo.Tables[0].Rows[0];
            Assert.IsNotNull(dossierInformation);
            Assert.AreEqual(dossierInformation.Field<string>("Remarks"), actual.Remarks);
            Assert.AreEqual(dossierInformation.Field<int>("UserId"), actual.DossierUserId);
            Assert.AreEqual(dossierInformation.Field<string>("DossierType"), actual.DossierType);
            Assert.AreEqual(false, actual.ShowChangeOwner);
            Assert.AreEqual(2, actual.SharedUsers.Count);
            Assert.AreEqual(false, actual.ShowTagLink);
            Assert.AreEqual(dossierInformation.Field<int>("TotalUserShared"), actual.TotalUserShared);
            Assert.AreEqual(dossierInformation.Field<int>("TotalDeptShared"), actual.TotalDepartmentShared);
            Assert.AreEqual(dossierInformation.Field<string>("ToMeSharedAsUser"), actual.ToMeSharedAsUser);
            Assert.IsNull(actual.ToMeSharedAsDepartment);
            Assert.AreEqual(dossierInformation.Field<string>("CompanyAccessRights"), actual.CompanyAccessRights);
            Assert.AreEqual(dossierInformation.Field<string>("Owner"), actual.Owner);
            Assert.AreEqual(false, actual.IsExternalDossier);
            Assert.AreEqual(true, actual.ShowPublicDossierLink);
            Assert.AreEqual(true, actual.ShowMoreLink);
            Assert.AreEqual(2, actual.SharedUserCountWithAnotherCompany);
            Assert.AreEqual(false, actual.IsExternalCompanySharing);
            Assert.AreEqual(dossierInformation.Field<long>("ParentNewsletterId"), actual.ParentNewsletterId);
            Assert.AreEqual(dossierInformation.Field<string>("ArchiveOwner"), actual.ArchiveOwner);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier preview information.
        /// </summary>
        /// <value>
        /// The dossier preview information.
        /// </value>
        private static DataSet DossierPreviewInfo
        {
            get
            {
                var dossierPreviewInfo = new DataSet("DossierPreviewInfomation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossierInfo = new DataTable("DossierInfo")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossierInfo.Clear();
                dossierInfo.Columns.Add("Name", typeof(string));
                dossierInfo.Columns.Add("Remarks", typeof(string));
                dossierInfo.Columns.Add("LastChangedDate", typeof(DateTime));
                dossierInfo.Columns.Add("LastNewsletterSentOn", typeof(DateTime));
                dossierInfo.Columns.Add("UserId", typeof(int));
                dossierInfo.Columns.Add("IsPublic", typeof(bool));
                dossierInfo.Columns.Add("TypeID", typeof(int));
                dossierInfo.Columns.Add("CompanyAccessRights", typeof(string));
                dossierInfo.Columns.Add("DossierType", typeof(string));
                dossierInfo.Columns.Add("TotalDoc", typeof(int));
                dossierInfo.Columns.Add("Owner", typeof(string));
                dossierInfo.Columns.Add("TotalUserShared", typeof(int));
                dossierInfo.Columns.Add("TotalDeptShared", typeof(int));
                dossierInfo.Columns.Add("ToMeSharedAsUser", typeof(string));
                dossierInfo.Columns.Add("ToMeSharedAsDept", typeof(string));
                dossierInfo.Columns.Add("ExternCompName", typeof(string));
                dossierInfo.Columns.Add("IsExternal", typeof(string));
                dossierInfo.Columns.Add("EnableSharingWithExternalCompany", typeof(bool));
                dossierInfo.Columns.Add("ParentNewsletterId", typeof(long));
                dossierInfo.Columns.Add("ArchiveOwner", typeof(string));
                var dataRow = dossierInfo.NewRow();
                dataRow["Name"] = "Test dossier";
                dataRow["Remarks"] = "This is test dossier";
                dataRow["LastChangedDate"] = DateTime.Now;
                dataRow["LastNewsletterSentOn"] = DateTime.Now;
                dataRow["UserId"] = 114754;
                dataRow["IsPublic"] = false;
                dataRow["TypeID"] = SharingTypes.Group;
                dataRow["CompanyAccessRights"] = SharingAccessType.Read;
                dataRow["DossierType"] = DossierType.Dossier;
                dataRow["TotalDoc"] = 4;
                dataRow["Owner"] = "Test User";
                dataRow["TotalUserShared"] = 0;
                dataRow["TotalDeptShared"] = 0;
                dataRow["ToMeSharedAsUser"] = SharingAccessType.Read;
                dataRow["ToMeSharedAsDept"] = SharingAccessType.Read;
                dataRow["ExternCompName"] = "GWN";
                dataRow["IsExternal"] = DBNull.Value;
                dataRow["EnableSharingWithExternalCompany"] = 0;
                dataRow["ParentNewsletterId"] = 0;
                dataRow["ArchiveOwner"] = "Test user";
                dossierInfo.Rows.Add(dataRow);
                dossierPreviewInfo.Tables.Add(dossierInfo);
                return dossierPreviewInfo;
            }
        }

        /// <summary>
        /// Gets the shared user department.
        /// </summary>
        /// <value>
        /// The shared user department.
        /// </value>
        private static DataSet SharedUserDepartment
        {
            get
            {
                var sharedUserDepartment = new DataSet("SharedUserDepartment")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var departmentInfo = new DataTable("DepartmentInfo")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                departmentInfo.Clear();
                departmentInfo.Columns.Add("Name", typeof(string));
                departmentInfo.Columns.Add("IsUser", typeof(int));
                departmentInfo.Columns.Add("CompanyID", typeof(int));
                var dataRow = departmentInfo.NewRow();
                dataRow["Name"] = "IT";
                dataRow["IsUser"] = 0;
                dataRow["CompanyID"] = 1;
                departmentInfo.Rows.Add(dataRow);
                dataRow = departmentInfo.NewRow();
                dataRow["Name"] = "Hardware";
                dataRow["IsUser"] = 0;
                dataRow["CompanyID"] = 1;
                departmentInfo.Rows.Add(dataRow);
                dataRow = departmentInfo.NewRow();
                dataRow["Name"] = "Support";
                dataRow["IsUser"] = 1;
                dataRow["CompanyID"] = 1;
                departmentInfo.Rows.Add(dataRow);
                dataRow = departmentInfo.NewRow();
                dataRow["Name"] = "Admin";
                dataRow["IsUser"] = 1;
                dataRow["CompanyID"] = 3;
                departmentInfo.Rows.Add(dataRow);
                sharedUserDepartment.Tables.Add(departmentInfo);
                var department = new DataTable("Department")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                department.Clear();
                department.Columns.Add("Department", typeof(string));
                dataRow = department.NewRow();
                dataRow["Department"] = "IT";
                department.Rows.Add(dataRow);
                dataRow = department.NewRow();
                dataRow["Department"] = "Support";
                department.Rows.Add(dataRow);
                sharedUserDepartment.Tables.Add(department);
                return sharedUserDepartment;
            }
        }

        /// <summary>
        /// Gets the external dossier preview information.
        /// </summary>
        /// <value>
        /// The external dossier preview information.
        /// </value>
        private static DataSet ExternalDossierPreviewInfo
        {
            get
            {
                var dossierPreviewInfo = new DataSet("DossierPreviewInfomation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossierInfo = new DataTable("DossierInfo")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossierInfo.Clear();
                dossierInfo.Columns.Add("Name", typeof(string));
                dossierInfo.Columns.Add("Remarks", typeof(string));
                dossierInfo.Columns.Add("LastChangedDate", typeof(DateTime));
                dossierInfo.Columns.Add("LastNewsletterSentOn", typeof(DateTime));
                dossierInfo.Columns.Add("UserId", typeof(int));
                dossierInfo.Columns.Add("IsPublic", typeof(bool));
                dossierInfo.Columns.Add("TypeID", typeof(int));
                dossierInfo.Columns.Add("CompanyAccessRights", typeof(string));
                dossierInfo.Columns.Add("DossierType", typeof(string));
                dossierInfo.Columns.Add("TotalDoc", typeof(int));
                dossierInfo.Columns.Add("Owner", typeof(string));
                dossierInfo.Columns.Add("TotalUserShared", typeof(int));
                dossierInfo.Columns.Add("TotalDeptShared", typeof(int));
                dossierInfo.Columns.Add("ToMeSharedAsUser", typeof(string));
                dossierInfo.Columns.Add("ToMeSharedAsDept", typeof(string));
                dossierInfo.Columns.Add("ExternCompName", typeof(string));
                dossierInfo.Columns.Add("IsExternal", typeof(string));
                dossierInfo.Columns.Add("EnableSharingWithExternalCompany", typeof(bool));
                dossierInfo.Columns.Add("ParentNewsletterId", typeof(long));
                dossierInfo.Columns.Add("ArchiveOwner", typeof(string));
                var dataRow = dossierInfo.NewRow();
                dataRow["Name"] = "Test external dossier";
                dataRow["Remarks"] = "This is external dossier";
                dataRow["LastChangedDate"] = DateTime.Now;
                dataRow["LastNewsletterSentOn"] = DateTime.Now;
                dataRow["UserId"] = 11487;
                dataRow["IsPublic"] = true;
                dataRow["TypeID"] = SharingTypes.Group;
                dataRow["CompanyAccessRights"] = SharingAccessType.Read;
                dataRow["DossierType"] = DossierType.Dossier;
                dataRow["TotalDoc"] = 4;
                dataRow["Owner"] = "Test User";
                dataRow["TotalUserShared"] = 0;
                dataRow["TotalDeptShared"] = 0;
                dataRow["ToMeSharedAsUser"] = SharingAccessType.Read;
                dataRow["ToMeSharedAsDept"] = SharingAccessType.Read;
                dataRow["ExternCompName"] = "Legal intelligence";
                dataRow["IsExternal"] = "1";
                dataRow["EnableSharingWithExternalCompany"] = 1;
                dataRow["ParentNewsletterId"] = 0;
                dataRow["ArchiveOwner"] = "Test user";
                dossierInfo.Rows.Add(dataRow);
                dossierPreviewInfo.Tables.Add(dossierInfo);
                return dossierPreviewInfo;
            }
        }

        /// <summary>
        /// Gets the external dossier shared user department.
        /// </summary>
        /// <value>
        /// The external dossier shared user department.
        /// </value>
        private static DataSet ExternalDossierSharedUserDepartment
        {
            get
            {
                var sharedUserDepartment = new DataSet("SharedUserDepartment")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var departmentInfo = new DataTable("DepartmentInfo")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                departmentInfo.Clear();
                departmentInfo.Columns.Add("Name", typeof(string));
                departmentInfo.Columns.Add("IsUser", typeof(int));
                departmentInfo.Columns.Add("CompanyID", typeof(int));
                var dataRow = departmentInfo.NewRow();
                dataRow["Name"] = "IT";
                dataRow["IsUser"] = 0;
                dataRow["CompanyID"] = 3;
                departmentInfo.Rows.Add(dataRow);
                dataRow = departmentInfo.NewRow();
                dataRow["Name"] = "Operations";
                dataRow["IsUser"] = 0;
                dataRow["CompanyID"] = 4;
                departmentInfo.Rows.Add(dataRow);
                sharedUserDepartment.Tables.Add(departmentInfo);
                var department = new DataTable("Department")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                department.Clear();
                department.Columns.Add("Department", typeof(string));
                dataRow = department.NewRow();
                dataRow["Department"] = "Admin";
                department.Rows.Add(dataRow);
                dataRow = department.NewRow();
                dataRow["Department"] = "Support";
                department.Rows.Add(dataRow);
                dataRow = department.NewRow();
                dataRow["Department"] = "IT";
                department.Rows.Add(dataRow);
                sharedUserDepartment.Tables.Add(department);
                return sharedUserDepartment;
            }
        }

        /// <summary>
        /// Gets the public dossier preview information.
        /// </summary>
        /// <value>
        /// The public dossier preview information.
        /// </value>
        private static DataSet PublicDossierPreviewInfo
        {
            get
            {
                var dossierPreviewInfo = new DataSet("PublicDossierPreviewInfomation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossierInfo = new DataTable("PublicDossierInfo")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossierInfo.Clear();
                dossierInfo.Columns.Add("Name", typeof(string));
                dossierInfo.Columns.Add("Remarks", typeof(string));
                dossierInfo.Columns.Add("LastChangedDate", typeof(DateTime));
                dossierInfo.Columns.Add("LastNewsletterSentOn", typeof(DateTime));
                dossierInfo.Columns.Add("UserId", typeof(int));
                dossierInfo.Columns.Add("IsPublic", typeof(bool));
                dossierInfo.Columns.Add("TypeID", typeof(int));
                dossierInfo.Columns.Add("CompanyAccessRights", typeof(string));
                dossierInfo.Columns.Add("DossierType", typeof(string));
                dossierInfo.Columns.Add("TotalDoc", typeof(int));
                dossierInfo.Columns.Add("Owner", typeof(string));
                dossierInfo.Columns.Add("TotalUserShared", typeof(int));
                dossierInfo.Columns.Add("TotalDeptShared", typeof(int));
                dossierInfo.Columns.Add("ToMeSharedAsUser", typeof(string));
                dossierInfo.Columns.Add("ToMeSharedAsDept", typeof(string));
                dossierInfo.Columns.Add("ExternCompName", typeof(string));
                dossierInfo.Columns.Add("IsExternal", typeof(string));
                dossierInfo.Columns.Add("EnableSharingWithExternalCompany", typeof(bool));
                dossierInfo.Columns.Add("ParentNewsletterId", typeof(long));
                dossierInfo.Columns.Add("ArchiveOwner", typeof(string));
                var dataRow = dossierInfo.NewRow();
                dataRow["Name"] = "Test dossier";
                dataRow["Remarks"] = "This is test dossier";
                dataRow["LastChangedDate"] = DateTime.Now;
                dataRow["LastNewsletterSentOn"] = DateTime.Now;
                dataRow["UserId"] = 114757;
                dataRow["IsPublic"] = true;
                dataRow["TypeID"] = SharingTypes.Group;
                dataRow["CompanyAccessRights"] = SharingAccessType.Read;
                dataRow["DossierType"] = DossierType.Dossier;
                dataRow["TotalDoc"] = 4;
                dataRow["Owner"] = "Test User";
                dataRow["TotalUserShared"] = 0;
                dataRow["TotalDeptShared"] = 0;
                dataRow["ToMeSharedAsUser"] = SharingAccessType.Read;
                dataRow["ToMeSharedAsDept"] = SharingAccessType.Read;
                dataRow["ExternCompName"] = "GWN";
                dataRow["IsExternal"] = DBNull.Value;
                dataRow["EnableSharingWithExternalCompany"] = 0;
                dataRow["ParentNewsletterId"] = 0;
                dataRow["ArchiveOwner"] = "Test user";
                dossierInfo.Rows.Add(dataRow);
                dossierPreviewInfo.Tables.Add(dossierInfo);
                return dossierPreviewInfo;
            }
        }
    }

    #endregion
}