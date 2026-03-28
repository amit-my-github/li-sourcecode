using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Dossier;
using LI.Web.Controllers.Share;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Share
{
    /// <summary>
    /// ShareViaLinkController test
    /// </summary>
    [TestClass]
    public class ShareViaLinkControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private ShareViaLinkController _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ShareViaLinkController
            {
                DossierManagementService = MockDossierManagementServiceProxy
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
        /// Scenario: When user request to share link with blank or null Title
        /// Expectation: Result should not be null and Revert with error message
        /// </summary>
        [TestMethod]
        public void IndexTitleBlankOrNullTest()
        {
            //Arrange
            var shareViaLinkRequestData = new ShareViaLinkRequestData { Campaign = null, Channel = null, DossierId = 4244, Dossier = "Tips", Title = null, Url = "https://abc-avs.nl/nieuws/ongeoor-verge-reclame-door.368509.lynkx", Description = "Hof Arnhem-Leeuwarden, 21 maart 2017, ECLI:NL:GHARL:2017:2332" };

            //Act
            var actual = _target.Index(shareViaLinkRequestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareViaLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: When user request to share link with blank or null URL
        /// Expectation: Result should not be null and Revert with error message
        /// </summary>
        [TestMethod]
        public void IndexUrlBlankOrNullTest()
        {
            //Arrange
            var shareViaLinkRequestData = new ShareViaLinkRequestData { Campaign = null, Channel = null, DossierId = 4244, Dossier = "Tips", Title = "Test", Url ="", Description = "Hof Arnhem-Leeuwarden, 21 maart 2017, ECLI:NL:GHARL:2017:2332" };

            //Act
            var actual = _target.Index(shareViaLinkRequestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareViaLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: When user request to share link with blank or null Title and URL
        /// Expectation: Result should not be null and Revert with error message
        /// </summary>
        [TestMethod]
        public void IndexUrlAndTitleBlankOrNullTest()
        {
            //Arrange
            var shareViaLinkRequestData = new ShareViaLinkRequestData { Campaign = null, Channel = null, DossierId = 4244, Dossier = "Tips", Title = "", Url = "", Description = "Hof Arnhem-Leeuwarden, 21 maart 2017, ECLI:NL:GHARL:2017:2332" };

            //Act
            var actual = _target.Index(shareViaLinkRequestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareViaLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: When user request to share link
        /// Expectation: Result should not be null and Redirect to the valid dossier
        /// </summary>
        [TestMethod]
        public void IndexValidateDossierSuccessTest()
        {
            //Arrange
            var shareViaLinkResponse = new ShareViaLinkResponse { DossierId = 4244, Status = ResponseStatus.Success };
            MockDossierManagementServiceProxy.Expect(x => x.SaveContentInDossier(ShareViaLinkRequest)).Return(shareViaLinkResponse).IgnoreArguments();
            const string expectedUrl = "~/Dossiers/4244?ShareTitle=Ongeoorloofde+vergelijkende+reclame&URL=https://abc-avs.nl/nieuws/ongeoor-verge-reclame-door.368509.lynkx&Description=Hof+Arnhem-Leeuwarden%2c+21+maart+2017%2c+ECLI%3aNL%3aGHARL%3a2017%3a2332";
            
            //Act
            var actual = _target.Index(ShareViaLinkRequestData) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual(expectedUrl, actual.Url);
        }
        
        /// <summary>
        /// Scenario: When user request to share link
        /// Expectation: Result should not be null and Redirect to the valid dossier
        /// </summary>
        [TestMethod]
        public void ShareViaLinkWithSelectDossierTest()
        {
            //Arrange
            var requestData = ShareViaLinkRequestData;
            requestData.SelectDossier = true;

            //Act
            var actual = _target.Index(requestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareViaLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(ShareViaLinkRequestData.Description, viewModel.Description);
            Assert.AreEqual(ShareViaLinkRequestData.Url, viewModel.Url);
            Assert.AreEqual(ShareViaLinkRequestData.Title, viewModel.Title);
        }
        
        /// <summary>
        /// Scenario: When user request to share link with dossier having no access right granted
        /// Expectation: Result should not be null and Revert with error message 
        /// </summary>
        [TestMethod]
        public void IndexValidateDossierNoAccessTest()
        {
            //Arrange
            var shareViaLinkResponse = new ShareViaLinkResponse { DossierId = 4545, Status = ResponseStatus.Invalid };
            MockDossierManagementServiceProxy.Expect(x => x.SaveContentInDossier(ShareViaLinkRequest)).Return(shareViaLinkResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(ShareViaLinkRequestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareViaLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: When user request to share link with dossier id invalid
        /// Expectation: Result should not be null and Revert with error message 
        /// </summary>
        [TestMethod]
        public void IndexValidateDossierInvalidTest()
        {
            //Arrange
            var shareViaLinkResponse = new ShareViaLinkResponse { DossierId = 0, Status = ResponseStatus.Invalid };
            MockDossierManagementServiceProxy.Expect(x => x.SaveContentInDossier(ShareViaLinkRequest)).Return(shareViaLinkResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(ShareViaLinkRequestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareViaLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: When user request to share link with dossier and dossier reached its maximum number
        /// Expectation: Result should not be null and Revert with error message 
        /// </summary>
        [TestMethod]
        public void IndexValidateDossierMaxReachedTest()
        {
            //Arrange
            var shareViaLinkResponse = new ShareViaLinkResponse { DossierId = 0, Status = ResponseStatus.MaxDossiersReached };
            MockDossierManagementServiceProxy.Expect(x => x.SaveContentInDossier(ShareViaLinkRequest)).Return(shareViaLinkResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(ShareViaLinkRequestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareViaLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Invalid Message Type");
            Assert.AreEqual(DossierResourceManager.GetMaxDossierMainDisplayText(DossierType.Dossier), viewModel.FrontEndActionMessageViewModel.Message, "Invalid Error Message");
        }

        /// <summary>
        /// Scenario: When user request to share link with null request object
        /// Expectation: Result should not be null and Revert with error message
        /// </summary>
        [TestMethod]
        public void IndexRequestNullTest()
        {
            //Act
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareViaLinkViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType, "Invalid Message Type");
        }

        #endregion

        #region TestData

        private static ShareViaLinkRequestData ShareViaLinkRequestData
        {
            get
            {
                return new ShareViaLinkRequestData
                {
                    Campaign = "LI_CustomerPortal_Usage_2017Q3",
                    Channel = "Navigator",
                    DossierId = 4244,
                    Dossier = "Tips",
                    Title = "Ongeoorloofde vergelijkende reclame",
                    Url = "https://abc-avs.nl/nieuws/ongeoor-verge-reclame-door.368509.lynkx",
                    Description = "Hof Arnhem-Leeuwarden, 21 maart 2017, ECLI:NL:GHARL:2017:2332",
                    SelectDossier = false
                };
            }
        }

        /// <summary>
        /// Gets the share via link request.
        /// </summary>
        /// <value>
        /// The share via link request.
        /// </value>
        private static ShareViaLinkRequest ShareViaLinkRequest
        {
            get
            {
                return new ShareViaLinkRequest
                {
                    UserId = 114754,
                    CompanyId = 1,
                    DossierId = 4244,
                    Dossier = "Tips"
                };
            }
        }

        #endregion
    }
}
