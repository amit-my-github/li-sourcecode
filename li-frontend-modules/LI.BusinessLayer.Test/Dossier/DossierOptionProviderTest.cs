using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier option provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DossierOptionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target of interface dossierOptionProvider
        /// </summary>
        private IDossierOptionProvider _target;

        /// <summary>
        /// The dossier option unit of work
        /// </summary>
        private DossierOptionUnitOfWork _dossierOptionUnitOfWork;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockUserRoleRepository;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierAuthorization.SetupAllProperties();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsersCountHavingWriteAccess(It.IsAny<long>())).Returns(It.IsAny<int>());
            _mockUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(It.IsAny<List<string>>());
            _dossierOptionUnitOfWork = new DossierOptionUnitOfWork(_mockDossierRepository.Object, _mockSharedDossierRepository.Object, _mockUserRoleRepository.Object, _mockHomepageDossierRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object);
            _target = new DossierOptionProvider(SubSiteCode.LegalIntelligence, _mockDossierAuthorization.Object, _mockFeatureAccessProvider.Object, _dossierOptionUnitOfWork)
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
        /// Scenario: Test the action/method when user pass object as null for dossier options not found.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDossierOptionNullTest()
        {
            //Act
            var actual = _target.GetDossierOption(null);

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test the action/method when unauthorized user. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDossierOptionForUnauthorizedUserTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetDossierOption(DossierOptionRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test the action/method when Dossier not found. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDossierOptionNoDossierOptionTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierOptionInformation(It.IsAny<List<long>>(), It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetDossierOption(DossierOptionRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test the action/method when get value ShowChangeFeatures and ShowShare. 
        /// Expectation: Result should not be null and as per require.
        /// </summary>
        [TestMethod]
        public void GetDossierOptionForShowChangeFeaturesTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierOptionInformation(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(DossierOptionShowChangeFeatures);
            _mockDossierRepository.Setup(x => x.CheckSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns(10);
            _mockDossierRepository.Setup(x => x.GetParentNewsletterIdByDossierId(It.IsAny<long>())).Returns((long?)null);
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns(Dossiers);
            const int expectedcount = 1;
            const long expectedDossierId = 4677;

            //Act
            var actual = _target.GetDossierOption(DossierOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedcount, actual.DossierOptionResponseMetadata.Count);
            Assert.AreEqual(expectedDossierId, actual.DossierOptionResponseMetadata.First().DossierId);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowAddToHomepage);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowChangeFeatures);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowChangeOwner);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowDelete);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowPdf);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowPublicDossierLink);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowShare);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowTagLink);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().IsDossierOnHomepage);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowNewsletter);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().IsNewsletterSubscribed);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.ElementAt(0).IsShared);
        }

        /// <summary>
        /// Scenario: Test the action/method when get access rights value. 
        /// Expectation: Result should not be null and as per require.
        /// </summary>
        [TestMethod]
        public void GetDossierOptionForAccessRights()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierOptionInformation(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(DossierOptionForAccessRights);
            _mockDossierRepository.Setup(x => x.CheckSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns(10);
            _mockDossierRepository.Setup(x => x.GetParentNewsletterIdByDossierId(It.IsAny<long>())).Returns((long?)null);
            _mockDossierRepository.Setup(x => x.GetDossierAccessRights(It.IsAny<int>(), It.IsAny<long>())).Returns(SharingAccessType.Read);
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns(Dossiers);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.IsDossierMappedWithAlert(It.IsAny<long>(), It.IsAny<long?>())).Returns(true);
            const int expectedcount = 1;
            const long expectedDossierId = 4677;

            //Act
            var actual = _target.GetDossierOption(DossierOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedcount, actual.DossierOptionResponseMetadata.Count);
            Assert.AreEqual(expectedDossierId, actual.DossierOptionResponseMetadata.First().DossierId);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowAddToHomepage);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowChangeFeatures);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowChangeOwner);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowDelete);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowPdf);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowPublicDossierLink);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowShare);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowTagLink);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().IsDossierOnHomepage);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowNewsletter);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().IsNewsletterSubscribed);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowLinkToAlert);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().IsDossierMappedWithAlert);
        }

        /// <summary>
        /// Scenario: Test the action/method when user get dossier option.
        /// Expectation: Result should not be null and as per require.
        /// </summary>
        [TestMethod]
        public void GetDossierOptionTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetParentNewsletterIdByDossierId(It.IsAny<long>())).Returns((long?)null);
            _mockDossierRepository.Setup(x => x.CheckSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns(null);
            _mockDossierRepository.Setup(x => x.GetDossierOptionInformation(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(DossierOptionForNewsletterDossierData);
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns((DataSet)null);
            _mockCompanyRepository.Setup(x => x.GetCompanyType(It.IsAny<int>())).Returns(CompanyType.Alumni);
            const int expectedcount = 1;
            const long expectedDossierId = 4677;

            //Act
            var actual = _target.GetDossierOption(DossierOptionRequestForPublicDossier);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedcount, actual.DossierOptionResponseMetadata.Count);
            Assert.AreEqual(expectedDossierId, actual.DossierOptionResponseMetadata.First().DossierId);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowAddToHomepage);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowChangeFeatures);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowChangeOwner);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowDelete);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowPdf);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowPublicDossierLink);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowShare);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowTagLink);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsDossierOnHomepage);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowNewsletter);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsNewsletterSubscribed);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowLinkToAlert);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsDossierMappedWithAlert);
        }

        /// <summary>
        /// Scenario:Tests the method when the user gets with dossier option with NewsletterDossier.
        /// Expectation:Result should not be null and should be as required
        /// </summary>
        [TestMethod]
        public void GetDossierOptionWithNewsletterDossierTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetParentNewsletterIdByDossierId(It.IsAny<long>())).Returns(2);
            _mockDossierRepository.Setup(x => x.CheckSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns(null);
            _mockDossierRepository.Setup(x => x.GetDossierOptionInformation(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(DossierOptionInfo);
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns((DataSet)null);
            const int expectedcount = 1;
            const long expectedDossierId = 4677;


            //Act
            var actual = _target.GetDossierOption(DossierOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedcount, actual.DossierOptionResponseMetadata.Count);
            Assert.AreEqual(expectedDossierId, actual.DossierOptionResponseMetadata.First().DossierId);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowAddToHomepage);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowChangeFeatures);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowChangeOwner);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowDelete);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowPdf);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowPublicDossierLink);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowShare);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowTagLink);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsDossierOnHomepage);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowNewsletter);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsNewsletterSubscribed);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowLinkToAlert);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsDossierMappedWithAlert);
        }

        /// <summary>
        /// Scenario:Tests the method when the user gets with dossier option to hide delete button for shared users.
        /// Expectation:Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDossierOptionToHideDeleteButtonTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetParentNewsletterIdByDossierId(It.IsAny<long>())).Returns(2);
            _mockDossierRepository.Setup(x => x.CheckSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns(null);
            _mockDossierRepository.Setup(x => x.GetDossierOptionInformation(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(DossierInformation);
            _mockHomepageDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns((DataSet)null);
            const int expectedcount = 1;
            const long expectedDossierId = 4677;

            //Act
            var actual = _target.GetDossierOption(DossierOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedcount, actual.DossierOptionResponseMetadata.Count);
            Assert.AreEqual(expectedDossierId, actual.DossierOptionResponseMetadata.First().DossierId);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowAddToHomepage);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowChangeFeatures);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowChangeOwner);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowDelete);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowPdf);
            Assert.AreEqual(true, actual.DossierOptionResponseMetadata.First().ShowPublicDossierLink);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowShare);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowTagLink);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsDossierOnHomepage);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowNewsletter);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsNewsletterSubscribed);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().ShowLinkToAlert);
            Assert.AreEqual(false, actual.DossierOptionResponseMetadata.First().IsDossierMappedWithAlert);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the dossier option request.
        /// </summary>
        /// <value>
        /// The dossier option request.
        /// </value>
        private static DossierOptionRequest DossierOptionRequest
        {
            get
            {
                var dossierOptionRequest = new DossierOptionRequest
                {
                    UserId = 114734
                };
                dossierOptionRequest.DossierIds.AddRange(new List<long> { 4677 });
                return dossierOptionRequest;
            }
        }

        private static DossierOptionRequest DossierOptionRequestForPublicDossier
        {
            get
            {
                var dossierOptionRequest = new DossierOptionRequest
                {
                    UserId = 134
                };
                dossierOptionRequest.DossierIds.AddRange(new List<long> { 4677 });
                return dossierOptionRequest;
            }
        }

        /// <summary>
        /// Gets the dossier option information.
        /// </summary>
        /// <value>
        /// The dossier option information.
        /// </value>
        private static DataSet DossierOptionInfo()
        {
            var dossierOptionInfo = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dossierInfo = new DataTable { Locale = CultureInfo.InvariantCulture };
            dossierInfo.Locale = CultureInfo.InvariantCulture;
            dossierInfo.Clear();
            dossierInfo.Columns.Add("ID", typeof(long));
            dossierInfo.Columns.Add("Name", typeof(string));
            dossierInfo.Columns.Add("UserId", typeof(int));
            dossierInfo.Columns.Add("IsPublic", typeof(bool));
            dossierInfo.Columns.Add("DossierType", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsUser", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsDept", typeof(string));
            dossierInfo.Columns.Add("ParentNewsletterId", typeof(long));
            dossierInfo.Columns.Add("IsNewsletterSubscribed", typeof(int));
            var dataRow = dossierInfo.NewRow();
            dataRow["ID"] = 4677;
            dataRow["Name"] = "Test dossier";
            dataRow["UserId"] = 114734;
            dataRow["IsPublic"] = true;
            dataRow["DossierType"] = DossierType.Dossier;
            dataRow["ToMeSharedAsUser"] = SharingAccessType.Write;
            dataRow["ToMeSharedAsDept"] = SharingAccessType.Write;
            dataRow["ParentNewsletterId"] = 1;
            dataRow["IsNewsletterSubscribed"] = 0;
            dossierInfo.Rows.Add(dataRow);
            dossierOptionInfo.Tables.Add(dossierInfo);
            return dossierOptionInfo;
        }

        /// <summary>
        /// Gets the dossier option for NewsletterDossierData.
        /// </summary>
        /// <value>
        /// The dossier option for NewsletterDossierData.
        /// </value>
        private static DataSet DossierOptionForNewsletterDossierData()
        {
            var dossierOptionInfo = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dossierInfo = new DataTable { Locale = CultureInfo.InvariantCulture };
            dossierInfo.Locale = CultureInfo.InvariantCulture;
            dossierInfo.Clear();
            dossierInfo.Columns.Add("ID", typeof(long));
            dossierInfo.Columns.Add("Name", typeof(string));
            dossierInfo.Columns.Add("UserId", typeof(int));
            dossierInfo.Columns.Add("IsPublic", typeof(bool));
            dossierInfo.Columns.Add("DossierType", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsUser", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsDept", typeof(string));
            dossierInfo.Columns.Add("ParentNewsletterId", typeof(long));
            dossierInfo.Columns.Add("IsNewsletterSubscribed", typeof(int));
            var dataRow = dossierInfo.NewRow();
            dataRow["ID"] = 4677;
            dataRow["Name"] = "Test dossier";
            dataRow["UserId"] = 114734;
            dataRow["IsPublic"] = true;
            dataRow["DossierType"] = DossierType.Dossier;
            dataRow["ToMeSharedAsUser"] = SharingAccessType.Write;
            dataRow["ToMeSharedAsDept"] = SharingAccessType.Write;
            dataRow["ParentNewsletterId"] = DBNull.Value;
            dataRow["IsNewsletterSubscribed"] = 0;
            dossierInfo.Rows.Add(dataRow);
            dossierOptionInfo.Tables.Add(dossierInfo);
            return dossierOptionInfo;
        }

        /// <summary>
        /// Gets the dossier option show change features.
        /// </summary>
        /// <value>
        /// The dossier option show change features.
        /// </value>
        private static DataSet DossierOptionShowChangeFeatures()
        {
            var dossierOptionShowChangeFeatures = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dossierInfo = new DataTable { Locale = CultureInfo.InvariantCulture };
            dossierInfo.Locale = CultureInfo.InvariantCulture;
            dossierInfo.Clear();
            dossierInfo.Columns.Add("ID", typeof(long));
            dossierInfo.Columns.Add("Name", typeof(string));
            dossierInfo.Columns.Add("UserId", typeof(int));
            dossierInfo.Columns.Add("IsPublic", typeof(bool));
            dossierInfo.Columns.Add("DossierType", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsUser", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsDept", typeof(string));
            dossierInfo.Columns.Add("ParentNewsletterId", typeof(long));
            dossierInfo.Columns.Add("IsNewsletterSubscribed", typeof(int));
            dossierInfo.Columns.Add("TotalUserShared", typeof(int));
            var dataRow = dossierInfo.NewRow();
            dataRow["ID"] = 4677;
            dataRow["Name"] = "Test dossier";
            dataRow["UserId"] = 114734;
            dataRow["IsPublic"] = true;
            dataRow["DossierType"] = DossierType.Dossier;
            dataRow["ToMeSharedAsUser"] = SharingAccessType.Write;
            dataRow["ToMeSharedAsDept"] = SharingAccessType.Write;
            dataRow["ParentNewsletterId"] = DBNull.Value;
            dataRow["IsNewsletterSubscribed"] = 1;
            dataRow["TotalUserShared"] = 1;
            dossierInfo.Rows.Add(dataRow);
            dossierOptionShowChangeFeatures.Tables.Add(dossierInfo);
            return dossierOptionShowChangeFeatures;
        }

        /// <summary>
        /// Gets the dossier option for access rights.
        /// </summary>
        /// <value>
        /// The dossier option for access rights.
        /// </value>
        private static DataSet DossierOptionForAccessRights()
        {
            var dossierOptionForAccessRights = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dossierInfo = new DataTable { Locale = CultureInfo.InvariantCulture };
            dossierInfo.Locale = CultureInfo.InvariantCulture;
            dossierInfo.Clear();
            dossierInfo.Columns.Add("ID", typeof(long));
            dossierInfo.Columns.Add("Name", typeof(string));
            dossierInfo.Columns.Add("UserId", typeof(int));
            dossierInfo.Columns.Add("IsPublic", typeof(bool));
            dossierInfo.Columns.Add("DossierType", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsUser", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsDept", typeof(string));
            dossierInfo.Columns.Add("ParentNewsletterId", typeof(long));
            dossierInfo.Columns.Add("IsNewsletterSubscribed", typeof(int));
            var dataRow = dossierInfo.NewRow();
            dataRow["ID"] = 4677;
            dataRow["Name"] = "Test dossier";
            dataRow["UserId"] = 114735;
            dataRow["IsPublic"] = true;
            dataRow["DossierType"] = DossierType.Dossier;
            dataRow["ToMeSharedAsUser"] = SharingAccessType.Write;
            dataRow["ToMeSharedAsDept"] = SharingAccessType.Write;
            dataRow["ParentNewsletterId"] = DBNull.Value;
            dataRow["IsNewsletterSubscribed"] = 1;
            dossierInfo.Rows.Add(dataRow);
            dossierOptionForAccessRights.Tables.Add(dossierInfo);
            return dossierOptionForAccessRights;
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        private static DataSet Dossiers()
        {
            var dossiers = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dossier = new DataTable { Locale = CultureInfo.InvariantCulture };
            dossier.Locale = CultureInfo.InvariantCulture;
            dossier.Clear();
            dossier.Columns.Add("HomePageDossierId", typeof(int));
            dossier.Columns.Add("SubDossierDocId", typeof(long));
            dossier.Columns.Add("DossierNote", typeof(string));
            dossier.Columns.Add("DossierId", typeof(long));
            dossier.Columns.Add("DossierType", typeof(int));
            dossier.Columns.Add("Id", typeof(int));
            dossier.Columns.Add("IsPinned", typeof(bool));
            dossier.Columns.Add("IsDeleted", typeof(bool));
            dossier.Columns.Add("ModifiedDate", typeof(DateTime));
            dossier.Columns.Add("LastSearchDate", typeof(DateTime));
            dossier.Columns.Add("LastModifiedDate", typeof(DateTime));
            dossier.Columns.Add("SharingInfo", typeof(string));
            dossier.Columns.Add("Name", typeof(string));
            var dataRow = dossier.NewRow();
            dataRow["HomePageDossierId"] = 1;
            dataRow["SubDossierDocId"] = DBNull.Value;
            dataRow["DossierNote"] = "Law";
            dataRow["DossierId"] = 4677;
            dataRow["DossierType"] = 2501;
            dataRow["IsPinned"] = 1;
            dataRow["LastModifiedDate"] = new DateTime(2017, 02, 23);
            dataRow["SharingInfo"] = "Niet gedeeld";
            dataRow["Name"] = "Notitiesssss";
            dossier.Rows.Add(dataRow);
            dataRow = dossier.NewRow();
            dataRow["HomePageDossierId"] = 12;
            dataRow["SubDossierDocId"] = DBNull.Value;
            dataRow["DossierNote"] = "Water";
            dataRow["DossierId"] = 3855;
            dataRow["DossierType"] = 2501;
            dataRow["IsPinned"] = 0;
            dataRow["LastModifiedDate"] = new DateTime(2018, 02, 23);
            dataRow["LastSearchDate"] = DBNull.Value;
            dataRow["SharingInfo"] = "Gedeeld met mij";
            dataRow["Name"] = "Testing";
            dossier.Rows.Add(dataRow);
            dossiers.Tables.Add(dossier);
            return dossiers;
        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <value>
        /// The dossier information.
        /// </value>
        private static DataSet DossierInformation()
        {
            var dossierOptionForAccessRights = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dossierInfo = new DataTable { Locale = CultureInfo.InvariantCulture };
            dossierInfo.Locale = CultureInfo.InvariantCulture;
            dossierInfo.Clear();
            dossierInfo.Columns.Add("ID", typeof(long));
            dossierInfo.Columns.Add("Name", typeof(string));
            dossierInfo.Columns.Add("UserId", typeof(int));
            dossierInfo.Columns.Add("IsPublic", typeof(bool));
            dossierInfo.Columns.Add("DossierType", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsUser", typeof(string));
            dossierInfo.Columns.Add("ToMeSharedAsDept", typeof(string));
            dossierInfo.Columns.Add("ParentNewsletterId", typeof(long));
            dossierInfo.Columns.Add("IsNewsletterSubscribed", typeof(int));
            var dataRow = dossierInfo.NewRow();
            dataRow["ID"] = 4677;
            dataRow["Name"] = "Test dossier";
            dataRow["UserId"] = 114735;
            dataRow["IsPublic"] = true;
            dataRow["DossierType"] = DossierType.Dossier;
            dataRow["ToMeSharedAsUser"] = SharingAccessType.Write;
            dataRow["ToMeSharedAsDept"] = SharingAccessType.Write;
            dataRow["ParentNewsletterId"] = 2;
            dataRow["IsNewsletterSubscribed"] = 1;
            dossierInfo.Rows.Add(dataRow);
            dossierOptionForAccessRights.Tables.Add(dossierInfo);
            return dossierOptionForAccessRights;
        }

        #endregion
    }
}
