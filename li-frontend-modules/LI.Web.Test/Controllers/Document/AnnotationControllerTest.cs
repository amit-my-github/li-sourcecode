using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Documents;
using LI.Web.Controllers.Document;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Document
{
    /// <summary>
    /// Annotation controller test class
    /// </summary>
    [TestClass]
    public class AnnotationControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private AnnotationController _target;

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
            _target = new AnnotationController
            {
                AnnotationService = MockAnnotationServiceProxy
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
        /// Scenario: Test fetch annotations for requested document id
        /// Expectation: Result should not be null and annotation list should be same as expected
        /// </summary>
        [TestMethod]
        public void FetchTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockAnnotationServiceProxy.Expect(x => x.GetAnnotations(null)).Return(Annotations).IgnoreArguments();

            //Act
            var actual = _target.Fetch("13219004");

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonToken = actual.Parse();
            var viewModel = jsonToken.GetObject<ICollection<Annotation>>("response");
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(3, viewModel.Count);
        }

        /// <summary>
        /// Scenario: Test fetch annotations for requested document id when annotation flag is off
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void FetchWhenAnnotationDisabledTest()
        {
            //Arrange
            MockAppSettingManager.Expect(x => x.GetKeyInternal("AnnotationEnabled", false)).Return(false).Repeat.Any();

            //Act
            var actual = _target.Fetch("13219004");

            //Assert
            Assert.IsNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test load save annotation
        /// Expectation: Result should return partial view along with manage annotation viewmodel 
        /// </summary>
        [TestMethod]
        public void LoadSaveAnnotationTest()
        {
            //Arrange
            const string expectedQuote = "Quote for Volksgezondheid - Agreed point";
            MockAnnotationServiceProxy.Expect(x => x.GetAnnotation(new AnnotationRequest { DocumentId = "13219004" })).Return(Annotation).IgnoreArguments();

            //Act
            var actual = _target.LoadSaveAnnotation("16042889", false) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ManageAnnotationViewModel;
            Assert.IsNotNull(viewModel, "Result should not be null");
            Assert.AreEqual(expectedQuote, viewModel.Quote);
        }

        /// <summary>
        /// Scenario: Test load save annotation for unauthorized data  test
        /// Expectation: Result should bad request 
        /// </summary>
        [TestMethod]
        public void LoadSaveAnnotationForUnauthorizedDataTest()
        {
            //Arrange
            MockAnnotationServiceProxy.Expect(x => x.GetAnnotation(new AnnotationRequest { DocumentId = "13219007" })).Return(new AnnotationResponse { Status = ResponseStatus.NoAccess }).IgnoreArguments();

            //Act
            var actual = _target.LoadSaveAnnotation("16042889", false) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test load add annotation
        /// Expectation: Result should return partial view along with manage annotation viewmodel 
        /// </summary>
        [TestMethod]
        public void LoadAddAnnotationTest()
        {
            //Arrange
            const string expectedMode = AnnotationAction.Write;

            //Act
            var actual = _target.LoadAddAnnotation() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ManageAnnotationViewModel;
            Assert.IsNotNull(viewModel, "Result should not be null");
            Assert.AreEqual(expectedMode, viewModel.Mode);
        }

        /// <summary>
        /// Scenario: Test add annotation
        /// Expectation: returns success message and generated uuid 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.SaveAnnotationViewModel.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void AddTest()
        {
            //Arrange
            var request = new SaveAnnotationViewModel
                {
                    Quote = "Quote for Volksgezondheid - Agreed point",
                    Text = "Volksgezondheid",
                    ForDocumentId = "13219004",
                    Source = "BWBR0022160",
                    Range = new RangeViewModel
                    {
                        Start = "/wie[1]",
                        End = "/wie[1]",
                        StartOffset = 16,
                        EndOffset = 31
                    }
                };
            SessionManager.UserId = TestUserData.UserId;
            MockAnnotationServiceProxy.Expect(x => x.Add(null)).Return(new SaveAnnotationResponse { DocumentId = "16042889", Status = ResponseStatus.Success }).IgnoreArguments();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.IsNotNull(jsonToken.GetObject<string>("DocumentId"));
        }

        /// <summary>
        /// Scenario: Test add annotation when annotation flag is disabled
        /// Expectation: returns should be null 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.SaveAnnotationViewModel.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid"), TestMethod]
        public void AddWhenAnnotationDisabledTest()
        {
            //Arrange
            var request = new SaveAnnotationViewModel
            {
                Quote = "Quote for Volksgezondheid - Agreed point",
                Text = "Volksgezondheid",
                ForDocumentId = "13219004",
                Source = "BWBR0022160",
                Range = new RangeViewModel
                {
                    Start = "/wie[1]",
                    End = "/wie[1]",
                    StartOffset = 16,
                    EndOffset = 31
                }
            };
            MockAppSettingManager.Expect(x => x.GetKeyInternal("AnnotationEnabled", false)).Return(false).Repeat.Any();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test add annotation when it is already exist
        /// Expectation: returns success as false 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.SaveAnnotationViewModel.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Geneesmiddelenwet"), TestMethod]
        public void AddDuplicateAnnotationTest()
        {
            //Arrange
            var request = new SaveAnnotationViewModel
            {
                Quote = "Quote",
                Text = "Geneesmiddelenwet",
                ForDocumentId = "13219003",
                Source = "BWBR0022161",
                Range = new RangeViewModel
                {
                    Start = "/p[1]",
                    End = "/p[1]",
                    StartOffset = 172,
                    EndOffset = 189
                }
            };
            SessionManager.UserId = TestUserData.UserId;
            MockAnnotationServiceProxy.Expect(x => x.Add(null)).Return(new SaveAnnotationResponse { Status = ResponseStatus.Failure }).IgnoreArguments();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test update annotation
        /// Expectation: returns success message 
        /// </summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            var request = new SaveAnnotationViewModel
            {
                DocumentId = "16042889",
                Quote = "Quote",
                IsAuthenticationRequired = false
            };
            SessionManager.UserId = TestUserData.UserId;
            MockAnnotationServiceProxy.Expect(x => x.Update(null)).Return(new SaveAnnotationResponse { Status = ResponseStatus.Success }).IgnoreArguments();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test update annotation for unauthorized data
        /// Expectation: returns failure message 
        /// </summary>
        [TestMethod]
        public void UpdateForUnauthorizedDataTest()
        {
            //Arrange
            var request = new SaveAnnotationViewModel
            {
                DocumentId = "16042889",
                Quote = "Quote",
                IsAuthenticationRequired = true
            };
            SessionManager.UserId = TestUserData.UserId;
            MockAnnotationServiceProxy.Expect(x => x.Update(null)).Return(new SaveAnnotationResponse { Status = ResponseStatus.NoAccess }).IgnoreArguments();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test delete annotation
        /// Expectation: returns success message 
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockAnnotationServiceProxy.Expect(x => x.Delete(null)).Return(new DeleteAnnotationResponse { Status = ResponseStatus.Success }).IgnoreArguments();

            //Act
            var actual = _target.Delete("16042889", false);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test delete annotation for unauthorized data
        /// Expectation: returns failure message 
        /// </summary>
        [TestMethod]
        public void DeleteForUnauthorizedDataTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockAnnotationServiceProxy.Expect(x => x.Delete(null)).Return(new DeleteAnnotationResponse { Status = ResponseStatus.NoAccess }).IgnoreArguments();

            //Act
            var actual = _target.Delete("16042889", true);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test delete annotation when annotation is disabled
        /// Expectation: returns success message 
        /// </summary>
        [TestMethod]
        public void DeleteWhenAnnotationDisabledTest()
        {
            //Arrange
            MockAppSettingManager.Expect(x => x.GetKeyInternal("AnnotationEnabled", false)).Return(false).Repeat.Any();

            //Act
            var actual = _target.Delete("16042889", false);

            //Assert
            Assert.IsNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test load delete annotation
        /// Expectation: Result should return partial view along with manage annotation viewmodel 
        /// </summary>
        [TestMethod]
        public void LoadDeleteAnnotationTest()
        {
            //Arrange
            const string expectedMode = AnnotationAction.Delete;

            //Act
            var actual = _target.LoadDeleteAnnotation("16042889") as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ManageAnnotationViewModel;
            Assert.IsNotNull(viewModel, "Result should not be null");
            Assert.AreEqual(expectedMode, viewModel.Mode);
        }

        /// <summary>
        /// Scenario: Test load outdated annotation
        /// Expectation: Result should return partial view  
        /// </summary>
        [TestMethod]
        public void LoadOutdatedAnnotationTest()
        {
            //Act
            var actual = _target.LoadOutdatedAnnotation("16042889") as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.ViewBag.DocumentId, "ViewBag.DocumentId should not be null");
        }

        #endregion

        #region Test Data


        /// <summary>
        /// Gets the annotations.
        /// </summary>
        /// <value>
        /// The annotations.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Documents.Annotation.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Regeling"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Volksgezondheid")]
        private static ICollection<Annotation> Annotations
        {
            get
            {
                return new List<Annotation>
                    {
                         new Annotation
                         {
                             DocumentId = "16042889",
                             Text = "Volksgezondheid",
                             Range = new Range
                             {
                                 Start = "/wie[1]",
                                 End = "/wie[1]",
                                 StartOffset = 16,
                                 EndOffset = 31,
                             }
                         },
                         new Annotation
                         {
                             DocumentId = "16042890",
                             Text = "MVG ",
                             Range = new Range
                             {
                                 Start = "/p[1]",
                                 End = "/p[1]",
                                 StartOffset = 89,
                                 EndOffset = 93,
                             }
                         },
                         new Annotation
                         {
                             DocumentId = "16042891",
                             Text = "Regeling ",
                             Range = new Range
                             {
                                 Start = "/p[1]",
                                 End = "/p[1]",
                                 StartOffset = 0,
                                 EndOffset = 9,
                             }
                         }
                    };
            }
        }

        /// <summary>
        /// Gets the annotation.
        /// </summary>
        /// <value>
        /// The annotation.
        /// </value>
        private static AnnotationResponse Annotation
        {
            get
            {
                return new AnnotationResponse
                    {
                        Status = ResponseStatus.Success,
                        Annotation = new Annotation
                            {
                                Quote = "Quote for Volksgezondheid - Agreed point"
                            }
                    };
            }
        }

        #endregion
    }
}
