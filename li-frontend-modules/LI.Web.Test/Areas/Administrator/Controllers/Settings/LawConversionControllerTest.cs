using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Settings;
using LI.ServiceProxy.Settings;
using LI.Web.Areas.Administrator.Controllers.Settings;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Law conversion controller test class
    /// </summary>
    [TestClass]
    public class LawConversionControllerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target controller
        /// </summary>
        private LawConversionController _target;

        /// <summary>
        /// The mock law conversion service proxy
        /// </summary>
        private ILawConversionServiceProxy _mockLawConversionServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockLawConversionServiceProxy = MockRepository.GenerateMock<ILawConversionServiceProxy>();
            _target = new LawConversionController
            {
                LawConversionService = _mockLawConversionServiceProxy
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

        #region Methods

        /// <summary>
        /// Scenario: Test Index action
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        ///Scenario: Test GetLawConversions action
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetLawConversionsTest()
        {
            //Arrange
            _mockLawConversionServiceProxy.Expect(x => x.GetLawConversions(0, string.Empty)).Return(LawConversionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetLawConversions(0, string.Empty) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonData = actual.Data as LawConversionViewModel;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(2, jsonData.TotalCount);
            var lawConversions = jsonData.LawConversions as List<LawConversionDetailViewModel>;
            Assert.IsNotNull(lawConversions);
            Assert.AreEqual(2, lawConversions.Count);
            Assert.AreEqual("BWBR0027431/5/5A", lawConversions.ElementAt(0).FromSearchNumber);
            Assert.AreEqual("Crisis- en herstelwet", lawConversions.ElementAt(0).FromLawName);
            Assert.AreEqual("Art. 5.5a Chw", lawConversions.ElementAt(0).FromLabel);
            Assert.AreEqual("BWBR0027435/5", lawConversions.ElementAt(0).ToSearchNumber);
            Assert.AreEqual("Omgevingswet", lawConversions.ElementAt(0).ToLawName);
            Assert.AreEqual("Art. 5", lawConversions.ElementAt(0).ToLabel);
            Assert.AreEqual(1, lawConversions.ElementAt(0).Id);
        }

        /// <summary>
        /// Scenario: Test Import action
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void ImportTest()
        {
            //Act
            var actual = _target.Import() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test ImportLawConversions action
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void ImportLawConversionsTest()
        {
            //Arrange
            var file = GetExcelFile();
            _mockLawConversionServiceProxy.Expect(x => x.Import(LawConversionExcelData)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.ImportLawConversions(file) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as LawConversionExcelDataViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(TextResources.AdminLawConversionImportSuccessMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test ImportLawConversions action when file is invalid
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void ImportLawConversionsWithInvalidFileTypeTest()
        {
            //Arrange
            var file = GetFileWithInvalidType();
            _mockLawConversionServiceProxy.Expect(x => x.Import(LawConversionExcelData)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.ImportLawConversions(file) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as LawConversionExcelDataViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(TextResources.AdminLawConversionImportFileSupported, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test ImportLawConversions action without file
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void ImportLawConversionsWithNullTest()
        {
            //Act
            var actual = _target.ImportLawConversions(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as LawConversionExcelDataViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(TextResources.AdminLawConversionImportFileNotSelected, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        ///Scenario: Test GetLawConversion action
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetLawConversionTest()
        {
            //Arrange
            _mockLawConversionServiceProxy.Expect(x => x.GetLawConversionById(1)).Return(LawConversion).IgnoreArguments();

            //Act
            var actual = _target.GetLawConversion(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as EditLawConversionViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("BWBR0027431/5/5A", viewModel.FromSearchNumber);
            Assert.AreEqual("Crisis- en herstelwet", viewModel.FromLawName);
            Assert.AreEqual("Art. 5.5a Chw", viewModel.FromLabel);
            Assert.AreEqual("BWBR0027435/5", viewModel.ToSearchNumber);
            Assert.AreEqual("Omgevingswet", viewModel.ToLawName);
            Assert.AreEqual("Art. 5", viewModel.ToLabel);
            Assert.AreEqual(1, viewModel.Id);
            Assert.AreEqual(LawConversionType.Law, viewModel.FromType);
            Assert.AreEqual(LawConversionType.Law, viewModel.ToType);
            Assert.AreEqual("Overgangsrecht", viewModel.Subject);
            Assert.AreEqual("Komt te vervallen", viewModel.Comment);
        }

        /// <summary>
        ///Scenario: Test GetLawConversion action with invalid id
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetLawConversionBadRequestTest()
        {
            //Act
            var actual = _target.GetLawConversion(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        ///Scenario: Test Update action
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            _mockLawConversionServiceProxy.Expect(x => x.UpdateLawConversion(LawConversionRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Update(EditLawConversionViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        ///Scenario: Test Update action
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void UpdateFailureTest()
        {
            //Arrange
            _mockLawConversionServiceProxy.Expect(x => x.UpdateLawConversion(LawConversionRequest)).Return(ResponseStatus.Failure).IgnoreArguments();

            //Act
            var actual = _target.Update(EditLawConversionViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as EditLawConversionViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(TextResources.AdminLawConversionUpdateFailureMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        ///Scenario: Test Update action when model is invalid
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void UpdateInvalidModelTest()
        {
            //Arrange
            _target.ModelState.AddModelError("FromSearchNumber", @"From search number is required");

            //Act
            var actual = _target.Update(EditLawConversionViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test LoadDeleteLightBox action
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxTest()
        {
            //Arrange
            const int id = 1;
            const string fromSearchNumber = "BWBR0027431/5/5A";

            // Act
            var actual = _target.LoadDeleteLightBox(id, fromSearchNumber) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as DeleteLawConversionViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(id, model.Id);
            Assert.AreEqual(fromSearchNumber, model.FromSearchNumber);
        }

        /// <summary>
        /// Scenario: Test load delete library collection action.
        /// Expectation: Result should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxBadRequestTest()
        {
            //Arrange
            const int id = 0;

            //Act
            var actual = _target.LoadDeleteLightBox(id, "") as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((long)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        ///Scenario: Test Delete action
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            _mockLawConversionServiceProxy.Expect(x => x.DeleteLawConversion(1)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Delete(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        ///Scenario: Test Delete action with invalid id
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void DeleteBadRequestTest()
        {
            //Act
            var actual = _target.Delete(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        ///Scenario: Test Export action
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            const string fileLocation = "https://files.legalintelligence.com/remote.php/webdav/lawconversions/excel/1663585210369.xlsx";
            _mockLawConversionServiceProxy.Expect(x => x.Export()).Return(fileLocation).IgnoreArguments();

            //Act
            var actual = _target.Export() as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(fileLocation, actual.Data);
        }

        /// <summary>
        /// Scenario: Test ImportLawConversions action when file is empty
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void ImportLawConversionsWhenNoDataTest()
        {
            //Arrange
            var file = GetEmptyFile();

            //Act
            var actual = _target.ImportLawConversions(file) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as LawConversionExcelDataViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(TextResources.AdminLawConversionImportNoDataFound, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test ImportLawConversions action when file is invalid
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void ImportLawConversionsWithInvalidFileTest()
        {
            //Arrange
            var file = GetInvalidFile();
            _mockLawConversionServiceProxy.Expect(x => x.Import(LawConversionExcelData)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.ImportLawConversions(file) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as LawConversionExcelDataViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(TextResources.AdminLawConversionInvalidImportFile, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        ///Scenario: Test GetLawConversion action when response is null
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetLawConversionWithNullResponseTest()
        {
            //Arrange
            _mockLawConversionServiceProxy.Expect(x => x.GetLawConversionById(1)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetLawConversion(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        ///Scenario: Test Delete action when unable to delete
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void DeleteFailureTest()
        {
            //Arrange
            _mockLawConversionServiceProxy.Expect(x => x.DeleteLawConversion(1)).Return(ResponseStatus.Failure).IgnoreArguments();

            //Act
            var actual = _target.Delete(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library book collection response.
        /// </summary>
        /// <value>
        /// The library book collection response.
        /// </value>
        private static LawConversionResponse LawConversionResponse
        {
            get
            {
                var response = new LawConversionResponse
                {
                    TotalCount = 2
                };
                response.LawConversions.AddRange(LawConversions);
                return response;
            }

        }

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <value>
        /// The law conversions.
        /// </value>
        private static ICollection<LawConversion> LawConversions => new List<LawConversion>()
        {
            new LawConversion
            {

               FromSearchNumber = "BWBR0027431/5/5A",
               FromLabel = "Art. 5.5a Chw",
               FromLawName = "Crisis- en herstelwet",
               ToSearchNumber = "BWBR0027435/5",
               ToLabel = "Art. 5",
               ToLawName = "Omgevingswet",
               Id = 1
            },
            new LawConversion
            {
               FromSearchNumber = "BWBR0027431/5/5A",
               FromLabel = "Art. 5.5a Chw",
               FromLawName = "Crisis- en herstelwet",
               ToSearchNumber = "BWBR0027437/10",
               ToLabel = "Art. 10",
               ToLawName = "Omgevingswet",
               Id = 2
            }
        };

        /// <summary>
        /// Gets the excel file.
        /// </summary>
        /// <returns>Returns the excel file</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static HttpPostedFileBase GetExcelFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("Law_Conversion_Test_Data.xlsx");
            fileMock.Stub(x => x.ContentType).Return("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            var stream = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Law_Conversion_Test_Data.xlsx"));
            fileMock.Expect(x => x.ContentLength).Return((int)stream.Length);
            fileMock.Stub(x => x.InputStream).Return(stream);
            return fileMock;
        }

        /// <summary>
        /// Gets the invalid format file.
        /// </summary>
        /// <returns>Returns the file with invalid format.</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static HttpPostedFileBase GetFileWithInvalidType()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("Import_test_InvalidFile.txt");
            fileMock.Stub(x => x.ContentType).Return("text/csv");
            var stream = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_test_InvalidFile.txt"));
            fileMock.Stub(x => x.InputStream).Return(stream);
            return fileMock;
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
        /// Sets the law conversion excel data.
        /// </summary>
        /// <value>
        /// The law conversion excel data.
        /// </value>
        private static List<LawConversionExcelData> LawConversionExcelData => new List<LawConversionExcelData>
        {
            new LawConversionExcelData
            {
                Subject = "Overgangsrecht",
                Comment = "Komt te vervallen",
                FromSearchNumber = "BWBR0027431/5/5A",
                FromLabel = "Art. 5.5a Chw",
                FromLawName = "Crisis- en herstelwet",
                FromType = LawConversionType.Law,
                ToSearchNumber = "BWBR0027435/5",
                ToLabel = "Art. 5",
                ToLawName = "Omgevingswet",
                ToType = LawConversionType.Law
            },
            new LawConversionExcelData
            {
                Subject = "Overgangsrecht",
                Comment = "Komt te vervallen",
                FromSearchNumber = "BWBR0027431/5/5A",
                FromLabel = "Art. 5.5a Chw",
                FromLawName = "Crisis- en herstelwet",
                FromType = LawConversionType.Law,
                ToSearchNumber = "BWBR0027437/10",
                ToLabel = "Art. 10",
                ToLawName = "Omgevingswet",
                ToType = LawConversionType.Decree
            }
        };

        /// <summary>
        /// Gets the law conversion.
        /// </summary>
        /// <value>
        /// The law conversion.
        /// </value>
        private static LawConversion LawConversion
        {
            get
            {
                var response = new LawConversion
                {
                    Subject = "Overgangsrecht",
                    Comment = "Komt te vervallen",
                    FromSearchNumber = "BWBR0027431/5/5A",
                    FromLabel = "Art. 5.5a Chw",
                    FromLawName = "Crisis- en herstelwet",
                    FromType = LawConversionType.Law,
                    ToSearchNumber = "BWBR0027435/5",
                    ToLabel = "Art. 5",
                    ToLawName = "Omgevingswet",
                    ToType = LawConversionType.Law,
                    Id = 1
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the law conversion request.
        /// </summary>
        /// <value>
        /// The law conversion request.
        /// </value>
        private static SaveLawConversionRequest LawConversionRequest
        {
            get
            {
                var response = new SaveLawConversionRequest
                {
                    Subject = "Overgangsrecht",
                    Comment = "Komt te vervallen",
                    FromSearchNumber = "BWBR0027431/5/5A",
                    FromLabel = "Art. 5.5a Chw",
                    FromLawName = "Crisis- en herstelwet",
                    FromType = LawConversionType.Law,
                    ToSearchNumber = "BWBR0027435/5",
                    ToLabel = "Art. 5",
                    ToLawName = "Omgevingswet",
                    ToType = LawConversionType.Law,
                    Id = 1
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the edit law conversion view model.
        /// </summary>
        /// <value>
        /// The edit law conversion view model.
        /// </value>
        private static EditLawConversionViewModel EditLawConversionViewModel
        {
            get
            {
                var response = new EditLawConversionViewModel
                {
                    Subject = "Overgangsrecht",
                    Comment = "Komt te vervallen",
                    FromSearchNumber = "BWBR0027431/5/5A",
                    FromLabel = "Art. 5.5a Chw",
                    FromLawName = "Crisis- en herstelwet",
                    FromType = LawConversionType.Law,
                    ToSearchNumber = "BWBR0027435/5",
                    ToLabel = "Art. 5",
                    ToLawName = "Omgevingswet",
                    ToType = LawConversionType.Law,
                    Id = 1
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the empty file.
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static HttpPostedFileBase GetEmptyFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("Law_Conversion_Test_NoData.xlsx");
            fileMock.Stub(x => x.ContentType).Return("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            var stream = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Law_Conversion_Test_NoData.xlsx"));
            fileMock.Stub(x => x.InputStream).Return(stream);
            return fileMock;
        }

        /// <summary>
        /// Gets the invalid format file.
        /// </summary>
        /// <returns>Returns the file with invalid format.</returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static HttpPostedFileBase GetInvalidFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("Law_Conversion_Test_InvalidExcelFile.xlsx");
            fileMock.Stub(x => x.ContentType).Return("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            var stream = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Law_Conversion_Test_InvalidExcelFile.xlsx"));
            fileMock.Stub(x => x.InputStream).Return(stream);
            return fileMock;
        }

        #endregion
    }
}
