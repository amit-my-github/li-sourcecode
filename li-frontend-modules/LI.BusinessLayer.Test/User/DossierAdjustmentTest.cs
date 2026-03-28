using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Dossier adjustment test class.
    /// </summary>
    [TestClass]
    public class DossierAdjustmentTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierAdjustment _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock user detail repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock dossier note XML generator
        /// </summary>
        private Mock<IDossierNoteXmlGenerator> _mockDossierNoteXmlGenerator;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        /// <summary>
        /// The mock newsletter recipient repository
        /// </summary>
        private Mock<INewsletterRecipientRepository> _mockNewsletterRecipientRepository;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The dossier adjustment unit of work
        /// </summary>
        private IDossierAdjustmentUnitOfWork _dossierAdjustmentUnitOfWork;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockSharedDossierRepository.SetupAllProperties();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierNoteRepository.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockDossierNoteXmlGenerator = new Mock<IDossierNoteXmlGenerator>();
            _mockDossierNoteXmlGenerator.SetupAllProperties();
            _mockIndexer = new Mock<IIndexer>();
            _mockIndexer.SetupAllProperties();
            _mockNewsletterRecipientRepository = new Mock<INewsletterRecipientRepository>();
            _mockNewsletterRecipientRepository.SetupAllProperties();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockHomepageDossierRepository.SetupAllProperties();

            _dossierAdjustmentUnitOfWork = new DossierAdjustmentUnitOfWork(_mockDossierRepository.Object, _mockSharedDossierRepository.Object, _mockDossierNoteRepository.Object, _mockCompanyRepository.Object, _mockNewsletterRecipientRepository.Object, _mockHomepageDossierRepository.Object);
            _target = new DossierAdjustment("LI", _dossierAdjustmentUnitOfWork, _mockDossierNoteXmlGenerator.Object, _mockIndexer.Object)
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
        /// Scenario: Adjusts the dossier ownership for remove user.
        /// Expectation:  The adjust dossier ownership function should call methods from repositories.
        /// </summary>
        [TestMethod]
        public void AdjustDossierOwnershipTest()
        {
            //Arrange
            _mockDossierRepository.Setup(x => x.GetDossierNotes(It.IsAny<int>(), It.IsAny<int>())).Returns(DossierNotesDataSet);
            _mockDossierRepository.Setup(x => x.ChangeDossierOwnerOnDelete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<long>>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.ChangeDossierOwnerOnDelete(It.IsAny<int>(), It.IsAny<List<long>>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.ChangeOwnerDossierNotesForAttachNotes(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.ChangeOwnerDossierNotesForDetachedNotes(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserDataForDossierNoteIndexing(It.IsAny<List<int>>())).Returns(AppUserData);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDataForIndexing(It.IsAny<List<long>>())).Returns(DossierNoteData);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("GWN & Officiële  kantoor's..");
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForUpdateDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(DossierNoteXml);
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.AdjustDossierOwnership(13515, RemoveUserRequest);

            //Assert
            _mockDossierRepository.Verify();
            _mockSharedDossierRepository.Verify();
            _mockDossierNoteRepository.Verify();
            _mockIndexer.Verify();
        }

        /// <summary>
        /// Scenario: Adjusts the dossier access for new user test.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void AdjustDossierAccessForNewUserTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockSharedDossierRepository.Setup(x => x.AdjustDossierAccessForNewUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.AdjustNewsletterRecipientAccessForNewUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = true,
                UserId = 113942,
                CompanyId = 1,
                DepartmentName = "IT",
                OldDepartmentName = string.Empty,
                IsEditWithMove = false
            };

            //Act
            var actualStatus = _target.AdjustDossierAccess(dependencyAdjustmentInfo);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
            _mockSharedDossierRepository.Verify();
            _mockNewsletterRecipientRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not null and return Failure.
        /// </summary>
        [TestMethod]
        public void AdjustDossierAccessWithNullRequestTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Failure;

            //Act
            var actual = _target.AdjustDossierAccess(null);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Adjusts the dossier access move to another department in same company test.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void AdjustDossierAccessMoveToAnotherDepartmentTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockHomepageDossierRepository.Setup(x => x.DeleteByDepartment(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.DeleteByDepartment(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteByDepartment(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.AdjustDossierAccessMoveToAnotherDepartment(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.AdjustNewsletterRecipientAccessMoveToAnotherDepartment(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = false,
                UserId = 113942,
                CompanyId = 1,
                DepartmentName = "IT",
                OldDepartmentName = "CS",
                IsEditWithMove = false
            };

            //Act
            var actualStatus = _target.AdjustDossierAccess(dependencyAdjustmentInfo);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
            _mockHomepageDossierRepository.Verify();
            _mockSharedDossierRepository.Verify();
            _mockNewsletterRecipientRepository.Verify();
            _mockSharedDossierRepository.Verify();
            _mockNewsletterRecipientRepository.Verify();
        }

        /// <summary>
        /// Scenario: Adjusts the dossier access move to another company test.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void AdjustDossierAccessMoveToAnotherCompanyTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockSharedDossierRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockNewsletterRecipientRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockSharedDossierRepository.Setup(x => x.AdjustDossierAccessMoveToAnotherCompany(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.AdjustDossierAccessMoveToAnotherDepartment(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.AdjustNewsletterRecipientAccessMoveToAnotherCompany(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.AdjustNewsletterRecipientAccessMoveToAnotherDepartment(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = false,
                UserId = 113942,
                CompanyId = 2,
                DepartmentName = "IT",
                OldDepartmentName = string.Empty,
                IsEditWithMove = true
            };

            //Act
            var actualStatus = _target.AdjustDossierAccess(dependencyAdjustmentInfo);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
            _mockSharedDossierRepository.Verify();
            _mockSharedDossierRepository.Verify();
            _mockNewsletterRecipientRepository.Verify();
            _mockNewsletterRecipientRepository.Verify();
        }

        /// <summary>
        /// Scenario: Adjusts the dossier note ownership for remove user.
        /// Expectation:  The adjust dossier note ownership function should call methods from repositories.
        /// </summary>
        [TestMethod]
        public void AdjustDossierNoteOwnershipTest()
        {
            //Arrange
            _mockDossierNoteRepository.Setup(x => x.GetUserDataByUserId(It.IsAny<int>())).Returns(UserDetails);

            //Act
            _target.AdjustDossierNoteOwnership(13515);

            //Assert
            _mockDossierNoteRepository.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier notes detail data.
        /// </summary>
        /// <value>
        /// The dossier notes detail data.
        /// </value>
        public static DataTable DossierNotesDetailData
        {
            get
            {
                var selectedData = new DataTable("DossierNotes") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("DossierID");
                selectedData.Columns.Add("DocumentID");
                selectedData.Columns.Add("UserID");
                selectedData.Columns.Add("Uuid");
                selectedData.Columns.Add("Title");
                selectedData.Columns.Add("Text");
                selectedData.Columns.Add("Status");
                selectedData.Columns.Add("IsPublic");
                selectedData.Rows.Add(2687, 20163410256389, 13515, "abf91ca4-a5e5-4c3c-8a76-a50a78653eac", "note1", string.Empty, "PROCESSED", false);
                selectedData.Rows.Add(2688, 20163410268960, 13515, "91c7cd1a-9ec4-418f-8fc8-66c3f25cd018", "note2", string.Empty, "PROCESSED", false);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the dossier notes data set.
        /// </summary>
        /// <value>
        /// The dossier notes data set.
        /// </value>
        public static DataSet DossierNotesDataSet
        {
            get
            {
                var response = new DataSet("DossierNotes") { Locale = CultureInfo.InvariantCulture };
                var dossierNotesTable = DossierNotesDetailData;
                response.Tables.Add(dossierNotesTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the remove user request.
        /// </summary>
        /// <value>
        /// The remove user request.
        /// </value>
        public static RemoveUserRequest RemoveUserRequest
        {
            get
            {
                return new RemoveUserRequest
                {
                    CompanyId = 1,
                    NewOwnerUserId = 11195,
                    CurrentLoggedInUserId = 113720,
                    DossierIds = DossierIds,
                    UserIds = new List<int>(new[] { 13515 })
                };
            }
        }

        /// <summary>
        /// Gets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        private static Dictionary<int, ICollection<long>> DossierIds
        {
            get
            {
                var dossierIds = new Dictionary<int, ICollection<long>>();
                {
                    dossierIds.Add(13515, new Collection<long> { 2687, 2688 });
                }
                return dossierIds;
            }
        }

        /// <summary>
        /// Gets the application user dto.
        /// </summary>
        /// <value>
        /// The application user dto.
        /// </value>
        public static List<AppUserDTO> AppUserData
        {
            get
            {
                return new List<AppUserDTO>
                {
                   new AppUserDTO{
                                AllowInternalContent = false,
                                AllowSelfService = false,
                                CompanyName = "GWN & Officiële  kantoor's..",
                                CompanyType = null,
                                IsPublisher = null,
                                IsUpdateSsoUserLastActivateDate = false,
                                MaxUsers = 0,
                                UseAlternativeUserIdentification = false
                   }
                };
            }
        }

        /// <summary>
        /// Gets the dossier note dto.
        /// </summary>
        /// <value>
        /// The dossier note dto.
        /// </value>
        public static List<DossierNoteDTO> DossierNoteData
        {
            get
            {
                return new List<DossierNoteDTO>
                {
                   new DossierNoteDTO{ ID = 123, Uuid = "f4041b11-2316-4208-aef9-15e16eb4ab98"}
                };
            }

        }

        /// <summary>
        /// Gets the dossier note XML.
        /// </summary>
        /// <value>
        /// The dossier note XML.
        /// </value>
        public static string DossierNoteXml
        {
            get { return "<?xml version='1.0' encoding='utf-8'?><Batch><Records><Record><Action>update</Action><UserID>11195</UserID><DossierID>2687</DossierID><SpecialDocumentType>DOSSIER_NOTE</SpecialDocumentType><AccessCode>DOSSIER_NOTE_2687_11195</AccessCode><Title><![CDATA[note1]]></Title><CompanyID>1</CompanyID><CompanyName><![CDATA[GWN & Officiële  kantoor's..]]></CompanyName><UserEmail><![CDATA[bhavnik.gajjar@gatewaynintec.com]]></UserEmail><URL><![CDATA[https://localhost/LIWeb/Permalink?dnid=]]></URL></Record><Record><Action>update</Action><UserID>11195</UserID><DossierID>2688</DossierID><SpecialDocumentType>DOSSIER_NOTE</SpecialDocumentType><AccessCode>DOSSIER_NOTE_2688_11195</AccessCode><Title><![CDATA[note2]]></Title><CompanyID>1</CompanyID><CompanyName><![CDATA[GWN & Officiële  kantoor's..]]></CompanyName><UserEmail><![CDATA[bhavnik.gajjar@gatewaynintec.com]]></UserEmail><URL><![CDATA[https://localhost/LIWeb/Permalink?dnid=]]></URL></Record></Records></Batch>"; }
        }

        private static DataSet UserDetails
        {
            get
            {
                var response = new DataSet("UserData")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var user = new DataTable("User")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                user.Columns.Add("NoteID", typeof(long));
                user.Columns.Add("ID", typeof(long));
                user.Columns.Add("UserID", typeof(int));
                user.Rows.Add(6252, 21, 3);
                response.Tables.Add(user);
                return response;
            }
        }

        #endregion

    }
}