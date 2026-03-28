using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Publisher;
using LI.Web.Areas.Administrator.Controllers.AccessRight;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Digibieb;
using LI.Web.Areas.Administrator.ViewModel.Library;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.TestConfiguration;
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

namespace LI.Web.Test.Areas.Administrator.Controllers.AccessRight
{
    /// <summary>
    /// Library access right controller test class
    /// </summary>
    [TestClass]
    public class LibraryAccessRightControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private LibraryAccessRightController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new LibraryAccessRightController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                DigibiebAccessRightsService = MockDigibiebAccessCodeRightsServiceProxy,
                LogManager = MockLoggingManager,
                LibraryCreditService = MockLibraryCreditServiceProxy,
                LibraryBookCollectionService = MockLibraryBookCollectionService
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
        /// Scenario: Test Index action for specific company.
        /// Expectation: Retrieving all publisher details.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const int companyId = 615;
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.GetPublishers(companyId)).Return(PublishersByCompany);
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.Index(companyId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AccessRightViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(1, model.Publishers.Count, "Publisher count is not same");
            var publisher = (List<AccessRightPublisher>)model.Publishers;
            Assert.AreEqual("Kluwer", publisher[0].Name, "Publisher name is not equal");
            Assert.AreEqual(3, publisher[0].AccessCount, "Access count is not equal");
            Assert.AreEqual(3, publisher[0].SubSiteCount, "Sub site count is not equal");
            Assert.IsNotNull(model.ImportOptions);
            Assert.AreEqual(3, model.ImportOptions.Count);
            Assert.AreEqual(DigibiebAddedFromType.Access, model.ImportOptions.ElementAt(1).Value);
            Assert.AreEqual(DigibiebAddedFromType.AnnualPackage, model.ImportOptions.ElementAt(2).Value);
        }

        /// <summary>
        /// Scenario: Test Index action for specific company when no publisher data exist.
        /// Expectation: No publisher item return.
        /// </summary>
        [TestMethod]
        public void IndexNoPublisherTest()
        {
            //Arrange
            const int companyId = 615;
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.GetPublishers(companyId)).Return(new List<AccessRightPublisher>());
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.Index(companyId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as AccessRightViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminAccessRightNoAccessCodeAssignedMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
            Assert.IsNotNull(model.ImportOptions);
            Assert.AreEqual(3, model.ImportOptions.Count);
            Assert.AreEqual(DigibiebAddedFromType.Access, model.ImportOptions.ElementAt(1).Value);
            Assert.AreEqual(DigibiebAddedFromType.AnnualPackage, model.ImportOptions.ElementAt(2).Value);
        }

        /// <summary>
        /// Scenario: Test method for verifying retrieval of sources,access code and subsite 
        /// access assignment based on provided search term. 
        /// Expectation: Expected response should be same.
        ///</summary>
        [TestMethod]
        public void GetDigibiebAccessCodesByPublisherSearchTextTest()
        {
            //Arrange
            const int companyId = 615;
            const string searchText = "9789013150568";
            const string publisher = "Kluwer";
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.GetDigibiebAccessCodesByPublisher(publisher, companyId, searchText)).Return(AcessCodesForSearchText);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetDigibiebAccessCodesByPublisher(publisher, companyId, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<AccessCode>;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(1, jsonData.Count, "Access Code count is not equal");
            Assert.AreEqual(1, jsonData[0].SubSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[0].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3957, jsonData[0].Id, "Access code id is not equal");
            Assert.AreEqual("DIGIBIEB_9789013150568", jsonData[0].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[0].HasAccess, "Access code assignment is not equal");
            var sources = (List<AccessRightSource>)jsonData[0].Sources;
            var subSites = (List<SubSiteAccess>)jsonData[0].SubSites;
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", sources[0].Name, "Name is not null");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", sources[0].DisplayCode, "Display is not null");
            Assert.AreEqual(false, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, sources[0].License, "License value should be same");
            Assert.AreEqual("9789013150568", sources[0].Isbn, "Isbn number hould be same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub Site assignment is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying retrieval of sources,access code and subSite, access code, sources.  
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetDigibiebAccessCodesByPublisherTest()
        {
            //Arrange
            const int companyId = 615;

            const string publisher = "Kluwer";
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.GetDigibiebAccessCodesByPublisher(publisher, companyId, string.Empty)).Return(CompanyAcessCodesData);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetDigibiebAccessCodesByPublisher(publisher, companyId, string.Empty) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<AccessCode>;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(3, jsonData.Count, "Access Code count is not equal");
            var sources = (List<AccessRightSource>)jsonData[0].Sources;
            var subSites = (List<SubSiteAccess>)jsonData[0].SubSites;
            Assert.AreEqual(1, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[0].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3957, jsonData[0].Id, "Access code id is not equal");
            Assert.AreEqual("DIGIBIEB_9789013150568", jsonData[0].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[0].HasAccess, "Access code assignment is not equal");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", sources[0].Name, "Source name is not equal");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(false, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, sources[0].License, "License should be same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub Site assignment is not equal");
            sources = (List<AccessRightSource>)jsonData[1].Sources;
            subSites = (List<SubSiteAccess>)jsonData[1].SubSites;
            Assert.AreEqual(1, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[1].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3958, jsonData[1].Id, "Access code id is not equal");
            Assert.AreEqual("DIGIBIEB_9789013150995", jsonData[1].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[1].HasAccess, "Access code assignment is not equal");
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", sources[0].Name, "Source name is not equal");
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(false, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub Site assignment is not equal");
            sources = (List<AccessRightSource>)jsonData[2].Sources;
            subSites = (List<SubSiteAccess>)jsonData[2].SubSites;
            Assert.AreEqual(1, subSites.Count, "Sub site count is not equal");
            Assert.AreEqual(1, jsonData[2].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3959, jsonData[2].Id, "Access code id is not equal");
            Assert.AreEqual("DIGIBIEB_9789013144536", jsonData[2].Code, "Access code is not equal");
            Assert.AreEqual(false, jsonData[2].HasAccess, "Access code assignment is not equal");
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", sources[0].Name, "Source name is not equal");
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", sources[0].DisplayCode, "Display code is not equal");
            Assert.AreEqual(false, sources[0].IsActive, "Source is not active");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub Site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub Site code is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub Site assignment is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying unauthorized access. 
        /// Expectation: Expected result should be no access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesNoAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryAccessRightRequestViewModel { AccessCodeIds = new List<int> { 3957, 3958, 3959 }, CompanyAccessCodes = CompanyAccessData, BookLicenses = BookLicensesModelItems, BookPurchases = BookPurchaseModelItems };
            const int companyId = 615;
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.SaveDigibiebAccessCodes(new SaveCompanyAccessRightRequest())).Return(AccessRightResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.SaveDigibiebAccessCodes(companyId, requestData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying model state invalid test. 
        /// Expectation: Expected status is bad request exception.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesModelStateInvalidTest()
        {
            //Arrange

            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryAccessRightRequestViewModel { AccessCodeIds = new List<int> { 3957, 3958, 3959 }, CompanyAccessCodes = CompanyAccessData, BookLicenses = BookLicensesModelItems };
            const int companyId = 615;
            _target.ModelState.AddModelError("AccessCodeIds", @"Should not be null");

            //Act
            var actual = _target.SaveDigibiebAccessCodes(companyId, requestData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying digibieb save access. 
        /// Expectation: Expected response status should be successfull.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryAccessRightRequestViewModel
            {
                AccessCodeIds = new List<int> { 3957, 3958, 3959 },
                CompanyAccessCodes = CompanyAccessData,
                BookLicenses = BookLicensesModelItems,
                BookContracts = new List<BookContractViewModel>
                {
                    new BookContractViewModel
                    {
                        StartDate = "23-01-2018",
                        EndDate = "23-01-2050",
                        License = 1
                    }
                }
            };
            const int companyId = 615;
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.SaveDigibiebAccessCodes(new SaveCompanyAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveDigibiebAccessCodes(companyId, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminAccessRightSaveMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method to save access code with invalid book contract start date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesInvalidContractStartDateTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryAccessRightRequestViewModel
            {
                AccessCodeIds = new List<int> { 3957, 3958, 3959 },
                CompanyAccessCodes = CompanyAccessData,
                BookLicenses = BookLicensesModelItems,
                BookContracts = new List<BookContractViewModel>
                {
                    new BookContractViewModel
                    {
                        StartDate = "01-23-2018",
                        EndDate = "01-11-2019",
                        License = 1
                    }
                }
            };
            const int companyId = 615;
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.SaveDigibiebAccessCodes(new SaveCompanyAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveDigibiebAccessCodes(companyId, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.InvalidContractDate, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminBookContractInvalidDataMessage + ", " + TextResources.AdminBookContractInvalidDataSubMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method to save access code with invalid book contract end date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesInvalidContractEndDateTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryAccessRightRequestViewModel
            {
                AccessCodeIds = new List<int> { 3957, 3958, 3959 },
                CompanyAccessCodes = CompanyAccessData,
                BookLicenses = BookLicensesModelItems,
                BookContracts = new List<BookContractViewModel>
                {
                    new BookContractViewModel
                    {
                        StartDate = "01-01-2018",
                        EndDate = "01-23-2019",
                        License = 1
                    }
                }
            };
            const int companyId = 615;
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.SaveDigibiebAccessCodes(new SaveCompanyAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveDigibiebAccessCodes(companyId, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.InvalidContractDate, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminBookContractInvalidDataMessage + ", " + TextResources.AdminBookContractInvalidDataSubMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method to save access code with invalid book contract start and end date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesInvalidContractStartAndEndDateTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryAccessRightRequestViewModel
            {
                AccessCodeIds = new List<int> { 3957, 3958, 3959 },
                CompanyAccessCodes = CompanyAccessData,
                BookLicenses = BookLicensesModelItems,
                BookContracts = new List<BookContractViewModel>
                {
                    new BookContractViewModel
                    {
                        StartDate = "01-10-2019",
                        EndDate = "01-01-2019",
                        License = 1
                    }
                }
            };
            const int companyId = 615;
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.SaveDigibiebAccessCodes(new SaveCompanyAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveDigibiebAccessCodes(companyId, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.InvalidContractDate, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminBookContractInvalidDataMessage + ", " + TextResources.AdminBookContractInvalidDataSubMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method to save invalid access code.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveInvalidAccessCodesTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryAccessRightRequestViewModel
            {
                InvalidAccessCodes = new List<string> { "DIGIBIEB_9789463150149" },
                BookLicenses = BookLicensesModelItems,
                BookContracts = new List<BookContractViewModel>
                {
                    new BookContractViewModel
                    {
                        StartDate = "23-01-2018",
                        EndDate = "23-01-2050",
                        License = 1
                    }
                }
            };
            const int companyId = 615;
            var expected = TextResources.AdminAccessRightSaveMessageWithNoSubSite + Convert.ToString(string.Join(", ", requestData.InvalidAccessCodes), CultureInfo.InvariantCulture);
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.SaveDigibiebAccessCodes(new SaveCompanyAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveDigibiebAccessCodes(companyId, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.Success, model.Status, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndErrorActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(expected, model.FrontEndErrorActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying import access rights csv upload functionality. 
        /// Expectation: Expected response status should be successful.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessTest()
        {
            //Arrange
            var file1 = GetCsvFile();
            const int companyId = 748;
            SessionManager.UserId = 1;
            var responseData = new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.Success };
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.ImportAccess(new ImportDigibiebAccessRequest())).Return(responseData).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(true, model.Success, "Message status is not same");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminDigibiebUploadSuccessfully, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying import digibieb access rights csv upload functionality. 
        /// Expectation: Expected response status should be bad request.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessInvalidTest()
        {
            //Arrange
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(null, companyId, DigibiebAddedFromType.Access) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying invalid file type. 
        /// Expectation: Expected response should carry invalid file type message .
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessInvalidFileTypeTest()
        {
            //Arrange
            var file1 = GetInvalidFile();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminDigibiebImportInvalidFileType, model.FrontEndActionMessageViewModel.Message, "Message is not same");

        }

        /// <summary>
        /// Scenario: Test method for verifying mandatory filed in csv file.
        /// Expectation: Expected response should carry mandatory filed message.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessMandatoryFieldTest()
        {
            //Arrange
            var file1 = GetMissingFieldFile();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminDigibiebMandatoryFieldMissing, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying mandatiory filed in csv file.
        /// Expectation: Expected response should carry mandatory filed message.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessFileHeaderMissingTest()
        {
            //Arrange
            var file1 = GetInvalidFileHeaderFile();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminDigibiebImportInvalidFormat, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying file records. 
        /// Expectation: Expected response status should be unsuccessful.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessInvalidRecordsTest()
        {
            //Arrange
            var file1 = GetInvalidRecordsFile();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, null)).IgnoreArguments();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying file when no header is present in file. 
        /// Expectation: Expected response status should be unsuccessful.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessNoHeaderTest()
        {
            //Arrange
            var file1 = GetNoHeaderFile();
            const int companyId = 748;
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, null)).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying import access rights with multiple subSite csv upload functionality. 
        /// Expectation: Expected response status should be successful.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessForMultipleSubSiteTest()
        {
            //Arrange
            var file1 = GetCsvFileWithMultipleSubSite();
            const int companyId = 748;
            SessionManager.UserId = 1;
            var responseData = new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.Success };
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.ImportAccess(new ImportDigibiebAccessRequest())).Return(responseData).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(true, model.Success);
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.AdminDigibiebUploadSuccessfully, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario:The Test method is verifying import access rights functionality. 
        /// Expectation: Expected response status should be successful and
        /// also contain list of unsuccessful isbn entries.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessNotSavedDigibiebAccessesTest()
        {
            //Arrange
            var file1 = GetCsvFileWithMultipleSubSite();
            const int companyId = 748;
            SessionManager.UserId = 1;
            var responseData = new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.Success };
            responseData.NotSavedDigibiebAccesses.Add("9351692992");
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.ImportAccess(new ImportDigibiebAccessRequest())).Return(responseData).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(true, model.Success);
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method for verifying import the digibieb access rights with wrong TI subSite values csv upload functionality. 
        /// Expectation: Expected response status should be successful.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessWithWrongMultipleTISubSiteValueTest()
        {
            //Arrange
            var file1 = GetCsvFileWithWrongTIMultipleSubSiteValue();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method for verifying import the digibieb access rights with wrong li subSite values csv upload functionality. 
        /// Expectation: Expected response status should be successful.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessWithWrongMultipleLISubSiteValueTest()
        {
            //Arrange
            var file1 = GetCsvFileWithWrongLIMultipleSubSiteValue();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method for verifying import the digibieb access rights with wrong pi subSite values csv upload functionality. 
        /// Expectation: Expected response status should be successful.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessWithWrongMultiplePISubSiteValueTest()
        {
            //Arrange
            var file1 = GetCsvFileWithWrongPIMultipleSubSiteValue();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method for verifying import the digibieb access rights with Empty values csv upload functionality. 
        /// Expectation: Expected response status should be successful.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessWithEmptyDataTest()
        {
            //Arrange
            var file1 = GetCsvFileWithNoDataValue();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.AdminDigibiebImportNoData, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for verifying with no access csv file.
        /// Expectation: Expected response status should be no access.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessForNoAccessTest()
        {
            //Arrange
            var file1 = GetCsvFile();
            const int companyId = 748;
            SessionManager.UserId = 1;
            var responseData = new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.NoAccess };
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.ImportAccess(new ImportDigibiebAccessRequest())).Return(responseData).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for verifying mandatory filed in csv file.
        /// Expectation: Expected response should carry mandatory filed message.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessFileLicenseZeroTest()
        {
            //Arrange
            var file1 = GetCsvFileWithZeroLicense();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminDigibiebImportInvalidFormat, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }


        /// <summary>
        /// Scenario: Test method for verifying invalid isbn. 
        /// Expectation: Expected response status should be successfull.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void ImportDigibiebAccessInvalidIsbnTest()
        {
            //Arrange
            var file1 = GetCsvFileWithMultipleSubSite();
            const int companyId = 748;
            SessionManager.UserId = 1;
            var responseData = new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.Success };
            responseData.FailedDigibiebAccesses.Add("9351692992");
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.ImportAccess(new ImportDigibiebAccessRequest())).Return(responseData).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(true, model.Success);
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual("Digibieb toegangscode csv bestand upload succesvol <br/> Kan de ISBN('s) niet uploaden. Controleer of de volgende ISBN('s) correct zijn of niet. ISBN: <br/>  9351692992", model.FrontEndActionMessageViewModel.Message, "Message is not same");

        }


        /// <summary>
        /// Scenario: Test method for verifying import access feature for invalid isbn.
        /// Expectation: Expected response should carry invalid isbn status.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void ImportDigibiebAccessForAllInvalidIsbnTest()
        {
            //Arrange
            var file1 = GetCsvFile();
            const int companyId = 748;
            SessionManager.UserId = 1;
            var responseData = new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.ImportInvalidIsbn };
            responseData.FailedDigibiebAccesses.Add("9351692992");
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.ImportAccess(new ImportDigibiebAccessRequest())).Return(responseData).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success);
            Assert.AreEqual("Kan de ISBN('s) niet uploaden. Controleer of de volgende ISBN('s) correct zijn of niet. ISBN: <br/>  9351692992", model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying import access feature for invalid data.
        /// Expectation: Expected response should carry invalid data message.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessForAllInvalidDataTest()
        {
            //Arrange
            var file1 = GetCsvFile();
            const int companyId = 748;
            SessionManager.UserId = 1;
            var responseData = new ImportDigibiebAccessResponse { Status = AccessRightResponseStatus.Invalid };
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.ImportAccess(new ImportDigibiebAccessRequest())).Return(responseData).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success);
            Assert.AreEqual("Invalid data or operation. Please retry.", model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying mandatiory filed in csv file.
        /// Expectation: Expected response should carry mandatory filed message.
        ///</summary>
        [TestMethod]
        public void ImportDigibiebAccessFileWithNoHeaderTest()
        {
            //Arrange
            var file1 = GetCsvFileWithNoHeader();
            const int companyId = 748;

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as ImportDigibiebAccessCodeViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(false, model.Success, "Message status is not same");
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminDigibiebImportInvalidFormat, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test the ImportDigibiebAccessFile method when throws exception.
        /// Expectation: Returns exception. 
        /// </summary>
        [TestMethod]
        public void ImportDigibiebAccessFileWhenThrowsExceptionTest()
        {
            //Arrange
            var file1 = GetCsvFile();
            const int companyId = 748;
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.ImportAccess(new ImportDigibiebAccessRequest())).Throw(new ArgumentException("Invalid header")).IgnoreArguments();

            //Act
            var actual = _target.ImportDigibiebAccess(file1, companyId, DigibiebAddedFromType.Access) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to save library credit with invalid credit start date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCreditInvalidCreditStartDateTest()
        {
            //Arrange
            var libraryCreditDetailViewModel = new LibraryCreditDetailViewModel
            {
                CreditStartDate = string.Empty,
                CreditEndDate = "01-10-2019",
                Amount = 10
            };
            SessionManager.UserId = 1;
            const int companyId = 615;

            //Act
            var actual = _target.SaveLibraryCredit(companyId, libraryCreditDetailViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveLibraryCreditResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.Invalid, model.Status);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.LibraryCreditInvalidDataMessage + ", " + TextResources.LibraryCreditInvalidDataSubMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to save library credit with invalid credit end date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCreditInvalidCreditEndDateTest()
        {
            //Arrange
            var libraryCreditDetailViewModel = new LibraryCreditDetailViewModel
            {
                CreditStartDate = "01-10-2019",
                CreditEndDate = string.Empty,
                Amount = 10
            };
            SessionManager.UserId = 1;
            const int companyId = 615;

            //Act
            var actual = _target.SaveLibraryCredit(companyId, libraryCreditDetailViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveLibraryCreditResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.Invalid, model.Status);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.LibraryCreditInvalidDataMessage + ", " + TextResources.LibraryCreditInvalidDataSubMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to save library credit with invalid credit start date and end date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCreditInvalidCreditStartEndDateTest()
        {
            //Arrange
            var libraryCreditDetailViewModel = new LibraryCreditDetailViewModel
            {
                CreditStartDate = "10-10-2019",
                CreditEndDate = "01-10-2019",
                Amount = 10
            };
            SessionManager.UserId = 1;
            const int companyId = 615;

            //Act
            var actual = _target.SaveLibraryCredit(companyId, libraryCreditDetailViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveLibraryCreditResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.Invalid, model.Status);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.LibraryCreditInvalidDataMessage + ", " + TextResources.LibraryCreditInvalidDataSubMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to save library credit with past end date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCreditPastEndDateTest()
        {
            //Arrange
            var libraryCreditDetailViewModel = new LibraryCreditDetailViewModel
            {
                CreditStartDate = DateTime.Today.AddDays(-10).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                CreditEndDate = DateTime.Today.AddDays(-1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                Amount = 10
            };
            SessionManager.UserId = 1;
            const int companyId = 615;

            //Act
            var actual = _target.SaveLibraryCredit(companyId, libraryCreditDetailViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveLibraryCreditResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.Invalid, model.Status);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.LibraryCreditInvalidDataMessage + ", " + TextResources.LibraryCreditInvalidEndDateSubMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to save library credit with past end date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCreditInvalidCreditAmountTest()
        {
            //Arrange
            var libraryCreditDetailViewModel = new LibraryCreditDetailViewModel
            {
                CreditStartDate = DateTime.Today.AddDays(-10).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                CreditEndDate = DateTime.Today.AddDays(2).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                Amount = 0
            };
            SessionManager.UserId = 1;
            const int companyId = 615;

            //Act
            var actual = _target.SaveLibraryCredit(companyId, libraryCreditDetailViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveLibraryCreditResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.Invalid, model.Status);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.LibraryCreditInvalidDataMessage + ", " + TextResources.LibraryCreditInvalidAmountSubMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to save library credit with past end date.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCreditTest()
        {
            //Arrange
            var libraryCreditDetailViewModel = new LibraryCreditDetailViewModel
            {
                CreditStartDate = DateTime.Today.AddDays(-10).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                CreditEndDate = DateTime.Today.AddDays(2).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                Amount = 10
            };
            SessionManager.UserId = 1;
            const int companyId = 615;
            MockLibraryCreditServiceProxy.Expect(x => x.Add(new LibraryCredit())).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveLibraryCredit(companyId, libraryCreditDetailViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveLibraryCreditResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(ResponseStatus.Success, model.Status);
        }

        /// <summary>
        /// Scenario: Test method to save library credit with invalid argument.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveLibraryCreditBadRequestTest()
        {
            // Act
            var actual = _target.SaveLibraryCredit(1, null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to load library credit light-box.
        /// Expectation: Result should not be null and match with expectation value.
        /// </summary>
        [TestMethod]
        public void LoadLibraryCreditLightBoxTest()
        {
            //Arrange
            var response = LibraryCredits;
            const int companyId = 1;
            const string publisher = "Kluwer";
            MockLibraryCreditServiceProxy.Expect(x => x.GetLibraryCredits(companyId, publisher)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.LoadLibraryCredit(companyId, publisher) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as Web.Areas.Administrator.ViewModel.LibraryCreditViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(publisher, viewModel.Publisher);
            Assert.IsNotNull(viewModel.Publisher);
            Assert.AreEqual(response.Count, viewModel.LibraryCredits.Count);
            Assert.AreEqual(response.ElementAt(0).Id, viewModel.LibraryCredits.ElementAt(0).Id);
            Assert.AreEqual(response.ElementAt(0).StartDate, viewModel.LibraryCredits.ElementAt(0).StartDate);
            Assert.AreEqual(response.ElementAt(0).EndDate, viewModel.LibraryCredits.ElementAt(0).EndDate);
            Assert.AreEqual(response.ElementAt(0).Amount, viewModel.LibraryCredits.ElementAt(0).Amount);
            Assert.AreEqual(response.ElementAt(1).Id, viewModel.LibraryCredits.ElementAt(1).Id);
            Assert.AreEqual(response.ElementAt(1).StartDate, viewModel.LibraryCredits.ElementAt(1).StartDate);
            Assert.AreEqual(response.ElementAt(1).EndDate, viewModel.LibraryCredits.ElementAt(1).EndDate);
            Assert.AreEqual(response.ElementAt(1).Amount, viewModel.LibraryCredits.ElementAt(1).Amount);
        }

        /// <summary>
        /// Scenario: Test method to load library credit light-box.
        /// Expectation: Result should not be null and match with expectation value.
        /// </summary>
        [TestMethod]
        public void LoadLibraryCreditLightBoxWithNoDataTest()
        {
            //Arrange
            const int companyId = 1;
            const string publisher = "Kluwer";
            MockLibraryCreditServiceProxy.Expect(x => x.GetLibraryCredits(companyId, publisher)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.LoadLibraryCredit(companyId, publisher) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as Web.Areas.Administrator.ViewModel.LibraryCreditViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(publisher, viewModel.Publisher);
            Assert.AreEqual(0, viewModel.LibraryCredits.Count);
        }

        /// <summary>
        /// Scenario: Test method to load library credit light-box.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadLibraryCreditBadRequestTest()
        {
            // Act
            var actual = _target.LoadLibraryCredit(1, string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to change status of library credit.
        /// Expectation:  Result should not be null and match with expectation value.
        /// </summary>
        [TestMethod]
        public void ChangeStatusTest()
        {
            // Arrange
            SessionManager.UserId = 1;
            const int companyId = 1;
            var libraryCreditDetailViewModel = new LibraryCreditDetailViewModel { Id = 1, IsEnabled = true };
            var libraryCredit = new LibraryCredit { Id = 1, IsEnabled = true };
            MockLibraryCreditServiceProxy.Expect(x => x.ChangeStatus(libraryCredit)).IgnoreArguments();

            // Act
            var actual = _target.ChangeStatus(companyId, libraryCreditDetailViewModel);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to change status of library credit with invalid argument.
        /// Expectation:  Result should not be null and match with expectation value.
        /// </summary>
        [TestMethod]
        public void ChangeStatusNullTest()
        {
            // Act
            var actual = _target.ChangeStatus(1, null);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to load library book collection access  light-box.
        /// Expectation: Result should not be null and match with expectation value.
        /// </summary>
        [TestMethod]
        public void LoadLibraryBookCollectionAccessTest()
        {
            //Arrange
            const int companyId = 1;
            const string publisher = "Kluwer";

            // Act
            var actual = _target.LoadLibraryBookCollectionAccess(companyId, publisher) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as LibraryBookCollectionAccessViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(publisher, viewModel.Publisher);
            Assert.AreEqual(0, viewModel.LibraryBookCollectionsAccess.Count);
        }

        /// <summary>
        /// Scenario: Test method to load library book collection access  light-box.
        /// Expectation: Response should be bad request code.
        /// </summary>
        [TestMethod]
        public void LoadLibraryBookCollectionAccessBadRequestTest()
        {
            //Arrange
            const int companyId = 1;

            // Act
            var actual = _target.LoadLibraryBookCollectionAccess(companyId, string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of library access collections details.
        /// Expectation: Result should not be null and match with expectation value.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookCollectionAccessTest()
        {
            //Arrange
            const int companyId = 1;
            const string publisher = "BJu";
            var collectionAccess = new List<LibraryBookCollectionAccessDetail> {new LibraryBookCollectionAccessDetail
            {
                License = 150,
                AccessCode = "DIGIBIEBCOLL_BJU_BP_ARBR",
                PublicationTitleId = 1,
                Name = "Arbeidsrecht",
                IsPublicationTitleActive = true
            } };
            collectionAccess.ElementAt(0).SubSiteAccesses.Add(new SubSiteAccess { SubSiteCode = "LI", HasAccess = true, SubSiteId = 1 });
            MockLibraryBookCollectionService.Expect(x => x.GetLibraryBookCollectionAccess(companyId, publisher)).IgnoreArguments().Return(collectionAccess);

            // Act
            var actual = _target.GetLibraryBookCollectionAccess(companyId, publisher) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as LibraryBookCollectionAccessViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(publisher, viewModel.Publisher);
            Assert.AreEqual(1, viewModel.LibraryBookCollectionsAccess.Count);
            Assert.AreEqual(1, viewModel.LibraryBookCollectionsAccess.ElementAt(0).PublicationTitleId);
            Assert.AreEqual("Arbeidsrecht", viewModel.LibraryBookCollectionsAccess.ElementAt(0).Name);
            Assert.AreEqual("DIGIBIEBCOLL_BJU_BP_ARBR", viewModel.LibraryBookCollectionsAccess.ElementAt(0).AccessCode);
            Assert.AreEqual(150, viewModel.LibraryBookCollectionsAccess.ElementAt(0).License);
            Assert.IsTrue(viewModel.LibraryBookCollectionsAccess.ElementAt(0).IsPublicationTitleActive);
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of library access collections when no data is present.
        /// Expectation: Result should not be null and response message of type 2.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookCollectionAccessWhenNoDataExistTest()
        {
            //Arrange
            const int companyId = 1;
            const string publisher = "Kluwer";
            var collectionAccess = new List<LibraryBookCollectionAccessDetail>();
            MockLibraryBookCollectionService.Expect(x => x.GetLibraryBookCollectionAccess(companyId, publisher)).IgnoreArguments().Return(collectionAccess);

            // Act
            var actual = _target.GetLibraryBookCollectionAccess(companyId, publisher) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as LibraryBookCollectionAccessViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(viewModel.FrontEndActionMessageViewModel.Message, TextResources.AdminLibraryBookCollectionNotExistMessage);
        }

        /// <summary>
        /// Scenario: Test method is verifying the bad request.
        /// Expectation: Response should be bad request code.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookCollectionAccessBadRequestTest()
        {
            //Arrange
            const int companyId = 1;

            // Act
            var actual = _target.GetLibraryBookCollectionAccess(companyId, string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method is verifying saving of library collection access. 
        /// Expectation: Expected result should be successful.
        ///</summary>
        [TestMethod]
        public void SaveLibraryBookCollectionAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryBookCollectionSaveRequestViewModel
            {
                Publisher = "Kluwer",
            };
            requestData.LibraryCollectionsAccess.Add(new LibraryCollectionAccessViewModel { PublicationTitleId = 1, License = 10, SiteId = 1 });
            requestData.LibraryCollectionsAccess.Add(new LibraryCollectionAccessViewModel { PublicationTitleId = 2, License = 20, SiteId = 1 });
            const int companyId = 615;
            MockLibraryBookCollectionService.Expect(x => x.SaveLibraryBookCollectionAccess(new LibraryBookCollectionAccessSaveRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveLibraryBookCollectionAccess(companyId, requestData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Data as LibraryBookCollectionSaveAccessResponseViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(ResponseStatus.Success, viewModel.Status);
        }

        /// <summary>
        /// Scenario: Test method is verifying unauthorized access. 
        /// Expectation: Expected response status should be should No access.
        ///</summary>
        [TestMethod]
        public void SaveLibraryBookCollectionAccessNoAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = 1;
            var requestData = new LibraryBookCollectionSaveRequestViewModel
            {
                Publisher = "Kluwer",
            };
            requestData.LibraryCollectionsAccess.Add(new LibraryCollectionAccessViewModel { PublicationTitleId = 1, License = 10, SiteId = 1 });
            requestData.LibraryCollectionsAccess.Add(new LibraryCollectionAccessViewModel { PublicationTitleId = 2, License = 20, SiteId = 1 });
            const int companyId = 615;
            MockLibraryBookCollectionService.Expect(x => x.SaveLibraryBookCollectionAccess(new LibraryBookCollectionAccessSaveRequest())).Return(AccessRightResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.SaveLibraryBookCollectionAccess(companyId, requestData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method is verifying the bad request.
        /// Expectation: Response should be bad request code.
        /// </summary>
        [TestMethod]
        public void SaveLibraryBookCollectionAccessBadRequestTest()
        {
            //Arrange
            const int companyId = 0;
            var requestData = new LibraryBookCollectionSaveRequestViewModel
            {
                Publisher = "Kluwer",
            };
            requestData.LibraryCollectionsAccess.Add(new LibraryCollectionAccessViewModel { PublicationTitleId = 1, License = 10, SiteId = 1 });
            requestData.LibraryCollectionsAccess.Add(new LibraryCollectionAccessViewModel { PublicationTitleId = 2, License = 20, SiteId = 1 });

            // Act
            var actual = _target.SaveLibraryBookCollectionAccess(companyId, requestData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test GetPublisherByIsbn method.
        /// Expectation: Response should same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetPublisherByIsbnTest()
        {
            //Arrange
            var isbnNumber = "1234567812345";
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.GetPublisherByIsbn(isbnNumber)).Return("Ars Aequi");

            //Act
            var actual = _target.GetPublisherByIsbn(isbnNumber) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.AreEqual("Ars Aequi", response.Data);
        }

        /// <summary>
        /// Scenario: Test GetPublisherByIsbn method with no result found.
        /// Expectation: Response should same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetPublisherByIsbnNoDataFoundTest()
        {
            //Arrange
            var isbnNumber = "1234567812345";
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.GetPublisherByIsbn(isbnNumber)).Return(null);

            //Act
            var actual = _target.GetPublisherByIsbn(isbnNumber) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test GetPublisherByIsbn method with invalid ISBN number.
        /// Expectation: Response should same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ISBN")]
        [TestMethod]
        public void GetPublisherByIsbnInvalidISBNTest()
        {
            //Arrange
            var isbnNumber = "Invalidisbnno";
            MockDigibiebAccessCodeRightsServiceProxy.Expect(x => x.GetPublisherByIsbn(isbnNumber)).Return(null);

            //Act
            var actual = _target.GetPublisherByIsbn(isbnNumber) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }



        #endregion

        #region Test Data

        /// <summary>
        /// Gets the book licenses model items.
        /// </summary>
        /// <value>
        /// The book licenses model items.
        /// </value>
        private static ICollection<Web.Areas.Administrator.Models.Library.BookLicense> BookLicensesModelItems
        {
            get
            {
                return new List<Web.Areas.Administrator.Models.Library.BookLicense>
                {
                    new Web.Areas.Administrator.Models.Library.BookLicense {License = 2, Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                    new Web.Areas.Administrator.Models.Library.BookLicense {License = 3, Source = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"},
                    new Web.Areas.Administrator.Models.Library.BookLicense {License = 4, Source = "Belastingwetten - pocketeditie 2018 - druk: 1"}
                };
            }
        }

        /// <summary>
        /// Gets the book purchase model items.
        /// </summary>
        /// <value>
        /// The book purchase model items.
        /// </value>
        private static ICollection<BookPurchase> BookPurchaseModelItems
        {
            get
            {
                return new List<BookPurchase>
                {
                    new BookPurchase {License = 1, SourceId = 12345, CompanyId = 0, Price = new decimal(25.50)},
                    new BookPurchase {License = 3, SourceId = 12346, CompanyId = 0, Price = new decimal(75.50)},
                    new BookPurchase {License = 4, SourceId = 12347, CompanyId = 0, Price = new decimal(125.50)}
                };
            }
        }

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <value>
        /// The publishers by company.
        /// </value>
        private static ICollection<AccessRightPublisher> PublishersByCompany
        {
            get
            {
                return new List<AccessRightPublisher>
                {
                    new AccessRightPublisher {Id = 0, Name = "Kluwer", AccessCount = 3, SubSiteCount = 3}
                };
            }
        }

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <value>
        /// The publishers by user.
        /// </value>
        private static List<AccessCode> CompanyAcessCodesData
        {
            get
            {
                return new List<AccessCode>
                {
                    new AccessCode
                    {
                        Id = 3957, Code = "DIGIBIEB_9789013150568", HasAccess = false,
                        Sources = new List<AccessRightSource>
                        {
                            new AccessRightSource {Name = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", DisplayCode = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", IsActive = false, License = 1, Isbn = "9789013150568"}
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess {SubSiteCode = "LI", HasAccess = false, SubSiteId = 1}
                        }
                    },
                    new AccessCode
                    {
                        Id = 3958, Code = "DIGIBIEB_9789013150995", HasAccess = false, HasAccessToAll = false, IsExcluded = false,
                        Sources = new List<AccessRightSource>
                        {
                            new AccessRightSource {Name = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", DisplayCode = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", IsActive = false, Isbn = "9789013150995", License = 1}
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess {SubSiteCode = "LI", HasAccess = false, IsDefault = true, SubSiteId = 1},
                        }
                    },
                    new AccessCode
                    {
                        Id = 3959, Code = "DIGIBIEB_9789013144536", HasAccess = false, HasAccessToAll = false, IsExcluded = false,
                        Sources = new List<AccessRightSource>
                        {
                            new AccessRightSource {Name = "Belastingwetten - pocketeditie 2018 - druk: 1", DisplayCode = "Belastingwetten - pocketeditie 2018 - druk: 1", License = 1, IsActive = false, Isbn = "9789013144536"}
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess {SubSiteCode = "LI", HasAccess = false, IsDefault = true, SubSiteId = 1}
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the company access rights data.
        /// </summary>
        /// <value>
        /// The company access rights data.
        /// </value>
        private static ICollection<Web.Areas.Administrator.Models.CompanyAccessCode> CompanyAccessData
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
        /// Gets the access codes for search text.
        /// </summary>
        /// <value>
        /// The access codes for search text.
        /// </value>
        private static List<AccessCode> AcessCodesForSearchText
        {
            get
            {
                return new List<AccessCode>
                {
                    new AccessCode
                    {
                        Id = 3957, Code = "DIGIBIEB_9789013150568", HasAccess = false,
                        Sources = new List<AccessRightSource>
                        {
                            new AccessRightSource
                            {
                                IsActive = false, Name = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", DisplayCode = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", License = 1,
                                Isbn = "9789013150568"
                            }
                        },
                        SubSites = new List<SubSiteAccess>
                        {
                            new SubSiteAccess {SubSiteCode = "LI", HasAccess = false, SubSiteId = 1},
                        }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the csv format file.
        /// </summary>
        /// <returns>The http post base file.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetCsvFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_DigibiebAccessCode.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_DigibiebAccessCode.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the invalid file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetInvalidFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_DigibiebAccessCodeInvalidFileType.txt");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_DigibiebAccessCodeInvalidFileType.txt"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the missing field file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetMissingFieldFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_DigibiebAccessCodeMissingField.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_DigibiebAccessCodeMissingField.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the missing file header file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetInvalidFileHeaderFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_DigibiebAccessCodeInvalidFileHeader.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_DigibiebAccessCodeInvalidFileHeader.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the invalid records file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetInvalidRecordsFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_DigibiebAccessCodeInvalidRecords.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_DigibiebAccessCodeInvalidRecords.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the no header file.
        /// </summary>
        /// <returns>
        /// Returns HTTP posted file base
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetNoHeaderFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_DigibiebAccessCodeNoHeader.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_DigibiebAccessCodeNoHeader.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Reads the document.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>Returns Byte[]</returns>
        private static byte[] ReadDocument(string path)
        {
            using (var stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(path))
            {
                if (stream != null)
                {
                    using (var ms = new MemoryStream())
                    {
                        stream.CopyTo(ms);
                        return ms.ToArray();
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the CSV file with multiple sub site.
        /// </summary>
        /// <returns>Returns Byte[]</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetCsvFileWithMultipleSubSite()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_MultipleDigibiebAccessCodeWithSubsite.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_MultipleDigibiebAccessCodeWithSubsite.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the CSV file with wrong multiple sub site value.
        /// </summary>
        /// <returns>Returns Byte[]</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetCsvFileWithWrongTIMultipleSubSiteValue()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_MultipleDigibiebAccessCodeWithSubsiteWithWrongTIValues.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_MultipleDigibiebAccessCodeWithSubsiteWithWrongTIValues.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the CSV file with wrong multiple sub site value.
        /// </summary>
        /// <returns>Returns Byte[]</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetCsvFileWithWrongLIMultipleSubSiteValue()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_MultipleDigibiebAccessCodeWithSubsiteWithWrongLIValues.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_MultipleDigibiebAccessCodeWithSubsiteWithWrongLIValues.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the CSV file with wrong multiple sub site value.
        /// </summary>
        /// <returns>Returns Byte[]</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetCsvFileWithWrongPIMultipleSubSiteValue()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_MultipleDigibiebAccessCodeWithSubsiteWithWrongPIValues.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_MultipleDigibiebAccessCodeWithSubsiteWithWrongPIValues.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the CSV file with no data value.
        /// </summary>
        /// <returns>Returns Byte[]</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetCsvFileWithNoDataValue()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_MultipleDigibiebAccessCodeWithNoData.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_MultipleDigibiebAccessCodeWithNoData.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the CSV file with zero license.
        /// </summary>
        /// <returns>Returns Byte[]</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetCsvFileWithZeroLicense()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_MultipleDigibiebAccessCodeWithNoLicense.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_MultipleDigibiebAccessCodeWithNoLicense.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the CSV file with no header.
        /// </summary>
        /// <returns>Returns Byte[]</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000: Disposeobjectsbeforelosingscope")]
        private static HttpPostedFileBase GetCsvFileWithNoHeader()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_DigibiebAccessCodeWithoutHeader.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_DigibiebAccessCodeWithoutHeader.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <value>
        /// The library credits.
        /// </value>
        private static ICollection<LibraryCredit> LibraryCredits => new List<LibraryCredit>
        {
            new LibraryCredit
            {
                Id = 1,
                StartDate = new DateTime(2019, 11, 01, 00, 00, 00),
                EndDate = DateTime.Now.Date.AddDays(365),
                Amount = 100,
                IsEnabled = true
            },
            new LibraryCredit
            {
                Id = 2,
                StartDate = new DateTime(2019, 11, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 11, 20, 00, 00, 00),
                Amount = new decimal(50.50),
                IsEnabled = true
            },
            new LibraryCredit
            {
                Id = 3,
                StartDate = new DateTime(2019, 11, 11, 00, 00, 00),
                EndDate = new DateTime(2019, 11, 25, 00, 00, 00),
                Amount = 10,
                IsEnabled = true
            }
        };

        #endregion
    }
}