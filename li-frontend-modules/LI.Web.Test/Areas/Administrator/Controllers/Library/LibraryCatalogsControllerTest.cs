using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Database.Tables;
using LI.Core.Extensions;
using LI.Core.FileUpload;
using LI.Core.FileUpload.Data;
using LI.Core.IO;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Library;
using LI.ServiceProxy.Search;
using LI.Web.Areas.Administrator.Controllers.Library;
using LI.Web.Areas.Administrator.Models.Library;
using LI.Web.Areas.Administrator.ViewModel.Library;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using LibraryCatalogInformation = LI.Model.BusinessModel.Library.LibraryCatalogInformation;
using LibraryCatalogRequest = LI.Web.Areas.Administrator.Models.Library.LibraryCatalogRequest;
using LibraryCatalogUrl = LI.Model.BusinessModel.Library.LibraryCatalogUrl;
using SearchByOption = LI.Web.Core.General.WebConstants.SearchByOption;

namespace LI.Web.Test.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Library catalogs controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class LibraryCatalogsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private LibraryCatalogsController _target;

        /// <summary>
        /// The mock law area service proxy
        /// </summary>
        private ILawAreaServiceProxy _mockLawAreaServiceProxy;

        /// <summary>
        /// The mock publisher service proxy
        /// </summary>
        private IPublisherServiceProxy _mockPublisherServiceProxy;

        /// <summary>
        /// The mock library catalog service proxy
        /// </summary>
        private ILibraryCatalogServiceProxy _mockLibraryCatalogServiceProxy;

        /// <summary>
        /// The mock directory wrapper
        /// </summary>
        private IDirectoryWrapper _mockDirectoryWrapper;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private IFileWrapper _mockFileWrapper;

        /// <summary>
        /// The mock file uploader
        /// </summary>
        private IFileUploader _mockFileUploader;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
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
            _mockLawAreaServiceProxy = MockRepository.GenerateMock<ILawAreaServiceProxy>();
            _mockPublisherServiceProxy = MockRepository.GenerateMock<IPublisherServiceProxy>();
            _mockLibraryCatalogServiceProxy = MockRepository.GenerateMock<ILibraryCatalogServiceProxy>();
            _mockDirectoryWrapper = MockRepository.GenerateMock<IDirectoryWrapper>();
            _mockFileWrapper = MockRepository.GenerateMock<IFileWrapper>();
            _mockFileUploader = MockRepository.GenerateMock<IFileUploader>();
            _target = new LibraryCatalogsController
            {
                LawAreaService = _mockLawAreaServiceProxy,
                PublisherService = _mockPublisherServiceProxy,
                LibraryCatalogService = _mockLibraryCatalogServiceProxy,
                DirectoryWrapper = _mockDirectoryWrapper,
                FileWrapper = _mockFileWrapper,
                LocalContentProviderServiceProxy = MockLocalContentProviderServiceProxy,
                FileUploader = _mockFileUploader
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test index method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var request = new SearchRequest { SearchText = "recht" };
            const string expectedLibraryCatalogSearchType = "lc";

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(expectedLibraryCatalogSearchType, viewModel.SearchRequest.SearchType);
        }

        /// <summary>
        /// Scenario: Test index method with request to search by title.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexSearchByTitleTest()
        {
            //Arrange
            var request = new SearchRequest { SearchText = "recht", SearchBy = SearchByOption.Title };
            const string expectedLibraryCatalogSearchType = "lc";

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(expectedLibraryCatalogSearchType, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(SearchByOption.Title, viewModel.SearchRequest.SearchBy);
        }

        /// <summary>
        /// Scenario: Test Load method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadTest()
        {
            //Arrange
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Load() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
        }

        /// <summary>
        /// Scenario: Test Edit method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditTest()
        {
            //Arrange
            const long id = 1;
            var message = MessageType.Success.ToString();
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(GetCatalog(id)).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetTopicsByCompanyId(1)).Return(new List<string> { "Topic1", "Topic2" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, message) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.AreEqual(id, viewModel.Id);
            Assert.AreEqual("test1", viewModel.Title);
            Assert.AreEqual("23-12-2019", viewModel.PublicationDate);
            Assert.AreEqual("Series name", viewModel.SeriesName);
            Assert.AreEqual("2020", viewModel.IssueYear);
            Assert.AreEqual("PUB001", viewModel.PublicationNumber);
            Assert.IsNotNull(viewModel.Keywords);
            Assert.AreEqual(2, viewModel.Keywords.Count);
            Assert.AreEqual("Kluwer", viewModel.Publisher);
            Assert.AreEqual("Tjeenk Willink", viewModel.OtherPublisher);
            Assert.AreEqual(2, LibraryCatalogUrls.Count);
            Assert.IsTrue(!LibraryCatalogUrls.Any(x => string.IsNullOrWhiteSpace(x.Url)));
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Success, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(2, viewModel.LawAreas.Count);
            Assert.AreEqual("Aanbestedingsrecht", viewModel.LawAreas.ElementAt(0));
            Assert.AreEqual(1, viewModel.Topics.Count);
            Assert.AreEqual("BTW", viewModel.Topics.ElementAt(0));
            Assert.AreEqual("Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950", viewModel.Annotation);
            Assert.AreEqual("https://localhost/LIWeb/documents/5754548?PreventCatalog=true", viewModel.PdfDocumentUrl);
        }

        /// <summary>
        /// Scenario: Test Edit method with zero id
        /// Expectation:Result should be bad request.
        /// </summary>
        [TestMethod]
        public void EditWithZeroIdTest()
        {
            //Arrange
            const long id = 0;

            //Act
            var actual = _target.Edit(id, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Edit method with post
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Document = GetDocumentFile();
            model.CoverImage = GetImageFile();
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(GetCatalog(id)).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.Exists(string.Empty)).Return(false).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.CreateDirectory(string.Empty)).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Exists(string.Empty)).Return(true).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Delete(string.Empty)).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.Save(new LibraryCatalogSaveRequest())).Return(new LibraryCatalogSaveResponse { Status = ResponseStatus.Success, CatalogId = id, AccessCode = "LICATALOG_2_NW", DocumentUrl = "https://test.legalintelligence.com//calalogs/1" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Bookshelf", actual.RouteValues["Action"]);
            Assert.AreEqual("LibraryCatalogs", actual.RouteValues["Controller"]);
        }

        /// <summary>
        /// Scenario: Test Edit method with post when validation fail
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenValidationFailTest()
        {
            //Arrange
            const long id = 1;
            var model = new LibraryCatalogViewModel();
            ValidateModel(_target, model);

            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetTopicsByCompanyId(1)).Return(new List<string> { "Topic1", "Topic2" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.AreEqual(2, viewModel.TopicList.Count);
        }

        /// <summary>
        /// Scenario: Test Edit method with post when author validation fail
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenAuthorValidationFailTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Authors.Add("test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test test");

            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetTopicsByCompanyId(1)).Return(new List<string> { "Topic1", "Topic2" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(3, viewModel.TopicList.Count);
        }

        /// <summary>
        /// Scenario: Test Edit method with post when keyword length is invalid.
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenKeywordsExceededLimitTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Keywords.Add("Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book.");
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetTopicsByCompanyId(1)).Return(new List<string> { "Topic1", "Topic2" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.FrontEndActionMessageViewModel.Messages.HasItem());
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "Keyword must contain less than {0} characters.", LibraryCatalog.Keyword), viewModel.FrontEndActionMessageViewModel.Messages.FirstOrDefault());
            Assert.AreEqual(3, viewModel.TopicList.Count);
        }

        /// <summary>
        /// Scenario: Test Edit method with post when url is empty
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenUrlIsEmptyTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.LibraryCatalogUrls.Add(new LibraryCatalogUrlViewModel { Title = "Solr Sharp" });
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.FrontEndActionMessageViewModel.Messages.HasItem());
            Assert.AreEqual("Url should not be empty.", viewModel.FrontEndActionMessageViewModel.Messages.FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test Edit method with post when url is empty
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenUrlAndUrlTitleAreEmptyTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.LibraryCatalogUrls.Add(new LibraryCatalogUrlViewModel { Title = "This is Solr sharp" });
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.FrontEndActionMessageViewModel.Messages.HasItem());
            Assert.AreEqual("Url should not be empty.", viewModel.FrontEndActionMessageViewModel.Messages.FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test Edit method with post when url length is invalid
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenUrlLengthInvalidTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.LibraryCatalogUrls.Add(new LibraryCatalogUrlViewModel { Url = "https://www.googleadservices.com/pagead/aclk?sa=L&ai=DChcSEwij0PfnoODrAhUGfysKHZjpDsoYABAAGgJzZg&ohost=www.google.com&cid=CAESQeD2owURl8QNVgFY9LYV6JNd7xcXmuhaN74WINlgkYTOVSBGh8TnwXk2zeXnVAuQ-2wWcZPfREvHr3iD5ue-GZpO&sig=AOD64_03_tK24P9xPf79zlUbvq19UmBbcA&q&adurl&ved=2ahUKEwij_e7noODrAhUrILcAHf2sAdgQ0Qx6BAgiEAE&cid=CAESQeD2owURl8QNVgFY9LYV6JNd7xcXmuhaN74WINlgkYTOVSBGh8TnwXk2zeXnVAuQ-2wWcZPfREvHr3iD5ue-GZpO&sig=AOD64_03_tK24P9xPf79zlUbvq19UmBbcA&q&adurl&ved=2ahUKEwij_e7noODrAhUrILcAHf2sAdgQ0Qx6BAgiEAE" });
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.FrontEndActionMessageViewModel.Messages.HasItem());
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "Url must contain less than {0} characters.", LI.Core.Database.Tables.LibraryCatalogUrl.Url), viewModel.FrontEndActionMessageViewModel.Messages.FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test Edit method with post when url name length is invalid
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenUrlNameLengthInvalidTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.LibraryCatalogUrls.Add(new LibraryCatalogUrlViewModel { Url = "https://www.googleadservices.com", Title = "Deliver services to users, no matter where they are, with speed and reliability—all on Google’s infrastructure.Efficiently capture, manage, process, and visualize data with Google Cloud data analytics products.Easily add sight, language, conversation, and structured data into your applications with plug-and-play tools." });
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.FrontEndActionMessageViewModel.Messages.HasItem());
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "Url name must contain less than {0} characters.", LI.Core.Database.Tables.LibraryCatalogUrl.Title), viewModel.FrontEndActionMessageViewModel.Messages.FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test Edit method with post with invalid url
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWithInvalidUrlTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.LibraryCatalogUrls.Add(new LibraryCatalogUrlViewModel { Url = "www.googleadservices.com", Title = "Deliver services to users." });
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.FrontEndActionMessageViewModel.Messages.HasItem());
            Assert.AreEqual("Invalid url.", viewModel.FrontEndActionMessageViewModel.Messages.FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test Edit method with post with duplicate authors and keywords
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWithDuplicateAuthorsAndKeywordsUrlTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Authors.AddRange(new List<string> { "Author-1", "author-1" });
            model.Keywords.AddRange(new List<string> { "Keyword-1", "keyword-1" });
            model.LibraryCatalogUrls.Add(new LibraryCatalogUrlViewModel { Url = "www.googleadservices.com", Title = "Deliver services to users." });
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.FrontEndActionMessageViewModel.Messages.HasItem());
            Assert.AreEqual(3, viewModel.FrontEndActionMessageViewModel.Messages.Count);
            Assert.AreEqual("Invalid url.", viewModel.FrontEndActionMessageViewModel.Messages.ElementAt(0));
            Assert.AreEqual("Remove duplicate author name.", viewModel.FrontEndActionMessageViewModel.Messages.ElementAt(1));
            Assert.AreEqual("Remove duplicate keyword.", viewModel.FrontEndActionMessageViewModel.Messages.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test Edit method with post when invalid catalog ID
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenInvalidCatalogIdTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);

            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Edit method with post when save fail
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWhenSaveFailTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Document = GetDocumentFile();
            model.CoverImage = GetImageFile();

            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(GetCatalog(id)).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.Exists(string.Empty)).Return(false).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.CreateDirectory(string.Empty)).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Exists(string.Empty)).Return(false).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Delete(string.Empty)).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.Save(new LibraryCatalogSaveRequest())).Return(new LibraryCatalogSaveResponse { Status = ResponseStatus.NoAccess }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Edit method with post and null model
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodAndNullModelTest()
        {
            //Arrange
            const long id = 1;

            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, (LibraryCatalogViewModel)null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
        }

        /// <summary>
        /// Scenario: Test Bookshelf method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void BookshelfTest()
        {
            //Arrange
            const long id = 1;
            var message = MessageType.Success.ToString();

            _mockLibraryCatalogServiceProxy.Expect(x => x.IsAccessible(1, 1)).Return(true).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCatalogInformation(1)).Return(new List<LibraryCatalogInformation>
            {
                new LibraryCatalogInformation
                {
                    Id = 1,
                    PlaceCode = "G1",
                    Material = "Boek",
                    Location = "L1",
                    Place = "P1"
                }
            }).IgnoreArguments();

            //Act
            var actual = _target.Bookshelf(id, message) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as BookshelfViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(1, viewModel.LibraryCatalogInformation.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Success, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test Bookshelf method when no data
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void BookshelfWhenNoDataTest()
        {
            //Arrange
            const long id = 1;

            _mockLibraryCatalogServiceProxy.Expect(x => x.IsAccessible(1, 1)).Return(true).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCatalogInformation(1)).Return(new List<LibraryCatalogInformation>()).IgnoreArguments();

            //Act
            var actual = _target.Bookshelf(id, (string)null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as BookshelfViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(1, viewModel.LibraryCatalogInformation.Count);
            Assert.IsNull(viewModel.FrontEndActionMessageViewModel);
        }

        /// <summary>
        /// Scenario: Test Bookshelf method when invalid catalog
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void BookshelfWhenInvalidCatalogTest()
        {
            //Arrange
            const long id = 1;

            _mockLibraryCatalogServiceProxy.Expect(x => x.IsAccessible(1, 1)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Bookshelf(id, (string)null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Bookshelf method with post method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void BookshelfWithPostMethodTest()
        {
            //Arrange
            const long id = 1;
            var model = new BookshelfViewModel
            {
                LibraryCatalogInformation = new List<LibraryCatalogInformationViewModel>
                {
                    new LibraryCatalogInformationViewModel
                    {
                        Id = 1,
                        PlaceCode = "G1",
                        Material = "Boek",
                        Location = "L1"
                    }
                }
            };

            _mockLibraryCatalogServiceProxy.Expect(x => x.IsAccessible(1, 1)).Return(true).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.SaveLibraryCatalogInformation(new LibraryCatalogInformationSaveRequest())).Return(new LibraryCatalogInformationSaveResponse { Status = ResponseStatus.Success }).IgnoreArguments();

            //Act
            var actual = _target.Bookshelf(id, model) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Bookshelf", actual.RouteValues["Action"]);
            Assert.AreEqual("LibraryCatalogs", actual.RouteValues["Controller"]);
        }

        /// <summary>
        /// Scenario: Test Bookshelf method with post method when invalid data
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void BookshelfWithPostMethodWhenInvalidDataTest()
        {
            //Arrange
            const long id = 1;
            var model = new BookshelfViewModel();

            _mockLibraryCatalogServiceProxy.Expect(x => x.IsAccessible(1, 1)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Bookshelf(id, model) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Cancel method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void CancelTest()
        {
            //Act
            var actual = _target.Cancel() as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Index", actual.RouteValues["Action"]);
        }

        /// <summary>
        /// Scenario: Test method to load remove catalog without any document.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LoadRemoveCatalogWithInvalidRequestTest()
        {
            //Act
            var actual = _target.LoadRemoveCatalog(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to load remove catalog documents.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LoadRemoveCatalogTest()
        {
            //Arrange
            var documentIds = new List<string> { "152423", "152424", "152425" };

            //Act
            var actual = _target.LoadRemoveCatalog(documentIds) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model as ICollection<string>;
            Assert.IsNotNull(viewmodel);
            Assert.IsTrue(viewmodel.HasItem());
            CollectionAssert.AreEqual(documentIds, viewmodel.ToList());
        }

        /// <summary>
        /// Scenario: Test method without documents.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RemoveCatalogDocumentsWithoutDocumentsTest()
        {
            //Arrange
            const string expectedErrorMessage = "Invalid data or operation. Please retry.";

            //Act
            var actual = _target.RemoveCatalogDocuments(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsNotNull(actual.GetObject<object>("response"));
            var frontEndActionMessageViewModel = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(frontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, frontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(expectedErrorMessage, frontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to remove catalog documents.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RemoveCatalogDocumentsWithUnauthorizedAccessTest()
        {
            //Arrange
            var documentIds = new List<string> { "152423", "152424", "152425" };
            SessionManager.UserId = 114909;
            _mockLibraryCatalogServiceProxy.Expect(x => x.Delete(null)).IgnoreArguments().Return(new List<string> { "152423", "152424", "152425" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCoverImageFilesNameByDocumentIds(null)).IgnoreArguments().Return(new List<string>());
            const string expectedErrorMessage = "Delete catalog document(s) request is not valid, It has unauthorized document(s) or document(s) not found.";

            //Act
            var actual = _target.RemoveCatalogDocuments(documentIds) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsNotNull(actual.GetObject<object>("response"));
            var frontEndActionMessageViewModel = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(frontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, frontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(expectedErrorMessage, frontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to remove catalog documents but failed to remove.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RemoveCatalogDocumentsWhenFailedToRemoveTest()
        {
            //Arrange
            var documentIds = new List<string> { "152423", "152424", "152425" };
            SessionManager.UserId = 114909;
            _mockLibraryCatalogServiceProxy.Expect(x => x.Delete(null)).IgnoreArguments().Return(new List<string>()).IgnoreArguments();
            const string expectedErrorMessage = "There is some problem, unable to process your request.";

            //Act
            var actual = _target.RemoveCatalogDocuments(documentIds) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsNotNull(actual.GetObject<object>("response"));
            var frontEndActionMessageViewModel = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(frontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, frontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(expectedErrorMessage, frontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to remove catalog documents.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RemoveCatalogDocumentsTest()
        {
            //Arrange
            var documentIds = new List<string> { "152423", "152424", "152425" };
            SessionManager.UserId = 114907;
            _mockLibraryCatalogServiceProxy.Expect(x => x.Delete(null)).IgnoreArguments().Return(new List<string> { "152423", "152424", "152425" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCoverImageFilesNameByDocumentIds(null)).IgnoreArguments().Return(new List<string> { "16d61b7f-12c4-4980-9002-e29cc6409d0f.jpg", "961fa9bd-6000-4d04-af5a-47e62231d061.jpg", "4ae72310-7e4d-49e1-b834-59a61c91e93a.jpg" });
            _mockFileWrapper.Expect(x => x.Exists(string.Empty)).Return(true).Repeat.Times(documentIds.Count).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Delete(string.Empty)).Repeat.Times(documentIds.Count).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.RemoveCatalogDocuments(null)).IgnoreArguments();
            const string expectedSuccessMessage = "The removal request for the catalog is being processed. This will take some time.";

            //Act
            var actual = _target.RemoveCatalogDocuments(documentIds) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsNotNull(actual.GetObject<object>("response"));
            var frontEndActionMessageViewModel = actual.GetObject<FrontEndActionMessageViewModel>("response");
            Assert.IsNotNull(frontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Success, frontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(expectedSuccessMessage, frontEndActionMessageViewModel.Message);
            _mockLibraryCatalogServiceProxy.VerifyAllExpectations();
            _mockFileWrapper.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: User enter search term in text box.
        /// Expectation: related search authors will display. 
        /// </summary>
        [TestMethod]
        public void GetAuthorsWithSearchResultTest()
        {
            //Arrange
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetAutoCompleteAuthors(null)).Return(AutoCompleteAuthorSuggestions).IgnoreArguments();
            const string query = "kl";

            //Act
            var actual = _target.GetAuthors(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var authorAutocompleteList = actual.Data as List<string>;
            Assert.IsNotNull(authorAutocompleteList);
            Assert.AreEqual(10, authorAutocompleteList.Count);
            Assert.AreEqual("Klaassen, C.J.M.", authorAutocompleteList.ElementAt(0));
            Assert.AreEqual("Klomp, R.J.Q.", authorAutocompleteList.ElementAt(1));
            Assert.AreEqual("Kleijn, X.", authorAutocompleteList.ElementAt(2));
            Assert.AreEqual("Kleijn, W.M.", authorAutocompleteList.ElementAt(3));
            Assert.AreEqual("Kloosterhuis, H.T.M.", authorAutocompleteList.ElementAt(4));
            Assert.AreEqual("Kloosterman, A.M.", authorAutocompleteList.ElementAt(5));
            Assert.AreEqual("Kluiver de, H.J.", authorAutocompleteList.ElementAt(6));
            Assert.AreEqual("Klinkert-Cino, J.A.M.", authorAutocompleteList.ElementAt(7));
            Assert.AreEqual("Driessen-Kleijn, J.I.", authorAutocompleteList.ElementAt(8));
            Assert.AreEqual("Kloostra, J.", authorAutocompleteList.ElementAt(9));
        }

        /// <summary>
        /// Scenario: User enter search term in text box.
        /// Expectation: search result will be empty. 
        /// </summary>
        [TestMethod]
        public void GetAuthorsWithNullSearchResultTest()
        {
            //Arrange
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetAutoCompleteAuthors(null)).Return(null).IgnoreArguments();
            const string query = "kl";

            //Act
            var actual = _target.GetAuthors(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var authorAutocompleteList = actual.Data as List<string>;
            Assert.IsNotNull(authorAutocompleteList);
            Assert.AreEqual(0, authorAutocompleteList.Count);
        }

        /// <summary>
        /// Scenario: Get book metadata with empty isbn.
        /// Expectation: search result will be empty. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetBookMetadataWithEmptyIsbnTest()
        {
            //Act
            var actual = _target.GetBookMetadata(string.Empty) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual.Data as JsonResponse;
            Assert.IsNotNull(actualResponse);
            Assert.IsTrue(!actualResponse.Success);
        }

        /// <summary>
        /// Scenario: Get book metadata with invalid isbn.
        /// Expectation: search result will be empty. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetBookMetadataWithInvalidIsbnTest()
        {
            //Act
            var actual = _target.GetBookMetadata("978904115835X") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual.Data as JsonResponse;
            Assert.IsNotNull(actualResponse);
            Assert.IsTrue(!actualResponse.Success);
        }

        /// <summary>
        /// Scenario: Get book metadata with isbn.
        /// Expectation: search result will be empty. 
        /// </summary>
        [TestMethod]
        public void GetBookMetadataTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetBookMetadata("9789041158352")).Return(GetBookMetadata()).IgnoreArguments();
            var publicationDate = new DateTime(2020, 08, 14, 08, 24, 00);

            //Act
            var actual = _target.GetBookMetadata("9789041158352") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual.Data as JsonResponse;
            Assert.IsNotNull(actualResponse);
            Assert.IsTrue(actualResponse.Success);
            Assert.IsNotNull(actualResponse.Data);
            var bookMetaDataResponse = actualResponse.Data as BookMetadataResponse;
            Assert.IsNotNull(bookMetaDataResponse);
            Assert.AreEqual("MAS-2020 - Directors’ Liability: A Worldwide Review", bookMetaDataResponse.Title);
            Assert.AreEqual("MAS-2020", bookMetaDataResponse.PublicationNumber);
            Assert.AreEqual("Kluwer Law International", bookMetaDataResponse.Publisher);
            Assert.AreEqual("9789041158352", bookMetaDataResponse.Isbn);
            Assert.AreEqual("<p>This acclaimed reference book for international business lawyers first appeared in 2006, with a second edition in 2010. Now in its third edition, and once again published in conjunction with the International Bar Association, this comparative study of a crucial issue in corporate law gives practitioners a powerful and decisive tool for ascertaining and comparing the law affecting directors’ liability in today’s globalizing economies.</p> <p></p> <p>Covering nearly fifty jurisdictions worldwide (including eight not previously covered), the third edition affords senior lawyers in major firms the opportunity to provide concise, detailed, and easy-to-understand summaries on his or her home law on directors’ liability. Authors whose research appeared in earlier editions have updated their chapters, and the case law summarized and analysed now reflects published cases through the end of March 2016.</p> <p></p> <p>The contributions describe the relevant law in force in each particular jurisdiction, along with an insightful discussion of trends and future prospects. For each of the different jurisdictions the authors detail and explain such factors as the following:</p> <p></p> <ul> <li>- national legal theories of director liabilities;</li> <li>- recent cases dealing with directors’ liability;</li> <li>- corporate governance; and</li> <li>- indemnification and insurance.</li> </ul> <p></p> <p>Where applicable, coverage also includes the legal implications of jurisdictional variations in such matters as judicial review, lawyer directorship, directors’ reliance on outside professionals, and the effect of the European Action Plan. References have been thoroughly updated throughout, and include many new online sources.</p> <p></p> <p>This publication will be of enormous value to legal practitioners, whether in private practice or in the legal department of a globally active company, as a comprehensive and easy means of access to the law of foreign jurisdictions on directors’ liability.</p>", bookMetaDataResponse.Summary);
            Assert.AreEqual("9789041158352", bookMetaDataResponse.Isbn);
            CollectionAssert.AreEqual(new[] { "Loos, A." }, bookMetaDataResponse.Authors.ToArray());
            CollectionAssert.AreEqual(new[] { "Keyword-1", "Keyword-2", "Keyword-3" }, bookMetaDataResponse.Keywords.ToArray());
            CollectionAssert.AreEqual(new[] { "Buitenlands Recht/Religieus recht" }, bookMetaDataResponse.LawAreas.ToArray());
            CollectionAssert.AreEqual(new[] { "Boeken" }, bookMetaDataResponse.DocumentTypes.ToArray());
            Assert.AreEqual("5", bookMetaDataResponse.Edition);
            Assert.AreEqual("Topic of MAS-2020", bookMetaDataResponse.Topics.ElementAt(0));
            Assert.AreEqual(publicationDate.Date, bookMetaDataResponse.PublicationDate);
            Assert.AreEqual(publicationDate.Year, bookMetaDataResponse.IssueYear);
            Assert.AreEqual("International Bar Association Series Set", bookMetaDataResponse.SeriesName);
        }

        /// <summary>
        /// Scenario: Get book metadata with old version of isbn number.
        /// Expectation: search result will be empty. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetBookMetadataWithOldVersionOfIsbnNumberTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetBookMetadata("9789041158")).Return(GetOldVersionIsbnBookMetadata()).IgnoreArguments();
            var publicationDate = new DateTime(2020, 08, 14, 08, 24, 00);

            //Act
            var actual = _target.GetBookMetadata("9789041158") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual.Data as JsonResponse;
            Assert.IsNotNull(actualResponse);
            Assert.IsTrue(actualResponse.Success);
            Assert.IsNotNull(actualResponse.Data);
            var bookMetaDataResponse = actualResponse.Data as BookMetadataResponse;
            Assert.IsNotNull(bookMetaDataResponse);
            Assert.AreEqual("MAS-2020 - Directors’ Liability: A Worldwide Review", bookMetaDataResponse.Title);
            Assert.AreEqual("MAS-2020", bookMetaDataResponse.PublicationNumber);
            Assert.AreEqual("Kluwer Law International", bookMetaDataResponse.Publisher);
            Assert.AreEqual("9789041158", bookMetaDataResponse.Isbn);
            Assert.AreEqual("<p>This acclaimed reference book for international business lawyers first appeared in 2006, with a second edition in 2010. Now in its third edition, and once again published in conjunction with the International Bar Association, this comparative study of a crucial issue in corporate law gives practitioners a powerful and decisive tool for ascertaining and comparing the law affecting directors’ liability in today’s globalizing economies.</p> <p></p> <p>Covering nearly fifty jurisdictions worldwide (including eight not previously covered), the third edition affords senior lawyers in major firms the opportunity to provide concise, detailed, and easy-to-understand summaries on his or her home law on directors’ liability. Authors whose research appeared in earlier editions have updated their chapters, and the case law summarized and analysed now reflects published cases through the end of March 2016.</p> <p></p> <p>The contributions describe the relevant law in force in each particular jurisdiction, along with an insightful discussion of trends and future prospects. For each of the different jurisdictions the authors detail and explain such factors as the following:</p> <p></p> <ul> <li>- national legal theories of director liabilities;</li> <li>- recent cases dealing with directors’ liability;</li> <li>- corporate governance; and</li> <li>- indemnification and insurance.</li> </ul> <p></p> <p>Where applicable, coverage also includes the legal implications of jurisdictional variations in such matters as judicial review, lawyer directorship, directors’ reliance on outside professionals, and the effect of the European Action Plan. References have been thoroughly updated throughout, and include many new online sources.</p> <p></p> <p>This publication will be of enormous value to legal practitioners, whether in private practice or in the legal department of a globally active company, as a comprehensive and easy means of access to the law of foreign jurisdictions on directors’ liability.</p>", bookMetaDataResponse.Summary);
            CollectionAssert.AreEqual(new[] { "Loos, A." }, bookMetaDataResponse.Authors.ToArray());
            CollectionAssert.AreEqual(new[] { "Keyword-1", "Keyword-2", "Keyword-3" }, bookMetaDataResponse.Keywords.ToArray());
            CollectionAssert.AreEqual(new[] { "Buitenlands Recht/Religieus recht" }, bookMetaDataResponse.LawAreas.ToArray());
            CollectionAssert.AreEqual(new[] { "Boeken" }, bookMetaDataResponse.DocumentTypes.ToArray());
            Assert.AreEqual("5", bookMetaDataResponse.Edition);
            Assert.AreEqual("Topic of MAS-2020", bookMetaDataResponse.Topics.ElementAt(0));
            Assert.AreEqual(publicationDate.Date, bookMetaDataResponse.PublicationDate);
            Assert.AreEqual(publicationDate.Year, bookMetaDataResponse.IssueYear);
            Assert.AreEqual("International Bar Association Series Set", bookMetaDataResponse.SeriesName);
        }

        /// <summary>
        /// Scenario: Get book metadata with old version of isbn number.
        /// Expectation: search result will be empty. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetBookMetadataWithInvalidIsbnInputTest()
        {
            //Arrange
            const string isbnWhichExceedDatabaseFieldLength = "DSC-9789d41F15-89T554H";
            SessionManager.UserId = 114907;
            _mockLibraryCatalogServiceProxy.VerifyAllExpectations();

            //Act
            var actual = _target.GetBookMetadata(isbnWhichExceedDatabaseFieldLength) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual.Data as JsonResponse;
            Assert.IsNotNull(actualResponse);
            Assert.IsFalse(actualResponse.Success);
            Assert.IsNull(actualResponse.Data);
            Assert.AreEqual("ISBN number is not valid. Maximum 20 characters(characters + digits + symbol) are  allowed as ISBN number.", actualResponse.Message);
        }

        /// <summary>
        /// Scenario: Test method for testing the export method.
        /// Expectation: Expected response should not be null.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var requestData = new LibraryCatalogRequest();
            requestData.DocumentIds.AddRange(new List<string> { "1234567", "3456789" });
            requestData.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Arbeids/Sociaal Recht" });
            _mockLibraryCatalogServiceProxy.Expect(x => x.Export(LibraryCatalogExportRequest())).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Export(requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method for testing the export method when search was performed on book code.
        /// Expectation: Expected response should not be null.
        /// </summary>
        [TestMethod]
        public void ExportBookCodeResultTest()
        {
            //Arrange
            var requestData = new LibraryCatalogRequest { SearchText = "B1004", CatalogSearchBy = SearchByOption.BookCode, CatalogFilter = CatalogFilter.CheckIn };
            requestData.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Arbeids/Sociaal Recht" });
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalogDocumentIds(null, 0)).IgnoreArguments().Return(new List<string>{ "44015285", "44015286" });
            _mockLibraryCatalogServiceProxy.Expect(x => x.Export(LibraryCatalogExportRequest())).Return(ResponseStatus.Success).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCheckInDocumentIds(1, false)).IgnoreArguments().Return(new List<string> { "44015285", "44015286" });

            //Act
            var actual = _target.Export(requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for testing the export with invalid book code.
        /// Expectation: Expected response should not be null.
        /// </summary>
        [TestMethod]
        public void ExportWithInvalidBookCodeSearchTest()
        {
            //Arrange
            var requestData = new LibraryCatalogRequest { SearchText = "B1004", CatalogSearchBy = SearchByOption.BookCode };
            requestData.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Arbeids/Sociaal Recht" });
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalogDocumentIds(null, 0)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.Export(requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for testing the export method for invalid data.
        /// Expectation: Expected response should not be null.
        /// </summary>
        [TestMethod]
        public void ExportForInvalidDataTest()
        {
            //Arrange
            var requestData = new LibraryCatalogRequest();
            requestData.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Arbeids/Sociaal Recht" });
            _mockLibraryCatalogServiceProxy.Expect(x => x.Export(LibraryCatalogExportRequest())).Return(ResponseStatus.Invalid).IgnoreArguments();

            //Act
            var actual = _target.Export(requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Edit method with post when validation fail
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IsLibraryBookCoverImageTest()
        {
            //Arrange
            var model = GetCatalogViewModelForIsbnSearch();
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetImageDocumentId("5444785468924")).Return("5754548").IgnoreArguments();
            MockLocalContentProviderServiceProxy.Expect(x => x.GetThumbnailImage("5754548", string.Empty)).IgnoreArguments().Return(DocumentContent).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.Save(new LibraryCatalogSaveRequest())).Return(new LibraryCatalogSaveResponse { Status = ResponseStatus.Success, CatalogId = 1, AccessCode = "LICATALOG_2_NW", DocumentUrl = "https://test.legalintelligence.com//calalogs/1" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(null, model) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test load topics.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadTopicsTest()
        {
            //Act
            var actual = _target.Topics() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Gets the topics for null data test.
        /// Expectation: Result should  be null.
        /// </summary>
        [TestMethod]
        public void GetTopicsForNullDataTest()
        {
            var response = new LibraryCatalogTopicResponse
            {
                TotalResult = 10
            };
            response.LibraryCatalogTopic.AddRange(LibraryCatalogTopicListItem);
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetTopics(0, 832)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetTopics(12) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: When the user  add catalog on homepage.
        /// Expectation: Response should not be null and returns partial view with appropriate view model.
        /// </summary>
        [TestMethod]
        public void GetTopicsTest()
        {
            // Arrange
            const int startOffset = 0;
            const int companyId = 832;
            var response = new LibraryCatalogTopicResponse
            {
                TotalResult = 10
            };
            response.LibraryCatalogTopic.AddRange(LibraryCatalogTopicListItem);
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetTopics(startOffset, companyId)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.GetTopics(0) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsNotNull(actual.GetObject<object>("response"));
        }

        /// <summary>
        /// Scenario: Test method to test Load edit library catalog topic for null data.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadEditLibraryCatalogTopicTestForNullDataTest()
        {
            //Act
            var actual = _target.LoadEditLibraryCatalogTopic(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        ///Scenario: Test method to test Loads the edit library catalog topic lightBox.
        ///Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadEditLibraryCatalogTopicTest()
        {
            //Act
            var actual = _target.LoadEditLibraryCatalogTopic(LibraryCatalogTopicViewModel) as PartialViewResult;

            //Arrange
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model;
            Assert.IsNotNull(viewmodel);
        }

        /// <summary>
        /// Scenario: Test method to test Load delete library catalog topic view for null data.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadDeleteLibraryCatalogTopicForNullDataTest()
        {
            //Act
            var actual = _target.LoadDeleteLibraryCatalogTopic(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method to test Load delete library catalog topic lightBox.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLibraryCatalogTopicTest()
        {
            //Act
            var actual = _target.LoadDeleteLibraryCatalogTopic(LibraryCatalogTopicViewModel) as PartialViewResult;

            //Arrange
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model;
            Assert.IsNotNull(viewmodel);
        }

        /// <summary>
        /// Scenario: Test method to test Save library catalog topic method for null request.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveLibraryCatalogTopicForNullRequestTest()
        {
            //Act
            var actual = _target.SaveLibraryCatalogTopic(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test method to test Save library catalog topic method for already existing topic.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveLibraryCatalogTopicForAlreadyExistingTopicTest()
        {
            // Arrange
            var libraryCatalogTopicRequest = new LibraryCatalogTopicRequest
            {
                CompanyId = 832,
                StartOffset = 2,
                Topic = "Rubriek",
                TopicId = 12345,
                AddedOn = DateTime.Now
            };
            _mockLibraryCatalogServiceProxy.Expect(x => x.SaveLibraryCatalogTopic(libraryCatalogTopicRequest)).Return(ResponseStatus.AlreadyExist).IgnoreArguments();

            //Act
            var actual = _target.SaveLibraryCatalogTopic(LibraryCatalogTopicViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test method to test Save library catalog topic method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveLibraryCatalogTopicTest()
        {
            // Arrange
            var libraryCatalogTopicRequest = new LibraryCatalogTopicRequest
            {
                CompanyId = 832,
                StartOffset = 2,
                Topic = "Rubriek",
                TopicId = 12345,
                AddedOn = DateTime.Now
            };
            _mockLibraryCatalogServiceProxy.Expect(x => x.SaveLibraryCatalogTopic(libraryCatalogTopicRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveLibraryCatalogTopic(LibraryCatalogTopicViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test method to test Save library catalog topic method when no access.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveLibraryCatalogTopicForNoAccessTest()
        {
            // Arrange
            var libraryCatalogTopicRequest = new LibraryCatalogTopicRequest
            {
                CompanyId = 832,
                StartOffset = 2,
                Topic = "Rubriek",
                TopicId = 12345,
                AddedOn = DateTime.Now
            };
            _mockLibraryCatalogServiceProxy.Expect(x => x.SaveLibraryCatalogTopic(libraryCatalogTopicRequest)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.SaveLibraryCatalogTopic(LibraryCatalogTopicViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method to test delete library catalog topic method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteLibraryCatalogTopicTest()
        {
            // Arrange
            const int id = 33;
            const int companyId = 832;
            _mockLibraryCatalogServiceProxy.Expect(x => x.DeleteLibraryCatalogTopic(id, companyId)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.DeleteLibraryCatalogTopic(id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test method to test delete library catalog topic method for no access response.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteLibraryCatalogTopicForNoAccessTest()
        {
            // Arrange
            const int id = 1234;
            const int companyId = 832;
            _mockLibraryCatalogServiceProxy.Expect(x => x.DeleteLibraryCatalogTopic(id, companyId)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.DeleteLibraryCatalogTopic(id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test method to test delete library catalog topic method for no data.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteLibraryCatalogTopicForNoDataTest()
        {
            // Arrange
            const int id = -2;
            const int companyId = 832;
            _mockLibraryCatalogServiceProxy.Expect(x => x.DeleteLibraryCatalogTopic(id, companyId)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.DeleteLibraryCatalogTopic(id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test Edit method with post with duplicate and invalid length of law areas and topics.
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWithDuplicateAndInvalidLengthLawAreasAndTopicsTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.LawAreas.AddRange(new List<string> { "Algemeen", "Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht Aanbestedingsrecht" });
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            model.Topics.AddRange(new List<string> { "BTW", "Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1 Topic1" });
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetTopicsByCompanyId(1)).Return(new List<string> { "Topic1", "Topic2" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.IsTrue(viewModel.FrontEndActionMessageViewModel.Messages.HasItem());
            Assert.AreEqual(4, viewModel.FrontEndActionMessageViewModel.Messages.Count);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "Law area must contain less than {0} characters.", LibraryCatalog.LawArea), viewModel.FrontEndActionMessageViewModel.Messages.ElementAt(0));
            Assert.AreEqual("Remove duplicate law area.", viewModel.FrontEndActionMessageViewModel.Messages.ElementAt(1));
            Assert.AreEqual(4, viewModel.TopicList.Count);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, "Topic must contain less than {0} characters.", LibraryCatalog.Topic), viewModel.FrontEndActionMessageViewModel.Messages.ElementAt(2));
            Assert.AreEqual("Remove duplicate topic.", viewModel.FrontEndActionMessageViewModel.Messages.ElementAt(3));
        }

        /// <summary>
        /// Scenario: Test Edit method with post with invalid law areas and document type.
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodWithInvalidLawAreasAndDocumentTypeTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.DocumentType = "test";
            model.LawAreas.AddRange(new List<string> { "Arbeidsrecht" });
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(4, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
        }

        /// <summary>
        /// Scenario: Test Edit method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithNullResponseTest()
        {
            //Arrange
            const long id = 1;
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(null).IgnoreArguments();
            
            //Act
            var actual = _target.Edit(id, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Edit method with post
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditPostMethodWithRemoveFileRequestTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Document = GetDocumentFile();
            model.CoverImage = GetImageFile();
            model.FileOperation = FileOperation.Remove;
            model.CoverImageOperation = FileOperation.Remove;
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(GetCatalog(id)).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.Exists(string.Empty)).Return(false).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.CreateDirectory(string.Empty)).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Exists(string.Empty)).Return(true).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Delete(string.Empty)).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.Save(new LibraryCatalogSaveRequest())).Return(new LibraryCatalogSaveResponse { Status = ResponseStatus.Success, CatalogId = id, AccessCode = "LICATALOG_2_NW", DocumentUrl = "https://test.legalintelligence.com//calalogs/1" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.RemoveCoverImage(new RemoveCoverImageRequest())).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.RemoveFile(new RemoveFileRequest())).Return(true).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Bookshelf", actual.RouteValues["Action"]);
            Assert.AreEqual("LibraryCatalogs", actual.RouteValues["Controller"]);
        }

        /// <summary>
        /// Scenario: Test Edit method with post
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditPostMethodWithUploadFileRequestTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Document = GetPdfDocumentFile();
            model.CoverImage = GetImageFile();
            model.FileOperation = FileOperation.Upload;
            SessionManager.CompanyId = 2;
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(GetCatalog(id)).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.Exists(string.Empty)).Return(false).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.CreateDirectory(string.Empty)).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Exists(string.Empty)).Return(true).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Delete(string.Empty)).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.Save(new LibraryCatalogSaveRequest())).Return(new LibraryCatalogSaveResponse { Status = ResponseStatus.Success, CatalogId = id, AccessCode = "LICATALOG_2_NW", DocumentUrl = "https://test.legalintelligence.com//calalogs/1" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.RemoveFile(new RemoveFileRequest())).Return(true).IgnoreArguments();
            _mockFileUploader.Expect(x => x.Upload(new FileUploadRequest())).Return("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/2/Catalog/08d3ddbf-eac5-4e2e-946e-bc061ef0d42e.pdf").IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Bookshelf", actual.RouteValues["Action"]);
            Assert.AreEqual("LibraryCatalogs", actual.RouteValues["Controller"]);
        }

        /// <summary>
        /// Scenario: Test Edit method with post
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(AggregateException))]
        public void EditPostMethodWithUploadFileRequestThrowsExceptionTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Document = GetPdfDocumentFile();
            model.CoverImage = GetImageFile();
            model.FileOperation = FileOperation.Upload;
            SessionManager.CompanyId = 2;
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(GetCatalog(id)).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.Exists(string.Empty)).Return(false).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.CreateDirectory(string.Empty)).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Exists(string.Empty)).Return(true).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Delete(string.Empty)).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.Save(new LibraryCatalogSaveRequest())).Return(new LibraryCatalogSaveResponse { Status = ResponseStatus.Success, CatalogId = id, AccessCode = "LICATALOG_2_NW", DocumentUrl = "https://test.legalintelligence.com//calalogs/1" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.RemoveFile(new RemoveFileRequest())).Return(true).IgnoreArguments();
            _mockFileUploader.Expect(x => x.Upload(new FileUploadRequest())).Throw(new AggregateException()).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Bookshelf", actual.RouteValues["Action"]);
            Assert.AreEqual("LibraryCatalogs", actual.RouteValues["Controller"]);
        }

        /// <summary>
        /// Scenario: Test Bookshelf method with post method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void BookshelfPostMethodFailureTest()
        {
            //Arrange
            const long id = 1;
            var model = new BookshelfViewModel
            {
                LibraryCatalogInformation = new List<LibraryCatalogInformationViewModel>
                {
                    new LibraryCatalogInformationViewModel
                    {
                        Id = 1,
                        PlaceCode = "G1",
                        Material = "Boek",
                        Location = "L1"
                    }
                }
            };

            _mockLibraryCatalogServiceProxy.Expect(x => x.IsAccessible(1, 1)).Return(true).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.SaveLibraryCatalogInformation(new LibraryCatalogInformationSaveRequest())).Return(new LibraryCatalogInformationSaveResponse { Status = ResponseStatus.Failure }).IgnoreArguments();

            //Act
            var actual = _target.Bookshelf(id, model) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Edit method with post when failure returned in response.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void EditWithPostMethodFailureTest()
        {
            //Arrange
            const long id = 1;
            var model = GetCatalogViewModel(id);
            model.Document = GetDocumentFile();
            model.CoverImage = GetImageFile();
            _mockLawAreaServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" }).IgnoreArguments();
            _mockPublisherServiceProxy.Expect(x => x.GetPublishers(1)).Return(new List<string> { "Kluwer", "SDU" }).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalog(1, 1)).Return(GetCatalog(id)).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.Exists(string.Empty)).Return(false).IgnoreArguments();
            _mockDirectoryWrapper.Expect(x => x.CreateDirectory(string.Empty)).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Exists(string.Empty)).Return(true).IgnoreArguments();
            _mockFileWrapper.Expect(x => x.Delete(string.Empty)).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.Save(new LibraryCatalogSaveRequest())).Return(new LibraryCatalogSaveResponse { Status = ResponseStatus.Failure, CatalogId = id, AccessCode = "LICATALOG_2_NW", DocumentUrl = "https://test.legalintelligence.com//calalogs/1" }).IgnoreArguments();

            //Act
            var actual = _target.Edit(id, model) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryCatalogViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(11, viewModel.DocumentTypes.Count);
            Assert.AreEqual(5, viewModel.LawAreaList.Count);
            Assert.AreEqual(3, viewModel.Publishers.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test Bookshelf method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void BookshelfWhenMessageTypeWarningTest()
        {
            //Arrange
            const long id = 1;
            var message = MessageType.Warning.ToString();
            _mockLibraryCatalogServiceProxy.Expect(x => x.IsAccessible(1, 1)).Return(true).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCatalogInformation(1)).Return(new List<LibraryCatalogInformation>
            {
                new LibraryCatalogInformation
                {
                    Id = 1,
                    PlaceCode = "G1",
                    Material = "Boek",
                    Location = "L1",
                    Place = "P1"
                }
            }).IgnoreArguments();

            //Act
            var actual = _target.Bookshelf(id, message) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as BookshelfViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(1, viewModel.LibraryCatalogInformation.Count);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Success, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method to check duplicate book code.
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void CheckDuplicateBookCodeTest()
        {
            //Arrange
            SessionManager.CompanyId = 1;
            var request = new LibraryCatalogBookCodeValidationViewModel
            {
                LibraryCatalogId = 1
            };
            request.LibraryBookCodeInformation.AddRange(LibraryBookCodes);
            _mockLibraryCatalogServiceProxy.Expect(x => x.CheckDuplicateBookCode(new LibraryCatalogBookCodeValidationRequest())).Return(LibraryCatalogInformationSaveResponse).IgnoreArguments();

            //Act
            var actual = _target.CheckDuplicateBookCode(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(ResponseStatus.InError, actual.GetObject<string>("Status"));
        }

        /// <summary>
        /// Scenario: Test method to check duplicate book code when request is null.
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void CheckDuplicateBookCodeWithNullRequestTest()
        {
            //Act
            var actual = _target.CheckDuplicateBookCode(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for testing the export when request is null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ExportWithNullRequestTest()
        {
            //Act
            var actual = _target.Export(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual("Invalid data or operation. Please retry.", actual.GetObject<string>("errorMessage"));
        }

        /// <summary>
        /// Scenario: Test method for testing the export method for library filter checkout.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ExportWithLibraryFilterCheckoutTest()
        {
            //Arrange
            var requestData = new LibraryCatalogRequest { SearchText = "B1004", CatalogSearchBy = SearchByOption.BookCode, CatalogFilter = CatalogFilter.Checkout };
            requestData.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Arbeids/Sociaal Recht" });
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetLibraryCatalogDocumentIds(null, 0)).IgnoreArguments().Return(new List<string> { "44015285", "44015286" });
            _mockLibraryCatalogServiceProxy.Expect(x => x.Export(LibraryCatalogExportRequest())).Return(ResponseStatus.Success).IgnoreArguments();
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCheckoutDocumentIds(1, false)).IgnoreArguments().Return(new List<string> { "44015285", "44015286" });

            //Act
            var actual = _target.Export(requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method to load catalog user selection.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LoadCatalogUserSelectionTest()
        {
            //Arrange
            var libraryCatalogUserSelectionViewModel = new LibraryCatalogUserSelectionViewModel { Id = 1, CompanyId = 101, DocumentId = "111", UserId = 11 };

            //Act
            var actual = _target.LoadCatalogUserSelection(libraryCatalogUserSelectionViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model as LibraryCatalogUserSelectionViewModel;
            Assert.IsNotNull(viewmodel);
            Assert.AreEqual(1, viewmodel.Id);
            Assert.AreEqual(101, viewmodel.CompanyId);
            Assert.AreEqual("111", viewmodel.DocumentId);
            Assert.AreEqual(11, viewmodel.UserId);
        }

        /// <summary>
        /// Scenario: Test method for AutoCompleteUserCatalogList method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void AutoCompleteUserCatalogListTest()
        {
            //Arrange
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetUserAutoCompleteListForCatalog(string.Empty, 1)).Return(AutoCompleteUserList).IgnoreArguments();

            //Act
            var actual = _target.AutoCompleteUserCatalogList(string.Empty) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var autoCompleteUserResults = actual.Data as AutoCompleteUserResults;
            Assert.IsNotNull(autoCompleteUserResults);
            Assert.AreEqual(2, autoCompleteUserResults.Suggestions.Count);
            Assert.AreEqual("1", autoCompleteUserResults.Suggestions.ElementAt(0).Data);
            Assert.AreEqual("user1 - user1@test.comx", autoCompleteUserResults.Suggestions.ElementAt(0).Value);
            Assert.AreEqual("2", autoCompleteUserResults.Suggestions.ElementAt(1).Data);
            Assert.AreEqual("user2 - user2@test.comx", autoCompleteUserResults.Suggestions.ElementAt(1).Value);
        }

        /// <summary>
        /// Scenario: Test method to test UpdateCheckInStatus method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void UpdateCheckInStatusTest()
        {
            //Arrange
            _mockLibraryCatalogServiceProxy.Expect(x => x.UpdateCheckInStatus(LibraryCatalogBorrowRequest)).IgnoreArguments();

            //Act
            var actual = _target.UpdateCheckInStatus(LibraryCatalogBorrowRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method to test UpdateCheckInStatus method with bad request.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void UpdateCheckInStatusWithBadRequestTest()
        {
            //Arrange
            var request = LibraryCatalogBorrowRequest;
            request.Id = 0;

            //Act
            var actual = _target.UpdateCheckInStatus(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to test UpdateCheckInStatus method with null request.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void UpdateCheckInStatusWithNullRequestTest()
        {
            //Act
            var actual = _target.UpdateCheckInStatus(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to test UpdateBorrowStatus method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void UpdateBorrowStatusTest()
        {
            // Arrange
            var libraryCatalogBorrowRequestViewModel = new LibraryCatalogBorrowRequestViewModel { Id = 1, DocumentId = "5659683", UserId = 1, Action = LibraryCatalogBorrowAction.CheckIn };
            _mockLibraryCatalogServiceProxy.Expect(x => x.UpdateBorrowStatus(LibraryCatalogBorrowRequest)).IgnoreArguments();

            //Act
            var actual = _target.UpdateBorrowStatus(libraryCatalogBorrowRequestViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
        }

        /// <summary>
        /// Scenario: Test method to test GetCheckoutId method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetCheckoutIdTest()
        {
            // Arrange
            _mockLibraryCatalogServiceProxy.Expect(x => x.GetCheckoutId(1)).Return(101).IgnoreArguments();

            //Act
            var actual = _target.GetCheckoutId(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(101, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to load catalog check-in confirmation.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LoadCatalogCheckInConfirmationTest()
        {
            //Arrange
            var checkInConfirmationViewModel = new CheckInConfirmationViewModel { LibraryCatalogInformationId = 1, CompanyId = 101, DocumentId = "111", UserId = 11, Action = LibraryCatalogBorrowAction.CheckIn, BookCode = "123" };

            //Act
            var actual = _target.LoadCatalogCheckInConfirmation(checkInConfirmationViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model as CheckInConfirmationViewModel;
            Assert.IsNotNull(viewmodel);
            Assert.AreEqual(1, viewmodel.LibraryCatalogInformationId);
            Assert.AreEqual(101, viewmodel.CompanyId);
            Assert.AreEqual("111", viewmodel.DocumentId);
            Assert.AreEqual(11, viewmodel.UserId);
            Assert.AreEqual(LibraryCatalogBorrowAction.CheckIn, viewmodel.Action);
            Assert.AreEqual("123", viewmodel.BookCode);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the catalog.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Library catalog detail
        /// </returns>
        private static LibraryCatalogDetail GetCatalog(long id)
        {
            var catalog = new LibraryCatalogDetail
            {
                Id = id,
                DocumentId = "5754548",
                Title = "test1",
                CoverImageFile = "1.png",
                DocumentType = "Website",
                Edition = "1",
                Isbn = "5444785468924",
                IsUploaded = true,
                PublicationDate = new DateTime(2019, 12, 23),
                Publisher = "Kluwer",
                UniqueId = "08d3ddbf-eac5-4e2e-946e-bc061ef0d42e",
                Summary = "test1",
                SeriesNumber = "Series number",
                SeriesName = "Series name",
                IssueYear = 2020,
                PublicationNumber = "PUB001",
                Annotation = "Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950",
                OtherPublisher = "Tjeenk Willink",
                BookCode = "123",
                FileLocation = "08d3ddbf-eac5-4e2e-946e-bc061ef0d42e.pdf",
                IsDocumentFileUploaded = true
            };
            catalog.Authors.Add("a1");
            catalog.Keywords.AddRange(new List<string> { "Keyword-1", "Keyword-2" });
            catalog.LibraryCatalogUrls.AddRange(LibraryCatalogUrls);
            catalog.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht" });
            catalog.Topics.Add("BTW");
            return catalog;
        }

        /// <summary>
        /// Gets the get library catalog urls.
        /// </summary>
        /// <value>
        /// The get library catalog urls.
        /// </value>
        private static ICollection<LibraryCatalogUrl> LibraryCatalogUrls => new List<LibraryCatalogUrl>
        {
            new LibraryCatalogUrl{Url = "https://www.google.com", Title = "Google home"},
            new LibraryCatalogUrl{Url = "http://www.yahoo.com"}
        };

        /// <summary>
        /// Gets the catalog view model.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Library catalog view model
        /// </returns>
        private static LibraryCatalogViewModel GetCatalogViewModel(long? id)
        {
            var catalog = new LibraryCatalogViewModel
            {
                Id = id,
                Title = "test1",
                CoverImageFile = "1.png",
                DocumentType = "Boeken",
                Edition = "1",
                Isbn = "5444785468924",
                PublicationDate = "23-12-2019",
                Publisher = "Kluwer",
                Summary = "test1",
                Authors = new List<string> { "a1" },
                SeriesNumber = "Series number",
                SeriesName = "Series name",
                IssueYear = "2020",
                PublicationNumber = "PUB001",
                OtherPublisher = "other publisher",
                Keywords = new List<string> { "Keyword-1", "Keyword-2" }
            };
            catalog.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen" });
            catalog.Topics.Add("BTW");
            return catalog;
        }

        /// <summary>
        /// Gets the document file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetDocumentFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("file1.pdf");
            fileMock.Stub(x => x.ContentLength).Return(110888);
            fileMock.Stub(x => x.ContentType).Return("application/pdf");
            fileMock.Stub(x => x.InputStream.Length).Return(110888);
            return fileMock;
        }

        /// <summary>
        /// Gets the image file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetImageFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("file1.png");
            fileMock.Stub(x => x.ContentLength).Return(110888);
            fileMock.Stub(x => x.ContentType).Return("image/png");
            fileMock.Stub(x => x.InputStream.Length).Return(110888);
            return fileMock;
        }

        /// <summary>
        /// Gets the autocomplete author suggestions.
        /// </summary>
        /// <value>
        /// The autocomplete author suggestions.
        /// </value>
        private static ICollection<string> AutoCompleteAuthorSuggestions => new List<string> { "Klaassen, C.J.M.", "Klomp, R.J.Q.", "Kleijn, X.", "Kleijn, W.M.", "Kloosterhuis, H.T.M.", "Kloosterman, A.M.", "Kluiver de, H.J.", "Klinkert-Cino, J.A.M.", "Driessen-Kleijn, J.I.", "Kloostra, J." };

        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <returns>
        /// Returns Book metadata
        /// </returns>
        private static BookMetadata GetBookMetadata()
        {
            var bookMetadata = new BookMetadata
            {
                Edition = "5",
                Isbn = "9789041158352",
                IssueYear = 2020,
                PublicationDate = new DateTime(2020, 8, 14, 0, 0, 0),
                PublicationNumber = "MAS-2020",
                Publisher = "Kluwer Law International",
                SeriesName = "International Bar Association Series Set",
                Summary = "<p>This acclaimed reference book for international business lawyers first appeared in 2006, with a second edition in 2010. Now in its third edition, and once again published in conjunction with the International Bar Association, this comparative study of a crucial issue in corporate law gives practitioners a powerful and decisive tool for ascertaining and comparing the law affecting directors’ liability in today’s globalizing economies.</p> <p></p> <p>Covering nearly fifty jurisdictions worldwide (including eight not previously covered), the third edition affords senior lawyers in major firms the opportunity to provide concise, detailed, and easy-to-understand summaries on his or her home law on directors’ liability. Authors whose research appeared in earlier editions have updated their chapters, and the case law summarized and analysed now reflects published cases through the end of March 2016.</p> <p></p> <p>The contributions describe the relevant law in force in each particular jurisdiction, along with an insightful discussion of trends and future prospects. For each of the different jurisdictions the authors detail and explain such factors as the following:</p> <p></p> <ul> <li>- national legal theories of director liabilities;</li> <li>- recent cases dealing with directors’ liability;</li> <li>- corporate governance; and</li> <li>- indemnification and insurance.</li> </ul> <p></p> <p>Where applicable, coverage also includes the legal implications of jurisdictional variations in such matters as judicial review, lawyer directorship, directors’ reliance on outside professionals, and the effect of the European Action Plan. References have been thoroughly updated throughout, and include many new online sources.</p> <p></p> <p>This publication will be of enormous value to legal practitioners, whether in private practice or in the legal department of a globally active company, as a comprehensive and easy means of access to the law of foreign jurisdictions on directors’ liability.</p>",
                Title = "MAS-2020 - Directors’ Liability: A Worldwide Review",
            };
            bookMetadata.Authors.AddRange(new List<string> { "Loos, A." });
            bookMetadata.DocumentTypes.AddRange(new List<string> { "Boeken" });
            bookMetadata.Keywords.AddRange(new List<string> { "Keyword-1", "Keyword-2", "Keyword-3" });
            bookMetadata.LawAreas.AddRange(new List<string> { "Buitenlands Recht/Religieus recht" });
            bookMetadata.Topics.AddRange(new List<string> { "Topic of MAS-2020" });
            return bookMetadata;
        }


        /// <summary>
        /// Gets the old version isbn book metadata.
        /// </summary>
        /// <returns></returns>
        private static BookMetadata GetOldVersionIsbnBookMetadata()
        {
            var bookMetadata = new BookMetadata
            {
                Edition = "5",
                Isbn = "9789041158",
                IssueYear = 2020,
                PublicationDate = new DateTime(2020, 8, 14, 0, 0, 0),
                PublicationNumber = "MAS-2020",
                Publisher = "Kluwer Law International",
                SeriesName = "International Bar Association Series Set",
                Summary = "<p>This acclaimed reference book for international business lawyers first appeared in 2006, with a second edition in 2010. Now in its third edition, and once again published in conjunction with the International Bar Association, this comparative study of a crucial issue in corporate law gives practitioners a powerful and decisive tool for ascertaining and comparing the law affecting directors’ liability in today’s globalizing economies.</p> <p></p> <p>Covering nearly fifty jurisdictions worldwide (including eight not previously covered), the third edition affords senior lawyers in major firms the opportunity to provide concise, detailed, and easy-to-understand summaries on his or her home law on directors’ liability. Authors whose research appeared in earlier editions have updated their chapters, and the case law summarized and analysed now reflects published cases through the end of March 2016.</p> <p></p> <p>The contributions describe the relevant law in force in each particular jurisdiction, along with an insightful discussion of trends and future prospects. For each of the different jurisdictions the authors detail and explain such factors as the following:</p> <p></p> <ul> <li>- national legal theories of director liabilities;</li> <li>- recent cases dealing with directors’ liability;</li> <li>- corporate governance; and</li> <li>- indemnification and insurance.</li> </ul> <p></p> <p>Where applicable, coverage also includes the legal implications of jurisdictional variations in such matters as judicial review, lawyer directorship, directors’ reliance on outside professionals, and the effect of the European Action Plan. References have been thoroughly updated throughout, and include many new online sources.</p> <p></p> <p>This publication will be of enormous value to legal practitioners, whether in private practice or in the legal department of a globally active company, as a comprehensive and easy means of access to the law of foreign jurisdictions on directors’ liability.</p>",
                Title = "MAS-2020 - Directors’ Liability: A Worldwide Review",
            };
            bookMetadata.Authors.AddRange(new List<string> { "Loos, A." });
            bookMetadata.DocumentTypes.AddRange(new List<string> { "Boeken" });
            bookMetadata.Keywords.AddRange(new List<string> { "Keyword-1", "Keyword-2", "Keyword-3" });
            bookMetadata.LawAreas.AddRange(new List<string> { "Buitenlands Recht/Religieus recht" });
            bookMetadata.Topics.AddRange(new List<string> { "Topic of MAS-2020" });
            return bookMetadata;
        }

        /// <summary>
        /// Gets the Library catalog export request.
        /// </summary>
        /// <returns>
        /// Returns Library catalog export request
        /// </returns>
        private static LibraryCatalogExportRequest LibraryCatalogExportRequest()
        {
            var catalog = new LibraryCatalogExportRequest
            {
                UserId = 123,
                CompanyId = 23,
                SearchText = "Catalog"
            };
            catalog.DocumentIds.AddRange(new List<string> { "1234567", "3456789" });
            catalog.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Arbeids/Sociaal Recht" });
            return catalog;
        }

        /// <summary>
        /// Gets the catalog view model for isbn search.
        /// </summary>
        /// <returns>
        /// Returns Library catalog details
        /// </returns>
        private static LibraryCatalogViewModel GetCatalogViewModelForIsbnSearch()
        {
            var catalog = new LibraryCatalogViewModel
            {
                Title = "test1",
                CoverImageFile = "1.png",
                DocumentType = "Boeken",
                Edition = "1",
                Isbn = "5444785468924",
                PublicationDate = "23-12-2019",
                Publisher = "Kluwer",
                Summary = "test1",
                Authors = new List<string> { "a1" },
                SeriesNumber = "Series number",
                SeriesName = "Series name",
                IssueYear = "2020",
                PublicationNumber = "PUB001",
                OtherPublisher = "other publisher",
                IsbnSearch = "5444785468924",
                IsLibraryBookCoverImage = true,
                Keywords = new List<string> { "Keyword-1", "Keyword-2" }
            };
            catalog.Topics.Add("BTW");
            return catalog;
        }

        /// <summary>
        /// Gets the content of the document.
        /// </summary>
        /// <value>
        /// The content of the document.
        /// </value>
        private static DocumentContent DocumentContent => new DocumentContent
        {
            ContentType = "image/png",
            Content = new byte[] { 100, 32, 31, 24 }
        };

        /// <summary>
        /// Gets the library catalog topic view model.
        /// </summary>
        /// <value>
        /// The library catalog topic view model.
        /// </value>
        private static LibraryCatalogTopicViewModel LibraryCatalogTopicViewModel => new LibraryCatalogTopicViewModel
        {
            CompanyId = 831,
            Topic = "Rubriek",
            TopicId = 1234
        };

        /// <summary>
        /// Gets the library catalog topic list item.
        /// </summary>
        /// <value>
        /// The library catalog topic list item.
        /// </value>
        private static ICollection<LibraryCatalogTopic> LibraryCatalogTopicListItem => new List<LibraryCatalogTopic>
        {
            new LibraryCatalogTopic
            {
                CompanyId = 831,
                Topic = "Rubriek",
                TopicId = 1234
            }
        };

        /// <summary>
        /// Gets the PDF document file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetPdfDocumentFile()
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
        /// Gets the library book codes.
        /// </summary>
        /// <value>
        /// The library book codes.
        /// </value>
        private static ICollection<LibraryBookCode> LibraryBookCodes => new List<LibraryBookCode>
        {
            new LibraryBookCode
            {
                CatalogInformationId = 1,
                BookCode = "BookCode1"
            },
            new LibraryBookCode
            {
                CatalogInformationId = 2,
                BookCode = "BookCode1"
            }
        };

        /// <summary>
        /// Gets the library catalog information save response.
        /// </summary>
        /// <value>
        /// The library catalog information save response.
        /// </value>
        private static LibraryCatalogInformationSaveResponse LibraryCatalogInformationSaveResponse => new LibraryCatalogInformationSaveResponse
        {
            Status = ResponseStatus.InError,
            DuplicateBookCode = new List<string> { "BookCode1", "BookCode1" }
        };

        /// <summary>
        /// Sets the automatic complete user list.
        /// </summary>
        /// <value>
        /// The automatic complete user list.
        /// </value>
        private static ICollection<LibraryCatalogAutoCompleteData> AutoCompleteUserList => new List<LibraryCatalogAutoCompleteData>
        {
            new LibraryCatalogAutoCompleteData
            {
                UserId = "1",
                UserName = "user1 - user1@test.comx"
            },
            new LibraryCatalogAutoCompleteData
            {
                UserId = "2",
                UserName = "user2 - user2@test.comx"
            }
        };

        /// <summary>
        /// Gets the library catalog borrow request.
        /// </summary>
        /// <value>
        /// The library catalog borrow request.
        /// </value>
        private static LibraryCatalogBorrowRequest LibraryCatalogBorrowRequest => new LibraryCatalogBorrowRequest
        {
            Id = 1,
            DocumentId = "5659683",
            UserId = 1,
            CompanyId = 2,
            Action = LibraryCatalogBorrowAction.CheckIn
        };

        #endregion
    }
}