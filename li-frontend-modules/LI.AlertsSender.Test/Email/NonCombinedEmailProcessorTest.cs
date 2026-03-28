using LI.AlertsSender.Common;
using LI.AlertsSender.Email;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.AlertsSender.Test.Email
{
    /// <summary>
    /// Non combined email processor test class
    /// </summary>
    [TestClass]
    public class NonCombinedEmailProcessorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private NonCombinedEmailProcessor _target;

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
            _target = new NonCombinedEmailProcessor
            {
                Logger = MockLogger.Object,
                NonCombinedEmailConstructor = MockNonCombinedEmailConstructor.Object,
                EmailDispatcher = MockEmailDispatcher.Object,
                AlertSenderManagement = MockAlertSenderManagement.Object,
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
        /// Scenario: Test method for verifying a Construct combined mail for any search type. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessNonCombinedWeeklyTest()
        {
            //Arrange
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Alert-MVC-CS-SR-3</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Criteria:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Er is gezocht met uitgebreid zoeken.</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht in titel:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Zonder de woorden:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>india</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Achternaam auteur:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>author</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            var nonCombinedParameters = new EmailBuilderParameters { AlertInfo = Common.TestData.BasicSearchInfo, UserInfo = Common.TestData.AppUserInfo, CopyToExclusive = true };
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = "hardik.kasundra@gatewaytechnolabs.co.in";
            nonCombinedParameters.AlertInfo.Frequency = "W";
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockNonCombinedEmailConstructor.Setup(x => x.ConstructHtmlFromDocuments(nonCombinedParameters, CultureCode.DutchNetherlands)).Returns(expectedHtml);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });

            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying a Construct combined mail for any search type. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessNonCombinedIntradayTest()
        {
            //Arrange
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Alert-MVC-CS-SR-3</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Criteria:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Er is gezocht met uitgebreid zoeken.</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht in titel:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Zonder de woorden:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>india</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Achternaam auteur:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>author</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            var nonCombinedParameters = new EmailBuilderParameters {AlertInfo = Common.TestData.BasicSearchInfo, UserInfo = Common.TestData.AppUserInfo, CopyToExclusive = true };
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = "hardik.kasundra@gatewaytechnolabs.co.in";
            nonCombinedParameters.AlertInfo.Frequency = "D";
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockNonCombinedEmailConstructor.Setup(x => x.ConstructHtmlFromDocuments(nonCombinedParameters, CultureCode.DutchNetherlands)).Returns(expectedHtml);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });

            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying a Construct combined mail for any search type. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessNonCombinedDailyTest()
        {
            //Arrange
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Alert-MVC-CS-SR-3</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Criteria:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Er is gezocht met uitgebreid zoeken.</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht in titel:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Zonder de woorden:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>india</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Achternaam auteur:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>author</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            var nonCombinedParameters = new EmailBuilderParameters { AlertInfo = Common.TestData.BasicSearchInfo, UserInfo = Common.TestData.AppUserInfo, CopyToExclusive = true };
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = "hardik.kasundra@gatewaytechnolabs.co.in";
            nonCombinedParameters.AlertInfo.Frequency = "N";
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockNonCombinedEmailConstructor.Setup(x => x.ConstructHtmlFromDocuments(nonCombinedParameters, CultureCode.DutchNetherlands)).Returns(expectedHtml);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });


            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once);
        }
        
        /// <summary>
        /// Scenario: Test method for verifying a Construct combined mail for any search type. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessNonCombinedForSharedUserTest()
        {
            //Arrange
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Alert-MVC-CS-SR-3</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Criteria:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Er is gezocht met uitgebreid zoeken.</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht in titel:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Zonder de woorden:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>india</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Achternaam auteur:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>author</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            var nonCombinedParameters = new EmailBuilderParameters {AlertInfo = Common.TestData.BasicSearchInfo, UserInfo = Common.TestData.AppUserInfo};
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = "hardik.kasundra@gatewaytechnolabs.co.in";
            nonCombinedParameters.AlertInfo.Frequency = "N";
            nonCombinedParameters.SharedUser = true;
            nonCombinedParameters.CopyToExclusive = false;
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockNonCombinedEmailConstructor.Setup(x => x.ConstructHtmlFromDocuments(nonCombinedParameters, CultureCode.DutchNetherlands)).Returns(expectedHtml);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });

            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying a construct combined mail for any search type. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessNonCombinedForNonSharedUserTest()
        {
            //Arrange
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Alert-MVC-CS-SR-3</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Criteria:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Er is gezocht met uitgebreid zoeken.</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht in titel:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Zonder de woorden:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>india</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Achternaam auteur:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>author</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            var nonCombinedParameters = new EmailBuilderParameters { AlertInfo = Common.TestData.BasicSearchInfo, UserInfo = Common.TestData.AppUserInfo, CopyToExclusive = true };
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = "hardik.kasundra@gatewaytechnolabs.co.in";
            nonCombinedParameters.AlertInfo.Frequency = "N";
            nonCombinedParameters.SharedUser = false;
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockNonCombinedEmailConstructor.Setup(x => x.ConstructHtmlFromDocuments(nonCombinedParameters, CultureCode.DutchNetherlands)).Returns(expectedHtml);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });

            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying an non combined process of alert when alert conneted with subdossier. 
        /// Expectation: Update method call should be same.
        ///</summary>
        [TestMethod]
        public void ProcessNonCombinedForConnectedWithNewsletterTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 8462,
                UserId = 11810,
                Name = "Alert-1",
                SearchType = SearchType.Basic,
                MarkDeleted = false,
                SiteCode = SubSiteCode.DefaultSubSiteCode,
                Frequency = "D",
                Day = 0,
                SiteId = 1,
                SendAlertEmail = false,
                ConnectedWithNewsletter = true
            };
            var nonCombinedParameters = new EmailBuilderParameters { AlertInfo = alertInfo, UserInfo = Common.TestData.AppUserInfo, CopyToExclusive = false };
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = string.Empty;
            nonCombinedParameters.AlertInfo.Frequency = "D";
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });

            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying an non combined process of alert. 
        /// Expectation: Update method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessNonCombinedTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 8462,
                UserId = 11810,
                Name = "Alert-1",
                SearchType = SearchType.Basic,
                MarkDeleted = false,
                SiteCode = SubSiteCode.DefaultSubSiteCode,
                Frequency = "D",
                Day = 0,
                SiteId = 1,
                SendAlertEmail = true,
                ConnectedWithNewsletter = false
            };
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Alert-MVC-CS-SR-3</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Criteria:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Er is gezocht met uitgebreid zoeken.</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht in titel:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Zonder de woorden:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>india</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Achternaam auteur:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>author</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            var nonCombinedParameters = new EmailBuilderParameters { AlertInfo = alertInfo, UserInfo = Common.TestData.AppUserInfo, CopyToExclusive = false };
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = string.Empty;
            nonCombinedParameters.AlertInfo.Frequency = "D";
            nonCombinedParameters.SharedUser = false;
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockNonCombinedEmailConstructor.Setup(x => x.ConstructHtmlFromDocuments(nonCombinedParameters, CultureCode.DutchNetherlands)).Returns(expectedHtml);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });

            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying an non combined process of alert. 
        /// Expectation: Update method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessNonCombinedSendEmailToOwnerExclusiveTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 8462,
                UserId = 11810,
                Name = "Alert-1",
                SearchType = SearchType.Basic,
                MarkDeleted = false,
                SiteCode = SubSiteCode.DefaultSubSiteCode,
                Frequency = "D",
                Day = 0,
                SiteId = 1,
                SendAlertEmail = true,
                ConnectedWithNewsletter = false
            };
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Alert-MVC-CS-SR-3</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Criteria:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Er is gezocht met uitgebreid zoeken.</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht in titel:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Zonder de woorden:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>india</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Achternaam auteur:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>author</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            var nonCombinedParameters = new EmailBuilderParameters {AlertInfo = alertInfo, UserInfo = Common.TestData.AppUserInfo, CopyToExclusive = true, SendToOwnerExclusive = true};
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = "manish.solanki@thegatewaydigital.comx";
            nonCombinedParameters.AlertInfo.Frequency = "D";
            nonCombinedParameters.SharedUser = false;
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockNonCombinedEmailConstructor.Setup(x => x.ConstructHtmlFromDocuments(nonCombinedParameters, CultureCode.DutchNetherlands)).Returns(expectedHtml);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });

            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying an non combined process of alert. 
        /// Expectation: Update method call should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessNonCombinedWTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 8462,
                UserId = 11810,
                Name = "Alert-1",
                SearchType = SearchType.Basic,
                MarkDeleted = false,
                SiteCode = SubSiteCode.DefaultSubSiteCode,
                Frequency = "D",
                Day = 0,
                SiteId = 1,
                SendAlertEmail = true,
                ConnectedWithNewsletter = false
            };
            var expectedHtml = new Dictionary<string, string>
            {
                {Placeholder.EmailInfo, "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Attendering:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Alert-MVC-CS-SR-3</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Criteria:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Er is gezocht met uitgebreid zoeken.</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht in titel:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Zonder de woorden:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>india</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Achternaam auteur:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>author</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr><tr><td valign='top' width='17%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'>Gezocht op:</td><td valign='top' width='5%'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='20' height='1' style='display:block;' alt='' border='0' /></td><td valign='top' width='78%' style='font-family: Arial, Helvetica, sans-serif; font-size:12px; line-height:16px; color:#333333; text-align:left;'><strong>Recht</strong></td></tr><tr><td valign='top' height='20' style='height:20px; font-size:0; line-height:0;'><img src='https://localhost/LIWeb/Content/Images/spacer.gif' align='top' width='1' height='20' style='display:block;' alt='' border='0' /></td></tr></table>"}
            };
            var nonCombinedParameters = new EmailBuilderParameters { AlertInfo = alertInfo, UserInfo = Common.TestData.AppUserInfo, CopyToExclusive = false };
            nonCombinedParameters.ResultDocuments.AddRange(Common.TestData.SearchResultDocuments);
            nonCombinedParameters.AlertInfo.CopyTo = string.Empty;
            nonCombinedParameters.AlertInfo.Frequency = "D";
            nonCombinedParameters.SharedUser = false;
            MockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            MockNonCombinedEmailConstructor.Setup(x => x.ConstructHtmlFromDocuments(nonCombinedParameters, CultureCode.DutchNetherlands)).Returns(expectedHtml);
            MockEmailDispatcher.Setup(x => x.DispatchMail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            var actualViewId = string.Empty;
            MockAwarenessSentProvider.Setup(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("cb244b05-3907-44ca-8b29-69211ee0db6e");
            MockAlertSenderManagement.Setup(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>())).Callback((UpdateAwarenessDocumentRequest updateRequest) => { actualViewId = updateRequest.ViewId; });

            //Act
            _target.ProcessNonCombinedAlert(nonCombinedParameters);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualViewId));
            Assert.AreEqual("cb244b05-3907-44ca-8b29-69211ee0db6e", actualViewId);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Once());
            MockAlertSenderManagement.Verify(x => x.UpdateAwarenessDocument(It.IsAny<UpdateAwarenessDocumentRequest>()), Times.Once);
        }

        #endregion
    }
}
