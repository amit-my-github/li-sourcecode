using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template dossier manager test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateDossierManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateDossierManager _target;

        /// <summary>
        /// The mock for homepage template dossier repository interface
        /// </summary>
        private Mock<IHomepageTemplateDossierRepository> _mockHomepageTemplateDossierRepository;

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
            _mockHomepageTemplateDossierRepository = new Mock<IHomepageTemplateDossierRepository>();
            _mockHomepageTemplateDossierRepository.SetupAllProperties();
            _target = new HomepageTemplateDossierManager(SubSiteCode.LegalIntelligence, _mockHomepageTemplateDossierRepository.Object)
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

        #region Test Data

        /// <summary>
        /// Gets the homepage template dossier list.
        /// </summary>
        /// <value>
        /// The homepage template dossier list.
        /// </value>
        private static DataSet HomepageTemplateDossierList
        {
            get
            {
                var response = new DataSet("DossierList") { Locale = CultureInfo.InvariantCulture };
                var dossierList = new DataTable("Dossiers") { Locale = CultureInfo.InvariantCulture };
                dossierList.Columns.Add("HomePageTemplateDossierId");
                dossierList.Columns.Add("SubDossierDocId");
                dossierList.Columns.Add("DossierId");
                dossierList.Columns.Add("Name");
                dossierList.Rows.Add(1, 12589, 1805, "1.a");
                dossierList.Rows.Add(2, null, 4430, "2.b");
                dossierList.Rows.Add(3, null, 7740, "3.c");
                response.Tables.Add(dossierList);
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage template dossier list response data.
        /// </summary>
        /// <value>
        /// The homepage template dossier list response data.
        /// </value>
        private static List<HomepageTemplateDossierListResponse> HomepageTemplateDossierListResponseData
        {
            get
            {
                var homepageTemplateDossierListResponse = new List<HomepageTemplateDossierListResponse>();
                var homepageTemplateDossierList = new HomepageTemplateDossierListResponse
                {
                    HomepageTemplateDossierId = 1,
                    DossierId = 1805,
                    DossierDocId = 12589,
                    Name = "1.a",

                };
                homepageTemplateDossierListResponse.Add(homepageTemplateDossierList);
                homepageTemplateDossierList = new HomepageTemplateDossierListResponse
                {
                    HomepageTemplateDossierId = 2,
                    DossierId = 4430,
                    DossierDocId = null,
                    Name = "2.b"
                };
                homepageTemplateDossierListResponse.Add(homepageTemplateDossierList);
                homepageTemplateDossierList = new HomepageTemplateDossierListResponse
                {
                    HomepageTemplateDossierId = 3,
                    DossierId = 7740,
                    DossierDocId = null,
                    Name = "3.c"
                };
                homepageTemplateDossierListResponse.Add(homepageTemplateDossierList);
                return homepageTemplateDossierListResponse;
            }
        }

        /// <summary>
        /// Gets the add to homepage template dossier list.
        /// </summary>
        /// <value>
        /// The add to homepage template dossier list.
        /// </value>
        public static DataSet AddToHomepageTemplateDossierList
        {
            get
            {
                var addToHomepageTemplateDossierListData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dossierList = new DataTable("DossierList") { Locale = CultureInfo.InvariantCulture };
                dossierList.Columns.Add("DossierId");
                dossierList.Columns.Add("Name");
                dossierList.Rows.Add(1984, "dossier 1");
                dossierList.Rows.Add(1985, "dossier 2");
                var subDossierList = new DataTable("SubDossierList") { Locale = CultureInfo.InvariantCulture };
                subDossierList.Columns.Add("DossierId");
                subDossierList.Columns.Add("Name");
                subDossierList.Columns.Add("DossierHeaderId");
                subDossierList.Columns.Add("DossierHeaderName");
                subDossierList.Columns.Add("SortingPrio");
                subDossierList.Columns.Add("DossierDocId");
                subDossierList.Columns.Add("Level");
                subDossierList.Columns.Add("HomepageTemplateDossierId");
                subDossierList.Rows.Add(1985, "dossier 2", 1678, "h10", 1, 54478, 1, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1675, "h1", 1, 54459, 1, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1670, "h111", 1, 54455, 3, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1671, "h1111", 2, 54451, 2, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1645, "h11111", 2, 54435, 2, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1513, "h3.1", 2, 54446, 3, null);
                subDossierList.Rows.Add(1985, "dossier 2", 1514, "h3.2", 2, 54447, 4, null);
                subDossierList.Rows.Add(1984, "dossier 1", 1674, "h2", 2, 54458, 1, null);
                subDossierList.Rows.Add(1984, "dossier 1", 1681, "h4", 3, 54460, 2, 10);
                subDossierList.Rows.Add(1984, "dossier 1", 1689, "h5", 4, 54461, 3, null);
                subDossierList.Rows.Add(1984, "dossier 1", 1699, "h11", 11, 54487, 4, null);
                subDossierList.Rows.Add(1984, "dossier 1", 1690, "h12", 11, 54488, 4, 1);
                subDossierList.Rows.Add(1984, "dossier 1", 1698, "h22", 12, 54417, 5, 2);
                subDossierList.Rows.Add(1984, "dossier 1", 1673, "h3", 13, 54445, 1, null);
                addToHomepageTemplateDossierListData.Tables.Add(dossierList);
                addToHomepageTemplateDossierListData.Tables.Add(subDossierList);
                addToHomepageTemplateDossierListData.AcceptChanges();
                return addToHomepageTemplateDossierListData;
            }
        }

        /// <summary>
        /// Gets the add dossier to homepage template response data.
        /// </summary>
        /// <value>
        /// The add dossier to homepage template response data.
        /// </value>
        private static ICollection<AddToHomepageDossierListResponse> AddToHomepageTemplateDossierListResponseData
        {
            get
            {
                var addToHomepageTemplateDossierListResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "dossier 1"
                };
                addToHomepageTemplateDossierList.HomepageDossierList.AddRange(FirstLevelAddToHomepageTemplateSubDossier);
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1985,
                    Name = "dossier 2"
                };
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                return addToHomepageTemplateDossierListResponse;
            }
        }

        /// <summary>
        /// Gets the first level add to homepage template sub dossier.
        /// </summary>
        /// <value>
        /// The first level add to homepage template sub dossier.
        /// </value>
        private static List<AddToHomepageDossierListResponse> FirstLevelAddToHomepageTemplateSubDossier
        {
            get
            {
                var addToHomepageTemplateDossierListResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h2",
                    DossierDocId = 54458,
                    SubDossierId = 1674
                };
                addToHomepageTemplateDossierList.HomepageDossierList.AddRange(SecondLevelAddToHomepageTemplateSubDossier);
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h3",
                    DossierDocId = 54445,
                    SubDossierId = 1673
                };
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                return addToHomepageTemplateDossierListResponse;
            }
        }

        /// <summary>
        /// Gets the second level add to homepage template sub dossier.
        /// </summary>
        /// <value>
        /// The second level add to homepage template sub dossier.
        /// </value>
        private static List<AddToHomepageDossierListResponse> SecondLevelAddToHomepageTemplateSubDossier
        {
            get
            {
                var addToHomepageTemplateDossierListResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h4",
                    DossierDocId = 54460,
                    SubDossierId = 1681
                };
                addToHomepageTemplateDossierList.HomepageDossierList.AddRange(ThirdLevelAddToHomepageTemplateSubDossier);
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                return addToHomepageTemplateDossierListResponse;
            }
        }

        /// <summary>
        /// Gets the third level add to homepage template sub dossier.
        /// </summary>
        /// <value>
        /// The third level add to homepage template sub dossier.
        /// </value>
        private static List<AddToHomepageDossierListResponse> ThirdLevelAddToHomepageTemplateSubDossier
        {
            get
            {
                var addToHomepageTemplateDossierListResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h5",
                    DossierDocId = 54461,
                    SubDossierId = 1689
                };
                addToHomepageTemplateDossierList.HomepageDossierList.AddRange(FourthLevelAddToHomepageTemplateSubDossier);
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                return addToHomepageTemplateDossierListResponse;
            }
        }

        /// <summary>
        /// Gets the fourth level add to homepage template sub dossier.
        /// </summary>
        /// <value>
        /// The fourth level add to homepage template sub dossier.
        /// </value>
        private static List<AddToHomepageDossierListResponse> FourthLevelAddToHomepageTemplateSubDossier
        {
            get
            {
                var addToHomepageTemplateDossierListResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h11",
                    DossierDocId = 54487,
                    SubDossierId = 1699
                };
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h12",
                    DossierDocId = 54488,
                    SubDossierId = 1690
                };
                addToHomepageTemplateDossierList.HomepageDossierList.AddRange(FifthLevelAddToHomepageTemplateSubDossier);
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                return addToHomepageTemplateDossierListResponse;
            }
        }

        /// <summary>
        /// Gets the fifth level add to homepage template sub dossier.
        /// </summary>
        /// <value>
        /// The fifth level add to homepage template sub dossier.
        /// </value>
        private static List<AddToHomepageDossierListResponse> FifthLevelAddToHomepageTemplateSubDossier
        {
            get
            {
                var addToHomepageTemplateDossierListResponse = new List<AddToHomepageDossierListResponse>();
                var addToHomepageTemplateDossierList = new AddToHomepageDossierListResponse
                {
                    DossierId = 1984,
                    Name = "h22",
                    DossierDocId = 54417,
                    SubDossierId = 1698,
                };
                addToHomepageTemplateDossierListResponse.Add(addToHomepageTemplateDossierList);
                return addToHomepageTemplateDossierListResponse;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to add dossier on personal home page template.
        /// Expectation: Status should be success.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateDossierTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetAddToDossiersCount(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetDossiersCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateDossierRepository.Setup(x => x.IsDossierAlreadyAdded(It.IsAny<HomepageTemplateDossier>())).Returns(false);
            _mockHomepageTemplateDossierRepository.Setup(x => x.AddHomepageTemplateDossier(It.IsAny<HomepageTemplateDossier>()));
            var requestData = new AddHomepageTemplateDossierRequest { HomepageTemplateId = 15, DossierId = 1, SubDossierDocumentId = 1285 };

            //Act
            var actual = _target.AddHomepageTemplateDossier(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page template when maximum dossiers already added 
        /// Expectation: Status should be set for maximum dossier limit reached.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateDossierWithMaximumAddToDossierLimitReachedTest()
        {
            //Arrange 
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetAddToDossiersCount(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetDossiersCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(25);
            var requestData = new AddHomepageTemplateDossierRequest { HomepageTemplateId = 15, DossierId = 1, SubDossierDocumentId = 1285 };
            const string expectedStatus = ResponseStatus.MaxLimitReached;

            //Act
            var actual = _target.AddHomepageTemplateDossier(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual, "Invalid Status");
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page template which he does not has access
        /// Expectation: Status should be set for no access.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateDossierWithNoAccessStatusTest()
        {
            //Arrange 
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetAddToDossiersCount(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(2);
            var requestData = new AddHomepageTemplateDossierRequest { HomepageTemplateId = 15, DossierId = 1, SubDossierDocumentId = 1285 };
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.AddHomepageTemplateDossier(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to add dossier on personal home page template when selected dossier is already added
        /// Expectation: Status should be success.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateDossierWithAlreadyExistDossierTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.AlreadyExist;
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetAddToDossiersCount(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetDossiersCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateDossierRepository.Setup(x => x.IsDossierAlreadyAdded(It.IsAny<HomepageTemplateDossier>())).Returns(true);
            var requestData = new AddHomepageTemplateDossierRequest { HomepageTemplateId = 15, DossierId = 1, SubDossierDocumentId = 1285 };

            //Act
            var actual = _target.AddHomepageTemplateDossier(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }


        /// <summary>
        /// Scenario: Request to delete dossier on personal home page template.
        /// Expectation: Status should be success and delete function should call to delete dossier.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateDossierTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetAddToDossiersCount(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetDeleteDossierCountCheck(It.IsAny<List<long>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            var requestData = new DeleteHomepageTemplateDossierRequest { HomepageTemplateDossierId = 15, CompanyId = 2 };
            _mockHomepageTemplateDossierRepository.Setup(x => x.DeleteHomepageTemplateDossier(It.IsAny<int>()));

            //Act
            var actual = _target.DeleteHomepageTemplateDossier(requestData);

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to delete dossier on personal home page template which he does not has access.
        /// Expectation: Status should be no access and delete function should not call to delete dossier.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateDossierWithNoAccessStatusTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetAddToDossiersCount(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(2);
            var requestData = new DeleteHomepageTemplateDossierRequest { HomepageTemplateDossierId = 15, CompanyId = 2 };

            //Act
            var actual = _target.DeleteHomepageTemplateDossier(requestData);

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to get dossier list for particular home page template.
        /// Expectation: Dossier list should be returned for selected home page template.
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateDossierListTest()
        {
            //Arrange 
            var expectedDossierList = HomepageTemplateDossierListResponseData;
            var response = HomepageTemplateDossierList;
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetHomepageTemplateDossierList(It.IsAny<int>(), It.IsAny<int>())).Returns(response);
            const int homepageTemplateId = 15;

            //Act
            var actual = _target.GetHomepageTemplateDossierList(homepageTemplateId, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDossierList.Count, actual.Count, "Invalid dossiers count");
        }

        /// <summary>
        /// Scenario: Request to get dossier list for particular home page template when no dossier added yet on selected home page template.
        /// Expectation: Dossier list should be empty.
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateDossierListForNoDossierAvailableTest()
        {

            //Arrange 
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetHomepageTemplateDossierList(It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);
            const int homepageTemplateId = 16;

            //Act
            var actual = _target.GetHomepageTemplateDossierList(homepageTemplateId, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to get dossier list for particular home page template.
        /// Expectation: Dossier list should be returned for selected user and company .
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateDossierListTest()
        {
            //Arrange 
            var response = AddToHomepageTemplateDossierList;
            var expectedDossierList = AddToHomepageTemplateDossierListResponseData;
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetDossiersCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetAddToHomepageTemplateDossierList(It.IsAny<HomepageTemplateDossierDTO>())).Returns(response);
            const string expectedStatus = ResponseStatus.Success;
            var request = new AddToHomepageTemplateDossierRequest
            {
                UserId = 111,
                CompanyId = 2,
                HomepageTemplateId = 15,
                UserRoles = new List<string> { UserRole.CompanyAdministrator }
            };

            //Act
            var actual = _target.GetAddToHomepageTemplateDossierList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Invalid Status");
            Assert.AreEqual(expectedDossierList.Count, actual.AddToHomepageDossierListResponse.Count, "Invalid dossiers count");
            Assert.AreEqual(expectedDossierList.ElementAt(0).DossierDocId, actual.AddToHomepageDossierListResponse.ElementAt(0).DossierDocId, "Invalid DossierDocId");
            Assert.IsNotNull(actual.AddToHomepageDossierListResponse.ElementAt(0).HomepageDossierList, "HomepageTemplateDossierList should not be null");

            var expectedFirstLevel = expectedDossierList.ElementAt(0).HomepageDossierList.ElementAt(0);
            var actualFirstLevel = expectedDossierList.ElementAt(0).HomepageDossierList.ElementAt(0);
            Assert.AreEqual(expectedFirstLevel.DossierDocId, actualFirstLevel.DossierDocId, "Invalid first level  DossierDocId");
            Assert.IsNotNull(actualFirstLevel.HomepageDossierList, "first level HomepageDossierList should not be null");
            Assert.AreEqual(expectedFirstLevel.HomepageDossierList.Count, actualFirstLevel.HomepageDossierList.Count, "Invalid first level HomepageTemplateDossierList count");

            var expectedSecondLevel = expectedFirstLevel.HomepageDossierList.ElementAt(0);
            var actualSecondLevel = actualFirstLevel.HomepageDossierList.ElementAt(0);
            Assert.AreEqual(expectedSecondLevel.DossierDocId, actualSecondLevel.DossierDocId, "Invalid second  level  DossierDocId");
            Assert.IsNotNull(actualSecondLevel.HomepageDossierList, "second  level HomepageDossierList should not be null");
            Assert.AreEqual(expectedSecondLevel.HomepageDossierList.Count, actualSecondLevel.HomepageDossierList.Count, "Invalid second level HomepageDossierList count");

            var expectedThirdLevel = expectedSecondLevel.HomepageDossierList.ElementAt(0);
            var actualThirdLevel = actualSecondLevel.HomepageDossierList.ElementAt(0);
            Assert.AreEqual(expectedThirdLevel.DossierDocId, actualThirdLevel.DossierDocId, "Invalid third  level  DossierDocId");
            Assert.IsNotNull(actualThirdLevel.HomepageDossierList, "third  level HomepageTemplateDossierList should not be null");
            Assert.AreEqual(expectedThirdLevel.HomepageDossierList.Count, actualThirdLevel.HomepageDossierList.Count, "Invalid third level HomepageTemplateDossierList count");

            var expectedFourthLevel = expectedThirdLevel.HomepageDossierList.ElementAt(1);
            var actualFourthLevel = actualThirdLevel.HomepageDossierList.ElementAt(1);
            Assert.AreEqual(expectedFourthLevel.DossierDocId, actualFourthLevel.DossierDocId, "Invalid fourth  level  DossierDocId");
            Assert.IsNotNull(actualFourthLevel.HomepageDossierList, "fourth  level HomepageTemplateDossierList should not be null");
            Assert.AreEqual(expectedFourthLevel.HomepageDossierList.Count, actualFourthLevel.HomepageDossierList.Count, "Invalid fourth level HomepageTemplateDossierList count");

            var expectedFifthLevel = expectedFourthLevel.HomepageDossierList.ElementAt(0);
            var actualFifthLevel = actualFourthLevel.HomepageDossierList.ElementAt(0);
            Assert.AreEqual(expectedFifthLevel.DossierDocId, actualFifthLevel.DossierDocId, "Invalid fifth  level  DossierDocId");

        }

        /// <summary>
        /// Scenario: Request to get dossier list for particular home page template when no dossier is available to add.
        /// Expectation: Dossier list should be empty for selected user and company.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateDossierListForNoDossierAvailableTest()
        {
            //Arrange 
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetDossiersCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(1);
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetAddToHomepageTemplateDossierList(It.IsAny<HomepageTemplateDossierDTO>())).Returns((DataSet)null);
            var request = new AddToHomepageTemplateDossierRequest
            {
                UserId = 112,
                CompanyId = 3,
                HomepageTemplateId = 16,
                UserRoles = new List<string> { UserRole.CompanyAdministrator }
            };
            //Act
            var actual = _target.GetAddToHomepageTemplateDossierList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.AddToHomepageDossierListResponse.Count);

        }

        /// <summary>
        /// Scenario: Request to get dossier list to when maximum dossiers already added 
        /// Expectation: Status should be set for maximum dossier limit reached.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateDossierListWithMaximumAddToDossierLimitReachedTest()
        {
            //Arrange 
            _mockHomepageTemplateDossierRepository.Setup(x => x.GetDossiersCountAddedOnHomepageTemplate(It.IsAny<int>())).Returns(ConfigurationParameter.MaxPinnedDossiersOnHomepage);
            const string expectedStatus = ResponseStatus.MaxLimitReached;
            var request = new AddToHomepageTemplateDossierRequest
            {
                UserId = 112,
                CompanyId = 3,
                HomepageTemplateId = 16,
                UserRoles = new List<string> { UserRole.CompanyAdministrator }
            };
            //Act
            var actual = _target.GetAddToHomepageTemplateDossierList(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Invalid Status");
        }

        /// <summary>
        /// Scenario: Test AddHomepageTemplateDossier with null request.
        /// Expectation: Result should be no-access response.
        /// </summary>
        [TestMethod]
        public void AddHomepageTemplateDossierForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.AddHomepageTemplateDossier(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test DeleteHomepageTemplateDossier with null request.
        /// Expectation: Result should be no-access response.
        /// </summary>
        [TestMethod]
        public void DeleteHomepageTemplateDossierForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.DeleteHomepageTemplateDossier(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAddToHomepageTemplateDossierListForNullRequestTest()
        {
            //Act
            var actual = _target.GetAddToHomepageTemplateDossierList(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

    }
}
