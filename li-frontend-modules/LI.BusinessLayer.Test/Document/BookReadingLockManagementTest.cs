using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Book reading lock management test class
    /// </summary>
    [TestClass]
    public class BookReadingLockManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookReadingLockManagement _target;

        /// <summary>
        /// The mock book reading lock repository
        /// </summary>
        private Mock<IBookReadingLockRepository> _mockBookReadingLockRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;


        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock library book title searcher
        /// </summary>
        private Mock<ILibraryBookTitleSearcher> _mockLibraryBookTitleSearcher;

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
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockLibraryBookTitleSearcher = new Mock<ILibraryBookTitleSearcher>();
            _target = new BookReadingLockManagement(SubSiteCode.LegalIntelligence, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockBookLicenseRepository.Object, _mockLibraryBookTitleSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "Update" method to update the book reading lock data.
        /// Expectation: It should return success.
        /// </summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(3);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookReadingLockData);
            _mockBookReadingLockRepository.Setup(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()));
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });
            var bookReadingLock = new Model.BusinessModel.Documents.BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 1
            };

            //Act
            var actual = _target.Update(bookReadingLock);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Success, actual);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Update" method to update the book reading lock data When changed in license count.
        /// Expectation: It should return locked status.
        /// </summary>
        [TestMethod]
        public void UpdateWhenUpdateLicenseDataTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookReadingLockData);
            _mockBookReadingLockRepository.Setup(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()));
            var bookReadingLock = new Model.BusinessModel.Documents.BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 3
            };
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.Update(bookReadingLock);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Locked, actual);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Update" method to update the book reading lock data with no book license.
        /// Expectation: It should return no license status.
        /// </summary>
        [TestMethod]
        public void UpdateWithNoBookLicenseTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(0);
            var bookReadingLock = new Model.BusinessModel.Documents.BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 1
            };
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.Update(bookReadingLock);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.NoLicense, actual);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Update" method for null request.
        /// Expectation: It should return empty string.
        /// </summary>
        [TestMethod]
        public void UpdateForNullRequestTest()
        {
            //Act
            var actual = _target.Update(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test "Delete" method for null request.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void DeleteForNullRequestTest()
        {
            //Act
            var actual = _target.Delete(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }


        /// <summary>
        /// Scenario: Test "Delete" method to delete the book reading lock record.
        /// Expectation: It should return true.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(true);
            _mockBookReadingLockRepository.Setup(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()));
            var bookReadingLock = new Model.BusinessModel.Documents.BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 1
            };
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.Delete(bookReadingLock);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "Delete" method to delete the book reading lock record with no data.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void DeleteWithNoDataTest()
        {
            //Arrange
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            var bookReadingLock = new Model.BusinessModel.Documents.BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 1
            };
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.Delete(bookReadingLock);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetUsers" method to get user data whose used that book.
        /// Expectation: It should return user emails.
        /// </summary>
        [TestMethod]
        public void GetUsersTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookReadingLockRepository.Setup(x => x.GetUsers(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<AppUserDTO> { new AppUserDTO { FullName = "harshad" , Email = "harshad@gtl.com"  } , new AppUserDTO
            {
                FullName = "harshad rathod",
                Email = "rathod@gtl.com"
            } });
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetUsers("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("harshad@gtl.com", actual.ElementAt(0).Email);
            Assert.AreEqual("harshad", actual.ElementAt(0).FullName);
            Assert.AreEqual("rathod@gtl.com", actual.ElementAt(1).Email);
            Assert.AreEqual("harshad rathod", actual.ElementAt(1).FullName);
        }

        /// <summary>
        /// Scenario: Test "GetUsers" method to get user data with no data.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetUsersWithNoDataTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookReadingLockRepository.Setup(x => x.GetUsers(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns((ICollection<AppUserDTO>)null);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetUsers("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetUsers" method to get user data with no book license.
        /// Expectation: It should return null.
        /// </summary>
        [TestMethod]
        public void GetUsersWithNoLicenseTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(0);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetUsers("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockBookReadingLockRepository.Verify(x => x.GetUsers(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }


        /// <summary>
        /// Scenario: Test "GetBookLockStatus" method to update book reading lock data.
        /// Expectation: It should return success.
        /// </summary>
        [TestMethod]
        public void GetBookLockStatusWithUpdateLockDataTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookReadingLockRepository.Setup(x => x.GetBookUnlockTime(It.IsAny<int?>(), It.IsAny<int>())).Returns(DateTime.Now.AddMinutes(-7));
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookCount(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(true);
            _mockBookReadingLockRepository.Setup(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()));
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(5);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Success, actual);
            _mockBookReadingLockRepository.Verify(x => x.GetBookReadingLock(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Add(It.IsAny<BookReadingLock>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GetBookLockStatus" method to update book reading lock data with no book license.
        /// Expectation: It should return no license status.
        /// </summary>
        [TestMethod]
        public void GetBookLockStatusWithNoBookLicenseTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(0);
            _mockBookReadingLockRepository.Setup(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()));

            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.NoLicense, actual);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookCount(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(true);
            _mockBookReadingLockRepository.Setup(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()));
            _mockBookReadingLockRepository.Verify(x => x.GetBookReadingLock(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Add(It.IsAny<BookReadingLock>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.AtLeastOnce);
            _mockBookReadingLockRepository.Verify(x => x.GetBookUnlockTime(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetBookLockStatus" method to add book reading lock.
        /// Expectation: It should return success status.
        /// </summary>
        [TestMethod]
        public void GetBookLockStatusWithAddLockDataTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookReadingLockRepository.Setup(x => x.GetBookUnlockTime(It.IsAny<int?>(), It.IsAny<int>())).Returns((DateTime?)null);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookCount(It.IsAny<int?>(), It.IsAny<int>())).Returns(1);
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            _mockBookReadingLockRepository.Setup(x => x.Add(It.IsAny<BookReadingLock>()));
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(5);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookReadingLockData);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Success, actual);
            _mockBookReadingLockRepository.Verify(x => x.GetBookReadingLock(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Add(It.IsAny<BookReadingLock>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GetBookLockStatus" method to check and update the used book reading lock.
        /// Expectation: It should return success status.
        /// </summary>
        [TestMethod]
        public void GetBookLockStatusWithAllBooksInUsedWithUpdateTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookReadingLockRepository.Setup(x => x.GetBookUnlockTime(It.IsAny<int?>(), It.IsAny<int>())).Returns((DateTime?)null);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookCount(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(true);
            _mockBookReadingLockRepository.Setup(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()));
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookReadingLockData);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Success, actual);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Add(It.IsAny<BookReadingLock>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.GetBookReadingLock(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GetBookLockStatus" method to check and update book locking data when changed in license count.
        /// Expectation: It should return success status.
        /// </summary>
        [TestMethod]
        public void GetBookLockStatusWhenLicenseUpdatedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookReadingLockRepository.Setup(x => x.GetBookUnlockTime(It.IsAny<int?>(), It.IsAny<int>())).Returns((DateTime?)null);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookCount(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(true);
            _mockBookReadingLockRepository.Setup(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()));
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(1);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(TopBookReadingLockData);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 3);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Locked, actual);
            _mockBookReadingLockRepository.Verify(x => x.Add(It.IsAny<BookReadingLock>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.GetBookReadingLock(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetBookLockStatus" method to check all book in used.
        /// Expectation: It should return locked status.
        /// </summary>
        [TestMethod]
        public void GetBookLockStatusWithAllBooksInUsedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookReadingLockRepository.Setup(x => x.GetBookUnlockTime(It.IsAny<int?>(), It.IsAny<int>())).Returns((DateTime?)null);
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookCount(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockBookReadingLockRepository.Setup(x => x.GetBookReadingLock(It.IsAny<int?>(), It.IsAny<int>())).Returns(UsedBookReadingLockData);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(2);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Locked, actual);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Add(It.IsAny<BookReadingLock>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetBookLockStatus" method to delete last used record and add new lock.
        /// Expectation: It should return success status.
        /// </summary>
        [TestMethod]
        public void GetBookLockStatusWithDeleteLastUsedBookAndAddNewRecordTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookReadingLockRepository.Setup(x => x.GetBookUnlockTime(It.IsAny<int?>(), It.IsAny<int>())).Returns((DateTime?)null);
            _mockBookReadingLockRepository.Setup(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>())).Returns(false);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookCount(It.IsAny<int?>(), It.IsAny<int>())).Returns(5);
            _mockBookReadingLockRepository.Setup(x => x.GetBookReadingLock(It.IsAny<int?>(), It.IsAny<int>())).Returns(UnUsedBookReadingLockData);
            _mockBookReadingLockRepository.Setup(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()));
            _mockBookReadingLockRepository.Setup(x => x.Add(It.IsAny<BookReadingLock>()));
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(5);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(LockedBookLockData);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Success, actual);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.AtLeastOnce);
            _mockBookReadingLockRepository.Verify(x => x.Add(It.IsAny<BookReadingLock>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GetBookLockStatus" method to add book reading lock with unlock time.
        /// Expectation: It should return terminate status.
        /// </summary>
        [TestMethod]
        public void GetBookLockStatusForUnlockUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(1);
            _mockBookReadingLockRepository.Setup(x => x.GetBookUnlockTime(It.IsAny<int?>(), It.IsAny<int>())).Returns(DateTime.Now);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookLockStatus("Het Nederlands strafprocesrecht DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Terminate, actual);
            _mockBookReadingLockRepository.Verify(x => x.GetBookReadingLock(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.IsBookLockExist(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Add(It.IsAny<BookReadingLock>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.GetLockedBookCount(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Update" method to update the book reading lock data with unlock time.
        /// Expectation: It should return terminate.
        /// </summary>
        [TestMethod]
        public void UpdateForUnlockUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(3);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookReadingunlockData);
            var bookReadingLock = new Model.BusinessModel.Documents.BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 1
            };
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });


            //Act
            var actual = _target.Update(bookReadingLock);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Terminate, actual);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Update" method When remove duplicate data of book reading lock in database.
        /// Expectation: It should return success.
        /// </summary>
        [TestMethod]
        public void UpdateWhenDuplicationBookReadingLockDataTest()
        {
            //Arrange
            var bookReadingLock = new Model.BusinessModel.Documents.BookReadingLock
            {
                Source = "Het Nederlands strafprocesrecht DIGIBIEB",
                UserId = 2
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseBySource(It.IsAny<int?>(), It.IsAny<int>())).Returns(3);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookLockData(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DuplicateBookReadingLockData);
            _mockBookReadingLockRepository.Setup(x => x.GetBookReadingLocks(It.IsAny<int?>(), It.IsAny<int>())).Returns(DuplicateBookReadingLockData);
            _mockBookReadingLockRepository.Setup(x => x.RemoveDuplicateData(It.IsAny<int?>(), It.IsAny<int>())).Verifiable();
            _mockBookReadingLockRepository.Setup(x => x.Update(It.IsAny<int?>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(bookReadingLock);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookStatus.Success, actual);
            _mockBookReadingLockRepository.Verify(x => x.RemoveDuplicateData(It.IsAny<int?>(), It.IsAny<int>()), Times.Once);
            _mockBookReadingLockRepository.Verify(x => x.Update(It.IsAny<int?>(), It.IsAny<int>()), Times.Once);
            _mockBookReadingLockRepository.Verify(x => x.Delete(It.IsAny<int?>(), It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static AppUserDTO UserData => new AppUserDTO { CompID = 526 };

        /// <summary>
        /// Gets the used book reading lock data.
        /// </summary>
        /// <value>
        /// The used book reading lock data.
        /// </value>
        private static BookReadingLock UsedBookReadingLockData => new BookReadingLock { LastVisitedDate = DateTime.Now.AddMinutes(-10) };

        /// <summary>
        /// Gets the un used book reading lock data.
        /// </summary>
        /// <value>
        /// The un used book reading lock data.
        /// </value>
        private static BookReadingLock UnUsedBookReadingLockData => new BookReadingLock { LastVisitedDate = DateTime.Now.AddMinutes(-20) };

        /// <summary>
        /// Gets the book reading lock data.
        /// </summary>
        /// <value>
        /// The book reading lock data.
        /// </value>
        private static ICollection<BookReadingLock> BookReadingLockData => new List<BookReadingLock>
        {
            new BookReadingLock {UserId = 1, UnlockTime = null},
            new BookReadingLock {UserId = 2, UnlockTime = null},
            new BookReadingLock {UserId = 2, UnlockTime = null}
        };

        /// <summary>
        /// Gets the top book reading lock data.
        /// </summary>
        /// <value>
        /// The top book reading lock data.
        /// </value>
        private static ICollection<BookReadingLock> TopBookReadingLockData => new List<BookReadingLock>
        {
            new BookReadingLock {UserId = 1, UnlockTime = null},
            new BookReadingLock {UserId = 2, UnlockTime = null}
        };

        /// <summary>
        /// Gets the locked book lock data.
        /// </summary>
        /// <value>
        /// The locked book lock data.
        /// </value>
        private static ICollection<BookReadingLock> LockedBookLockData => new List<BookReadingLock>
        {
            new BookReadingLock {UserId = 1,UnlockTime = DateTime.Now}
        };

        /// <summary>
        /// Gets the book readingunlock data.
        /// </summary>
        /// <value>
        /// The book readingunlock data.
        /// </value>
        private static ICollection<BookReadingLock> BookReadingunlockData => new List<BookReadingLock>
        {
            new BookReadingLock {UserId = 1, UnlockTime = DateTime.Now},
            new BookReadingLock {UserId = 2, UnlockTime = null},
            new BookReadingLock {UserId = 2, UnlockTime = null}
        };

        /// <summary>
        /// Gets the duplicate book reading lock data.
        /// </summary>
        /// <value>
        /// The duplicate book reading lock data.
        /// </value>
        private static ICollection<BookReadingLock> DuplicateBookReadingLockData => new List<BookReadingLock>
        {
            new BookReadingLock {UserId = 1, UnlockTime = null},
            new BookReadingLock {UserId = 2, UnlockTime =  DateTime.Now},
            new BookReadingLock {UserId = 2, UnlockTime =  DateTime.Now}
        };

        #endregion
    }
}
