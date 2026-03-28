using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.Controllers.Library;
using LI.Web.Areas.Administrator.Models.Library;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Digibieb;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using BookLicense = LI.Web.Areas.Administrator.Models.Library.BookLicense;
using ContentType = LI.Core.Common.Constants.ContentType;
using DigibiebPublisherBooksProviderRequest = LI.Model.BusinessModel.Digibieb.DigibiebPublisherBooksProviderRequest;
using LibraryCredit = LI.Model.BusinessModel.Digibieb.LibraryCredit;

namespace LI.Web.Test.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Digibieb controller test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class LibraryControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private LibraryController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new LibraryController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                DigibiebManagementServiceProxy = MockDigibiebManagementServiceProxy,
                LibraryBookManagementServiceProxy = MockLibraryBookManagementServiceProxy,
                LibraryBookContentXmlGenerator = MockLibraryBookContentXmlGenerator,
                WebDavRequestHandler = MockWebDavRequestHandler,
                DirectoryWrapper = MockDirectoryWrapper,
                FileWrapper = MockFileWrapper,
                LibraryAlertExecuteManagerServiceProxy = MockLibraryAlertExecuteManagerServiceProxy
            };
            InitializeController(_target);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
            _target.Dispose();
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test "LoadReleaseBookUserLock" method with Li-admin role to load release book user lock lightbox.
        /// Expectation: Result should return lightbox with user-data.
        /// </summary>
        [TestMethod]
        public void LoadReleaseBookUserLockTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDigibiebManagementServiceProxy.Expect(x => x.GetUsersOfLockedBook(12345, 1)).Return(Users).IgnoreArguments();

            // Act
            var actual = _target.LoadReleaseBookUserLock(12345, 1) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ReleaseBookUserLockViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(1, viewModel.CompanyId);
            Assert.AreEqual(12345, viewModel.SourceId);
            Assert.IsNotNull(viewModel.AppUsers);
            Assert.AreEqual(2, viewModel.AppUsers.Count);
            Assert.AreEqual(1, viewModel.AppUsers.ElementAt(0).UserId);
            Assert.AreEqual("harshad@gtl.com", viewModel.AppUsers.ElementAt(0).Email);
            Assert.AreEqual(2, viewModel.AppUsers.ElementAt(1).UserId);
            Assert.AreEqual("rathod@gtl.com", viewModel.AppUsers.ElementAt(1).Email);
        }

        /// <summary>
        /// Scenario: Test "LoadReleaseBookUserLock" method with digibieb shop-admin role to load release book user lock lightbox.
        /// Expectation: Result should return lighbox with user-data.
        /// </summary>
        [TestMethod]
        public void LoadReleaseBookUserLockForDigibiebShopAdministratorTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator, UserRole.DigibiebShopAdministrator });
            SessionManager.CompanyId = 2;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetUsersOfLockedBook(12345, 1)).Return(Users).IgnoreArguments();

            // Act
            var actual = _target.LoadReleaseBookUserLock(12345, null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ReleaseBookUserLockViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(2, viewModel.CompanyId);
            Assert.AreEqual(12345, viewModel.SourceId);
            Assert.IsNotNull(viewModel.AppUsers);
            Assert.AreEqual(2, viewModel.AppUsers.Count);
            Assert.AreEqual(1, viewModel.AppUsers.ElementAt(0).UserId);
            Assert.AreEqual("harshad@gtl.com", viewModel.AppUsers.ElementAt(0).Email);
            Assert.AreEqual(2, viewModel.AppUsers.ElementAt(1).UserId);
            Assert.AreEqual("rathod@gtl.com", viewModel.AppUsers.ElementAt(1).Email);
        }

        /// <summary>
        /// Scenario: Test "LoadReleaseBookUserLock" method with digibieb shop-admin role to load release book user lock lightbox.
        /// Expectation:  Result should be bad request.
        /// </summary>
        [TestMethod]
        public void LoadReleaseBookUserLockWithNullSourceTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator, UserRole.DigibiebShopAdministrator });
            SessionManager.CompanyId = 2;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetUsersOfLockedBook(12345, 1)).Return(Users).IgnoreArguments();

            // Act
            var actual = _target.LoadReleaseBookUserLock(null, null) as PartialViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ReleaseBookLock" method to release book reading lock.
        /// Expectation:  Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void ReleaseBookLockTest()
        {
            //Arrange
            var releaseBookUserLock = new ReleaseBookUserLock()
            {
                SourceId = 12345,
                CompanyId = 1
            };
            releaseBookUserLock.UserIds.AddRange(new List<int> { 1, 2 });
            SessionManager.CompanyId = 1;
            MockDigibiebManagementServiceProxy.Expect(x => x.ReleaseLock(releaseBookUserLock)).IgnoreArguments();

            // Act
            var actual = _target.ReleaseBookLock(releaseBookUserLock.UserIds, releaseBookUserLock.SourceId, releaseBookUserLock.CompanyId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test "ReleaseBookLock" method to release book reading lock when applied null source.
        /// Expectation:  Result should not be null and return fail status.
        /// </summary>
        [TestMethod]
        public void ReleaseBookLockWithNullUserIdTest()
        {
            //Arrange
            var releaseBookUserLock = new ReleaseBookUserLock()
            {
                Source = "De agentuurovereenkomst - druk: CA16",
                CompanyId = 1
            };
            releaseBookUserLock.UserIds.AddRange(new List<int> { 1, 2 });
            MockDigibiebManagementServiceProxy.Expect(x => x.ReleaseLock(releaseBookUserLock)).IgnoreArguments();

            // Act
            var actual = _target.ReleaseBookLock(null, null, 1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test Index action for specific company.
        /// Expectation: Retrieving company list.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const int companyId = 615;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies()).Return(CompanyDataList);
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as DigibiebBooklistViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.IsBookshopAdmin, "Expected li admin");
        }

        /// <summary>
        /// Scenario: Test Index action for specific company.
        /// Expectation: Retrieving all publisher details.
        /// </summary>
        [TestMethod]
        public void IndexShopAdminTest()
        {
            //Arrange
            const int companyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.CompanyId = 1;
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as DigibiebBooklistViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(true, model.IsBookshopAdmin, "Expected book shop admin");
            Assert.AreEqual(1, model.CompanyId, "Company id should be same");
            Assert.AreEqual("Test-Company", model.CompanyName, "Company name should be same");

        }

        /// <summary>
        /// Scenario: Test method for verifying retrieval of book list 
        /// Expectation: Expected response should be same and contain book list item.
        ///</summary>
        [TestMethod]
        public void GetBooksTest()
        {
            //Arrange
            var request = new LibraryBooklistRequest
            {
                StartOffset = 0,
                CompanyId = 1
            };
            request.NavigationRequest.AddRange(new List<LibraryNavigationRequest>
            {
                new LibraryNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Legal Intelligence"}
            });
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var response = new DigibiebBooklistResponse
            {
                TotalNonBuyableBook = 3,
                TotalAnnualPackageBook = 2,
                TotalAllInBook = 5,
                TotalCollectionAccessBook = 1
            };
            response.Books.AddRange(DigibiebBookItems);
            var requestData = Mapper.Map<LibraryBooklistRequest, DigibiebBookListRequest>(request);
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBooks(requestData)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetBooks(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as DigibiebBooklistViewModel;
            Assert.IsNotNull(jsonData);
            var books = jsonData.Books as List<DigibiebBook>;
            Assert.IsNotNull(books);
            Assert.AreEqual(3, books.Count, "Book list count is not equal");
            Assert.AreEqual(3959, books[0].AccessCodeId, "AccessCodeId is not equal");
            Assert.AreEqual("Dividendbelasting - druk: 26", books[0].Title, "Title is not equal");
            Assert.AreEqual("9789013123784", books[0].Isbn, "Isbn is not equal");
            Assert.AreEqual("Kluwer", books[0].Publisher, "Publisher is not equal");
            Assert.AreEqual(1, books[0].License, "License is not equal");
            Assert.AreEqual(BookStatus.Open, books[0].LockStatus, "License is not equal");
            Assert.AreEqual(2, jsonData.TotalAnnualPackageBook);
            Assert.AreEqual(5, jsonData.TotalAllInBook);
            Assert.AreEqual(1, jsonData.TotalCollectionAccessBook);
        }

        /// <summary>
        /// Scenario: Test method for verifying retrieval of book list  
        /// Expectation: Expected response should be same and contain book list item.
        ///</summary>
        [TestMethod]
        public void GetBooksShopOwnerTest()
        {
            //Arrange
            var request = new LibraryBooklistRequest
            {
                StartOffset = 0
            };
            var response = new DigibiebBooklistResponse
            {
                TotalNonBuyableBook = 3,
                TotalAnnualPackageBook = 2
            };
            response.Books.AddRange(DigibiebBookItems);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.CompanyId = 1;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBooks(Mapper.Map<LibraryBooklistRequest, DigibiebBookListRequest>(request))).IgnoreArguments().Return(response);


            //Act
            var actual = _target.GetBooks(request) as JsonResult;

            //Assert

            Assert.IsNotNull(actual);
            var jsonData = actual.Data as DigibiebBooklistViewModel;
            Assert.IsNotNull(jsonData);
            var books = jsonData.Books as List<DigibiebBook>;
            Assert.IsNotNull(books);
            Assert.AreEqual(3, books.Count, "Book list count is not equal");
            Assert.AreEqual(3959, books[0].AccessCodeId, "AccessCodeId is not equal");
            Assert.AreEqual("Dividendbelasting - druk: 26", books[0].Title, "Title is not equal");
            Assert.AreEqual("9789013123784", books[0].Isbn, "Isbn is not equal");
            Assert.AreEqual("Kluwer", books[0].Publisher, "Publisher is not equal");
            Assert.AreEqual(1, books[0].License, "License is not equal");
            Assert.AreEqual(BookStatus.Open, books[0].LockStatus, "License is not equal");
            Assert.AreEqual(2, jsonData.TotalAnnualPackageBook);
        }

        /// <summary>
        /// Scenario: Test method for verifying null test 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void GetBooksNullTest()
        {
            //Act
            var actual = _target.GetBooks(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as DigibiebBooklistViewModel;
            Assert.IsNotNull(jsonData);
        }

        /// <summary>
        /// Scenario: Test method for verifying null test 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void GetBuyableBooksNullTest()
        {
            //Act
            var actual = _target.GetBuyableBooks(null);

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as DigibiebBookshopViewModel;
            Assert.IsNotNull(jsonData);
            Assert.IsNotNull(jsonData.Books);
        }

        /// <summary>
        /// Scenario: Test Export method.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var request = new LibraryBooklistRequest
            {
                StartOffset = 0
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            var bytes = new byte[] { 1, 2, 3 };
            MockDigibiebManagementServiceProxy.Expect(x => x.Export(Mapper.Map<LibraryBooklistRequest, DigibiebBookListRequest>(request))).Return(bytes).IgnoreArguments();

            //Act
            var actual = _target.Export(request) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        /// <summary>
        /// Scenario: Test method for verifying authorize access test 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void PublisherAuthorizeAccessTest()
        {
            //Arrange
            var request = new Web.Areas.Administrator.Models.Library.DigibiebPublisherBooksProviderRequest
            {
                SearchText = "recht",
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"}
            });

            //Act
            var actual = _target.LoadPublisher(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Export null method.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void ExportNullTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test remove access code method.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void RemoveAccessCodesNullTest()
        {
            //Act
            var actual = _target.RemoveAccessCodes(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as DigibiebBooklistViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Books);
        }

        /// <summary>
        /// Scenario: Test remove access code method.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void RemoveAccessCodesTest()
        {
            //Arrange
            var request = new LibraryAccessCodeRemoveRequest();
            request.AccessCodes.AddRange(CompanyAccessModel);
            request.BookPurchase.AddRange(BookPurchase);
            MockDigibiebManagementServiceProxy.Expect(x => x.RemoveAccessCodes(Mapper.Map<LibraryAccessCodeRemoveRequest, RemoveDigibiebAccessCodeRequest>(request))).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.RemoveAccessCodes(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as DigibiebBooklistViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminAccessRightRemovalMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test remove access code method.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void RemoveAccessCodesNoAccessTest()
        {
            //Arrange
            var request = new LibraryAccessCodeRemoveRequest();
            request.AccessCodes.AddRange(CompanyAccessModel);
            MockDigibiebManagementServiceProxy.Expect(x => x.RemoveAccessCodes(Mapper.Map<LibraryAccessCodeRemoveRequest, RemoveDigibiebAccessCodeRequest>(request))).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.RemoveAccessCodes(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test order action for specific company.
        /// Expectation: Expected model should not be null.
        /// </summary>
        [TestMethod]
        public void OrderTest()
        {
            //Arrange
            var request = new Web.Areas.Administrator.Models.DigibiebBookshopRequest
            {
                SearchText = "recht",
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "publisher:kluwer", "law_area:Bank- en effectenrecht"
            });

            //Act
            var actual = _target.Order(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as DigibiebBookshopViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.NavigationFilter);
            Assert.AreEqual(2, model.NavigationFilter.Count);
            Assert.IsNotNull(model.SearchText);
            Assert.AreEqual(LibrarySortOrder.PublicationDateDesc, model.Sort);
        }

        /// <summary>
        /// Scenario: Test get buyable book list action for specific company.
        /// Expectation: Retrieving company buyable book list.
        /// </summary>
        [TestMethod]
        public void GetBuyableBooksTest()
        {
            //Arrange
            var request = new Web.Areas.Administrator.Models.DigibiebBookshopRequest
            {
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateAsc
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "publisher:kluwer"
            });
            DigibiebBookshopRequest libraryBookRequest = new DigibiebBookshopRequest { CompanyId = 1, IsbnIssn = request.IsbnIssn, StartOffset = request.StartOffset, SearchText = request.SearchText };
            var response = new DigibiebBookshopResponse
            {
                Status = LibraryBookResponseStatus.Success
            };
            response.Books.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {License = 5, AccessCodeId = 1, Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013123784", IsBookPurchased = false, Price = new decimal(75.25), Publisher = "Kluwer"}
            });
            response.CompanyName = "Test-Company";
            response.SubSites.AddRange(new List<int> { 1, 2, 3 });
            response.TotalCount = 1;
            response.NavigationGroup.Add(new DigibiebNavigationGroup { DisplayText = TextResources.AdministratorDigibiebBook });
            response.NavigationGroup.ElementAt(0).NavigationItems.Add(new DigibiebNavigationItem { DisplayText = TextResources.AdminDigibiebTotalBook, Count = 1, NavigationType = string.Empty });
            response.NavigationGroup.Add(new DigibiebNavigationGroup { DisplayText = TextResources.Publisher });
            response.NavigationGroup.Last().NavigationItems.Add(new DigibiebNavigationItem { Count = 1, DisplayText = "Kluwer", Value = "Kluwer" });
            response.NavigationGroup.Add(new DigibiebNavigationGroup { DisplayText = TextResources.LawArea });
            response.NavigationGroup.Last().NavigationItems.Add(new DigibiebNavigationItem { Count = 3, DisplayText = "Algemeen", Value = "Algemeen" });
            response.LibraryCredits.AddRange(new List<LibraryCredit> { new LibraryCredit { Publisher = "Kluwer", Amount = new decimal(100.50) }, new LibraryCredit { Publisher = "SDU", Amount = new decimal(100.00) } });
            SessionManager.CompanyId = 615;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBuyableBooks(libraryBookRequest)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetBuyableBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as DigibiebBookshopViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Books);
            Assert.IsNotNull(model.NavigationGroup);
            Assert.AreEqual(3, model.NavigationGroup.Count, "Navigation group count is not same");
            Assert.AreEqual(1, model.Books.Count, "Book count is not same");
            Assert.AreEqual(new decimal(75.25), model.Books.ElementAt(0).Price, "Price is not same");
            Assert.AreEqual("Kluwer", model.Books.ElementAt(0).Publisher, "Publisher is not same");
            Assert.AreEqual("Marres, O.C.R.", model.Books.ElementAt(0).Author, "Author is not same");
            Assert.AreEqual("Dividendbelasting - druk: 26", model.Books.ElementAt(0).Source, "Source is not same");
            Assert.AreEqual(1, model.Books.ElementAt(0).AccessCodeId, "Access code id is not same");
            Assert.AreEqual(5, model.Books.ElementAt(0).License, "License is not same");
            Assert.IsNotNull(model.LibraryCredits);
            Assert.AreEqual("Kluwer", model.LibraryCredits.ElementAt(0).Publisher);
            Assert.AreEqual("100,50", model.LibraryCredits.ElementAt(0).Amount);
            Assert.AreEqual("SDU", model.LibraryCredits.ElementAt(1).Publisher);
            Assert.AreEqual("100,00", model.LibraryCredits.ElementAt(1).Amount);
            Assert.AreEqual(LibrarySortOrder.PublicationDateAsc, model.Sort);
        }

        /// <summary>
        /// Scenario: Test purchase a new  book by company admin  
        /// Expectation: Retrieving company buyable book list and new navigation data.
        /// </summary>
        [TestMethod]
        public void SaveOrderTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            var requestData = new LibraryAccessRightRequestViewModel
            {
                AccessCodeIds = new List<int> { 3957 },
                BookAccess = new List<DigibiebBookAccess>
                {
                    new DigibiebBookAccess {AccessCodeId = 3957, License = 2, Reference = "Ref-1", Publisher = "Kluwer", Title = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}
                },
                BookLicenses = new List<BookLicense>()
            };
            requestData.BookLicenses.Add(new BookLicense { License = 5, Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1" });
            var saveCompanyAccessRightRequest = new SaveCompanyAccessRightRequest();
            foreach (var item in SaveCompanyAccess)
            {
                var book = new CompanyAccessCode
                {
                    CompanyId = 615,
                    Id = item.Id,
                    SubSiteId = item.SubSiteId,
                    HasAccessToAll = true,
                    PublisherName = item.PublisherName,
                    PublicationTitleName = item.PublicationTitleName
                };
                saveCompanyAccessRightRequest.AccessCodes.Add(book);
            }
            MockDigibiebManagementServiceProxy.Expect(x => x.Extend(saveCompanyAccessRightRequest)).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Extend(requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as DigibiebBookshopViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminDigibiebSaveOrderMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method is verifying a new book purchasing by company admin  
        /// Expectation: After purchasing user can see a buyable book list with changed navigation data.
        /// </summary>
        [TestMethod]
        public void ExtendTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            var requestData = new LibraryAccessRightRequestViewModel
            {
                AccessCodeIds = new List<int> { 3957 },
                BookAccess = new List<DigibiebBookAccess>
                {
                    new DigibiebBookAccess {AccessCodeId = 3957, License = 2, Reference = "Ref-1", Publisher = "Kluwer", Title = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}
                },
                BookLicenses = new List<BookLicense>(),
                CompanyAccessCodes = new List<Web.Areas.Administrator.Models.CompanyAccessCode>()
            };
            requestData.BookLicenses.Add(new BookLicense { License = 5, Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1" });
            requestData.CompanyAccessCodes.Add(new Web.Areas.Administrator.Models.CompanyAccessCode()
            {
                Id = 3957,
                License = 2,
                PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",
                PublisherName = "Kluwer",
                SubSiteId = 1
            });
            var saveCompanyAccessRightRequest = new SaveCompanyAccessRightRequest();
            foreach (var item in SaveCompanyAccess)
            {
                var book = new CompanyAccessCode
                {
                    CompanyId = 615,
                    Id = item.Id,
                    SubSiteId = item.SubSiteId,
                    HasAccessToAll = true,
                    PublisherName = item.PublisherName,
                    PublicationTitleName = item.PublicationTitleName
                };
                saveCompanyAccessRightRequest.AccessCodes.Add(book);
            }
            MockDigibiebManagementServiceProxy.Expect(x => x.Extend(saveCompanyAccessRightRequest)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.Extend(requestData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method is verifying extend null method. 
        /// Expectation: DigibiebBookshopViewModel response is return.
        /// </summary>
        [TestMethod]
        public void ExtendNullTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });

            //Act
            var actual = _target.Extend(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Data as DigibiebBookshopViewModel;
            Assert.IsNotNull(data);
        }

        /// <summary>
        /// Scenario: Test method is verifying a license quantity 
        /// Expectation: End user will see a invalid license value message.
        /// </summary>
        [TestMethod]
        public void BookLicenseTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            var requestData = new LibraryAccessRightRequestViewModel
            {
                AccessCodeIds = new List<int> { 3957 },
                BookAccess = new List<DigibiebBookAccess>
                {
                    new DigibiebBookAccess {AccessCodeId = 3957, License = 2, Reference = "Ref-1", Publisher = "Kluwer", Title = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}
                },
                BookLicenses = new List<BookLicense>()
            };
            requestData.BookLicenses.Add(new BookLicense { License = 5, Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1" });
            var saveCompanyAccessRightRequest = new SaveCompanyAccessRightRequest();
            foreach (var item in SaveCompanyAccess)
            {
                var book = new CompanyAccessCode
                {
                    CompanyId = 615,
                    Id = item.Id,
                    SubSiteId = item.SubSiteId,
                    HasAccessToAll = true,
                    PublisherName = item.PublisherName,
                    PublicationTitleName = item.PublicationTitleName
                };
                saveCompanyAccessRightRequest.AccessCodes.Add(book);
            }
            MockDigibiebManagementServiceProxy.Expect(x => x.Extend(saveCompanyAccessRightRequest)).Return(ResponseStatus.InvalidLicense).IgnoreArguments();

            var actual = _target.Extend(requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as DigibiebBookshopViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.InvalidLicense, model.Status, "Message status is not same");
        }

        /// <summary>
        /// Scenario: Test method is verified date filter
        /// Expectation: Retrieving company buyable book list.
        /// </summary>
        [TestMethod]
        public void GetBooksDateFiltersTest()
        {
            var request = new LibraryBooklistRequest
            {
                StartOffset = 0,
                CompanyId = 2
            };
            request.NavigationRequest.AddRange(new List<LibraryNavigationRequest>
            {
                new LibraryNavigationRequest {Type = DigibiebShopFilterType.PurchasedBooks, Value = string.Empty},
                new LibraryNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Legal Intelligence"}
            });
            var response = new DigibiebBooklistResponse
            {
                TotalBuyableBook = 3
            };
            var digibiebBookItems = new List<DigibiebBook>
            {
                new DigibiebBook {AccessCodeId = 3959, Title = "Dividendbelasting - druk: 26", Isbn = "9789013123784", Publisher = "Kluwer", License = 1, LockStatus = BookStatus.Open, Price = new decimal(25.50), PurchasedDate = new DateTime(2018, 10, 01)},
                new DigibiebBook {AccessCodeId = 3962, Title = "Verbintenissenrecht algemeen - druk: onbekend", Isbn = "9789013141542", Publisher = "Kluwer", License = 2, LockStatus = BookStatus.Open, Price = new decimal(75.50), PurchasedDate = new DateTime(2018, 10, 20)},
                new DigibiebBook {AccessCodeId = 3963, Title = "Horeca Memo 2018 - druk: onbekend", Isbn = "9789013142181", Publisher = "Kluwer", License = 3, LockStatus = BookStatus.Open, Price = new decimal(125.50), PurchasedDate = new DateTime(2018, 10, 25)}
            };
            response.Books.AddRange(digibiebBookItems);
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBooks(Mapper.Map<LibraryBooklistRequest, DigibiebBookListRequest>(request))).IgnoreArguments().Return(response);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetBooks(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as DigibiebBooklistViewModel;
            Assert.IsNotNull(jsonData);
            var books = jsonData.Books as List<DigibiebBook>;
            Assert.IsNotNull(books);
            Assert.AreEqual(3, books.Count, "Book list count is not equal");
            Assert.AreEqual(3959, books[0].AccessCodeId, "AccessCodeId is not equal");
            Assert.AreEqual("Dividendbelasting - druk: 26", books[0].Title, "Title is not equal");
            Assert.AreEqual("9789013123784", books[0].Isbn, "Isbn is not equal");
            Assert.AreEqual("Kluwer", books[0].Publisher, "Publisher is not equal");
            Assert.AreEqual(1, books[0].License, "License is not equal");
            Assert.AreEqual(BookStatus.Open, books[0].LockStatus, "License is not equal");
            Assert.AreEqual(new DateTime(2018, 10, 01), books[0].PurchasedDate, "Purchase date is not equal");
            Assert.AreEqual(new DateTime(2018, 10, 20), books[1].PurchasedDate, "Purchase date is not equal");
            Assert.AreEqual(new DateTime(2018, 10, 25), books[2].PurchasedDate, "Purchase date is not equal");
        }

        /// <summary>
        /// Scenario: Test book transaction history.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void TransactionHistoryTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.LoadBookTransactionHistory(null, 1) as HttpStatusCodeResult;


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "LoadBookTransactionHistory" method with shop admin role to load book transaction lightbox.
        /// Expectation: Result should return lightbox with book transaction history.
        /// </summary>
        [TestMethod]
        public void LoadBookTransactionHistoryTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });

            // Act
            var actual = _target.LoadBookTransactionHistory(1234, 1) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as LibraryBookTransactionHistoryRequest;
            Assert.IsNotNull(viewModel);
        }

        /// <summary>
        /// Scenario: Test publisher action for specific company.
        /// Expectation: Expected model should not be null.
        /// </summary>
        [TestMethod]
        public void PublisherTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = true;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.PublisherShopAdministrator });
            var request = new Web.Areas.Administrator.Models.Library.DigibiebPublisherBooksProviderRequest
            {
                SearchText = "recht",
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"}
            });

            //Act
            var actual = _target.LoadPublisher(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as DigibiebPublisherBooksProviderViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.NavigationFilter);
            Assert.AreEqual(1, model.NavigationFilter.Count);
            Assert.IsNotNull(model.SearchText);
        }

        /// <summary>
        /// Scenario: Test publisher action for specific company.
        /// Expectation: Expected model should not be null.
        /// </summary>
        [TestMethod]
        public void GetPublisherBooksTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new Web.Areas.Administrator.Models.Library.DigibiebPublisherBooksProviderRequest
            {
                SearchText = "Dividendbelasting",
                PageNumber = 1,
                CompanyId = 2
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"}
            });
            var serviceRequest = new DigibiebPublisherBooksProviderRequest
            {
                PageNumber = request.PageNumber,
                SearchText = request.SearchText,
                CompanyAdminId = 1
            };
            serviceRequest.NavigationFilters.AddRange(request.NavigationFilters);
            var response = new DigibiebPublisherBooksProviderResponse();
            response.Books.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {Title = "Dividendbelasting - druk: 26", License = 1, Price = new decimal(75.50), CompanyName = "Company-X"}
            });
            response.CompanyName = "Kluwer";
            response.TotalCount = 1;
            response.TotalAllInBook = 1;
            response.TotalBuyableBook = 1;
            response.NavigationGroups.Add(new DigibiebNavigationGroup { DisplayText = TextResources.AdministratorDigibiebBook });
            response.NavigationGroups.ElementAt(0).NavigationItems.Add(new DigibiebNavigationItem { DisplayText = TextResources.AdminDigibiebPurchased, Count = 1, NavigationType = string.Empty });
            response.NavigationGroups.ElementAt(0).NavigationItems.Add(new DigibiebNavigationItem { DisplayText = TextResources.AdminDigibiebAllIn, Count = 1, NavigationType = string.Empty });
            response.NavigationGroups.Add(new DigibiebNavigationGroup { DisplayText = TextResources.Customer });
            MockDigibiebManagementServiceProxy.Expect(x => x.GetPublisherBooks(serviceRequest)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.GetPublisherBooks(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as DigibiebPublisherBooksProviderViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.TotalCount);
            Assert.AreEqual(1, model.Books.Count);
            Assert.AreEqual(1, model.TotalAllInBook);
            Assert.AreEqual(1, model.TotalBuyableBook);
            Assert.AreEqual(2, model.NavigationGroups.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying null test 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void GetPublisherNullTest()
        {
            //Act
            var actual = _target.LoadPublisher(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as DigibiebPublisherBooksProviderViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(0, model.Books.Count);
            Assert.AreEqual(0, model.NavigationGroups.Count);
            Assert.AreEqual(0, model.TotalCount);
        }

        /// <summary>
        /// Scenario: Test method for verifying null test 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void GetPublisherBooksNullTest()
        {
            //Act
            var actual = _target.GetPublisherBooks(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as DigibiebPublisherBooksProviderViewModel;
            Assert.IsNotNull(jsonData);
            Assert.IsNotNull(jsonData.Books);
        }

        /// <summary>
        /// Scenario: Test method for verifying null test 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void GetPublisherBooksNullResponseTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new Web.Areas.Administrator.Models.Library.DigibiebPublisherBooksProviderRequest
            {
                SearchText = "Dividendbelasting",
                PageNumber = 1,
                CompanyId = 2
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"}
            });
            var serviceRequest = new DigibiebPublisherBooksProviderRequest
            {
                PageNumber = request.PageNumber,
                SearchText = request.SearchText,
                CompanyAdminId = 1
            };
            serviceRequest.NavigationFilters.AddRange(request.NavigationFilters);
            MockDigibiebManagementServiceProxy.Expect(x => x.GetPublisherBooks(serviceRequest)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetPublisherBooks(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as DigibiebPublisherBooksProviderViewModel;
            Assert.IsNotNull(jsonData);
            Assert.IsNotNull(jsonData.Books);
            Assert.AreEqual(0, jsonData.TotalCount);
            Assert.AreEqual(0, jsonData.Books.Count);
        }

        /// <summary>
        /// Scenario: Test Export method.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void ExportPublisherBooksTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = new Web.Areas.Administrator.Models.Library.DigibiebPublisherBooksProviderRequest
            {
                SearchText = "Dividendbelasting",
                PageNumber = 1,
                CompanyId = 2
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"}
            });
            var serviceRequest = new DigibiebPublisherBooksProviderRequest
            {
                PageNumber = request.PageNumber,
                SearchText = request.SearchText,
                CompanyAdminId = 1
            };
            serviceRequest.NavigationFilters.AddRange(request.NavigationFilters);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            var bytes = new byte[] { 1, 2, 3 };
            MockDigibiebManagementServiceProxy.Expect(x => x.ExportPublisherBooks(serviceRequest)).Return(bytes).IgnoreArguments();

            //Act
            var actual = _target.ExportPublisherBooks(request) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        /// <summary>
        /// Scenario: Test export publisher books null method.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void ExportPublisherBooksNullTest()
        {
            //Act
            var actual = _target.ExportPublisherBooks(null);

            //Assert
            Assert.IsNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test book transaction history.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void LoadBookTransactionHistoryForPublisherTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.UserId = 1;
            var request = new LibraryBookTransactionHistoryRequest()
            {
                NavigationFilters = new List<string>
                {
                    "Company:Company-X@@Publisher:Kluwer@@Source:Source-x"
                }
            };

            //Act
            var actual = _target.LoadBookTransactionHistoryForPublisher(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as LibraryBookTransactionHistoryRequest;
            Assert.IsNotNull(viewModel);
        }

        /// <summary>
        /// Scenario: Test book transaction history.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void BookTransactionHistoryForPublisherNullTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.UserId = 1;

            //Act
            var actual = _target.LoadBookTransactionHistoryForPublisher(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "LoadBookTransactionHistory" method with shop admin role to load book transaction lightbox.
        /// Expectation: Result should return lightbox with book transaction history.
        /// </summary>
        [TestMethod]
        public void GetBookTransactionHistoryTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBookTransactionHistory(1234, 1, 0, 50)).Return(BookTransactionsHistory).IgnoreArguments();

            // Act
            var actual = _target.GetBookTransactionHistory(1234, 1, 0) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test "LoadBookTransactionHistory" method with shop admin role to load book transaction lightbox.
        /// Expectation: Result should return lightbox with book transaction history.
        /// </summary>
        [TestMethod]
        public void GetBookTransactionHistoryNullTest()
        {
            // Act
            var actual = _target.GetBookTransactionHistory(null, 0, 0) as JsonResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test book transaction history.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetBookTransactionHistoryForPublisherTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.UserId = 1;
            var request = new LibraryBookTransactionHistoryRequest()
            {
                NavigationFilters = new List<string>
                {
                    "Company:Company-X@@Publisher:Kluwer@@Source:Source-x"
                }
            };
            var serviceRequest = new BookTransactionHistoryRequest();
            serviceRequest.NavigationFilters.AddRange(request.NavigationFilters);
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBookTransactionHistoryForPublisher(serviceRequest)).Return(BookTransactionsHistoryForPublisher).IgnoreArguments();

            //Act
            var actual = _target.GetBookTransactionHistoryForPublisher(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test book transaction history.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetBookTransactionHistoryForPublisherRequestNullTest()
        {
            //Act
            var actual = _target.GetBookTransactionHistoryForPublisher(null) as JsonResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test method is verifying Isbn validation in request parameter. 
        /// Expectation: Expected response should be bad request.
        ///</summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void IsbnValidationTest()
        {
            // Arrange
            var request = new Web.Areas.Administrator.Models.DigibiebBookshopRequest();

            //Act
            var actual = _target.LoadExtendLicense(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method is verifying extend license popup functionality 
        /// Expectation: Expected response should contain extend license view model.
        ///</summary>
        [TestMethod]
        public void LoadExtendLicenseTest()
        {
            // Arrange
            var request = new Web.Areas.Administrator.Models.DigibiebBookshopRequest
            {
                IsbnIssn = "9789013127706"
            };

            //Act
            var actual = _target.LoadExtendLicense(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as ExtendLicenseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual("9789013127706", model.Isbn, "Isbn should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying extend license popup functionality 
        /// Expectation: Expected response should contain book information of requested isbn.
        ///</summary>
        [TestMethod]
        public void GetBookTest()
        {
            //Arrange 
            var response = new DigibiebBookshopResponse();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            response.Books.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {IsPublisherCompanyExist = true, License = 5, AccessCodeId = 1, Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013127706", IsBookPurchased = false, Price = new decimal(75.25), Publisher = "Kluwer"}
            });
            response.CompanyName = "Test-Company";
            response.SubSites.AddRange(new List<int> { 1, 2, 3 });
            response.TotalCount = 1;
            response.Status = ResponseStatus.Success;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBook("9789013127706", 1, 1)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetBook("9789013127706", 1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ExtendLicenseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual("9789013127706", model.Book.Isbn, "Isbn should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying unauthorized access  
        /// Expectation: Expected response should contain unauthorized access message.
        ///</summary>
        [TestMethod]
        public void GetBookAccessDeniedTest()
        {
            //Arrange 
            var response = new DigibiebBookshopResponse();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            response.Status = ResponseStatus.NoAccess;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBook("9789013127706", 1, 1)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetBook("9789013127706", null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ExtendLicenseViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type should be same");

        }

        /// <summary>
        /// Scenario: Test method is verifying publisher accessibility   
        /// Expectation: Expected response should contain unauthorized access message.
        ///</summary>
        [TestMethod]
        public void GetBookPublisherAccessDeniedTest()
        {
            //Arrange 
            var response = new DigibiebBookshopResponse();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            response.Books.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {License = 5, AccessCodeId = 1, Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013127706", IsBookPurchased = false, Price = new decimal(75.25), Publisher = "Kluwer"}
            });
            response.CompanyName = "Test-Company";
            response.SubSites.AddRange(new List<int> { 1, 2, 3 });
            response.TotalCount = 1;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBook(string.Empty, 1, 1)).IgnoreArguments().Return(response);
            response.Status = LibraryBookResponseStatus.PublisherEmailNotAvailable;

            //Act
            var actual = _target.GetBook("9789013127706", null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ExtendLicenseViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying access code availability.   
        /// Expectation: Expected response should contain access code not available message.
        ///</summary>
        [TestMethod]
        public void GetBookAccessCodeNotExistTest()
        {
            //Arrange 
            var response = new DigibiebBookshopResponse();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            response.Books.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {License = 5, AccessCodeId = 1, Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013127706", IsBookPurchased = false, Price = new decimal(75.25), Publisher = "Kluwer"}
            });
            response.CompanyName = "Test-Company";
            response.SubSites.AddRange(new List<int> { 1, 2, 3 });
            response.TotalCount = 1;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBook(string.Empty, 1, 1)).IgnoreArguments().Return(response);
            response.Status = LibraryBookResponseStatus.AccessCodeNotAvailable;

            //Act
            var actual = _target.GetBook("9789013127706", null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ExtendLicenseViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying bad request during extend license popup    
        /// Expectation: Expected response should be bad request.
        ///</summary>
        [TestMethod]
        public void GetBookBadRequestTest()
        {
            //Arrange 
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });

            //Act
            var actual = _target.GetBook(string.Empty, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Response status should be same");
        }


        /// <summary>
        /// Scenario: Test method is verifying replay alert result.
        /// Expectation: Expected result contain related book item.
        ///</summary>
        [TestMethod]
        public void ExecuteTest()
        {
            // Arrange
            SessionManager.UserId = 1;

            var request = new Web.Areas.Administrator.Models.DigibiebBookshopRequest()
            {
                ViewId = "93042704-4c5b-45a2-9dc0-6103979a2d44",
                Sort = LibrarySortOrder.SourceTitle,
                StartOffset = 0,
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "publisher:kluwer"
            });
            var response = new DigibiebBookshopResponse();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            response.Books.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {License = 5, AccessCodeId = 1, Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013127706", IsBookPurchased = false, Price = new decimal(75.25), Publisher = "Kluwer"}
            });

            response.SubSites.AddRange(new List<int> { 1, 2, 3 });
            response.TotalCount = 1;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBook("9789013127706", 1, 1)).IgnoreArguments().Return(response);
            response.Status = ResponseStatus.Success;
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                DossierId = 134,
                SubDossierId = 1223,
                UserId = 114754
            };
            MockLibraryAlertExecuteManagerServiceProxy.Expect(x => x.ReplayAlert(searchRequest)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetBuyableBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as DigibiebBookshopViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.TotalCount, "Total book count should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying alert execution mode. 
        /// Expectation: Expected search result contain a book.
        ///</summary>
        [TestMethod]
        public void ExecuteAlertTest()
        {
            // Arrange
            SessionManager.UserId = 1;
            var request = new Web.Areas.Administrator.Models.DigibiebBookshopRequest()
            {
                Sort = LibrarySortOrder.PublicationDateAsc,
                StartOffset = 0,
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent.ToLower(CultureInfo.CurrentCulture)
            };
            var response = new DigibiebBookshopResponse();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            response.Books.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {License = 5, AccessCodeId = 1, Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013127706", IsBookPurchased = false, Price = new decimal(75.25), Publisher = "Kluwer"}
            });
            response.SubSites.AddRange(new List<int> { 1, 2, 3 });
            response.TotalCount = 1;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBook("9789013127706", 1, 1)).IgnoreArguments().Return(response);
            response.Status = ResponseStatus.Success;
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                DossierId = 134,
                SubDossierId = 1223,
                UserId = 114754
            };
            MockLibraryAlertExecuteManagerServiceProxy.Expect(x => x.ExecuteAlert(searchRequest)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetBuyableBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as DigibiebBookshopViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.TotalCount, "Total book count should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying alert execution mode with navigation serach. 
        /// Expectation: Expected search result contain a book.
        ///</summary>
        [TestMethod]
        public void ExecuteAlertWithNavigationFilterTest()
        {
            // Arrange
            SessionManager.UserId = 1;
            var request = new Web.Areas.Administrator.Models.DigibiebBookshopRequest()
            {
                Sort = LibrarySortOrder.PublicationDateDesc,
                StartOffset = 0,
                AlertId = 1,
                ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent.ToLower(CultureInfo.CurrentCulture)
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "publisher:kluwer"
            });
            var response = new DigibiebBookshopResponse();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            response.Books.AddRange(new List<DigibiebBook>
            {
                new DigibiebBook {License = 5, AccessCodeId = 1, Author = "Marres, O.C.R.", Source = "Dividendbelasting - druk: 26", Isbn = "9789013127706", IsBookPurchased = false, Price = new decimal(75.25), Publisher = "Kluwer"}
            });
            response.SubSites.AddRange(new List<int> { 1, 2, 3 });
            response.TotalCount = 1;
            MockDigibiebManagementServiceProxy.Expect(x => x.GetBook("9789013127706", 1, 1)).IgnoreArguments().Return(response);
            response.Status = ResponseStatus.Success;
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                DossierId = 134,
                SubDossierId = 1223,
                UserId = 114754
            };
            MockLibraryAlertExecuteManagerServiceProxy.Expect(x => x.ExecuteAlert(searchRequest)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetBuyableBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as DigibiebBookshopViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.TotalCount, "Total book count should be same");
        }

        /// <summary>
        /// Scenario: Test book upload book request when the knowhow configuration is not valid.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookWithInvalidKnowhowConfigurationTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = true;
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            var configuration = KnowhowCustomerIntegrationData;
            configuration.AccountName = string.Empty;
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(configuration).IgnoreArguments();

            //Act
            var actual = _target.UploadBook(string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.IsFalse(model.HasValidKnowhowConfiguration);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test book upload book request.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookGetMethodTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = true;
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();

            //Act
            var actual = _target.UploadBook(string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.AreEqual(11, model.LibraryCollectionNames.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.IsNull(model.FrontEndActionMessageViewModel);
        }

        /// <summary>
        /// Scenario: Test book upload book request when publisher doesn't have access to library collection.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookGetMethodWhenPublisherDoesNotHaveCollectionTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = true;
            var libraryBookUploadEssentialData = GetLibraryBookUploadEssentialData();
            libraryBookUploadEssentialData.LibraryCollectionNames.Clear();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(libraryBookUploadEssentialData).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();

            //Act
            var actual = _target.UploadBook(string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.AreEqual(0, model.LibraryCollectionNames.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.IsNull(model.FrontEndActionMessageViewModel);
        }

        /// <summary>
        /// Scenario: Test book upload book request.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookWhenBookUploadedWithPreviousRequestTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = true;
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();

            //Act
            var actual = _target.UploadBook(ResponseStatus.Success) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.AreEqual(11, model.LibraryCollectionNames.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test book upload book request without authors details.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookWhenRequestWithoutAuthorsDetailsTest()
        {
            //Arrange
            var request = GetLibraryBookUploadRequest();
            request.Authors.Clear();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();
            SessionManager.IsPublisherLogOn = true;
            //Act
            var actual = _target.UploadBook(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.AreEqual(11, model.LibraryCollectionNames.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test book upload book request with duplicate authors details.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookWhenRequestWithDuplicateAuthorsDetailsTest()
        {
            //Arrange
            var request = GetLibraryBookUploadRequest();
            request.Authors.Add("  MANISH ");
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();
            SessionManager.IsPublisherLogOn = true;

            //Act
            var actual = _target.UploadBook(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test book upload book request with invalid model.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookWhenRequestWithInvalidModelTest()
        {
            //Arrange
            var request = GetLibraryBookUploadRequest();
            request.CoverImage = GetNotSupportedBookCoverImageFile();
            _target.ModelState.AddModelError("CoverImage", @"Please upload valid image format (i.e .jpg, .jpeg, .png).");
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();
            SessionManager.IsPublisherLogOn = true;

            //Act
            var actual = _target.UploadBook(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
        }

        /// <summary>
        /// Scenario: Test book upload book request with invalid data.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookWhenRequestWithInvalidDataTest()
        {
            //Arrange
            var request = GetLibraryBookUploadRequest();
            request.Document = GetNotSupportedBookPdfDocumentFile();
            request.CoverImage = GetNotSupportedBookCoverImageFile();
            request.Price = null;
            request.PublicationDate = null;
            request.Pages = 0;
            request.Authors.Clear();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();
            SessionManager.IsPublisherLogOn = true;

            //Act
            var actual = _target.UploadBook(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test book upload book request with invalid price.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookWhenRequestWithInvalidPriceTest()
        {
            //Arrange
            var request = GetLibraryBookUploadRequest();
            request.Price = "52,23,25";
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();
            SessionManager.IsPublisherLogOn = true;

            //Act
            var actual = _target.UploadBook(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test book upload book request with invalid author name length.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UploadBookWhenRequestWithInvalidLengthOfAuthorNameTest()
        {
            //Arrange
            var request = GetLibraryBookUploadRequest();
            const string authorNameWithExceededLength = "Machine learning is closely related to computational statistics, which focuses on making predictions using computers. The study of mathematical optimization delivers methods, theory and application domains to the field of machine learning. Data mining is a field of study within machine learning.";
            const string authorNameWithSpaces = "  Manish Solanki   ";
            request.Authors.Add(authorNameWithExceededLength);
            request.Authors.Add(authorNameWithSpaces);
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();
            SessionManager.IsPublisherLogOn = true;

            //Act
            var actual = _target.UploadBook(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.IsNotNull(request.Authors);
            Assert.AreEqual(4, request.Authors.Count);
            Assert.AreEqual(authorNameWithSpaces.Trim(), request.Authors.Last());
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test book upload book request with valid information.
        /// Expectation: Expected response should be same.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [TestMethod]
        public void UploadBookPostMethodTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            SessionManager.CompanyId = 729;
            const string publisherName = "Kluwer";
            const long libraryBookId = 1;
            const string expectedTemporaryPath = @"D:\MISC\LibraryBookContent\114907\";
            const string tempBaseFolderForPublisher = @"D:\MISC\LibraryBookContent\114907\1234567890123\";
            var actualDirectoryExistPath = string.Empty;
            var actualDirectoryCreatePath = string.Empty;
            var actualMetadataFilePath = string.Empty;
            var actualUploadFiles = new List<LibraryBookFile>();
            var webDavUploadFileResponse = Task<bool>.Factory.StartNew(() => true);
            LibraryBookUploadRequest libraryBookUploadSaveRequest = null;
            var expectedUploadFilesPath = new[] { $"{tempBaseFolderForPublisher}1234567890123.png", $"{tempBaseFolderForPublisher}1234567890123.pdf", $"{tempBaseFolderForPublisher}1234567890123.xml" };
            var request = GetLibraryBookUploadRequest();
            var expectedPrice = request.Price;
            var expectedPages = request.Pages;
            request.CollectionName = "Arbeidsrecht";
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetPublisherName(0)).Return(publisherName).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.Save(null)).Return(libraryBookId).IgnoreArguments().Callback((LibraryBookUploadRequest bookUploadRequest) =>
            {
                libraryBookUploadSaveRequest = bookUploadRequest;
                return true;
            });
            MockDirectoryWrapper.Expect(x => x.Exists(null)).Return(false).IgnoreArguments().Callback((string path) =>
            {
                actualDirectoryExistPath = path;
                return true;
            }).Repeat.Once();
            MockDirectoryWrapper.Expect(x => x.CreateDirectory(null)).IgnoreArguments().Callback((string path) =>
            {
                actualDirectoryCreatePath = path;
                return true;
            });
            MockLibraryBookContentXmlGenerator.Expect(x => x.Generate(null, null, null)).IgnoreArguments().Callback((LibraryBookUploadRequest libraryBookUploadRequest, string publisherFolderPath, string publisherFileName) =>
            {
                actualMetadataFilePath = $"{publisherFolderPath}\\{publisherFileName}{FileExtension.Xml}";
                return true;
            }).Return(new LibraryBookFile { FilePath = expectedUploadFilesPath.Last(), ContentType = ContentType.Xml });
            MockWebDavRequestHandler.Expect(x => x.PutFiles(null, null)).IgnoreArguments().Callback((string directoryName, ICollection<LibraryBookFile> libraryBookFiles) =>
            {
                actualUploadFiles.AddRange(libraryBookFiles.ToList());
                return true;
            }).Return(webDavUploadFileResponse);
            MockLibraryBookManagementServiceProxy.Expect(x => x.UpdateBookUploadStatus(libraryBookId)).IgnoreArguments();
            MockDirectoryWrapper.Expect(x => x.Exists(null)).Return(false).IgnoreArguments().Repeat.Once();
            MockDirectoryWrapper.Expect(x => x.Exists(null)).Return(false).IgnoreArguments().Repeat.Once();
            MockDirectoryWrapper.Expect(x => x.Exists(null)).Return(true).IgnoreArguments().Repeat.Once();
            MockDirectoryWrapper.Expect(x => x.GetDirectories(null)).Return(new[] { expectedTemporaryPath, tempBaseFolderForPublisher }).IgnoreArguments();
            MockDirectoryWrapper.Expect(x => x.GetFiles(null)).Return(expectedUploadFilesPath).IgnoreArguments();
            SessionManager.IsPublisherLogOn = true;

            //Act
            var actual = _target.UploadBook(request) as RedirectToRouteResult;
            webDavUploadFileResponse.Wait();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("Library", actual.RouteValues["Controller"]);
            Assert.AreEqual("UploadBook", actual.RouteValues["Action"]);
            Assert.AreEqual(ResponseStatus.Success, actual.RouteValues["status"]);
            Assert.AreEqual(expectedTemporaryPath, actualDirectoryExistPath);
            Assert.AreEqual(expectedTemporaryPath, actualDirectoryCreatePath);
            Assert.AreEqual(3, actualUploadFiles.Count);
            Assert.IsNotNull(actualUploadFiles.LastOrDefault());
            Assert.AreEqual(actualMetadataFilePath, actualUploadFiles.LastOrDefault()?.FilePath);
            Assert.IsNotNull(libraryBookUploadSaveRequest);
            Assert.IsNotNull(libraryBookUploadSaveRequest.Pages);
            Assert.AreEqual(expectedPages, libraryBookUploadSaveRequest.Pages);
            Assert.IsNotNull(libraryBookUploadSaveRequest.Price);
            Assert.AreEqual(expectedPrice, libraryBookUploadSaveRequest.Price.ToString());
            Assert.AreEqual(request.Authors.Count, libraryBookUploadSaveRequest.Authors.Count);
            Assert.AreEqual("Arbeidsrecht", libraryBookUploadSaveRequest.CollectionName);
            CollectionAssert.AreEqual(request.Authors.ToArray(), libraryBookUploadSaveRequest.Authors.ToArray());
            CollectionAssert.AreEqual(expectedUploadFilesPath, actualUploadFiles.Select(x => x.FilePath).ToArray());
        }

        /// <summary>
        /// Scenario: Test book upload book request when files not uploaded.
        /// Expectation: Expected response should be same.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [TestMethod]
        public void UploadBookPostMethodWhenFilesNotUploadedTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            SessionManager.CompanyId = 729;
            const string publisherName = "Kluwer";
            const long libraryBookId = 1;
            const string expectedTemporaryPath = @"D:\MISC\LibraryBookContent\114907\";
            const string tempBaseFolderForPublisher = @"D:\MISC\LibraryBookContent\114907\1234567890123\";
            var actualDirectoryExistPath = string.Empty;
            var actualDirectoryCreatePath = string.Empty;
            var actualMetadataFilePath = string.Empty;
            var actualUploadFiles = new List<LibraryBookFile>();
            var webDavUploadFileResponse = Task<bool>.Factory.StartNew(() => false);
            var expectedUploadFilesPath = new[] { $"{tempBaseFolderForPublisher}1234567890123.png", $"{tempBaseFolderForPublisher}1234567890123.pdf", $"{tempBaseFolderForPublisher}1234567890123.xml" };
            var request = GetLibraryBookUploadRequest();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetKnowhowCustomerIntegration(0)).Return(KnowhowCustomerIntegrationData).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetPublisherName(0)).Return(publisherName).IgnoreArguments();
            MockLibraryBookManagementServiceProxy.Expect(x => x.Save(null)).Return(libraryBookId).IgnoreArguments();
            MockDirectoryWrapper.Expect(x => x.Exists(null)).Return(false).IgnoreArguments().Callback((string path) =>
            {
                actualDirectoryExistPath = path;
                return true;
            }).Repeat.Once();
            MockDirectoryWrapper.Expect(x => x.CreateDirectory(null)).IgnoreArguments().Callback((string path) =>
            {
                actualDirectoryCreatePath = path;
                return true;
            });
            MockLibraryBookContentXmlGenerator.Expect(x => x.Generate(null, null, null)).IgnoreArguments().Callback((LibraryBookUploadRequest libraryBookUploadRequest, string publisherFolderPath, string publisherFileName) =>
            {
                actualMetadataFilePath = $"{publisherFolderPath}\\{publisherFileName}{FileExtension.Xml}";
                return true;
            }).Return(new LibraryBookFile { FilePath = expectedUploadFilesPath.Last(), ContentType = ContentType.Xml });
            MockWebDavRequestHandler.Expect(x => x.PutFiles(null, null)).IgnoreArguments().Callback((string directoryName, ICollection<LibraryBookFile> libraryBookFiles) =>
            {
                actualUploadFiles.AddRange(libraryBookFiles.ToList());
                return true;
            }).Return(webDavUploadFileResponse);
            MockDirectoryWrapper.Expect(x => x.Exists(null)).Return(false).IgnoreArguments().Repeat.Once();
            MockDirectoryWrapper.Expect(x => x.Exists(null)).Return(false).IgnoreArguments().Repeat.Once();
            MockDirectoryWrapper.Expect(x => x.Exists(null)).Return(true).IgnoreArguments().Repeat.Once();
            MockDirectoryWrapper.Expect(x => x.GetDirectories(null)).Return(new[] { expectedTemporaryPath, tempBaseFolderForPublisher }).IgnoreArguments();
            MockDirectoryWrapper.Expect(x => x.GetFiles(null)).Return(expectedUploadFilesPath).IgnoreArguments();
            SessionManager.IsPublisherLogOn = true;

            //Act
            var actual = _target.UploadBook(request) as ViewResult;
            webDavUploadFileResponse.Wait();

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as LibraryBookUploadViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.PublishingStatusOptions.Count);
            Assert.AreEqual(4, model.LawAreaOptions.Count);
            Assert.IsTrue(model.HasValidKnowhowConfiguration);
            Assert.AreEqual(expectedTemporaryPath, actualDirectoryExistPath);
            Assert.AreEqual(expectedTemporaryPath, actualDirectoryCreatePath);
            Assert.AreEqual(3, actualUploadFiles.Count);
            Assert.IsNotNull(actualUploadFiles.LastOrDefault());
            Assert.AreEqual(actualMetadataFilePath, actualUploadFiles.LastOrDefault()?.FilePath);
            CollectionAssert.AreEqual(expectedUploadFilesPath, actualUploadFiles.Select(x => x.FilePath).ToArray());
        }

        /// <summary>
        /// Scenario: Test method is verifying publisher and document id in request parameter. 
        /// Expectation: Expected response should be bad request.
        ///</summary>
        [TestMethod]
        public void LoadEditPriceValidationTest()
        {
            // Arrange
            var request = new Web.Areas.Administrator.Models.LibraryBookEditPriceRequest();

            //Act
            var actual = _target.LoadEditPrice(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method is verifying edit price popup functionality 
        /// Expectation: Expected response should contain digibieb book edit price view model.
        ///</summary>
        [TestMethod]
        public void LoadEditPriceTest()
        {
            // Arrange
            var request = new Web.Areas.Administrator.Models.LibraryBookEditPriceRequest
            {
                Price = 99,
                BookTitle = "Handboek Handel met voorwetenschap - druk: 1 - 2018",
                DocumentId = "4919245"
            };

            //Act
            var actual = _target.LoadEditPrice(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryBookEditPriceViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("4919245", viewModel.DocumentId);
            Assert.AreEqual("99.00", viewModel.Price);
            Assert.AreEqual("Handboek Handel met voorwetenschap - druk: 1 - 2018", viewModel.BookTitle);
            Assert.AreEqual(2, viewModel.PublishingStatusOptions.Count);
        }

        /// <summary>
        /// Scenario: Test the UpdateLibraryBookPrice action method.
        /// Expectation: Expected response should successful response message.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryBookPriceTest()
        {
            //Arrange 
            var digibiebBookEditPriceViewModel = new LibraryBookEditPriceViewModel
            {
                Price = "99,08",
                DocumentId = "4919245",
                PublishingStatus = "04"
            };
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.PublisherShopAdministrator });
            MockLibraryBookManagementServiceProxy.Expect(x => x.UpdateLibraryBookPrice(new LibraryBookPriceRequest())).IgnoreArguments().Return(ResponseStatus.Success);

            //Act
            var actual = _target.UpdateLibraryBookPrice(digibiebBookEditPriceViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.GetObject<LibraryBookEditPriceViewModel>("response");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Success, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
        }

        /// <summary>
        /// Scenario: Test the UpdateLibraryBookPrice action method.
        /// Expectation: Expected response should failure response message.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryBookPriceFailureTest()
        {
            //Arrange 
            var digibiebBookEditPriceViewModel = new LibraryBookEditPriceViewModel
            {
                Price = "99,08",
                DocumentId = "4919245",
                PublishingStatus = "01"
            };
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.PublisherShopAdministrator });
            MockLibraryBookManagementServiceProxy.Expect(x => x.UpdateLibraryBookPrice(new LibraryBookPriceRequest())).IgnoreArguments().Return(ResponseStatus.Failure);

            //Act
            var actual = _target.UpdateLibraryBookPrice(digibiebBookEditPriceViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.GetObject<LibraryBookEditPriceViewModel>("response");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
        }

        /// <summary>
        /// Scenario: Test the UpdateLibraryBookPrice action method.
        /// Expectation: Expected response should invalid data message.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryBookPriceInvalidModelTest()
        {
            //Arrange 
            var digibiebBookEditPriceViewModel = new LibraryBookEditPriceViewModel
            {
                Price = "99.08",
                DocumentId = "4919245",
                PublishingStatus = "04"
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.PublisherShopAdministrator });
            ValidateModel(_target, digibiebBookEditPriceViewModel);

            //Act
            var actual = _target.UpdateLibraryBookPrice(digibiebBookEditPriceViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.GetObject<LibraryBookEditPriceViewModel>("response");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
        }

        /// <summary>
        /// Scenario: Test the UpdateLibraryBookPrice action method.
        /// Expectation: Expected response should bad request.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryBookPriceBadRequestTest()
        {
            //Arrange 
            var digibiebBookEditPriceViewModel = new LibraryBookEditPriceViewModel
            {
                Price = "99,08",
                DocumentId = null,
                PublishingStatus = "08"
            };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.PublisherShopAdministrator });

            //Act
            var actual = _target.UpdateLibraryBookPrice(digibiebBookEditPriceViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test the UpdateLibraryBookPrice action method.
        /// Expectation: Expected response should invalid data message.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryBookInvalidPriceTest()
        {
            //Arrange 
            var digibiebBookEditPriceViewModel = new LibraryBookEditPriceViewModel
            {
                Price = "-1",
                DocumentId = "4919245",
                PublishingStatus = "04"
            };
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.PublisherShopAdministrator });

            //Act
            var actual = _target.UpdateLibraryBookPrice(digibiebBookEditPriceViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.GetObject<LibraryBookEditPriceViewModel>("response");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
        }

        /// <summary>
        /// Scenario: Test the GetLibraryShopFilterCount action method.
        /// Expectation: Result should match with the expectations
        ///</summary>
        [TestMethod]
        public void GetLibraryShopFilterCountTest()
        {
            //Arrange
            var request = new LibraryBooklistRequest { PageNumber = 1 };
            SessionManager.CompanyId = 2;
            var response = new DigibiebBooklistResponse { TotalBuyableBook = 5, TotalNonBuyableBook = 10, TotalAnnualPackageBook = 3, TotalAllInBook = 10, TotalCollectionAccessBook = 2 };
            MockDigibiebManagementServiceProxy.Expect(x => x.GetLibraryShopFilterCount(Mapper.Map<LibraryBooklistRequest, DigibiebBookListRequest>(request))).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetLibraryShopFilterCount(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as DigibiebBooklistViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(5, model.TotalBuyableBook);
            Assert.AreEqual(10, model.TotalNonBuyableBook);
            Assert.AreEqual(3, model.TotalAnnualPackageBook);
            Assert.AreEqual(10, model.TotalAllInBook);
            Assert.AreEqual(2, model.TotalCollectionAccessBook);
        }

        /// <summary>
        /// Scenario: Test book upload without publisher log on.
        /// Expectation: Result should match with the expectations
        /// </summary>
        [TestMethod]
        public void UploadBookPostMethodWithoutPublisherLogOnTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = false;
            var request = GetLibraryBookUploadRequest();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(GetLibraryBookUploadEssentialData()).IgnoreArguments();

            //Act
            var actual = _target.UploadBook(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test book upload without publisher log on.
        /// Expectation: Result should match with the expectations
        /// </summary>
        [TestMethod]
        public void UploadBookGetMethodWithoutPublisherLogOnTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = false;
            var libraryBookUploadEssentialData = GetLibraryBookUploadEssentialData();
            libraryBookUploadEssentialData.LibraryCollectionNames.Clear();
            MockLibraryBookManagementServiceProxy.Expect(x => x.GetLibraryBookUploadEssentialData(0)).Return(libraryBookUploadEssentialData).IgnoreArguments();

            //Act
            var actual = _target.UploadBook(string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test EditBillingInformation action to get billing information.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditBillingInformationTest()
        {
            //Arrange
            MockCompanyManagementServiceProxy.Expect(x => x.GetBillingInformation(1)).Return(BillingInformation).IgnoreArguments();

            //Act
            var actual = _target.EditBillingInformation() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BillingInformationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual("Test address", model.Address);
            Assert.AreEqual("Test city", model.City);
            Assert.AreEqual("1234", model.Postcode);
            Assert.AreEqual("test@user.comx", model.EmailAddress);
        }

        /// <summary>
        /// Scenario: Test EditBillingInformation action to save billing information.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SaveBillingInformationTest()
        {
            //Arrange
            var billingInformationViewModel = new BillingInformationViewModel
            {
                Address = "Test address",
                Postcode = "1234",
                City = "Test city",
                EmailAddress = "test@user.comx"
            };
            SessionManager.UserId = 101;
            SessionManager.CompanyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.SaveBillingInformation(BillingInformation)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.EditBillingInformation(billingInformationViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BillingInformationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual("Test address", model.Address);
            Assert.AreEqual("Test city", model.City);
            Assert.AreEqual("1234", model.Postcode);
            Assert.AreEqual("test@user.comx", model.EmailAddress);
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.BillingInformationSavedSuccessfullyMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test EditBillingInformation action to save billing information when company is not found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SaveBillingInformationWhenNoCompanyFoundTest()
        {
            //Arrange
            var billingInformationViewModel = new BillingInformationViewModel
            {
                Address = "Test address",
                Postcode = "1234",
                City = "Test city",
                EmailAddress = "test@user.comx"
            };
            SessionManager.UserId = 101;
            SessionManager.CompanyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.SaveBillingInformation(BillingInformation)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.EditBillingInformation(billingInformationViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BillingInformationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.BillingInformationCompanyNotFoundMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test the UpdateLibraryBookPrice action method.
        /// Expectation: Result should not be null.
        ///</summary>
        [TestMethod]
        public void UpdateLibraryBookPriceInvalidTest()
        {
            //Arrange
            var digibiebBookEditPriceViewModel = new LibraryBookEditPriceViewModel
            {
                Price = "99,08",
                DocumentId = "4919245",
                PublishingStatus = "01"
            };
            _target.ModelState.AddModelError("digibiebBookEditPriceViewModel.Price", @"Fill valid book price from 0.01 to 99999.99.");
            MockLibraryBookManagementServiceProxy.Expect(x => x.UpdateLibraryBookPrice(new LibraryBookPriceRequest())).IgnoreArguments().Return(ResponseStatus.Failure);

            //Act
            var actual = _target.UpdateLibraryBookPrice(digibiebBookEditPriceViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.GetObject<LibraryBookEditPriceViewModel>("response");
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type should be same");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company access model.
        /// </summary>
        /// <value>
        /// The company access model.
        /// </value>
        private static ICollection<Web.Areas.Administrator.Models.CompanyAccessCode> CompanyAccessModel
        {
            get
            {
                return new List<Web.Areas.Administrator.Models.CompanyAccessCode>
                {
                    new Web.Areas.Administrator.Models.CompanyAccessCode {Id = 3957, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer"},
                    new Web.Areas.Administrator.Models.CompanyAccessCode {Id = 3958, SubSiteId = 1, PublicationTitleName = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", PublisherName = "Kluwer"},
                    new Web.Areas.Administrator.Models.CompanyAccessCode {Id = 3959, SubSiteId = 1, PublicationTitleName = "Belastingwetten - pocketeditie 2018 - druk: 1", PublisherName = "Kluwer"}
                };
            }
        }

        /// <summary>
        /// Gets the book purchase.
        /// </summary>
        /// <value>
        /// The book purchase.
        /// </value>
        private static ICollection<BookPurchase> BookPurchase
        {
            get
            {
                return new List<BookPurchase>
                {
                    new BookPurchase {License = 15, Price = new decimal(50.50), Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                    new BookPurchase {License = 25, Price = new decimal(75), Source = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"},
                    new BookPurchase {License = 5, Price = new decimal(25), Source = "Belastingwetten - pocketeditie 2018 - druk: 1"}
                };
            }
        }

        /// <summary>
        /// Gets the save company access.
        /// </summary>
        /// <value>
        /// The save company access.
        /// </value>
        private static ICollection<Web.Areas.Administrator.Models.CompanyAccessCode> SaveCompanyAccess
        {
            get
            {
                return new List<Web.Areas.Administrator.Models.CompanyAccessCode>
                {
                    new Web.Areas.Administrator.Models.CompanyAccessCode {Id = 3957,  SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer"},
                    new Web.Areas.Administrator.Models.CompanyAccessCode {Id = 3957, SubSiteId = 2, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer"},
                    new Web.Areas.Administrator.Models.CompanyAccessCode {Id = 3957,  SubSiteId = 3, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer"}
                };
            }
        }

        /// <summary>
        /// Gets the digibieb book items.
        /// </summary>
        /// <value>
        /// The digibieb book items.
        /// </value>
        private static ICollection<DigibiebBook> DigibiebBookItems
        {
            get
            {
                return new List<DigibiebBook>
                {
                    new DigibiebBook {AccessCodeId = 3959, Title = "Dividendbelasting - druk: 26", Isbn = "9789013123784", Publisher = "Kluwer", License = 1, LockStatus = BookStatus.Open},
                    new DigibiebBook {AccessCodeId = 3962, Title = "Verbintenissenrecht algemeen - druk: onbekend", Isbn = "9789013141542", Publisher = "Kluwer", License = 2, LockStatus = BookStatus.Open},
                    new DigibiebBook {AccessCodeId = 3963, Title = "Horeca Memo 2018 - druk: onbekend", Isbn = "9789013142181", Publisher = "Kluwer", License = 3, LockStatus = BookStatus.Open}
                };
            }
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        private static ICollection<AppUser> Users => new List<AppUser>
        {
            new AppUser {UserId = 1, Email = "harshad@gtl.com"},
            new AppUser {UserId = 2, Email = "rathod@gtl.com"}
        };

        /// <summary>
        /// Gets the book transactions history for publisher.
        /// </summary>
        /// <value>
        /// The book transactions history for publisher.
        /// </value>
        private static TransactionHistoryOverview BookTransactionsHistoryForPublisher
        {
            get
            {
                var bookTransactionHistory = new List<DigibiebBookTransactionHistory>();
#pragma warning disable S1199 // Nested code blocks should not be used
                {
                    var transactionHistory = new DigibiebBookTransactionHistory { PurchasedDate = new DateTime(2019, 05, 19), Email = "harshad@gtl.com", AddedFrom = DigibiebAddedFromType.Shopping, License = 10, BookPrice = new decimal(50.00), CustomerName = "User-1" };

                    bookTransactionHistory.Add(transactionHistory);
                    transactionHistory = new DigibiebBookTransactionHistory { PurchasedDate = new DateTime(2019, 05, 19), Email = "harshad@gtl.com", AddedFrom = DigibiebAddedFromType.Shopping, License = 10, BookPrice = new decimal(50.00), CustomerName = "User-1" };
                    bookTransactionHistory.Add(transactionHistory);
                }
#pragma warning restore S1199 // Nested code blocks should not be used
                var transactionHistoryOverview = new TransactionHistoryOverview() { TotalCount = 1 };
                transactionHistoryOverview.TransactionHistories.AddRange(bookTransactionHistory);
                return transactionHistoryOverview;
            }
        }

        /// <summary>
        /// Gets the book transactions history.
        /// </summary>
        /// <value>
        /// The book transactions history.
        /// </value>
        private static TransactionHistoryOverview BookTransactionsHistory
        {
            get
            {
                var bookTransactionHistory = new List<DigibiebBookTransactionHistory>();
#pragma warning disable S1199 // Nested code blocks should not be used
                {
                    var transactionHistory = new DigibiebBookTransactionHistory { BookPrice = 77, Email = "pankti.dave@gmail.com", AddedFrom = "SHOPPING_PAGE", License = 1, PurchasedDate = DateTime.Now, CustomerName = "pankti", Reference = "123" };
                    bookTransactionHistory.Add(transactionHistory);
                    transactionHistory = new DigibiebBookTransactionHistory { BookPrice = 77, Email = "pankti.dave@gmail.com", AddedFrom = "SHOPPING_PAGE", License = 1, PurchasedDate = DateTime.Now, CustomerName = "pankti", Reference = "123" };
                    bookTransactionHistory.Add(transactionHistory);
                }
#pragma warning restore S1199 // Nested code blocks should not be used
                var transactionHistoryOverview = new TransactionHistoryOverview() { TotalCount = 1 };
                transactionHistoryOverview.TransactionHistories.AddRange(bookTransactionHistory);
                return transactionHistoryOverview;
            }
        }

        /// <summary>
        /// Gets the company data list.
        /// </summary>
        /// <value>
        /// The company data list.
        /// </value>
        private static List<CompanyData> CompanyDataList
        {
            get
            {
                var companyDataList = new List<CompanyData>();
#pragma warning disable S1199 // Nested code blocks should not be used
                {
                    var companyData = new CompanyData { CompanyId = 1, CompanyName = "test company" };
                    companyDataList.Add(companyData);
                    companyData = new CompanyData { CompanyId = 2, CompanyName = "test company 2" };
                    companyDataList.Add(companyData);
                }
#pragma warning restore S1199 // Nested code blocks should not be used
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the library book upload essential data.
        /// </summary>
        /// <returns>
        /// Returns Library book upload essential data
        /// </returns>
        private static LibraryBookUploadEssentialData GetLibraryBookUploadEssentialData()
        {
            var libraryBookEssentialData = new LibraryBookUploadEssentialData { PublisherName = "Kluwer" };
            libraryBookEssentialData.LawAreas.AddRange(new List<string>
            {
                "Algemeen", "Belastingrecht", "Sportrecht"
            });
            libraryBookEssentialData.LibraryCollectionNames.AddRange(new List<string>
            {
                "Arbeidsrecht", "Gezondheidsrecht", "Personen- en familierecht", "Financieel recht", "Internationaal Recht", "Ondernemingsrecht en Insolventierecht", "Insolventierecht", "Burgerlijk Procesrecht", "Verbintenissenrecht", "Strafrecht"
            });
            return libraryBookEssentialData;
        }

        /// <summary>
        /// Gets the knowhow customer integration data.
        /// </summary>
        /// <value>
        /// The knowhow customer integration data.
        /// </value>
        private static KnowhowCustomerIntegrationData KnowhowCustomerIntegrationData => new KnowhowCustomerIntegrationData
        {
            AccountName = "mas",
            AccountPassword = "mas-001",
            RemotePath = "https://files.google.com/remote.php/webdav//publishers/mas/"
        };

        /// <summary>
        /// Gets the library book upload request.
        /// </summary>
        /// <returns>
        /// Returns Library book upload view model
        /// </returns>
        private static LibraryBookUploadViewModel GetLibraryBookUploadRequest()
        {
            var viewmodel = new LibraryBookUploadViewModel
            {
                SeriesNumber = "MAS01",
                TitleTextOfSeries = "DE NUMERUS IN HEX CLAUSUS GOEDERENRECHX",
                TitleTextOfBook = "Onderneming & Recht",
                SubtitleTextOfBook = "Onderneming & Recht - DE NUMERUS IN HEX CLAUSUS GOEDERENRECHX",
                EditionNumber = "1",
                Summary = "Voor u ligt een boek dat volgens de auteur ervan - gelet op het onderwerp- ongetwijfeld \"alarmingly short is.Het is gewijd aan de herkomsten de betekenis van de geslotenheid van het goederenrechtelijk systeem.Deze regel van goederenrecht,vaak kortweg aangeduid als de numerusclausus,krijgt in de literatuur meestal een beperkte uitleg: partijen kunnenslechts de in de wet geregelde goederenrechtelijke rechten vestigen. Overde rechtvaardiging en reikwijdte van deze regel blijkt echter veel meer tezeggen. De numerus clausus wordtnamelijk gedragen door grote algemenebeginselen en pas in het licht van deze beginselen kan de geslotenheidvan het goederenrechtelijk systeem echt worden begrepen. Zij drukt hetprimaat van de wetgever uit, maar reikt tevens de rechter gezichtspuntenaan met behulp waarvan hij de goederenrechtelijke regels kan uitleggen.Het proefschrift van Struycken bevat negen hoofdstukken.Na een inleidingen verantwoording betreffen de hoofdstukken 2,3 en 5 respectievelijkde wettelijke verankering, de herkomst en de ratio van de numerusclausus en bevat hoofdstuk 4 een rechtsvergelijkend overzicht van de geslotenheidvan het goederenrechtelijk systeem in een aantal vreemderechtsstelsels.Hoofdstuk 6 behandelt - uitgaande van de gedachte van eenbeperkte partijautonomie in het goederenrecht -de mogelijkheden en onmogelijkhedenbij de vestiging van beperkte rechten. Hoofdstuk 7 gaatdieper in op andere(on)mogelijke vormen van splitsing van rechten en afsplitsingvan bevoegdheden.Hoofdstuk 8 richt zich op de(wetssystematische)gevolgen van de numerus clausus, met aandacht voor de inwisselbaarheidvan wettelijk toegestane typen goederenrechtelijke rechten envoor het gebruik van verbintenisrechtelijke figuren in plaats van goederenrechtelijke.Hoofdstuk 9 ten slotte weeft de gesponnen draden aaneentot een eindoordeel over het belang en de toekomst van de numerus clausus.Het bevat een opdracht aan de wetgever, rechter en wetenschap.De studie van Struycken geeft niet alleen de liefhebber van dogmatischeexercities de nodige stof ter overdenking, maar bevat ook voor depraktijkjurist veel lezens-en behartigingswaardigs.Het boek nodigt beidenuit tot kritische overpeinzing.De redactie is verheugd dat ditboek inde Serie Onderneming en Recht verschijnt.",
                Sku = "SKU000123456",
                Isbn = "1234567890123",
                PublisherName = "Kluwer",
                IssueYear = "2019",
                PublicationDate = "15-12-2019",
                CityOfPublication = "De Pier",
                LawArea = "Algemeen",
                PublishingStatus = "08",
                Pages = 80,
                Price = "78.45",
                CoverImage = GetBookCoverImageFile(),
                Document = GetBookPdfDocumentFile()
            };
            viewmodel.Authors.AddRange(new List<string> { " Manish ", "Jaimin" });
            return viewmodel;
        }

        /// <summary>
        /// Gets the book cover image file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetBookCoverImageFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Kluwer-Book-Cover-Image.png");
            file1Mock.Stub(x => x.ContentType).Return("image/png");
            file1Mock.Stub(x => x.ContentLength).Return(500);
            using (var st = new MemoryStream(TestData.ReadDocument("LI.Web.Test.TestResources.LibraryBook.Kluwer-Book-Cover-Image.png")))
            {
                file1Mock.Stub(x => x.InputStream).Return(st);
            }
            return file1Mock;
        }

        /// <summary>
        /// Gets the not supported book cover image file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetNotSupportedBookCoverImageFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Not-Supported-Cover-Image-Format.gif");
            file1Mock.Stub(x => x.ContentType).Return("image/gif");
            file1Mock.Stub(x => x.ContentLength).Return(30);
            using (var st = new MemoryStream(TestData.ReadDocument("LI.Web.Test.TestResources.LibraryBook.Not-Supported-Cover-Image-Format.gif")))
            {
                file1Mock.Stub(x => x.InputStream).Return(st);
            }
            return file1Mock;
        }

        /// <summary>
        /// Gets the book PDF document file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetBookPdfDocumentFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Kluwer-Book.pdf");
            file1Mock.Stub(x => x.ContentType).Return(ContentType.Pdf);
            file1Mock.Stub(x => x.ContentLength).Return(400);
            using (var st = new MemoryStream(TestData.ReadDocument("LI.Web.Test.TestResources.LibraryBook.Kluwer-Book.pdf")))
            {
                file1Mock.Stub(x => x.InputStream).Return(st);
            }
            return file1Mock;
        }

        /// <summary>
        /// Gets the not supported book PDF document file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetNotSupportedBookPdfDocumentFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Not-Supported-Document-Format.html");
            file1Mock.Stub(x => x.ContentType).Return(ContentType.Html);
            file1Mock.Stub(x => x.ContentLength).Return(50);
            using (var st = new MemoryStream(TestData.ReadDocument("LI.Web.Test.TestResources.LibraryBook.Not-Supported-Document-Format.html")))
            {
                file1Mock.Stub(x => x.InputStream).Return(st);
            }

            return file1Mock;
        }

        /// <summary>
        /// Gets the billing information.
        /// </summary>
        /// <value>
        /// The billing information.
        /// </value>
        private static BillingInformation BillingInformation => new BillingInformation
        {
            Address = "Test address",
            Postcode = "1234",
            City = "Test city",
            EmailAddress = "test@user.comx"
        };

        #endregion
    }
}