using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Web.Areas.Administrator.Controllers.AcademicBookshop;
using LI.Web.Areas.Administrator.ViewModel.AcademicBookshop;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.AcademicBookshop
{
    /// <summary>
    /// Open access books controller test class
    /// </summary>
    [TestClass]
    public class OpenAccessBooksControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private OpenAccessBooksController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new OpenAccessBooksController()
            {
                OpenAccessBookService = MockOpenAccessBookServiceProxy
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
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test Index action.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model;
            Assert.IsNull(model);
        }

        /// <summary>
        /// Scenario: Test method for retrieval of open access books.
        /// Expectation: Test method should return successful response.
        /// </summary>
        [TestMethod]
        public void GetOpenAccessBooksTest()
        {
            //Arrange
            const int startOffset = 1;
            const string searchText = "";
            MockOpenAccessBookServiceProxy.Expect(x => x.GetOpenAccessBooks(new OpenAccessBookRequest())).Return(OpenAccessBookResponse).IgnoreArguments();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 10;

            //Act
            var actual = _target.GetOpenAccessBooks(startOffset, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonData = actual.Data as OpenAccessBookResponseViewModel;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(2, jsonData.TotalResult, "Total count is not equal");
            var books = jsonData.OpenAccessBooks.ToList();
            Assert.AreEqual(2, books.Count, "Open access book count is not equal");
            Assert.AreEqual(1, books[0].Id, "Id is not equal");
            Assert.AreEqual("98765432101234", books[0].Isbn, "Isbn is not equal");
            Assert.AreEqual("Book title1", books[0].BookTitle, "Book title is not equal");
            Assert.AreEqual(TextResources.All, books[0].AccessTypeText, "Access type is not equal");
            Assert.AreEqual(2, books[1].Id, "Id is not equal");
            Assert.AreEqual("98765432107896", books[1].Isbn, "Isbn is not equal");
            Assert.AreEqual("Book title2", books[1].BookTitle, "Book title is not equal");
            Assert.AreEqual(TextResources.AccessTypeStudent, books[1].AccessTypeText, "Access type is not equal");
        }

        /// <summary>
        /// Scenario: Test method for retrieval of open access books.
        /// Expectation: Test method should return successful response.
        /// </summary>
        [TestMethod]
        public void GetOpenAccessBooksSearchTest()
        {
            //Arrange
            const int startOffset = 1;
            const string searchText = "98765432101234";
            MockOpenAccessBookServiceProxy.Expect(x => x.GetOpenAccessBooks(new OpenAccessBookRequest())).Return(OpenAccessBookSearchResponse).IgnoreArguments();
            SessionManager.UserRoles = new List<string>(new[] { UserRole.PublisherShopAdministrator });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 10;

            //Act
            var actual = _target.GetOpenAccessBooks(startOffset, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonData = actual.Data as OpenAccessBookResponseViewModel;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(1, jsonData.TotalResult, "Total count is not equal");
            var books = jsonData.OpenAccessBooks.ToList();
            Assert.AreEqual(1, books.Count, "Open access book count is not equal");
            Assert.AreEqual(1, books[0].Id, "Id is not equal");
            Assert.AreEqual("98765432101234", books[0].Isbn, "Isbn is not equal");
            Assert.AreEqual("Book title1", books[0].BookTitle, "Book title is not equal");
            Assert.AreEqual(TextResources.All, books[0].AccessTypeText, "Access type is not equal");
        }

        /// <summary>
        /// Scenario: When user clicks on delete button in list.
        /// Expectation: Open light box display with Id and ISBN number
        /// </summary>
        [TestMethod]
        public void LoadDeleteOpenAccessBookTest()
        {
            //Arrange
            var request = new DeleteOpenAccessBookViewModel { OpenAccessBookId = 1, Isbn = "98765432101234" };

            //Act
            var actual = _target.LoadDeleteOpenAccessBook(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DeleteOpenAccessBookViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(1, viewModel.OpenAccessBookId, "Id is not equal");
            Assert.AreEqual("98765432101234", viewModel.Isbn, "Isbn is not equal");
        }

        /// <summary>
        /// Scenario: User tries to delete open access book.
        /// Expectation: Test method should return success status code.
        /// </summary>
        [TestMethod]
        public void DeleteOpenAccessBookSuccessTest()
        {
            //Arrange
            var request = new DeleteOpenAccessBookViewModel { OpenAccessBookId = 1, Isbn = "98765432101234" };
            MockOpenAccessBookServiceProxy.Expect(x => x.DeleteOpenAccessBook(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            //Act
            var actual = _target.DeleteOpenAccessBook(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("selfRedirect"));
            Assert.IsTrue(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User tries to delete open access book which is not of accessible to the publisher.
        /// Expectation: Test method should return warning message.
        /// </summary>
        [TestMethod]
        public void DeleteOpenAccessBookInvalidTest()
        {
            //Arrange
            var request = new DeleteOpenAccessBookViewModel { OpenAccessBookId = 1, Isbn = "98765432101234" };
            MockOpenAccessBookServiceProxy.Expect(x => x.DeleteOpenAccessBook(null)).Return(ResponseStatus.NotFound).IgnoreArguments();
            ArrangeSessionData();

            //Act
            var actual = _target.DeleteOpenAccessBook(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DeleteOpenAccessBookViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type is not equal");
            Assert.AreEqual(TextResources.InvalidRequestMessage, viewModel.FrontEndActionMessageViewModel.Message, "Message is not equal");
        }

        /// <summary>
        /// Scenario: User tries to delete open access book which does not have access to him .
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteOpenAccessBookBadRequestTest()
        {
            //Arrange
            var request = new DeleteOpenAccessBookViewModel { OpenAccessBookId = 0, Isbn = "98765432101234" };

            //Act
            var actual = _target.DeleteOpenAccessBook(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: When user clicks on add button.
        /// Expectation: Open light box display with ISBN number textbox and Access type dropdown
        /// </summary>
        [TestMethod]
        public void LoadAddOpenAccessBookTest()
        {
            //Act
            var actual = _target.LoadAddOpenAccessBook() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddOpenAccessBookViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(null, viewModel.Isbn, "Isbn is not equal");
            Assert.AreEqual(null, viewModel.AccessType, "Access type is not equal");
            var accessTypes = viewModel.AccessTypeList.ToList();
            Assert.AreEqual(4, accessTypes.Count, "Access types count is not equal");
            Assert.AreEqual(OpenAccessType.All, accessTypes[0].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Student, accessTypes[1].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Employee, accessTypes[2].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Teacher, accessTypes[3].Value, "Access type item is not equal");
        }

        /// <summary>
        /// Scenario: User tries to add open access book.
        /// Expectation: Test method should return success status code.
        /// </summary>
        [TestMethod]
        public void SaveOpenAccessBookSuccessTest()
        {
            //Arrange
            var request = new AddOpenAccessBookViewModel { Isbn = "98765432101234", AccessType = OpenAccessType.All };
            MockOpenAccessBookServiceProxy.Expect(x => x.SaveOpenAccessBook(null)).Return(ResponseStatus.Success).IgnoreArguments();
            ArrangeSessionData();

            //Act
            var actual = _target.SaveOpenAccessBook(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("selfRedirect"));
            Assert.IsTrue(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User tries to add open access book which is already added.
        /// Expectation: Test method should return already exists status code.
        /// </summary>
        [TestMethod]
        public void SaveOpenAccessBookAlreadyExistsTest()
        {
            //Arrange
            var request = new AddOpenAccessBookViewModel { Isbn = "98765432101234", AccessType = OpenAccessType.All };
            MockOpenAccessBookServiceProxy.Expect(x => x.SaveOpenAccessBook(null)).Return(ResponseStatus.AlreadyExist).IgnoreArguments();
            ArrangeSessionData();

            //Act
            var actual = _target.SaveOpenAccessBook(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddOpenAccessBookViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(MessageType.Warning, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type is not equal");
            Assert.AreEqual(TextResources.AdminOpenAccessBookAlreadyAddedMessage, viewModel.FrontEndActionMessageViewModel.Message, "Message is not equal");
            var accessTypes = viewModel.AccessTypeList.ToList();
            Assert.AreEqual(4, accessTypes.Count, "Access types count is not equal");
            Assert.AreEqual(OpenAccessType.All, accessTypes[0].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Student, accessTypes[1].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Employee, accessTypes[2].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Teacher, accessTypes[3].Value, "Access type item is not equal");
        }

        /// <summary>
        /// Scenario: User tries to add open access book which is not of accessible to the publisher.
        /// Expectation: Test method should return warning message.
        /// </summary>
        [TestMethod]
        public void SaveOpenAccessBookInvalidTest()
        {
            //Arrange
            var request = new AddOpenAccessBookViewModel { Isbn = "98765432101234", AccessType = OpenAccessType.All };
            MockOpenAccessBookServiceProxy.Expect(x => x.SaveOpenAccessBook(null)).Return(ResponseStatus.Invalid).IgnoreArguments();
            ArrangeSessionData();

            //Act
            var actual = _target.SaveOpenAccessBook(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddOpenAccessBookViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type is not equal");
            Assert.AreEqual(TextResources.InvalidISBNNumberMessage, viewModel.FrontEndActionMessageViewModel.Message, "Message is not equal");
            var accessTypes = viewModel.AccessTypeList.ToList();
            Assert.AreEqual(4, accessTypes.Count, "Access types count is not equal");
            Assert.AreEqual(OpenAccessType.All, accessTypes[0].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Student, accessTypes[1].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Employee, accessTypes[2].Value, "Access type item is not equal");
            Assert.AreEqual(OpenAccessType.Teacher, accessTypes[3].Value, "Access type item is not equal");
        }

        /// <summary>
        /// Scenario: User tries to add open access book.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void SaveOpenAccessBookWithNoResponseTest()
        {
            //Arrange
            var request = new AddOpenAccessBookViewModel { Isbn = "98765432101234", AccessType = OpenAccessType.All };
            MockOpenAccessBookServiceProxy.Expect(x => x.SaveOpenAccessBook(null)).Return(ResponseStatus.NotFound).IgnoreArguments();
            ArrangeSessionData();

            //Act
            var actual = _target.SaveOpenAccessBook(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User tries to add open access book with null request.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void SaveOpenAccessBookWithNullTest()
        {
            //Act
            var actual = _target.SaveOpenAccessBook(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the open access book response.
        /// </summary>
        /// <value>
        /// The open access book response.
        /// </value>
        private static OpenAccessBookListResponse OpenAccessBookResponse
        {
            get
            {
                return new OpenAccessBookListResponse
                {
                    OpenAccessBooks =
                    {
                        new OpenAccessBook
                        {
                            Id = 1,
                            Isbn = "98765432101234",
                            BookTitle = "Book title1",
                            AccessType = OpenAccessType.All
                        },
                        new OpenAccessBook
                        {
                            Id = 2,
                            Isbn = "98765432107896",
                            BookTitle = "Book title2",
                            AccessType = OpenAccessType.Student
                        }
                    },
                    TotalResult = 2
                };
            }
        }

        /// <summary>
        /// Gets the open access book search response.
        /// </summary>
        /// <value>
        /// The open access book search response.
        /// </value>
        private static OpenAccessBookListResponse OpenAccessBookSearchResponse
        {
            get
            {
                return new OpenAccessBookListResponse
                {
                    OpenAccessBooks =
                    {
                        new OpenAccessBook
                        {
                            Id = 1,
                            Isbn = "98765432101234",
                            BookTitle = "Book title1",
                            AccessType = OpenAccessType.All
                        }
                    },
                    TotalResult = 1
                };
            }
        }

        #endregion

        #region Common Functions

        /// <summary>
        /// Arranges the session data.
        /// </summary>
        private static void ArrangeSessionData()
        {
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserDepartment = TestUserData.Department;
            SessionManager.UserFunctionArea = TestUserData.FunctionArea;
            SessionManager.UserRoles = new List<string> { UserRole.PublisherShopAdministrator };
        }

        #endregion
    }
}