using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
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
    /// Delete dossier test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DeleteDossierManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDeleteDossierManager _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock select dossier manager unit of work
        /// </summary>
        private Mock<Data.Repository.Dossier.IDeleteDossierManagerUnitOfWork> _mockSelectDossierManagerUnitOfWork;

        /// <summary>
        /// The mock remove sharing notification sender
        /// </summary>
        private Mock<IRemoveSharingNotificationSender> _mockRemoveSharingNotificationSender;

        /// <summary>
        /// The mock dossier logger
        /// </summary>
        private Mock<IDossierLogger> _mockDossierLogger;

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
            _mockSelectDossierManagerUnitOfWork = new Mock<Data.Repository.Dossier.IDeleteDossierManagerUnitOfWork>();
            _mockRemoveSharingNotificationSender = new Mock<IRemoveSharingNotificationSender>();
            _mockDossierLogger = new Mock<IDossierLogger>();
            _target = new DeleteDossierManager("LI", _mockDossierAuthorization.Object, _mockSelectDossierManagerUnitOfWork.Object, _mockRemoveSharingNotificationSender.Object, _mockDossierLogger.Object)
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
        /// Scenario: Test delete dossier method for normal dossier.
        /// Expectation: Returns status success. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteDossiersTest()
        {
            //Arrange
            var requestData = new DeleteDossierRequest
            {
                UserId = 114788
            };
            requestData.SelectedDossiers.AddRange(SelectedDossiers);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.GetUserDossiers(It.IsAny<int>(), It.IsAny<List<long>>())).Returns(Dossiers);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierDocRepository.GetDossierIdsWithPrivateNote(It.IsAny<List<long>>(), requestData.UserId)).Returns((DataSet)null);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.HomepageDossierRepository.Delete(It.IsAny<int>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.HomepageTemplateDossierRepository.Delete(It.IsAny<int>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.SharedDossierRepository.DeleteExternalDossierSharing(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.Delete(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.DeleteArchiveDossiers(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierTagMappingRepository.RemoveDossierTagsMapping(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierHeaderAlertMappingRepository.RemoveDossierHeaderAlertMapping(It.IsAny<long>())).Returns(DossierAlertMappingList);
            _mockRemoveSharingNotificationSender.Setup(x => x.MailToSharedUsers(It.IsAny<long>()));
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.DeleteDossiers(requestData);

            //Assert
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test delete dossier method when dossier type is collection.
        /// Expectation: Returns status success. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteDossiersForCollectionTest()
        {
            //Arrange
            var requestData = new DeleteDossierRequest
            {
                UserId = 114788,
                IsSendNotificationEmailToSharedUsers = true
            };
            requestData.SelectedDossiers.AddRange(SelectedDossiers);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.GetUserDossiers(It.IsAny<int>(), It.IsAny<List<long>>())).Returns(CollectionDossiers);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierDocRepository.GetDossierIdsWithPrivateNote(It.IsAny<List<long>>(), requestData.UserId)).Returns((DataSet)null);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.HomepageDossierRepository.Delete(It.IsAny<int>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.HomepageTemplateDossierRepository.Delete(It.IsAny<int>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.SharedDossierRepository.DeleteExternalDossierSharing(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.Delete(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.DeleteArchiveDossiers(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierTagMappingRepository.RemoveDossierTagsMapping(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierHeaderAlertMappingRepository.RemoveDossierHeaderAlertMapping(It.IsAny<long>())).Returns(DossierAlertMappingList);
            _mockRemoveSharingNotificationSender.Setup(x => x.MailToSharedUsers(It.IsAny<long>()));
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.DeleteDossiers(requestData);

            //Assert
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test delete dossier method when dossier type is newsletter.
        /// Expectation: Returns status success. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteDossiersForNewsletterTest()
        {
            //Arrange
            var requestData = new DeleteDossierRequest
            {
                UserId = 114788
            };
            requestData.SelectedDossiers.AddRange(SelectedDossiers);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.GetUserDossiers(It.IsAny<int>(), It.IsAny<List<long>>())).Returns(NewsletterDossiers);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierDocRepository.GetDossierIdsWithPrivateNote(It.IsAny<List<long>>(), requestData.UserId)).Returns((DataSet)null);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.HomepageDossierRepository.Delete(It.IsAny<int>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.HomepageTemplateDossierRepository.Delete(It.IsAny<int>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.SharedDossierRepository.DeleteExternalDossierSharing(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.Delete(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.DeleteArchiveDossiers(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierTagMappingRepository.RemoveDossierTagsMapping(It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierHeaderAlertMappingRepository.RemoveDossierHeaderAlertMapping(It.IsAny<long>())).Returns(DossierAlertMappingList);
            _mockRemoveSharingNotificationSender.Setup(x => x.MailToSharedUsers(It.IsAny<long>()));
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.DeleteDossiers(requestData);

            //Assert
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test delete dossier method when request data is null.
        /// Expectation: Returns status no access. 
        /// </summary>
        [TestMethod]
        public void DeleteDossiersForNullRequestTest()
        {
            //Act
            var actual = _target.DeleteDossiers(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test delete dossier method with invalid authorization.
        /// Expectation: Returns status no access. 
        /// </summary>
        [TestMethod]
        public void DeleteDossiersAuthorizationTest()
        {
            //Arrange
            var requestData = new DeleteDossierRequest
            {
                UserId = 114788
            };
            requestData.SelectedDossiers.AddRange(SelectedDossiers);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.DeleteDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test delete dossier method for shared documents.
        /// Expectation: Returns status success. 
        /// </summary>
        [TestMethod]
        public void DeleteDossiersForSharedDocumentTest()
        {
            //Arrange
            var requestData = new DeleteDossierRequest
            {
                UserId = 114788
            };
            requestData.SelectedDossiers.AddRange(SelectedDossiers);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.GetUserDossiers(It.IsAny<int>(), It.IsAny<List<long>>())).Returns(SharedDocument);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.HomepageDossierRepository.Delete(It.IsAny<int>(), It.IsAny<long>()));
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierDocRepository.GetDossierIdsWithPrivateNote(It.IsAny<List<long>>(), It.IsAny<int>())).Returns(DossierPrivateNote);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.SharedDossierRepository.Delete(It.IsAny<int>(), It.IsAny<long>()));

            //Act
            var actual = _target.DeleteDossiers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test the method to get dossiers.
        /// Expectation: Returns dossiers to be deleted. 
        /// </summary>
        [TestMethod]
        public void GetDossiersTest()
        {
            //Arrange
            var deleteDossierRequest = new DeleteDossierRequest { UserId = 114788 };
            deleteDossierRequest.SelectedDossiers.AddRange(SelectedDossiers);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierRepository.GetUserDossiers(It.IsAny<int>(), null)).Returns(Dossier);
            _mockSelectDossierManagerUnitOfWork.Setup(x => x.DossierDocRepository.GetDossierIdsWithPrivateNote(It.IsAny<List<long>>(), deleteDossierRequest.UserId)).Returns(DossierPrivateNote);

            //Act
            var actual = _target.GetDossiers(deleteDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.PrivateNoteDossierIds);
            Assert.AreEqual(1, actual.PrivateNoteDossierIds.Count);
        }

        /// <summary>
        /// Scenario: Test the method to get dossiers.
        /// Expectation: Returns null if request data is null. 
        /// </summary>
        [TestMethod]
        public void GetDossiersForNullTest()
        {
            //Act
            var actual = _target.GetDossiers(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the selected dossiers.
        /// </summary>
        /// <value>
        /// The selected dossiers.
        /// </value>
        private static ICollection<DeleteDossierData> SelectedDossiers
        {
            get
            {
                var dossier = new List<DeleteDossierData> { new DeleteDossierData { DossierId = 4236 } };
                return dossier;
            }
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        private static DataSet Dossiers
        {
            get
            {
                var dossiers = new DataSet("Dossiers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossier = new DataTable("Dossier")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossier.Clear();
                dossier.Columns.Add("DossierID", typeof(long));
                dossier.Columns.Add("DossierType", typeof(string));
                dossier.Columns.Add("Name", typeof(string));
                dossier.Columns.Add("LastChangedDate", typeof(DateTime));
                dossier.Columns.Add("Remarks", typeof(string));
                dossier.Columns.Add("TotalDoc", typeof(int));
                dossier.Columns.Add("TotalSharedDoc", typeof(int));
                dossier.Columns.Add("UserId", typeof(int));
                dossier.Columns.Add("DossierRights", typeof(string));
                dossier.Columns.Add("Owner", typeof(string));
                dossier.Columns.Add("TypeID", typeof(string));
                dossier.Columns.Add("IsPublic", typeof(bool));
                dossier.Columns.Add("AddedFrom");
                var row = dossier.NewRow();
                row["DossierID"] = 59;
                row["DossierType"] = "DOSSIER";
                row["Name"] = "TestTodayDossier";
                row["LastChangedDate"] = DateTime.Now;
                row["Remarks"] = "";
                row["TotalDoc"] = "1";
                row["TotalSharedDoc"] = "0";
                row["UserId"] = 45414;
                row["DossierRights"] = "Full";
                row["Owner"] = "Test";
                row["TypeID"] = 2501;
                row["IsPublic"] = false;
                row["AddedFrom"] = null;
                dossier.Rows.Add(row);
                dossiers.Tables.Add(dossier);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the collection dossiers.
        /// </summary>
        /// <value>
        /// The collection dossiers.
        /// </value>
        private static DataSet CollectionDossiers
        {
            get
            {
                var dossiers = new DataSet("Dossiers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossier = new DataTable("Dossier")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossier.Clear();
                dossier.Columns.Add("DossierID", typeof(long));
                dossier.Columns.Add("DossierType", typeof(string));
                dossier.Columns.Add("Name", typeof(string));
                dossier.Columns.Add("LastChangedDate", typeof(DateTime));
                dossier.Columns.Add("Remarks", typeof(string));
                dossier.Columns.Add("TotalDoc", typeof(int));
                dossier.Columns.Add("TotalSharedDoc", typeof(int));
                dossier.Columns.Add("UserId", typeof(int));
                dossier.Columns.Add("DossierRights", typeof(string));
                dossier.Columns.Add("Owner", typeof(string));
                dossier.Columns.Add("TypeID", typeof(string));
                dossier.Columns.Add("IsPublic", typeof(bool));
                dossier.Columns.Add("AddedFrom");
                var row = dossier.NewRow();
                row["DossierID"] = 59;
                row["DossierType"] = "COLLECTION";
                row["Name"] = "TestTodayDossier";
                row["LastChangedDate"] = DateTime.Now;
                row["Remarks"] = "";
                row["TotalDoc"] = "1";
                row["TotalSharedDoc"] = "0";
                row["UserId"] = 45414;
                row["DossierRights"] = "Full";
                row["Owner"] = "Test";
                row["TypeID"] = 2501;
                row["IsPublic"] = false;
                row["AddedFrom"] = null;
                dossier.Rows.Add(row);
                dossiers.Tables.Add(dossier);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the newsletter dossiers.
        /// </summary>
        /// <value>
        /// The newsletter dossiers.
        /// </value>
        private static DataSet NewsletterDossiers
        {
            get
            {
                var dossiers = new DataSet("Dossiers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossier = new DataTable("Dossier")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossier.Clear();
                dossier.Columns.Add("DossierID", typeof(long));
                dossier.Columns.Add("DossierType", typeof(string));
                dossier.Columns.Add("Name", typeof(string));
                dossier.Columns.Add("LastChangedDate", typeof(DateTime));
                dossier.Columns.Add("Remarks", typeof(string));
                dossier.Columns.Add("TotalDoc", typeof(int));
                dossier.Columns.Add("TotalSharedDoc", typeof(int));
                dossier.Columns.Add("UserId", typeof(int));
                dossier.Columns.Add("DossierRights", typeof(string));
                dossier.Columns.Add("Owner", typeof(string));
                dossier.Columns.Add("TypeID", typeof(string));
                dossier.Columns.Add("IsPublic", typeof(bool));
                dossier.Columns.Add("AddedFrom");
                var row = dossier.NewRow();
                row["DossierID"] = 59;
                row["DossierType"] = "NEWSLETTER";
                row["Name"] = "TestTodayDossier";
                row["LastChangedDate"] = DateTime.Now;
                row["Remarks"] = "";
                row["TotalDoc"] = "1";
                row["TotalSharedDoc"] = "0";
                row["UserId"] = 45414;
                row["DossierRights"] = "Full";
                row["Owner"] = "Test";
                row["TypeID"] = 2501;
                row["IsPublic"] = false;
                row["AddedFrom"] = null;
                dossier.Rows.Add(row);
                dossiers.Tables.Add(dossier);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the shared document.
        /// </summary>
        /// <value>
        /// The shared document.
        /// </value>
        private static DataSet SharedDocument
        {
            get
            {
                var dossiers = new DataSet("Dossiers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossier = new DataTable("Dossier")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossier.Clear();
                dossier.Columns.Add("DossierID", typeof(long));
                dossier.Columns.Add("DossierType", typeof(string));
                dossier.Columns.Add("Name", typeof(string));
                dossier.Columns.Add("LastChangedDate", typeof(DateTime));
                dossier.Columns.Add("Remarks", typeof(string));
                dossier.Columns.Add("TotalDoc", typeof(int));
                dossier.Columns.Add("TotalSharedDoc", typeof(int));
                dossier.Columns.Add("UserId", typeof(int));
                dossier.Columns.Add("DossierRights", typeof(string));
                dossier.Columns.Add("Owner", typeof(string));
                dossier.Columns.Add("TypeID", typeof(string));
                dossier.Columns.Add("IsPublic", typeof(bool));
                dossier.Columns.Add("AddedFrom");
                var row = dossier.NewRow();
                row["DossierID"] = 59;
                row["DossierType"] = "DOSSIER";
                row["Name"] = "TestTodayDossier";
                row["LastChangedDate"] = DateTime.Now;
                row["Remarks"] = "";
                row["TotalDoc"] = "1";
                row["TotalSharedDoc"] = "-1";
                row["UserId"] = 45414;
                row["DossierRights"] = "Full";
                row["Owner"] = "Test";
                row["TypeID"] = 2501;
                row["IsPublic"] = false;
                row["AddedFrom"] = null;
                dossier.Rows.Add(row);
                dossiers.Tables.Add(dossier);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the dossier private note.
        /// </summary>
        /// <value>
        /// The dossier private note.
        /// </value>
        private static DataSet DossierPrivateNote
        {
            get
            {
                var dossiers = new DataSet("Dossiers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossier = new DataTable("Dossier")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossier.Clear();
                dossier.Columns.Add("DossierID", typeof(long));
                var row = dossier.NewRow();
                row["DossierID"] = 4236;
                dossier.Rows.Add(row);
                dossiers.Tables.Add(dossier);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        private static DataSet Dossier
        {
            get
            {
                var dossiers = new DataSet("Dossiers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dossier = new DataTable("Dossier")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dossier.Clear();
                dossier.Columns.Add("DossierID", typeof(long));
                dossier.Columns.Add("DossierType", typeof(string));
                dossier.Columns.Add("Name", typeof(string));
                dossier.Columns.Add("LastChangedDate", typeof(DateTime));
                dossier.Columns.Add("Remarks", typeof(string));
                dossier.Columns.Add("TotalDoc", typeof(int));
                dossier.Columns.Add("TotalSharedDoc", typeof(int));
                dossier.Columns.Add("UserId", typeof(int));
                dossier.Columns.Add("DossierRights", typeof(string));
                dossier.Columns.Add("Owner", typeof(string));
                dossier.Columns.Add("TypeID", typeof(string));
                dossier.Columns.Add("IsPublic", typeof(bool));
                dossier.Columns.Add("AddedFrom");
                var row = dossier.NewRow();
                row["DossierID"] = 4236;
                row["DossierType"] = "DOSSIER";
                row["Name"] = "TestTodayDossier";
                row["LastChangedDate"] = DateTime.Now;
                row["Remarks"] = "";
                row["TotalDoc"] = "1";
                row["TotalSharedDoc"] = "0";
                row["UserId"] = 45414;
                row["DossierRights"] = "Full";
                row["Owner"] = "Test";
                row["TypeID"] = 2501;
                row["IsPublic"] = false;
                row["AddedFrom"] = null;
                dossier.Rows.Add(row);
                dossiers.Tables.Add(dossier);
                return dossiers;
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping list.
        /// </summary>
        /// <value>
        /// The dossier alert mapping list.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierAlertMappingList => new List<DossierHeaderAlertMappingDTO>
        {
            new DossierHeaderAlertMappingDTO { DossierID = 1, DossierHeaderID = 1, AlertID = 1 },
            new DossierHeaderAlertMappingDTO { DossierID = 2, DossierHeaderID = 2, AlertID = 2 }
        };

        #endregion
    }
}
