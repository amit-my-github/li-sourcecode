using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Content;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Model.BusinessModel.Content;
using LI.Web.Areas.Administrator.Controllers.Content;
using LI.Web.Areas.Administrator.ViewModel.Content;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebSearchType = LI.Web.Core.General.WebConstants.SearchType;

namespace LI.Web.Test.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// Internal content controller test class
    /// </summary>
    [TestClass]
    public class InternalContentControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private InternalContentController _target;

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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new InternalContentController
            {
                AutoCompleteDataService = MockAutoCompleteDataServiceProxy,
                DocumentInformationServiceProxy = MockDocumentInformationServiceProxy,
                InternalContentService = MockInternalContentServiceProxy,
                FileUploader = MockFileUploader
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

        #region Method

        /// <summary>
        /// Scenario: Test Index action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index(new SearchRequest { SearchText = "recht" }) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebSearchType.InternalContents, viewModel.SearchRequest.SearchType);
        }

        /// <summary>
        /// Scenario: Test request to search internal content by title. 
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexWithTitleSearchTest()
        {
            //Act
            var actual = _target.Index(new SearchRequest { SearchText = "recht", SearchBy = SearchByOption.Title }) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(WebSearchType.InternalContents, viewModel.SearchRequest.SearchType);
            Assert.AreEqual(SearchByOption.Title, viewModel.SearchRequest.SearchBy);
        }

        /// <summary>
        /// Scenario: Test to add new internal content
        /// Expectation: Result should match with all expectations 
        /// </summary>
        [TestMethod]
        public void AddTest()
        {
            //Arrange
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Arbeids/Sociaal Recht", "Bouwrecht", "Buitenlands Recht/Religieus recht" });

            //Act
            var actual = _target.Add() as ViewResult;

            //Assert            
            Assert.IsNotNull(actual);
            var model = actual.Model as InternalContentViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.LawAreaOptions);
            Assert.AreEqual(3, model.LawAreaOptions.Count);
            Assert.IsNotNull(model.DocumentRelationOptions);
            Assert.AreEqual(3, model.DocumentRelationOptions.Count);
            Assert.IsTrue(model.DocumentRelationOptions.First().Selected);
            Assert.AreEqual(FileOperation.Upload, model.FileOperation);
        }

        /// <summary>
        /// Scenario: Test to edit internal content
        /// Expectation: Result should match with all expectations 
        /// </summary>
        [TestMethod]
        public void EditTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            var request = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(request)).IgnoreArguments().Return(GetInternalContentDetail(1));

            //Act
            var actual = _target.Edit(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as InternalContentViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.LawAreas);
            Assert.AreEqual(3, model.LawAreas.Count);
            Assert.IsNotNull(model.DocumentRelationOptions);
            Assert.AreEqual(3, model.DocumentRelationOptions.Count);
            Assert.AreEqual("Internal content title", model.Title);
            Assert.IsNotNull(model.Authors);
            Assert.AreEqual(3, model.Authors.Count);
            Assert.IsNotNull(model.LawAreas);
            Assert.AreEqual(3, model.LawAreas.Count);
            Assert.IsNotNull(model.Keywords);
            Assert.AreEqual(3, model.Keywords.Count);
        }

        /// <summary>
        /// Scenario: Test to edit internal content with invalid internal content identifier
        /// Expectation: Result should match with all expectations 
        /// </summary>
        [TestMethod]
        public void EditWithInvalidIdentifierTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            var request = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(request)).IgnoreArguments().Return(GetInternalContentDetail(1));

            //Act
            var actual = _target.Edit(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test to edit internal content
        /// Expectation: Result should match with all expectations 
        /// </summary>
        [TestMethod]
        public void EditOldInternalContentDocumentTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            var request = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };
            var oldInternalContent = GetInternalContentDetail(1);
            oldInternalContent.IsOpenInViewer = false;
            oldInternalContent.Version = InternalContentVersion.Version1;
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(request)).IgnoreArguments().Return(oldInternalContent);

            //Act
            var actual = _target.Edit(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as InternalContentViewModel;
            Assert.IsNotNull(model);
            Assert.IsTrue(model.IsOpenPdfDocument);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(model.PdfDocumentUrl));
            Assert.AreEqual("https://localhost/LIWeb/documents/9589590?PreventViewer=true", model.PdfDocumentUrl);
            Assert.IsNotNull(model.LawAreas);
            Assert.AreEqual(3, model.LawAreas.Count);
            Assert.IsNotNull(model.DocumentRelationOptions);
            Assert.AreEqual(3, model.DocumentRelationOptions.Count);
            Assert.AreEqual("Internal content title", model.Title);
            Assert.IsNotNull(model.Authors);
            Assert.AreEqual(3, model.Authors.Count);
            Assert.IsNotNull(model.LawAreas);
            Assert.AreEqual(3, model.LawAreas.Count);
            Assert.IsNotNull(model.Keywords);
            Assert.AreEqual(3, model.Keywords.Count);
        }


        /// <summary>
        /// Scenario: Test to edit unauthorized internal content access.
        /// Expectation: Result should match with all expectations 
        /// </summary>
        [TestMethod]
        public void EditWhenUnauthorizedInternalContentAccessTest()
        {
            //Arrange
            var request = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(request)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.Edit(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test to get authors based on search text provided.
        /// Expectation: Result should match with all expectations 
        /// </summary>
        [TestMethod]
        public void GetAuthorsTest()
        {
            //Arrange
            const string searchText = "asbreuk";
            var expectedAuthors = new[] { "Asbreuk, J.H.", "Asbreuk-van Os, M.M." };
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetAuthors(searchText)).Return(new List<string> { "Asbreuk, J.H.", "Asbreuk-van Os, M.M." });

            //Act
            var actual = _target.GetAuthors(searchText) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualAuthors = actual.Data as List<string>;
            CollectionAssert.AreEqual(expectedAuthors, actualAuthors.ToArray());
        }

        /// <summary>
        /// Scenario: Test to get law based on search text provided.
        /// Expectation: Result should match with all expectations 
        /// </summary>
        [TestMethod]
        public void GetLawsTest()
        {
            //Arrange
            const string searchText = "fiscale";
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetLaws(searchText)).Return(new List<string> { "Fiscale vereenvoudigingswet 2010", "Fiscale verzamelwet 2010", "Fiscale verzamelwet 2013", "Fiscale verzamelwet 2014", "Fiscale vereenvoudigingswet 2017", "Fiscale verzamelwet 2015", "Fiscale verzamelwet 2012", "Fiscale verzamelwet 2021", "Fiscale beleggingsinstelling bronbelasting", "Fiscale beleggingsinstelling heffingswijze dividendbelasting", "Fiscale beleggingsinstelling inhoudingsvrijstelling", "Fiscale beleggingsinstelling objectvrijstelling", "Fiscale claims bij ontvoeging", "Fiscale eenheid coöperaties en onderlinge waarborgmaatschappijen", "Fiscale eenheid vennootschapsbelasting", "Fiscale eenheid VPB" });

            //Act
            var actual = _target.GetLaws(searchText) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualLaws = actual.Data as List<string>;
            Assert.IsTrue(actualLaws.Count > 0);
        }


        /// <summary>
        /// Scenario: Test document types based on search text 
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetDocumentTypesTest()
        {
            //Arrange
            const int companyId = 99;
            var expectedDocumentTypes = new List<string> { "Vaan" };
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetDocumentTypes(companyId, string.Empty)).IgnoreArguments().Return(expectedDocumentTypes);

            //Act
            var actual = _target.GetDocumentTypes("Va") as JsonNetActionResult;

            //Assert            
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualDocumentTypes = actual.Data as List<string>;
            CollectionAssert.AreEqual(expectedDocumentTypes.ToArray(), actualDocumentTypes.ToArray());
        }

        /// <summary>
        /// Scenario: Test document sub-types based on search text
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void GetDocumentSubtypeListTest()
        {
            //Arrange
            const int companyId = 99;
            var expectedSubDocumentTypes = new List<string> { "Algemeen" };
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetDocumentSubtypes(companyId, string.Empty)).IgnoreArguments().Return(expectedSubDocumentTypes);

            //Act
            var actual = _target.GetDocumentSubtypes("Alg") as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var actualSubDocumentTypes = actual.Data as List<string>;
            CollectionAssert.AreEqual(expectedSubDocumentTypes.ToArray(), actualSubDocumentTypes.ToArray());
        }

        /// <summary>
        /// Scenario: Test to verify requested ecli number present in our solr environment
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void VerifyEcliTest()
        {
            //Arrange            
            MockDocumentInformationServiceProxy.Expect(x => x.IsEcliNumberExist("ECLI:NL:HR:2022:349")).Return(true);

            //Act
            var actual = _target.VerifyEcli("ECLI:NL:HR:2022:349") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var model = actual.Data as JsonResponse;
            Assert.IsTrue(model.Success);
        }

        /// <summary>
        /// Scenario: Test to verify requested ecli number present in our solr environment 
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void VerifyEcliWhichDoesNotExistTest()
        {
            //Arrange            
            MockDocumentInformationServiceProxy.Expect(x => x.IsEcliNumberExist("ECLI:NL:HR:2022:349")).Return(false);

            //Act
            var actual = _target.VerifyEcli("ECLI:NL:HR:2022:349") as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var model = actual.Data as JsonResponse;
            Assert.IsFalse(model.Success);
        }

        /// <summary>
        /// Scenario: Test load delete internal content 
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void LoadDeleteInternalContentTest()
        {
            //Arrange
            var model = new List<string> { "8305709", "5584565" };

            //Act
            var actual = _target.LoadDeleteInternalContent(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            var actualDeletedDocumentIds = actual.Model as ICollection<string>;
            Assert.IsNotNull(actualDeletedDocumentIds);
            Assert.AreEqual(2, actualDeletedDocumentIds.Count);
        }

        /// <summary>
        /// Scenario: Test load delete internal content without any document identifier
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void LoadDeleteInternalContentWhenRequestIsInvalidTest()
        {
            //Act
            var actual = _target.LoadDeleteInternalContent(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test delete internal content without any document identifier
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteWithInvalidRequestTest()
        {
            //Act
            var actual = _target.Delete(new List<string>()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test delete internal content with unauthorized document identifier
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteWithUnauthorizedDocumentIdTest()
        {
            //Arrange
            var request = new List<string> { "1", "2" };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContentDocumentCount(null)).IgnoreArguments().Return(1);

            //Act
            var actual = _target.Delete(request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test delete internal content documents
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            var expectedMessage = "Deleted document are still be a part of the current documents list. The changes will take an affect soon.";
            var request = new List<string> { "1", "2" };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContentDocumentCount(null)).IgnoreArguments().Return(2);
            MockInternalContentServiceProxy.Expect(x => x.Delete(null)).IgnoreArguments().Return(new List<string> { "1", "2" });

            //Act
            var actual = _target.Delete(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(expectedMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test delete internal content documents, when partial deletion process completes
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeletePartialProcessCompleteTest()
        {
            //Arrange
            var expectedMessage = "The internal content documents remove request has been processed. This changes will take an affect soon. <strong>Note: </strong>We are unable to remove few records.";
            var request = new List<string> { "1", "2" };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContentDocumentCount(null)).IgnoreArguments().Return(2);
            MockInternalContentServiceProxy.Expect(x => x.Delete(null)).IgnoreArguments().Return(new List<string> { "1" });

            //Act
            var actual = _target.Delete(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(expectedMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test delete internal content documents when due to some issues could not able to processed.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteNotProcessedTest()
        {
            //Arrange
            var expectedMessage = "There is some problem, unable to process your request.";
            var request = new List<string> { "1" };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContentDocumentCount(null)).IgnoreArguments().Return(1);
            MockInternalContentServiceProxy.Expect(x => x.Delete(null)).IgnoreArguments().Return(new List<string>());

            //Act
            var actual = _target.Delete(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(expectedMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content when model is not valid test.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentModelValidationTest()
        {
            //Arrange            
            var request = GetInternalContentViewModel(null);
            request.PublicationDate = DateTime.Now.ToString(CultureInfo.InvariantCulture);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetInvalidDocumentFile();
            ValidateModel(_target, request);

            //Act
            var actual = _target.UploadContent(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Upload", actual.ViewName);
            Assert.IsFalse(_target.ModelState.IsValid);
            Assert.AreEqual(2, _target.ModelState.Count);
            Assert.AreEqual("Maximum character length for PublicationDate  is 10.", _target.ModelState.Keys.ElementAt(0));
            Assert.AreEqual("The maximum file size is 50 MB and the allowed file type is limited to PDF.", _target.ModelState.Keys.ElementAt(1));
            MockInternalContentServiceProxy.AssertWasNotCalled(x => x.Save(Arg<SaveInternalContentRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content where most of data are not valid.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentWithIncorrectValuesCase1Test()
        {
            //Arrange            
            var request = GetInternalContentViewModel(null);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            SetInvalidDataProfile1(request);
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Arbeids/Sociaal Recht", "Bouwrecht", "Buitenlands Recht/Religieus recht" });

            //Act
            var actual = _target.UploadContent(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Upload", actual.ViewName);
            MockInternalContentServiceProxy.AssertWasNotCalled(x => x.Save(Arg<SaveInternalContentRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content where most of data are not valid.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentWithIncorrectValuesCase2Test()
        {
            //Arrange            
            var request = GetInternalContentViewModel(null);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            SetInvalidDataProfile2(request);
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Arbeids/Sociaal Recht", "Bouwrecht", "Buitenlands Recht/Religieus recht" });

            //Act
            var actual = _target.UploadContent(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Upload", actual.ViewName);
            MockInternalContentServiceProxy.AssertWasNotCalled(x => x.Save(Arg<SaveInternalContentRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content where most of data are not valid.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentWithIncorrectValuesCase3Test()
        {
            //Arrange            
            var request = GetInternalContentViewModel(null);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            SetInvalidDataProfile3(request);
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Arbeids/Sociaal Recht", "Bouwrecht", "Buitenlands Recht/Religieus recht" });

            //Act
            var actual = _target.UploadContent(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Upload", actual.ViewName);
            MockInternalContentServiceProxy.AssertWasNotCalled(x => x.Save(Arg<SaveInternalContentRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content where most of data are not valid.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentWithIncorrectValuesCase4Test()
        {
            //Arrange            
            var request = GetInternalContentViewModel(null);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            SetInvalidDataProfile4(request);
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Arbeids/Sociaal Recht", "Bouwrecht", "Buitenlands Recht/Religieus recht" });

            //Act
            var actual = _target.UploadContent(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Upload", actual.ViewName);
            MockInternalContentServiceProxy.AssertWasNotCalled(x => x.Save(Arg<SaveInternalContentRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content without any document relationship
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentWithNoDocumentRelationshipTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            SessionManager.UserId = 114907;
            SaveInternalContentRequest actualSaveInternalContentRequest = null;
            var request = GetInternalContentViewModel(null);
            request.RelationType = DocumentRelation.None;
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            ValidateModel(_target, request);
            MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Return("https://files.legalintelligence.com/remote.php/dav/files/LI_Process_Data/TST_FE_UPLOAD/729/Knowhow/8de781c2-0e50-4062-b05a-8512f600c5c2.pdf");
            MockInternalContentServiceProxy.Expect(x => x.Save(null)).IgnoreArguments().Callback((SaveInternalContentRequest req) =>
            {
                actualSaveInternalContentRequest = req;
                return true;
            }).Return(ResponseStatus.Success);

            //Act
            var actual = _target.UploadContent(null, request) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            var message = _target.TempData[GeneralTempDataKeyName.ActionMessage];
            Assert.AreEqual("Internal content document has been successfully uploaded. The changes will appear soon.", message);
            Assert.IsNotNull(actualSaveInternalContentRequest);
            Assert.IsTrue(actualSaveInternalContentRequest.IsFileUploaded);
            Assert.IsTrue(actualSaveInternalContentRequest.IsUploadedToBackEnd);
            Assert.IsTrue(actualSaveInternalContentRequest.IsOpenInViewer);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualSaveInternalContentRequest.FileLocation));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content when server not reachable while uploading attachment.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(WebException))]
        public void UploadContentUploadAttachmentThrowErrorTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            SessionManager.UserId = 114907;
            var request = GetInternalContentViewModel(null);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            ValidateModel(_target, request);
            MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Throw(new WebException("Server not reachable."));

            //Act
            _target.UploadContent(null, request);
        }

        /// <summary>
        /// Scenario: Test to upload new internal content
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            SessionManager.UserId = 114907;
            SaveInternalContentRequest actualSaveInternalContentRequest = null;
            var request = GetInternalContentViewModel(null);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            ValidateModel(_target, request);
            MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Return("https://files.legalintelligence.com/remote.php/dav/files/LI_Process_Data/TST_FE_UPLOAD/729/Knowhow/8de781c2-0e50-4062-b05a-8512f600c5c2.pdf");
            MockInternalContentServiceProxy.Expect(x => x.Save(null)).IgnoreArguments().Callback((SaveInternalContentRequest req) =>
            {
                actualSaveInternalContentRequest = req;
                return true;
            }).Return(ResponseStatus.Success);

            //Act
            var actual = _target.UploadContent(null, request) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            var message = _target.TempData[GeneralTempDataKeyName.ActionMessage];
            Assert.AreEqual("Internal content document has been successfully uploaded. The changes will appear soon.", message);
            Assert.IsNotNull(actualSaveInternalContentRequest);
            Assert.IsTrue(actualSaveInternalContentRequest.IsFileUploaded);
            Assert.IsTrue(actualSaveInternalContentRequest.IsUploadedToBackEnd);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualSaveInternalContentRequest.FileLocation));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content when backend service not able to process request
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Backend")]
        [TestMethod]
        public void UploadContentWhenBackendServiceNotProcessRequestTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            SessionManager.UserId = 114907;
            var request = GetInternalContentViewModel(null);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            ValidateModel(_target, request);
            MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Return("https://files.legalintelligence.com/remote.php/dav/files/LI_Process_Data/TST_FE_UPLOAD/729/Knowhow/8de781c2-0e50-4062-b05a-8512f600c5c2.pdf");
            MockInternalContentServiceProxy.Expect(x => x.Save(null)).IgnoreArguments().Return(ResponseStatus.Fail);

            //Act
            var actual = _target.UploadContent(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Upload", actual.ViewName);
            Assert.IsNotNull(actual.Model);
            var actualModel = actual.Model as InternalContentViewModel;
            Assert.IsNotNull(actualModel);
            Assert.IsNotNull(actualModel.FrontEndActionMessageViewModel);
            Assert.AreEqual("Something went wrong!. Please try again after some time", actualModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test to upload new internal content where user updated existing attachment for an unauthorized document
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentWithNewAttachmentForUnauthorizedDocumentTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            SessionManager.UserId = 114907;
            var request = GetInternalContentViewModel(1);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocumentFile();
            ValidateModel(_target, request);
            var internalContentRequest = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.UploadContent(1, request) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
            MockInternalContentServiceProxy.AssertWasNotCalled(x => x.Save(Arg<SaveInternalContentRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content where user updated existing attachment
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentWithNewAttachmentTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            SessionManager.UserId = 114907;
            SaveInternalContentRequest actualSaveInternalContentRequest = null;
            var request = GetInternalContentViewModel(1);
            request.PublicationDate = string.Empty;
            request.EnactmentDate = string.Empty;
            request.FileOperation = FileOperation.Upload;   
            request.Document = GetDocumentFile();
            ValidateModel(_target, request);
            var internalContentRequest = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };

            var oldInternalContent = GetInternalContentDetail(1);
            oldInternalContent.FileLocation = "https://files.legalintelligence.com/remote.php/dav/files/LI_Process_Data/TST_FE_UPLOAD/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf";
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).IgnoreArguments().Return(oldInternalContent);
            MockInternalContentServiceProxy.Expect(x => x.RemoveInternalContentAttachment(null)).IgnoreArguments().Return(true);
            MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Return("https://files.legalintelligence.com/remote.php/dav/files/LI_Process_Data/TST_FE_UPLOAD/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf");
            MockInternalContentServiceProxy.Expect(x => x.Save(null)).IgnoreArguments().Callback((SaveInternalContentRequest req) =>
            {
                actualSaveInternalContentRequest = req;
                return true;
            }).Return(ResponseStatus.Success);

            //Act
            var actual = _target.UploadContent(1, request) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            var message = _target.TempData[GeneralTempDataKeyName.ActionMessage];
            Assert.AreEqual("Internal content document has been successfully uploaded. The changes will appear soon.", message);
            Assert.IsNotNull(actualSaveInternalContentRequest);
            Assert.IsTrue(actualSaveInternalContentRequest.IsFileUploaded);
            Assert.IsTrue(actualSaveInternalContentRequest.IsUploadedToBackEnd);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualSaveInternalContentRequest.FileLocation));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UploadContentWithKeepExistingFileTest()
        {
            //Arrange
            SessionManager.CompanyId = 729;
            SessionManager.UserId = 114907;
            SaveInternalContentRequest actualSaveInternalContentRequest = null;
            var request = GetInternalContentViewModel(1);
            request.FileOperation = FileOperation.Keep;
            ValidateModel(_target, request);
            var oldInternalContent = GetInternalContentDetail(1);
            oldInternalContent.FileLocation = "https://files.legalintelligence.com/remote.php/dav/files/LI_Process_Data/TST_FE_UPLOAD/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf";
            var internalContentRequest = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).IgnoreArguments().Return(oldInternalContent);
            MockFileUploader.Expect(x => x.Upload(null)).IgnoreArguments().Return("https://files.legalintelligence.com/remote.php/dav/files/LI_Process_Data/TST_FE_UPLOAD/729/Knowhow/8de781c2-0e50-4062-b05a-8512f600c5c2.pdf");
            MockInternalContentServiceProxy.Expect(x => x.Save(null)).IgnoreArguments().Callback((SaveInternalContentRequest req) =>
            {
                actualSaveInternalContentRequest = req;
                return true;
            }).Return(ResponseStatus.Success);

            //Act
            var actual = _target.UploadContent(1, request) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual);
            var message = _target.TempData[GeneralTempDataKeyName.ActionMessage];
            Assert.AreEqual("Internal content document has been successfully uploaded. The changes will appear soon.", message);
            Assert.IsNotNull(actualSaveInternalContentRequest);
            Assert.IsTrue(actualSaveInternalContentRequest.IsFileUploaded);
            Assert.IsTrue(actualSaveInternalContentRequest.IsUploadedToBackEnd);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualSaveInternalContentRequest.FileLocation));
        }

        /// <summary>
        /// Scenario: Test to upload internal content with incorrect values and a DOC file
        /// Expectation: The result should match the expected behavior when incorrect values are provided for the document.
        /// </summary>
        [TestMethod]
        public void UploadContentWithIncorrectValuesCaseTestForDocFile()
        {
            // Arrange
            var request = GetInternalContentViewModel(null);
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocDocumentFile();
            SetInvalidDataProfile5(request);
            MockAutoCompleteDataServiceProxy.Expect(x => x.GetLawAreas()).Return(new List<string> { "Arbeids/Sociaal Recht", "Bouwrecht", "Buitenlands Recht/Religieus recht" });

            // Act
            var actual = _target.UploadContent(null, request) as ViewResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Upload", actual.ViewName);
            MockInternalContentServiceProxy.AssertWasNotCalled(x => x.Save(Arg<SaveInternalContentRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test to upload new internal content with values for a DOCX file
        /// Expectation: The internal content document should be successfully uploaded, and the changes will appear soon.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Docx")]
        [TestMethod]
        public void UploadContentWithValuesTestForDocxFile()
        {
            // Arrange  
            SessionManager.CompanyId = 729;
            SessionManager.UserId = 114907;
            SaveInternalContentRequest actualSaveInternalContentRequest = null;
            var request = GetInternalContentViewModelWithOcxFile(1);
            request.PublicationDate = string.Empty;
            request.EnactmentDate = string.Empty;
            request.FileOperation = FileOperation.Upload;
            request.Document = GetDocxDocumentFile();
            ValidateModel(_target, request);
            var internalContentRequest = new InternalContentRequest
            {
                InternalContentId = 1,
                CompanyId = 729
            };

            var oldInternalContent = GetInternalContentDetailfordocx(1);
            MockInternalContentServiceProxy.Expect(x => x.GetInternalContent(internalContentRequest)).IgnoreArguments().Return(oldInternalContent);
            MockInternalContentServiceProxy.Expect(x => x.RemoveInternalContentAttachment(null)).IgnoreArguments().Return(true);
            MockInternalContentServiceProxy.Expect(x => x.Save(null)).IgnoreArguments().Callback((SaveInternalContentRequest req) =>
            {
                actualSaveInternalContentRequest = req;
                return true;
            }).Return(ResponseStatus.Success);

            // Act
            var actual = _target.UploadContent(1, request) as RedirectToRouteResult;

            // Assert
            Assert.IsNotNull(actual);
            var message = _target.TempData[GeneralTempDataKeyName.ActionMessage];
            Assert.AreEqual("Internal content document has been successfully uploaded. The changes will appear soon.", message);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the internal content detail.
        /// </summary>
        /// <returns>
        /// Returns Internal content detail
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Content.InternalContentDetail.set_Text(System.String)")]
        private static InternalContentDetail GetInternalContentDetail(long? id)
        {
            var internalContent = new InternalContentDetail
            {
                Id = id ?? 0,
                CompanyId = 729,
                UniqueId = "8b9b9d5b-dab2-49b6-bd4e-3010415ec273",
                DocumentId = "9589590",
                Title = "Internal content title",
                DocumentType = "Vaan",
                Topic = "Algemeen",
                PublicationDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified),
                EnactmentDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified),
                Language = "Dutch",
                Text = "<strong>Internal Content</strong><p>This is internal content text</p>This is dutch version of internal content",
                RelationType = DocumentRelation.Ecli,
                SearchNumber = "ECLI:NL:HR:2022:349",
                Institution = "Hoge Raad",
                IsOpenInViewer = true,
                UploadedFileName = "internal-content-attachment.pdf",
                IsFileUploaded = true,
                IsUploadedToBackEnd = true,
                Version = InternalContentVersion.Version2
            };
            internalContent.Authors.AddRange(new[] { "Adam, A.", "Baak ter, M.H.J.M.", "Caanen, J.C." });
            internalContent.LawAreas.AddRange(new[] { "Algemeen", "Bank- en effectenrecht", "Gezondheidsrecht" });
            internalContent.Keywords.AddRange(new[] { "Arbeids", "Sociaal", "Recht" });
            return internalContent;
        }

        /// <summary>
        /// Gets the internal content view model.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Internal content view model
        /// </returns>
        private static InternalContentViewModel GetInternalContentViewModel(long? id)
        {
            var request = Mapper.Map<InternalContentDetail, InternalContentViewModel>(GetInternalContentDetail(id));
            request.PublicationDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            request.EnactmentDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return request;
        }

        /// <summary>
        /// Gets the internal content detail.
        /// </summary>
        /// <returns>
        /// Returns Internal content detail
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Content.InternalContentDetail.set_Text(System.String)")]
        private static InternalContentDetail GetInternalContentDetailfordocx(long? id)
        {
            var internalContent = new InternalContentDetail
            {
                Id = id ?? 0,
                CompanyId = 729,
                UniqueId = "8b9b9d5b-dab2-49b6-bd4e-3010415ec273",
                DocumentId = "9589590",
                Title = "Internal content title",
                DocumentType = "Vaan",
                Topic = "Algemeen",
                PublicationDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified),
                EnactmentDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified),
                Language = "Dutch",
                Text = "<strong>Internal Content</strong><p>This is internal content text</p>This is dutch version of internal content",
                RelationType = DocumentRelation.Ecli,
                SearchNumber = "ECLI:NL:HR:2022:349",
                Institution = "Hoge Raad",
                IsOpenInViewer = true,
                UploadedFileName = "internal-content-attachment.docx",
                IsFileUploaded = true,
                IsUploadedToBackEnd = true,
                Version = InternalContentVersion.Version2
            };
            internalContent.Authors.AddRange(new[] { "Adam, A.", "Baak ter, M.H.J.M.", "Caanen, J.C." });
            internalContent.LawAreas.AddRange(new[] { "Algemeen", "Bank- en effectenrecht", "Gezondheidsrecht" });
            internalContent.Keywords.AddRange(new[] { "Arbeids", "Sociaal", "Recht" });
            return internalContent;
        }

        private static InternalContentViewModel GetInternalContentViewModelWithOcxFile(long? id)
        {
            var request = Mapper.Map<InternalContentDetail, InternalContentViewModel>(GetInternalContentDetailfordocx(id));
            request.PublicationDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            request.EnactmentDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return request;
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
        /// Gets the invalid document file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetInvalidDocumentFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("file1.pdf");
            fileMock.Stub(x => x.ContentLength).Return(52428801);
            fileMock.Stub(x => x.ContentType).Return("application/pdf");
            fileMock.Stub(x => x.InputStream.Length).Return(52428801);
            return fileMock;
        }

        /// <summary>
        /// Gets the image document file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        private static HttpPostedFileBase GetImageDocumentFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("file1.jpeg");
            fileMock.Stub(x => x.ContentLength).Return(110888);
            fileMock.Stub(x => x.ContentType).Return("image/jpeg");
            fileMock.Stub(x => x.InputStream.Length).Return(110888);
            return fileMock;
        }


        /// <summary>
        /// Sets the invalid data.
        /// </summary>
        /// <param name="model">The model.</param>
        private static void SetInvalidDataProfile1(InternalContentViewModel model)
        {
            model.Topic = "Random text Random text Random text Random text Random text Random text Random text Random text Random text Random text Random text";
            model.PublicationDate = "200001235.33236";
            model.RelationType = DocumentRelation.Ecli;
            model.SearchNumber = string.Empty;
            model.Institution = string.Empty;
            model.Authors.Add(GetRandomText(300));
            model.LawAreas.Add(GetRandomText(300));
            model.Keywords.Add(GetRandomText(300));
        }

        /// <summary>
        /// Sets the invalid data.
        /// </summary>
        /// <param name="model">The model.</param>
        private static void SetInvalidDataProfile2(InternalContentViewModel model)
        {
            model.Topic = GetRandomText(100);
            model.PublicationDate = "200001235.33236";
            model.RelationType = DocumentRelation.Ecli;
            model.SearchNumber = "Random text Random text Random text Random text Random text Random text Random text Random text Random text Random text Random text";
            model.Institution = GetRandomText(400);
            model.Authors.Add(model.Authors.First());
            model.LawAreas.Add(model.LawAreas.First());
            model.Keywords.Add(model.Keywords.First());
        }

        /// <summary>
        /// Sets the invalid data.
        /// </summary>
        /// <param name="model">The model.</param>
        private static void SetInvalidDataProfile3(InternalContentViewModel model)
        {
            model.Topic = "Random text Random text Random text Random text Random text Random text Random text Random text Random text Random text Random text";
            model.PublicationDate = "200001235.33236";
            model.RelationType = DocumentRelation.Law;
            model.LawName = string.Empty;
            model.Document = GetImageDocumentFile();
        }

        /// <summary>
        /// Sets the invalid data.
        /// </summary>
        /// <param name="model">The model.</param>
        private static void SetInvalidDataProfile4(InternalContentViewModel model)
        {
            model.Topic = "Random text Random text Random text Random text Random text Random text Random text Random text Random text Random text Random text";
            model.PublicationDate = "200001235.33236";
            model.RelationType = DocumentRelation.Law;
            model.LawName = GetRandomText(4000);
        }

        /// <summary>
        /// Gets the random text.
        /// </summary>
        /// <param name="length">The length.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetRandomText(int length)
        {
            var str = "Lorem Ipsum is simply dummy text of the printing and typesetting industry.";
            while(str.Length < length)
            {
                str += str;
            }
            return str;
        }

        /// <summary>
        /// Gets the document document file.
        /// </summary>
        /// <returns>
        /// Returns a mock HTTP posted file base with properties set for a DOC document.
        /// </returns>
        private static HttpPostedFileBase GetDocDocumentFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("document.doc");
            fileMock.Stub(x => x.ContentLength).Return(12400);
            fileMock.Stub(x => x.ContentType).Return("application/msword");
            fileMock.Stub(x => x.InputStream.Length).Return(12400);
            return fileMock;
        }
        /// <summary>
        /// Sets the invalid data.
        /// </summary>
        /// <param name="model">The model.</param>
        private static void SetInvalidDataProfile5(InternalContentViewModel model)
        {
            model.Topic = "Random text Random text Random text Random text Random ";
            model.PublicationDate = new DateTime(2023, 03, 31, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            model.RelationType = DocumentRelation.Law;
            model.LawName = GetRandomText(400);
            model.Document = GetDocDocumentFile();
        }

        /// <summary>
        /// Gets the docx document file.
        /// </summary>
        /// <returns>
        /// Returns a mock HTTP posted file base with properties set for a DOCX document.
        /// </returns>
        private static HttpPostedFileBase GetDocxDocumentFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("document.docx");
            fileMock.Stub(x => x.ContentLength).Return(12400);
            fileMock.Stub(x => x.ContentType).Return("application/vnd.openxmlformats-officedocument.wordprocessingml.document");
            fileMock.Stub(x => x.InputStream.Length).Return(12400);
            return fileMock;
        }

        #endregion
    }
}
