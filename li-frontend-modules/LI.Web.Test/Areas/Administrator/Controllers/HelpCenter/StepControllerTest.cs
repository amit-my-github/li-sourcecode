using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Web.Areas.Administrator.Controllers.HelpCenter;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.HelpCenter
{
    /// <summary>
    /// Test class for steps controller 
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class StepControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private StepsController _target;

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
            _target = new StepsController
            {
                StepsService = MockStepsServiceProxy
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
        /// Scenario: Test the insert new step data
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateTest()
        {
            //Arrange
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            var stepsViewModel = new HelpCenterStepViewModel { SubtopicId = 3 };

            //Act
            var actual = _target.Create(stepsViewModel.SubtopicId, 3, "") as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditStep", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test the Invalid model pass to create action for steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateInvalidModelTest()
        {
            //Arrange
            _target.ModelState.AddModelError("Header", @"Header is required");
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            var stepsViewModel = new HelpCenterStepViewModel();

            //Act
            var actual = _target.Save(10, 5, stepsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("CreateEditStep", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test the create add action for steps
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void CreateAddTest()
        {
            //Arrange
            var stepsViewModel = new HelpCenterStepViewModel { Description = "TestDescription", SubtopicId = 3, IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFile().ContentType, File = GetFileDetail() };
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1 };
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.Save(steps)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(10, 5, stepsViewModel) as ViewResult;

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test the create method to add new steps details passing null save data
        /// Expectation: Result should be same view.
        /// </summary>
        [TestMethod]
        public void CreateWithNotSuccessTest()
        {
            //Arrange
            var stepsViewModel = new HelpCenterStepViewModel { Description = "TestDescription", SubtopicId = 3, IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFile().ContentType, File = GetFileDetail() };
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1 };
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.Save(steps)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.Save(10, 5, stepsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditStep", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test the create add data with no access for steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateNotAccessTest()
        {
            //Arrange
            var stepsViewModel = new HelpCenterStepViewModel { Description = "TestDescription", SubtopicId = 3, IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFile().ContentType, File = GetFileDetail() };
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1 };
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.Save(steps)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.Save(10, 5, stepsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test the create edit action for not valid image steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateEditTest()
        {
            //Arrange
            var stepsViewModel = new HelpCenterStepViewModel { Id = 25, SubtopicId = 3, IsEnabled = true, SortingPriority = 1, File = GetFile() };
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1 };
            MockStepsServiceProxy.Expect(x => x.Save(steps)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(10, 3, stepsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test the create edit action for valid image steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateEditValidTest()
        {
            //Arrange
            var stepsViewModel = new HelpCenterStepViewModel { Id = 25, SubtopicId = 3, IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFile().ContentType };
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFile().ContentType };
            MockStepsServiceProxy.Expect(x => x.Save(steps)).Return(ResponseStatus.Success).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(steps).IgnoreArguments();

            //Act
            var actual = _target.Save(10, 4, stepsViewModel) as ViewResult;

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test the create edit action for valid file image steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateEditValidFileTest()
        {
            //Arrange
            var stepsViewModel = new HelpCenterStepViewModel { Id = 25, Description = "TestDescription", SubtopicId = 3, IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFileDetail().ContentType, File = GetFileDetail() };
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFileDetail().ContentType };
            MockStepsServiceProxy.Expect(x => x.Save(steps)).Return(ResponseStatus.Success).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(steps).IgnoreArguments();

            //Act
            var actual = _target.Save(10, 4, stepsViewModel) as ViewResult;

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test the create edit action for without file image steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateEditNotFileTest()
        {
            //Arrange
            var stepsViewModel = new HelpCenterStepViewModel { Id = 25, Description = "TestDescription", SubtopicId = 3, IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFileDetail().ContentType };
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFileDetail().ContentType };
            MockStepsServiceProxy.Expect(x => x.Save(steps)).Return(ResponseStatus.Success).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(steps).IgnoreArguments();

            //Act
            var actual = _target.Save(10, 4, stepsViewModel) as ViewResult;

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test the create edit action for valid file image steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateValidFileTest()
        {
            //Arrange
            var stepsViewModel = new HelpCenterStepViewModel { Id = 25, Description = "TestDescription", SubtopicId = 3, IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFileDetail().ContentType, File = GetFileDetail() };
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFileDetail().ContentType };
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.Save(steps)).Return(ResponseStatus.Success).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(steps).IgnoreArguments();

            //Act
            var actual = _target.Save(10, 4, stepsViewModel) as ViewResult;

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test the create edit action for steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditTest()
        {
            //Arrange
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1, StepImage = GetFile().InputStream.ToByteArray(), StepImageContentType = GetFile().ContentType };
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(steps).IgnoreArguments();
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();

            //Act
            var actual = _target.Edit(10, 5) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("CreateEditStep", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test the create edit action null parameter for steps
        /// Expectation: Result should status code.
        /// </summary>
        [TestMethod]
        public void EditNullTest()
        {
            //Arrange
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.Edit(10, 2) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(400, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test the create edit action without id or pass zero for the steps
        /// Expectation: Result should status code.
        /// </summary>
        [TestMethod]
        public void EditNullIdTest()
        {
            //Arrange
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.Edit(0, 1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(400, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test the create edit action for steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetStepsImageTest()
        {
            //Arrange
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1, StepImage = FileByte, StepImageContentType = GetFile().ContentType };
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(steps).IgnoreArguments();

            //Act
            var actual = _target.GetStepsImage(10) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("image/jpeg", actual.ContentType);
        }

        /// <summary>
        /// Scenario: Test the step image null test
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetStepsImageNullTest()
        {
            //Arrange
            var steps = new StepInformation { SubtopicId = 3, Description = "TestDescription", IsEnabled = true, SortingPriority = 1, StepImage = null, StepImageContentType = GetFile().ContentType };
            MockStepsServiceProxy.Expect(x => x.GetStepsById(10)).Return(steps).IgnoreArguments();

            //Act
            var actual = _target.GetStepsImage(10) as FileContentResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test the delete image action for steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteStepImageTest()
        {
            //Arrange
            MockStepsServiceProxy.Expect(x => x.DeleteStepImage(10)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.DeleteStepImage(10) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test the delete image action for steps
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteStepImageNullTest()
        {
            //Arrange
            MockStepsServiceProxy.Expect(x => x.DeleteStepImage(0)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.DeleteStepImage(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(400, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Index action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            // Arrange
            MockStepsServiceProxy.Expect(x => x.GetStepBreadcrumb(1)).Return(StepBreadcrumb).IgnoreArguments();

            //Act
            var actual = _target.Index(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var helpCenterStepViewModel = actual.Model as HelpCenterStepViewModel;
            Assert.IsNotNull(helpCenterStepViewModel);
            Assert.AreEqual("Dossier", helpCenterStepViewModel.TopicTitle);
            Assert.AreEqual("SubDossier", helpCenterStepViewModel.SubtopicTitle);
            Assert.AreEqual(1, helpCenterStepViewModel.SubtopicId);
        }

        /// <summary>
        /// Scenario: Test GetSteps action with step list request.
        /// Expectation: Result should return step list response model.
        /// </summary>
        [TestMethod]
        public void GetStepsTest()
        {
            // Arrange
            MockStepsServiceProxy.Expect(x => x.GetSteps(StepListRequest)).Return(StepListResponse()).IgnoreArguments();

            // Act
            var actual = _target.GetSteps(StepListRequest) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var helpCenterStepListViewModel = (HelpCenterStepListViewModel)actual.Data;
            Assert.IsNotNull(helpCenterStepListViewModel);
            Assert.AreEqual(3, helpCenterStepListViewModel.TotalResult);
            var helpCenterStepDetailsViewModel = (List<HelpCenterStepDetailViewModel>)helpCenterStepListViewModel.Steps;
            Assert.IsNotNull(helpCenterStepDetailsViewModel);
            Assert.AreEqual(3, helpCenterStepDetailsViewModel.Count);
            Assert.AreEqual(1, helpCenterStepDetailsViewModel[0].Id);
            Assert.AreEqual("click on create button", helpCenterStepDetailsViewModel[0].Description);
            Assert.AreEqual(true, helpCenterStepDetailsViewModel[0].IsEnabled);
            Assert.AreEqual(2, helpCenterStepDetailsViewModel[1].Id);
            Assert.AreEqual("insert data", helpCenterStepDetailsViewModel[1].Description);
            Assert.AreEqual(true, helpCenterStepDetailsViewModel[1].IsEnabled);
            Assert.AreEqual(3, helpCenterStepDetailsViewModel[2].Id);
            Assert.AreEqual("click on save button", helpCenterStepDetailsViewModel[2].Description);
            Assert.AreEqual(false, helpCenterStepDetailsViewModel[2].IsEnabled);
        }

        /// <summary>
        /// Scenario: Test GetSteps action with step list request.
        /// Expectation: Result should return empty response.
        /// </summary>
        [TestMethod]
        public void GetStepsWithNullResponseTest()
        {
            // Arrange
            MockStepsServiceProxy.Expect(x => x.GetSteps(StepListRequest)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetSteps(StepListRequest) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var helpCenterStepListViewModel = (HelpCenterStepListViewModel)actual.Data;
            Assert.IsNotNull(helpCenterStepListViewModel);
            Assert.AreEqual(0, helpCenterStepListViewModel.TotalResult);
            var helpCenterStepDetailsViewModel = (List<HelpCenterStepDetailViewModel>)helpCenterStepListViewModel.Steps;
            Assert.IsNotNull(helpCenterStepDetailsViewModel);
            Assert.AreEqual(0, helpCenterStepDetailsViewModel.Count);
        }

        /// <summary>
        /// Scenario: Test method to load delete step view with model data.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxTest()
        {
            //Arrange
            const long stepId = 1;
            const string description = "click on save button";

            // Act
            var actual = _target.LoadDeleteLightBox(stepId, description) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var helpCenterStepDetailsViewModel = actual.Model as HelpCenterStepDetailViewModel;
            Assert.IsNotNull(helpCenterStepDetailsViewModel);
            Assert.AreEqual(stepId, helpCenterStepDetailsViewModel.Id);
            Assert.AreEqual(description, helpCenterStepDetailsViewModel.Description);
        }

        /// <summary>
        /// Scenario: Test load delete step action with invalid step identifier. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxWithInvalidStepIdTest()
        {
            //Arrange
            const long stepId = 0;
            const string description = "click on save button";

            // Act
            var actual = _target.LoadDeleteLightBox(stepId, description) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test delete step action
        /// Expectation: Method should return success 
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            const long stepId = 1;
            MockStepsServiceProxy.Expect(x => x.Delete(stepId)).IgnoreArguments();

            // Act
            var actual = _target.Delete(stepId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test delete step action with invalid step identifier.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteWithInvalidStepIdTest()
        {
            //Arrange
            const long stepId = 0;
            MockStepsServiceProxy.Expect(x => x.Delete(stepId)).IgnoreArguments();

            // Act
            var actual = _target.Delete(stepId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        #endregion

        #region Test Data        

        /// <summary>
        /// Gets the http postbase file.
        /// </summary>
        /// <value>
        /// The http postbase file.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static HttpPostedFileBase GetFile()
        {
            var stream = new MemoryStream(FileByte);
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("image/jpeg");
            file1Mock.Stub(x => x.ContentType).Return("image/jpeg");
            file1Mock.Stub(x => x.InputStream.Length).Return(stream.Length);
            file1Mock.Stub(x => x.ContentLength).Return((int)stream.Length);
            return file1Mock;
        }

        /// <summary>
        /// Gets the http postbase file.
        /// </summary>
        /// <value>
        /// The http postbase file.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static HttpPostedFileBase GetFileDetail()
        {
            var stream = new MemoryStream(FileByte);
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return(".jpeg");
            file1Mock.Stub(x => x.ContentType).Return("image/jpeg");
            file1Mock.Stub(x => x.InputStream.Length).Return(stream.Length);
            file1Mock.Stub(x => x.ContentLength).Return((int)stream.Length);
            return file1Mock;
        }

        /// <summary>
        /// Gets the file byte.
        /// </summary>
        /// <value>
        /// The file byte.
        /// </value>
        private static byte[] FileByte => Encoding.ASCII.GetBytes("0xFFD8FFE000104A46494600010200006400640000FFEC00114475636B79000100040000001E0000FFEE002141646F62650064C0000000010300100302030600000E7500001BBE00002E69FFDB008400100B0B0B0C0B100C0C10170F0D0F171B141010141B1F17171717171F1E171A1A1A1A171E1E23252725231E2F2F33332F2F40404040404040404040404040404001110F0F1113111512121514111411141A141616141A261A1A1C1A1A2630231E1E1E1E23302B2E2727272E2B35353030353540403F404040404040404040404040FFC200110801C801C203012200021101031101FFC400C80001000203010100000000000000000000000304010205060701010101010101000000000000000000000001020304051000020201030206010403010003000000010200030410110520123040213113063250412214233315346024161100010203060304080601050101010000010002112103102031415112617122819132043040A1B142521323506272331405C1D1E1829243B224151200010204030703040203000000000000010011102131022041513040718191122261B132506070A1C142527213FFDA000C03010002110311000000FA0000000000000000000C56B5192397D4A0800000D7600000000000000000000000000000C3388674DA5C8D4038372F7CDBA3E9A8A5E600002293488B200000000000000000000000000000310CF1F9F5BE6B4F1B0F4E5F37FA4780E893DD7C7BE8F5DB1C8001AF2FA7E7B57D2319CC00031900000000000000000C636C0CC7155945246400319159B69F17B4FBD69BDFCF7F9DFD13E5DEFCF36FD077BF5F93C87AFF002C0802A79BEA72BA5F5BBD4B7CE003033AED014000000000000000031914B4BF4B4967E7E4E8AAD88D844514B17C9EA1C2BE53F41F05F6F9C03DB26FAA7C97D7737B4CC13F088A4E0551D4E9AEDF5785DDE79086331E59DF4DE50DC31836000000000000000023930739343B338162C73F68B711F23A8AFC2F039923E9CE047DBE2FD0C62685D27D2BB3F39F63E78E21741573D2795F55883198873AF9752EFAEDE8C86916D43A541000000000030658190003434A76E8E9B8A033BE8F95D67E075FCCAD71EA285F6A79C5AADF439C9E8FCC7665EC8E6036F5BE47D57392458C792B38CF3B36719F7611EFE2F4EAFA0E6F480C800000311CA2AD6E9ABCE73BDA43A78ECF4B91D24F253574A6E3A3D05AF2A8F6947CD598BD351D6BB127226CDE9209BE4F5A54246ED2ADD2ADD55869A707B1CFF566B5AAB9F4E7D8A29F8B5DA6938DD3BBC5ED799B0E46DAEDA4BAF23C9FD0C74F9157D3F57ACC9E70000000000006397D55785D7D3F99ED3034012C5BC598A5D623962DE5B4871E6D2CD19F86E686F57F2EB9756F71BDF9C6339F4679D259DFACEEF479BD4F16B5471E53F6BCCC91E92B79CC49D6F3F6B8DE9910F5E5F46F1FEF78B239000000000060CB5C66EF88F1CD2F03B3897C86DD587AA8E6EA2966E08F5B998E4493E9D6619C62EADB6CDB7847F37A716877B95F473049976CC3AC9A6E5EEB52BFE4D73B26CDF49004D389D3E67A722FF69EAFB58CF94100006A360180D7666C7ACCE56149A71B81CE81071FBFCDE9290EA025DB4DF2822B35BAC6BBAA29E39F9EB7C6D8F16EA57E857DB88B56BDD8E75CB1AE52E76879DAC3B4CEFAEC0C2732AE71EEC3DC799FA0F36471000358E8D5CB1846581900003191A473E39585B6BE5D35DA3978DAD8A1E84D88F7892C47372B8AF3608D30824DE6E76AE64D395D63B582A69347E9CC7891D269CDEA72FB48B323BC8D208A0B5534AC92E759EA7B1E5F3C5EA5E67397A5C79B8EBD051E64952F7F49710C67232A00000015C9E9F369AF4E08A5F3EF152E4654D2BD5ED27969B6ED6FCCE8796DC452F0A962DF9D923933E7BAC72EDD15336B1EAC55D6E6BA7279DDA8FD3394E847D2525CC94924BA6FD1D26E762D2C2CA98B8AA4B99AA9DFC4FCE6D86D0C9B800000C19D2A71B56F73B0DD013C15A2FF002E8E7164C69B6E6419B3576CBB13F23A9E3D58CE64F3DCEDAEDC6EF9D77CB4D64D36D61923F66758A775CD54953777A799FA46708BD9A36226128DCC74769311B36B193A400000404BC7AD5F743540142B3C7C6BD227805E56BBC6EBBED9C994D13DDD1C6D9DE9B95B9BD3B184D98E3F36AE6338E174D248FA34C4553E8F392A4BAF79BE31B6981006D62AEE747A3C8B7CDD0DA39ACC64DC1A9B6B527ACA5418AE69C9EB5BD5E3CDD349CC8FAE38357D4416F94E158A5DC1AAD9D8CB4B7AB859E3D25E4AB7A79F16AA2592EB1E6AD4D16BC6EFB52B5E7D5FC671E5BA41622DABD4BF53D798C7AB3AE731EE4B8D77D30DE58D248E9596296AED9DADD2575B3C9E865B5CE95BC5D3730023DB3900000C787E8794EC0EA1662E5BC3CFACB05CE08BBA59A1CC51ADD1D5D3952575A4A377CD77922BBC6DCC698F2DDE3DB5CD8E3931B51C5BADEEC6A3A48B6CD5EF9BF052DB7338350DBA4732F77EEF3B42FE580400000000E55FF9DED5B07A003B547A7CA873A06B3579F367F3FD2E66E68C67A26DB19C36EB71FA3C6F42EC7278B598658773696294CC33D6F36F3AEADA1D77D7ACC51E83A4E3E7A363E873A9D676712398E6000000000018CF2EB83E74F4893A4725E92E65CA93BBBF9B5E7DE8079FD7D1738E66D7B6B79BCDEEF0B722636E89F38B1CEBA7147C5D4B1CCBDC6CB149146F2C52E5B57B15F86A31D19961B118C911693C1EEC2CD677CFA0DB8DD6C4DC400000000063E7BE979FD5C7F51DCDB28F7CB0C69BC7CE8600389DAE1EEE06AD2E37638FD15F6ABA769D5E8D5B5E5D060BB527B3A1A41630937D24E5735ACD6E1AD0742686424192391B576DAFD1E69236A762CF9E9F0EDB9F2C96D5F7895A6E00035DA8D72FD0E3602060D75CE38D08339A8F85DCF2FD6D9D217473383E97CD76637D33A7A2B14ADF875BE733641266FD6BF11EF8D2CB11E33E4DEBAC858B6DF26D8BAE0A2BC2845D4DBD1397B7673F479F225E9128CD606B9CA00000C43380006BB6996ACE79DC6D9CF498C9A57F2DEA7CB6EE46AE3C97AEE069CCC9D1D0EAF9BEEF9AF5504FE7338B45C58C72418923AAF863DFCF7DE173D59CD5CF1BD4928F4FC5A89BE385D59C62E6681DA59CC1BFBB1235CF6CE58CE80000000018D37D7173B1A814057F2DEB3C9EEE46AA85F578EC4F5FA9729E64F477B8D77C7AE8766874F803069BE36A3A7467F6F3E32CD7D300CF73856B2ECB19E770C8C328D5B230CAB19280000000035CB3014001A792F5FE4F7741AB9F43174F13C4793FAAFCB3B351B49DDF3DE8B95F5FB598FE65885319C769B5EA37BBE50584726A7A1D36F3EEB53D4B1D0F3F772EA35DB1400000000000000319C6400001E5BD4F9DD5A3D0A1EA7498738F9EFD0B97A7CC19C7A6BE87F3FF00AD736D1CF1F82C3158D3958B5DB5F44DAFF3BA1DF3B0C80035AD6D5427B034D88C80000000000000000001C4EDF36A87A1E575542403E7BE7BEA9F2EF45BDF52F9C7D1F9C632E68759E2F2EA382CE74A972AC9EACDC190000000000000000000000000002BD8C146FD3B941003C5FB48B4F9D7D2BE67F4AD361CCC64439922F3EB7A975E8CE92579AB6100000000000000000000000000010CDA6E00001C6DFADC7D3B0C672018C8D3663373AED9D4D76C0C8000000000000000000000000000000006810D92820060190000000000000000FFDA0008010200010500F148DBCC9062B86D54772F47EDE53210ED4648B34ABF2B57A00F4F21B74D8BD966364F7CA87F22378CBB1D147A1D54EE3C5066D36D32C7F9A60DA5D25ABB8806E637BC76ED5AFF000F2044CBFF007004941DA2AB03AC65D881B68DEF2DB3B8A7E33F6F106B76CCF45603C4728CAC1830F4D2C60A2CB4B683D957B8B1F5EADCC0F01066C276ACF8D6766D36846C1958107B603A63EE342408D74B493A20DD96B261D917C10488ADB8E87FC48065F4EE955B2A4DF42F2D27BB63190982A131D1434B4F826C410DE9065107FB0C67CEF3E7B20C878D6064961FE0541345BB8DE0F6B9817D681FC49D813B9EA3DE6354E6354EBAD6DD0A7F86F2F6FF001C47209B5763616006EFAA8D96D6E803AECA4342A548DE0F504ED1AC3B87B00F91E5D6376EFB8EE89F8CA47ACD844037DC6C5773D93B2768118EF3DFADA90E0A761116B2614522CACAC236960DD41DA28DE2FA0DE21ED1DE27709BEC0981CCF927C8235BBC00B7505DE00068C81C2D5D9AB0045B5F6C263573B9922DED2A74600C0098005D36D4B6F157A82EA06F00DA100C61DB3784C6F5869531AB025A3D623152A3B8230035308631536D76D77027719DC6063146DA3376C6FE50AB885DF4DA37E572E80CC77D14C236D15098AA04D81842885BAEB4D09D813B9D07A90861412C1B33FB1A8EFB104120D7607113F901581A1204364249EBAD773A58DEBA1F6AC01ADABB86F7A84BC028A8A60AF620B4A6CEC7EE1199BC10372A3604811AD500D827C8B038337110E84ED0B926DAF695FE377E09A1D31ECEE5846DE026CA1AC27473AA6893B4ECEDB99BC09DB2EFC1343A23946560C2159B19B74084EFA93B98013110C08227B18C363A16DA32875F8D906F3733E669F3194661421F71DC66E7C063B00098100D13DA21F59726C613B0DE0F7DBD1A8ADA361CB70ED0C69B442A44A721EB89955340EA7C06F5206DAA680EDA32860CA4173A56377EE9BE8C371A7689D8B361E00F7D534632A6DD65CBBAEFEB281FC9A6F03981818CBE417DD8EC2236CD2D3E96D7B40651EEDD1B99BEFE3AFBB7BE95B6E2DFCA595F6CC76D98FB7943EFA2B769B7DE11BC6435B030F980771A81DBE68F8FFFDA0008010300010500FD1F6F3AA632EDE747A865DBA87965F68576EA3A087DFC8AFB6846DD274021F243DB42379B741807986D76D4F921EF15BD4884EA3A0FB785B19DA676CED13B44ED13B4403D60F7DE11A8E86F07D26E26E3AFF78BEFA6D36F220EBB4DA6D36136100D4E8753369B4DA6D36F047A6BBCDE03A0D379BF91DB5DF69BEFD00E9BCDB79DA2107C7DBC2DE6F0687D7C0DFAF79BCDE6FD1E936E81AB0E927CA0D37D48DB430F8C3AC6860F7DE6F3D211B89B794DA030C1EFD0C3D7C41A8E81A19BC1EFD046FAEDE28EB33DA6E0F4B0DFC5DF41D00F5062277C0E26E342A0C2A66C7C41E01F6EBDFC51A13A83AB7B79410F483A379510F5031BCEEFBFFF0007FFDA0008010100010500F326D38D77EB175297D5C766B5793E096D9FF47DFAFED5896362707CBD5CB61F81904AA0208FD1880477143D3754B753839D7705CBE3645593475DE9DF4E05BF2E37E8E4020335643061D1F6EA455CE7D3F9C38D7F5B7E3C2DDFCBF48B5770AC54AB861AFDE15472A0953F57E6472583D56B76D7C65DF1E7F9D3BCEF02020F84C36209051C30D3EE8FDDCDCE1B93B38CCEA6DAEFABA793B455875B146AD83A748F32D5030DB6D45322B69B83D768D9A024147EED3EC193FD9E5F4FA4F2FDCBD3CE64775938CB3E4C2E95F7F325430BA93595B1D2265457561D176A0EC72F2D68C2B5CD966989936E264E0E6D79B84AC1974C8B968A6DB1ADB270566F47413B0AFDBCD1008B6B35B40482994C2258AE34BBDB5FB0DAA30B2B19F1ECD7E91CA04B287DACD396CDFEC5BA704FB5FD161F4AFDBA15D5C796BABEF4D4120D794445656177B6BCCE4FCF9B7D297D7752F4D9A62E4598B9157215DB74E5B90F8D75E25FB73B527604EE6BFC75C9B16BA690455E5F253B5FA11D90FCC2C1A67640C6C52493333146456CA55B4E0F398D77F2CA9884963AE137665E84ED19BB8C4FC75CFB45D99E63257BABE9115C8808339FCAEFB75E4713B8698D73D17605BF22745476B41DC1204662DA8F6D2FBEBC7A7EBD65B9F9BE3EE26E3AC8B2597322ADD531EA7B7E24CAAEC366BEF33B17E0B34E1AFDCF42FE4967F8C92751EFA1200FB2F39FDCB380C518BC57846325C6362DEF2CE2F2D8DFC773354B6ECDADFF00B3913FB99622E7E62C4E5B3D22F3DC8AC4FB1E4895FD950CAF9EE3DE579D876CCDC346B0596D65335844BEA7E8E46D3B4BF1BA2EA52EA9D4AB4E3ADF8F27DC68B5B344A95655FEAD57F296DB5D29CEFD95B2A7178A72F3C00078F7E2E3E42F21C0D9482083D409131AFB943E4DAD172562D88D2BC8B6B9565D6F0B0557B4BDAF5FF19934E804C9BA6527A45255B1ACF9285ADDA252ABAD3EB4EAA556723F68C0C41C8F319BC8BCFA661EEFE4B94E193243A32375507F9471B194D8E0AB8696DF6256AE0CC769753B4F432EABE37C8BBB0475EE5236294BBCE1517FA4353ED47FA4BA2CB794C3AA5DCEB19CC723977BE8012787C3185C7F93E638A19284107A6A3B3C71B895696773698CE45BEF2EA769C85AA9592498AA5A1C74579C19FF00EBA0F56BEA58D9B508D9CC6372598CAF65966B96FF0026469F5AC1FEDF25E579CE336618F798312E30615A60C2B27F45E2E1386FEAD91A8B40208357E3A3ACC7FF00703B4B2C544CEA996C61B32564C000968FE5B4E36EB2B15ABA53A8F6D2C6ECAC9DCE9F57E3CE271FE40B2886C10D861769B9840619541A2DE91ED32100B15005208D684FF2CBD3B95D15D6EC735593696FB8058F17866B6BCED4F5723676D1A70B8273F90550ABD6EE1157BBB75DC085C43634249EBCAA05F51041E843BACCA1E8BED0AE98C3D4E9657DAF9747CB56830EDB4D38F55231BDF2CED568BEFAF236775DA7D5B8D18985D6EEA8B496B9B5F59DA26C26C215061AC4284757238FDAFD159D2E5EEAD7DB42BBCC71B56601B9C85FE31B0AC6BAAC5AAA8FBEFB19400AB9AE09DA6C628D5982ABB1779C0F1C790CF0028EABF269C75A4DBC8DBEDE1B2030823A2CAD6C4B2B6ADE16513E4495B82C118CF849031769FD659FD658D8C62D656B8A258BDC955004BD3F9850237B8067634CB567BFE37136B84F92F13E7B61BAD3326D6EC80127EBD4E260E10B2B3370752E825BC86255323997618F4DD9D7D55A5493DFC32018C846B65F55733EDF9A6E5A05588D4095BD661B100393588B62B9D40056CAB683DAB5806D323F20379DA378EC110924EA4030D6A65D4B3B3635EA38AC3365901220BEE1065650872720C6666D29A5EFB3171931AA9EFE35F978F535B976D93DF4B53B1A5975758B32EC698D98C2021856DDADAA1FE32CAFD40D87EEF433B8C7400E32438A667576AD646D369B6AC3F8D35779AD1AC65A6B5438EA61C7710D6E26C46B5D6F63E162578B5968013E2E4E6D18C32793BEFD2AB77D6E0A52ECB3B924980EC71F20D455830A5F71A56741EA586C6BABB4151B9559DA232F68B0B166AEB78D854B438060C078D8D450BDAF90C04C5A7E34E8D84EC48B4876C6C54A1601BF896DB5D4B97CB3BC24B1D6AB7797E4D740BF29AC2CEAC7553B4C7C8351560425A0E80345EE2362085DCB7B6D3D633058CC5895043D6575BAE4A542BE4BEC36A856B62B2B0E944676C7C75A5605DFC4CCE4EAA25F916DEDD39398948FEE9B1F407A14CC7B9EA34D4D604AD52062277C161314EC01041DA126326F369B69657B4BF252A0953D8DAAB329AF2018083AD75BDAD463A52B02F86EE95AE6F28F6F5E6672A2DB6B5AD2ABF5060AC981144D84C5C6F4572A56E533BD21748182A83FC29B0342211BC2368EBA16005F90654958723A92C7429908D28A1EE3554952C0BD4CEA83E63D19395563265665B94DD59B98156CB1AC6D6AB882297D80034DE62D5F259AEF2AF572499DDB548766DE16023104175975EB59B2D773197788FBF5A564CA726DA22F2F8EB29BF1ED1D0F62563FE88B9EBA083AE6E7D78CBF0E6E63D7C2DC60E12B9FF12A8DC230967159692CA6DAA645A8B5E46435EFAD75BDAD8D855D012C64829C4BE3F1AC23E2DE931EAF86BDF4DE17131868D70F97F75F6684461B35C9DE9AB2EF11FBA1D4024A560697E62A466672AEE869E5F3E90BF62CD03FFD1E5C3CDF2571C4E1F2720D55574A6B7DF631A38EA6B2001D597651551CB72033B275AEB6B5F1F1D31D354C9B12635E963645A8B57719DC616114CC6FF5DB9004DCEF53F781ECDED2D1FCA5C9DAFABAED12CDE1116B262A8516DD5D42ECAB2DE9F7983C2E5654C3E3B1B0D7A1897288B5AF512147D8B9B39F77460630AABE827698A9DB5E4B6EFA1B2B58F9F528C5CAB2EA87BCC504DE0EF18E96C22589DEA41074DA32EC51CAC1915816E6930924F46270F999530F87C4C51E37DA79BED1D1838FF2DBD2A0BB8000C9BABADECE4944B33322C95EEC671EFB34DFD316AECAC120B583B94832D3099B896D61E11B69B88E410D906162483BEA88F6362F039774C5E230F1BC873FCB8E3715DD9DB500B1C6A45357431986A5ADBF2FB0E4BB3DDA5636595B9ADD1C3AE353DE742772B2B24C655D89AC4DEB8C98EF1A9A94F6289B09975763C1BEF8BC665E50C6FAE56B28C4C7C75F219593562D1C967DBC865F471D477BF413B095BFC544BFFDBA0D78A57B19765D09F48B2BF68FEDA583D605632CC37B9138D41128A6B98994D8EE8EAEBE47ED7CB7CF7742A966A2A1555D0C7473E9327D2FDE2FAB0D31715F25C3D6053677AA9DC39D962CAFDA3EA814B0AD04F6D2C5D8E98798D432B2BAF8FCFF002638FC2662CD29C6BEF6A3EB3CB5D2AFA5E51947D3F1A97FF838D0707893FE2624FF0089893FE2624BF0B1D6D18940831E913382A55943FCD13F2131B19AF66B1550120D56FAD7606167AA41ED5FE31BDB40763A91B82363A62663639AEC4B17C5660ABCEF24DC8E771DC366F22D81F53C0C715514D2BA13B9E83E82D3BDBA7227D7306CF13F2A47CB60F45D012A71EC22060C826D13D8FB37B6A8775D6C5DFA28C8B686C7CEAAEF17ED5C97F5B0F82FAC1B6575A549AB1D874B7E24EE74E47F2CEB6A01F284AACB2CBB1EB157422771076955A41AF626551C7F17040D6A3E9D0EBDA7A2ACDC8AA57CAA98391C53066D062DDDD01727A5DD6B4E3F04F2B9FD2C7D7A6D3B57B801AFAC46C969F60B2D359F5D293DB686834442C400041BCAD0A2032B3B359ED0D6A61A561A4CAAA7EF38F689F0DB3E2B27C5646A5D87F5B2091879448C0C9307179062F1462F174889838C90568BE0722AD932BAD2B4F0763029999FC3177275E56AF970B5C5B3E5C7ACEEA88588000D316BEFB232CDC82D7298083D0A7660771D08E548208F16843DDD2C7D340098146B9FFF00907B68CA1D6EACD76FEF38BBB635300E00034F5328C6F8E92083080637E409105AC20B960753A50DDD5F4AB152AE1BC9B7BC0BD39FFF00907B6BCDD3D995A258D5BD36ADD5635DDC34C0A3E4B61506356442761D21984C1BBFCC6986A686B79DAD363AAD8C20B54CEF59DC26FE31F52ABD59DFF907B6BCC51F2E24DF4E3B27E2B012A6AB058A01271EA14D5AD95ABAD943A750241C6B85D4F46C27689DAB3B566C3C73ECA3AF24138E3DB5F88DF33B16CC3CBD70327E6AAAB0D6DC6D62D6E83146ED7E05368BB06FA7A70727E0B3DFCBB7B0F4EBB86F56DB6AAACEDC771CB8ABF79E3BB2FD69B5A9B29717AE1E18C7C4E832A1BD9A5D8545B2EE32D48C8C874C0CD1B796FDFAD86EB70EDBB4E2B8F14A4E6705790E39D1AB7D7E9B8D6E467CB137E832AFF6743D75D82DE32A69671F9090AB29C4E40AC56571E77397B72E71187F3DBAFDC78C187C8EBF4CC218DC53AE8E9BF421D9FADEB471671D8EF170B2282975CB16C460083E6F984EDCE552ED8B42E3D1AFD878C1C971ACA55A5359B6DC4A4518B1D7631EBDF5FDD4EEBE115530003CDF3C9B3F0D40B32FA7EDFC4FF4B3A70140C8E5F42370CA54C7AF7846C663B6F5FE8DCDD7DD8BC0D7B53D3CD71A9C9F1F754F45BF4E50DCEEA402194A98D4AD8ACAC8719FB5FF0046CDAFE4C5E186D83D5F75E18ABFD52CF8B9CE82010CA54D67D6CAD6C1654D59A6CF917F452011C72FC75756451564D17E1DBC1F388C1D3A0804105483B82010D5354C8E1C7E8B5A84BFAFECBC28E530BEB59C72F8BE920180143A14F50DFA295FE5E0598FFF0033920411D5B6DA900FE9D65696A6317A8F9CFFDA0008010202063F00FA338AA22970A83589198A6F5FF4B257D9FB1A263E37FBF08725DC39E03BB5C04BB6E92165FF002C8EAB9264DBCDDCBDA1E5F2F7020FA62250DCAEE48019A007F55EA2B06C2C2815BC20370B9FFC8AEED290170408CF039298484591D84C292A2A424604AF208039E698C18D2EA42725E3D50267003D54E4116D938C454E6AE6C83F45DB757229CC24AE78CCA70282006C66429394E2DFDA900B2E8AA3A29B15C6177FA941D769A8F68B0F4C04EA9D138E445BFB53BDD4C748B60E0607D650170C903575A0C2068BB766E2453192929AA12A411C95500758321027942820E9DD55561E9B0F24CD09C93326C8C384E206906686A9A34544C02734D8B29D62C54E99184900029809C561252AEB89CE29E29C66A524D54D00420450A63D70CA6A719C658BD54E6BC0F22BB4DB12BBBAC7B0F11063CB0494D4C2F10D8FB8F283A7C1A40A6D57887802324F9E623AC26A4A78DCD045B1BE9025170F459F54E2EB8702A7713C5024C8C8ECD8265329DF1B94F9689C50AE6B9A383B4D6DF6D9771E4A528344C043D20C660A2D4344708B820450C25B278494F03698081985E4088D02A26B8789FD270C41D9C96B8BBB5C124CBE2DC24BC6EEA8B017702A765DD14C109BE56E87F855ED3A5CA575A79EC00C4F020A20D4268053C540BE23A2A6C09C060C9B481BB3B54E04E8233838DD40D5770A670BB14F736CC21C20E2888D46F2E81D4418A170F8EF5DBD3030F8FB7D27FFDA0008010302063F00FB118E7BFB8FB587DD74FC40FF008C26215FCA7FFFDA0008010101063F00F59DB50FD9A87A1C7E177CBCBF19752A822D78814FFEABCD38FF002294E8BDDFFAD2C8C75D7D106C31CF97E11037D9FD879688F35E4DDBDA5B9B4F8A29B59A40ACD80ACCCC3B5EDF421E3E12093C33408C0CC7E0F02A0EC32379F49DE1A8D2D3C88827ED8FD363DCCA8CF9980A657A2E0EA75007348F40F67CCD2131D98E923F4CBF088150C9445DAC0080706B87689AFF00F9FE61DF62A9FB44FC2ED23A1F40792AF44E3B8B8728FE131CC2885C74B8D70C5CC11EC41C2444C141951D1F354006D4199193BB6FB9DA0250395425A7B4C7D7A4A7252F4442885C6D7B7E46307788D8CF30C3D118546E45A714CAD4CEE63C0734F037AA13F1748ED4D70C5A426B86040378FACC584B4F05078DC350B181E2A57F9D910A071B3CCD48C60F2CFF00AF4DAEFEB2B3BA9B17D1274F885E67976FC3D4EEDC2CA5AB440F3BC79FAD4088851136AE92A0F1DA145A63741B62156AE4C0D36388E60493EA3B17B8B8F32636D3F3348C1F49C1C3B152F374A6DA8D8F6E6838606D7557C8347B724EAAEF138C6C7D338B5D1EC37628F3F5B81C0A86470B220C0A83C446B9A8B4C6D173F8E7FF007303C84D6D3369F09E172A7F5D55D27F55289CF368552813369DCD1F94E16FD1A67EDD3333A9B6A30E05A2038C6EC2F45B3118777AB919E57220C0A83FBD4418842E39A3C34BA47319A2C7E781D0A34DF88C388B69F98A476BE9B839A42F29E75860CF334C070D3407B6C3E5A91EB3E32321718327441EEB9151BAF2E3088DA399904C0E910D11E70F5888C1D762D30423222DA9573020D1A92892624E26C978DBE13FE116B84089116FF11C7F6DDF529F3D133E99DD5DED81FCA73251738C5C6649B949DC7DF738582E796F20DF8C9A9538067537BCFACC7317E730A49BE59A654E6EFD573EBD31D43C43516B6AB0C084E898CE23B6EB0E8E1EF51535C2D16BEB55706B1822495E6FFB4AA3A5FF006E903F0B465EA38DF911DA8FD4610DC3709FB02835D86B2BEEA87E109D549DDB8C49CEE40E0B737F6DF87036869331107FC5D6F31EF4DCC9014EF449801892BF87E58FD86183DC3E377FA2A2C841CF1BDE3F33BD1C94AA43FE214EB9EC1044B3CE3DA7484BDE8965575468D1E63DCB6D57D46BF471315FBAFF00FB15FBCFFF00B152ACFED712842A930D66BC6D238B42EB635DEC5F72916EB031502E734F10A0CACD24E519A2EA7238CB02A11208C8A83C478852740E86570521862EB3753ED171CC7E073D1169C8C2C6C4C89F6A8EB6C84B551C4A67E9170586A5570631B8B8C827795F244B7CBE0E7E05FF00ECA8D0C9CE113C04D00240480F502DACC0E07BFBD1ABE58FD466259F105038DF8830460F32E2B73BA885D420A466A462342A0EE93EC45C700229CF330E38705BD9369F659F51BFF216FD36FF00C8A0F19636070C44D537EA029096AA2666DA67F28B9B9C4003328B689FE455C20DC01E2546B3E14FE1A6D934595BCE3849A36323AE31F5335A800CAC26464EFF007458F10709106F91ADC84622CD81C60EC9685161E6B7370CC281C143E1330B637C47D9616EAA0B41A94C0665929DDA7FA42EA701CCA817EE76814285387177FB26D37D57168136C602D004C9C02A347E2DB179D499FAA1AF440159B323E60A0644622F0B39584D91C61634198366E6E1985B44EA7C2A2664D924499933B2A0FCDFE144E0015370EC5D209F62E96C3DA837EA6D00406D92FB8E2EE6636BDDD9DD6B0B87DBA3D6ED22301EADFCAA0220FEE346BAAF01584162029B82F1040EE122B10BC31E4A072B9109B644CF408D5C5AFF00670B22641402ECB1EC618029CE7925CE13BEE7680A2759DA2A3C42AD7EB7474F87D9EA38A9598D85A660C8845BF099B4F0BC2C31123352B9B865644621163A60A83B2C388B42801127246A54F1424DD138DFDB9BCFBADA54A1D00EE7E906CE1DA835A2000801C07A089ECE6BAB1CEE4D4A6A5258DF23E2136950388BA2C6BBBED958E3D969D310891E26CC5A09E86EA715D2227E638A2543537C3060C1EDB479878FBDE6044F06E43D017B8C1A264AFACE1067FE6D38F33E8305295FFACD12778B9DD22C3C277248F136870CAC70036B7189E2A206E76A50582319129AC8E13BC5C72114E79F88C6C6348FB54FAEA9E030F6A0008018017F75474341995BDE36F9661937E63C5407A3948A9DC2C7605163B11662B15019AC1409C51115895895D262802206C8A2355B9F33A28E175D3C24162A44AC4AC5788A8124EEB203129ADFA80D6A9D55381D149C0F685236CDC076A9BC13A05B683768F98E3D8A0E712317B8E885360835B87A5815C2DEA74F4135BD8D81189D42995D461C94C13CE6BA0F62995289448B801516D9B8F6582C8D85C72089389B930B45169964144B0C384D7D6A83A1984733644494AA3876A80ACF1DAA755C7B5751279D829D3112713A20C6E3F11D4D9C3D36DDD177CA14074B740A26675B381C2CEA33D33506F48E18ADB57A86B9A88310503967705910A1644C82C54890BA4C79ADA1B18E30D140DD8993733FE8BEA3841B9041833F720C0D101A29187B54A054C1B818C1171C0286351DE22A4A7E97ADD1764D18A2D6FDB668313CECDAEC723692E3084E2516D397E6512626D819B0E23440B4C415B4E230B616C145D8A8AC2C8A25CBA9A0A945BC949C3B54DE11A950EE86450A8F10A63C2D500A27C4EBB8058041AD6C4951802F389F4DBEA38340459E5FA5BF3E651738C49C49B9B5D8E454E6EC9A146A3A5934290B90503361C420E698838150777D920B09D9150B66A6A6A2262DDCF2BEA55933E162865A20E708851698DEDAD112544CDE713E98B19D7534C8735BAABA3A0C85E21A6799441947E2389BF050845871083849A5496164216445B118DCDC30501D4F38342FAB5E6726E42E4418283E4755116ED609FB94A6E389B27E8CB9E435A31251A743A599BB337CB5A65AEAA2EEC166D7F61B60A725AD82A54CF06A9494E4B158A96254543D97222C8944539F145C66F399BF232D140C8AE9F0E6E5B58399D6C9DE8B8C02F01C23D97373CCF26E6545E60CF85990BE437C3FFD2DCEEC17035D30705B9C086EAA56CFC2D99BA34161EE40F1B98A80118E0BA8CB4CAC889150388BF1382830F4FCA704057FB64E78FB9034AA35F1D0CFBAEEE7B8346A4C11A7E4DA6B3848BF0637B735BEABB7D4D721FA45C2D1D554E0DD39A350B4BA3F11937B17DC786F29A9D527B02FDC3DCBA2AC798828801C3819AFB8C2CE6117BCC290EF71D02DC441A24D68C85C0C60895B9DD55333A2F99BF29C161B5FA60BEDBA3C0C94D84F29A008838CCDC94D39C6CFA797F9B072B4A96230B911885038DC805133366DA7D4ED725B9C625458E2D3A830506D527F5757BD7506B8F282F0B57D3611174806B66855FEC2A388C7E944CF9E8853A6D0D68C00B9F47CB08D4F89E7C2C5F52A7DDAA665CE5012179F57CC10DA4C117128BE9B053A224C60D353C6E06304495B5B371F13AE40F50E2A72863144881264162B158A8A8F12B6B267551CD0D70285B1D6C88C0E1737050763AD9390500A2E33D33501D2DD05D920F78FA548CF71C48E01429B62FCDE71374B1B21F1396D6880BE5CE30031251F2F40C3CB533FF73ADDDEE1D6FF0060BDB8E2E9F620DD2DEA700A0C05C7B9106502642D10C062A22D16433C940E22EEA1751DAA14A43E6512624E7743B6FD367CCE97B10716FD4AA3E2764787A73FD7F9674CFEF387FF0037773BC0C99BC1BA9400C04939CF743866A149B1E264A6E80E1245CE313C6C730E785BB8F89DEE52503929142D8B7C4A0711662A532345068828931B818C05CE38013283AAFDA671F17728866F7E6E74FBBD43A083E62A4A98D3577622F79DCE718927326E00313208333C5C78DD82DDF285B193766744E2E3131B4581E3241E302B73BC23DB693618CD192F0D9D43B5100F7AC8D9B8785DEFB2483A9B20C3F119041DE61FBCE6D6E0B6D1A61A3DBDFEA2FF003154C194C4494FF31523032637E56E42E9AAE12661CEFB9C3C4F30163B9DE2D74A90F8B8E81002406561B4D86D8D920516996857DC712782E8600755AB0F8820E698B4E07D4BF8345DF6E91FB8466ED395D0D6CC9904D60C84EEC2C68D058EB05B01260F1390A54A4D67B78A81F10C6F9B60E115E10A5644676ED74E99C468839A620E07D41C5A7EFD4E9A63311F8BB11738C493126CD9469B9EE3900A74BE97EB92FBB5D83F4C4FBD0A8FF30F73878400005FB8FF0062C5C562E58B962E4E6B449A60BC315E14D6B44371F72275B05933B69B7C4E428D11B698EF2A21070C4621070ED178DA2E4142DDA674CE234E483D8620FA62E718344C93A273C13F4A9C594DBC0627B57D966DA79D4749A3FD507799FF00F45484C1F076041949818D18003D04744F3AB89B698D229A751605B1BDA7441824D190B6216F1DA118606E9B82E6E1DB73730CB31914013B1FA1F4BFC5A67EF5791864DCFBD37CD79F04331A74B37717214E9B4358D106B4480F44EE4513ADACED4D25C223218AE811E25341389843241A31CCDC9E0A4A23B42DC3C3EE36108C2E91778657601D11A19AFB8C23889AF111CC2E976EE422BA5AE8F11053101CE379CF71835A0927804FFEE3CD08D1061E5A9918B460E3E91C7815330529F25D220A9383881120C24A2666C63B47041DDB6F050164B143538D9CEDC148A915094D60BC25784AF0950DA54053715FB4E0BC30E6A65A1753E1C97538B9499DF35D2D0390F40DF22C240A93ACE18B580FF9324DA74C06B1A20D68C00F49508C769829DAF0316C1DDD718FE10EE5C9705016C4E0D9F6D92B003252B80E8A3ADDE0A23D33EB3FC4F328E2D6FCBE96A72B858707081ED4F6196D245AEA2739B50DDE138A80C2D80C4E080F8CCCA81B4A9496AA620A46C8662F4971D3D56776A72BA2A0C2A08F74AD0F6C9CD3109B51B989F02B63B1185BBDC3A59EFB26A53089D2F48A0C7993E439A91B30585CD429C962B1F5089BD5395D2E03AA9F54785CFA6E3D0FF61408C428E798400C4C93599E2EE7708C09CD6A351781122135E31C1C38DDC160B0582C3D4237EA01F29F72173E881B8BE500AAF95AB27D3740FBEE6D77EE3247885B861985F5B16B70E7780D545A363B51828C373751760EF03A478288F5787A078D5A7DCA1A5A18D11738C005BDFD559D89D38054BCFB074D41B2A43E61389B82A37118F109AEA73DF80E2A9D21E3022E3A9BCD1C6D896ED76A24A34CEF1ED5B5E0B4E86D146A9FD2EFF1EBE46A1541A388B7EBD511AAEC07CA2CADE58F88B62C3987098458F1B5CD3070391171C4FEC516EF3FAF002C88C6EB79DD83DA08E2A34C961D32521BC6A14C1050A75A6DC9DA2DCD310731EBD586AE27BECFACF1F6E9E1C5D73F914C429799EAFF009FC573EB110A9E61DB9DC849AA23B6C88C73B80F1F4107B438715100B4F0C14685497CA7050AD4E1F99A623B9630E7252F5B71C9CD05063665C601329372133A9B952901F75837D339C5B3876A2D70839A60471163290C5EE0D1DA60A8D1021F4D8D6F70859C2C88C6E03AFA38900A97ADD27EB107B16F38531B873BDFC8A4D850F31D52126BB31DB6796611183C3A5F9676C0AE164462A7601A4BF070FCDAE1DC5547FCCE10E50BD53CB1F1C375371C9E3029F4AA02D7B096B8194C2A20E4D79EE69B9036C7070CD41C20540E0EFC1EA373DA48E61375898DF1FD9D06F4BA55E191C9DFE150746110E6F7885D815350503DEB86457118FE0D03814FA47163CFB4C6FBE85501D4EA02D702A9B1F1D94EA35CC7FCCC2535EDF0B802391BB0364540CC2DF4E6336A88ED1F8354D6A41DDD2F404D300799A3D54CEBAB7B5530F956A1F6AA34E2D2C908DE815F94DBB9B277BD40C8FE0A1C31123CBD0FF3690DBE57CD90DF32D1835FF0D4E5AA889837F85B3FC39D4EA0DCC708381CC2FE3549ED1F6DFF003378FAEFFFD9");

        /// <summary>
        /// Gets the step list request.
        /// </summary>
        /// <value>
        /// The step list request.
        /// </value>
        private static StepRequest StepListRequest => new StepRequest { StartOffset = 0, SubtopicId = 1 };

        /// <summary>
        /// Steps the list response.
        /// </summary>
        /// <returns>
        /// Returns Step list response
        /// </returns>
        private static StepResponse StepListResponse()
        {
            var response = new StepResponse
            {
                TotalResults = 3
            };
            response.Steps.AddRange(Steps);
            return response;
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <value>
        /// The steps.
        /// </value>
        private static ICollection<StepDetail> Steps => new List<StepDetail>
        {
            new StepDetail {Id=1,Description = "click on create button",IsEnabled = true},
            new StepDetail {Id=2,Description = "insert data",IsEnabled = true},
            new StepDetail {Id=3,Description = "click on save button",IsEnabled = false}
        };

        /// <summary>
        /// Gets the step breadcrumb.
        /// </summary>
        /// <value>
        /// The step breadcrumb.
        /// </value>
        private static StepBreadcrumb StepBreadcrumb => new StepBreadcrumb
        {
            TopicTitle = "Dossier",
            SubtopicTitle = "SubDossier"
        };

        #endregion
    }
}