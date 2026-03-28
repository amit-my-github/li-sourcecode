using LI.AlertsSender.Common;
using LI.AlertsSender.Email;
using LI.AlertsSender.Test.Common;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.AlertsSender.Test.Email
{
    /// <summary>
    /// Combined email processor test class
    /// </summary>
    [TestClass]
    public class CombinedEmailProcessorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private CombinedEmailProcessor _target;

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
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
            _target = new CombinedEmailProcessor
            {
                Logger = MockLogger.Object,
                EmailDispatcher = MockEmailDispatcher.Object,
                EmailConstructor = MockCombinedEmailConstructor.Object,
                AlertSenderManagement = MockAlertSenderManagement.Object,
                AwarenessBoxCleanup = MockAwarenessBoxCleanup.Object,
                AwarenessSentProvider = MockAwarenessSentProvider.Object,
                UserDetailProvider = MockUserDetailProvider.Object
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods


        /// <summary>
        /// Scenario:Test method for verifying a process combined alert. 
        /// Expectation: Method call count should be same as expected
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessCombinedAlertTest()
        {
            //Arrange
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>1_NLRecht_Xref<br>Documenten toegevoegd na 05.01.2015</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.EnglishUnitedStates);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            MockCombinedEmailConstructor.Setup(x => x.ConstructCombinedEmail(It.IsAny<CombinedAlertsDetails>(), It.IsAny<string>())).Returns(expectedHtml).Callback((CombinedAlertsDetails combinedAlerts, string uiCultureCode) =>
            {
                combinedAlerts.IncludedAlertIds = new List<int> { 8137, 8140 };
                combinedAlerts.AwarenessIdsToUpdate = new List<SourceInfo> { new SourceInfo { AlertId = 8137, ViewId = Guid.NewGuid().ToString(), SubSiteCode = "LI" }, new SourceInfo { AlertId = 8140, ViewId = Guid.NewGuid().ToString(), SubSiteCode = "LI" } };
            });

            //Act
            _target.ProcessCombinedAlert(11810, TestData.CombinedAlertItems);

            //Assert
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.AtLeastOnce, "Method call should be same");
        }

        /// <summary>
        /// Scenario:Test method for verifying a process combined alert. 
        /// Expectation: Method call count should be same as expected
        ///</summary>
        [TestMethod]
        public void ProcessCombinedAlertForConnectedWithNewsletterTest()
        {
            //Arrange
            UpdateAwarenessDocumentRequest actualRequestForUpdateAwarenessDocument = null;
            MockAwarenessSentProvider.SetupSequence(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("a69363a8-778c-4590-a7f6-a7d068c968be").Returns("9ee15136-6950-4efa-9288-eef31cf91278");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualRequestForUpdateAwarenessDocument = updateRequest; });

            //Act
            _target.ProcessCombinedAlert(11810, CombinedAlertItems);

            //Assert
            Assert.IsNotNull(actualRequestForUpdateAwarenessDocument);
            Assert.AreEqual(11810, actualRequestForUpdateAwarenessDocument.UserId);
            Assert.AreEqual(8461, actualRequestForUpdateAwarenessDocument.AlertId);
            Assert.AreEqual("a69363a8-778c-4590-a7f6-a7d068c968be", actualRequestForUpdateAwarenessDocument.ViewId);
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.Is<AwarenessSentRequest>(y => y.UserId == 11810)), Times.Once);
        }


        /// <summary>
        /// Scenario:Test method for verifying a process combined alert with exception. 
        /// Expectation: Method call count should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ProcessCombinedAlertWithExceptionTest()
        {
            //Arrange
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>1_NLRecht_Xref<br>Documenten toegevoegd na 05.01.2015</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.EnglishUnitedStates);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            MockCombinedEmailConstructor.Setup(x => x.ConstructCombinedEmail(It.IsAny<CombinedAlertsDetails>(), It.IsAny<string>())).Returns(expectedHtml).Callback((CombinedAlertsDetails combinedAlerts, string uiCultureCode) =>
            {
                combinedAlerts.IncludedAlertIds = new List<int> { 8137, 8140 };
                combinedAlerts.AwarenessIdsToUpdate = new List<SourceInfo> { new SourceInfo { AlertId = 8137, ViewId = Guid.NewGuid().ToString(), SubSiteCode = "LI" }, new SourceInfo { AlertId = 8140, ViewId = Guid.NewGuid().ToString(), SubSiteCode = "LI" } };
            });
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Throws(new Exception("test")).Verifiable();

            //Act
            _target.ProcessCombinedAlert(11810, TestData.CombinedAlertItems);

            //Assert
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Exactly(2));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the combined alert.
        /// </summary>
        /// <value>
        /// The combined alert.
        /// </value>
        private static List<CombinedAlertInfo> CombinedAlertItems
        {
            get
            {
                var combinedAlertInfo = new List<CombinedAlertInfo>
                    {
                        new CombinedAlertInfo
                            {
                                UserId = 11810,
                                UserName = "Amit Gupta",
                                EmailAddress ="amit.gupta@gatewaynintec.com",
                                AlertName ="Alert-1",
                                AlertType ="D",
                                SearchType = SearchType.Basic,
                                NumberOfResults =1,
                                IsSeparateCc =false,
                                Remarks =string.Empty,
                                NoAlertToOwner=false,
                                Source =string.Empty,
                                SubSiteId = 1,
                                IssueNumber = string.Empty,
                                SubSiteCode =SubSiteCode.LegalIntelligence,
                                AlertId = 8461,
                                SendAlertEmail = false,
                                ConnectedWithNewsletter = true
                            },
                            new CombinedAlertInfo
                            {
                                UserId = 11810,
                                UserName = "Amit Gupta",
                                EmailAddress ="amit.gupta@gatewaynintec.com",
                                AlertName ="Alert-1",
                                AlertType ="D",
                                SearchType =SearchType.Basic,
                                NumberOfResults =0,
                                IsSeparateCc =false,
                                Remarks =string.Empty,
                                NoAlertToOwner=false,
                                Source =string.Empty,
                                SubSiteId = 1,
                                IssueNumber = string.Empty,
                                SubSiteCode =SubSiteCode.LegalIntelligence,
                                AlertId = 8462,
                                SendAlertEmail = false,
                                ConnectedWithNewsletter = true
                            }
                    };
                return combinedAlertInfo;
            }
        }

        #endregion
    }
}
