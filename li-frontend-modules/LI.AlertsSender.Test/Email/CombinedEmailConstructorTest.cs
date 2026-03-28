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
using System.Linq;
using System.Net;

namespace LI.AlertsSender.Test.Email
{
    /// <summary>
    /// Combined email constructor test class
    /// </summary>
    [TestClass]
    public class CombinedEmailConstructorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private CombinedEmailGenerator _target;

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
            _target = new CombinedEmailGenerator
            {
                SubSiteInformation = MockSubSiteInformation.Object,
                AwarenessBoxCleanup = MockAwarenessBoxCleanup.Object,
                Logger = MockLogger.Object,
                NonCombinedViewIdentifierStorage = MockNonCombinedViewIdentifierStorage.Object,
                AwarenessSentProvider = MockAwarenessSentProvider.Object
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
        /// Scenario: Test method for verifying a construct combined mail for any search type. 
        /// Expectation: Expected html content should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ConstructCombinedEmailTest()
        {
            //Arrange
            var combinedAlertsDetails = new CombinedAlertsDetails { UserId = 11810, SiteCode = "LI", SubSiteId = 1, IncludedAlertIds = new List<int>(), AwarenessIdsToUpdate = new List<SourceInfo>(), CombineAlertItems = CombinedAlertItems };
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);
            MockSubSiteInformation.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);
            MockPublicationTitleCaching.Setup(x => x.GetPublicationTitle(It.IsAny<string>())).Returns(TestData.PublicationTitle);
            MockNonCombinedViewIdentifierStorage.Setup(x => x.GetViewId(It.IsAny<string>())).Returns(Guid.NewGuid().ToString);
            MockAwarenessSentProvider.SetupSequence(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>())).Returns("f7132c41-429c-4f77-a95a-8ed5d6db71eb").Returns("e61f43e4-2e26-4a63-af3d-1bba7cbfef37").Returns("1a316b81-c716-4d51-b65c-7c59682216af").Returns("ec5ed2dc-0c16-45b4-b348-7b27cb222d3e").Returns("3f8fc27c-c56e-41c5-9768-eae51bb58f04").Returns("603e78a7-379f-4939-8dd1-9bf4ef9bf0c1").Returns("a69363a8-778c-4590-a7f6-a7d068c968be");

            //Act
            var actual = _target.ConstructCombinedEmail(combinedAlertsDetails, CultureCode.EnglishUnitedStates);

            //Assert
            Assert.AreEqual("Amit Gupta", actual.ElementAt(0).Value);
            Assert.AreEqual("amit.gupta@gatewaynintec.com", actual.ElementAt(1).Value);
            MockAwarenessSentProvider.Verify(x => x.GetUnsentViewIdOfAlert(It.IsAny<AwarenessSentRequest>()), Times.Exactly(7));
        }

        #endregion

        #region Data

        /// <summary>
        /// Gets the combined alert items.
        /// </summary>
        /// <value>
        /// The combined alert items.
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
                        EmailAddress = "amit.gupta@gatewaynintec.com",
                        AlertId = 1001,
                        AlertName = "Alert-1",
                        AlertType = "D",
                        SearchType = SearchType.DocumentBrowserWithBron,
                        NumberOfResults = 5,
                        IsSeparateCc = true,
                        Remarks = "Tested-1",
                        NoAlertToOwner = false,
                        Source = "TvGR",
                        SubSiteId = 1,
                        IssueNumber = string.Empty,
                        SubSiteCode = SubSiteCode.LegalIntelligence,
                        IsOwner = true
                    },
                    new CombinedAlertInfo
                    {
                       UserId = 11810,
                        UserName = "Amit Gupta",
                        EmailAddress = "amit.gupta@gatewaynintec.com",
                        AlertId = 1002,
                        AlertName = "Alert-1",
                        AlertType = "D",
                        SearchType = SearchType.DocumentBrowserWithBron,
                        NumberOfResults = 15,
                        IsSeparateCc = true,
                        Remarks = "Tested-1",
                        NoAlertToOwner = false,
                        Source = "TvRRB",
                        SubSiteId = 1,
                        IssueNumber = string.Empty,
                        SubSiteCode = SubSiteCode.LegalIntelligence,
                        IsOwner = true
                    },
                     new CombinedAlertInfo
                    {
                       UserId = 11810,
                        UserName = "Amit Gupta",
                        EmailAddress = "amit.gupta@gatewaynintec.com",
                        AlertId = 1003,
                        AlertName = "Alert-1",
                        AlertType = "D",
                        SearchType = SearchType.Basic,
                        NumberOfResults = 0,
                        IsSeparateCc = true,
                        Remarks = "Tested-2",
                        NoAlertToOwner = false,
                        Source = "M&R",
                        SubSiteId = 1,
                        IssueNumber = string.Empty,
                        SubSiteCode = SubSiteCode.LegalIntelligence,
                        IsOwner = true
                    },
                     new CombinedAlertInfo
                    {
                       UserId = 11810,
                        UserName = "Amit Gupta",
                        EmailAddress = "amit.gupta@gatewaynintec.com",
                        AlertId = 1004,
                        AlertName = "Alert-2",
                        AlertType = "D",
                        SearchType = SearchType.Library,
                        NumberOfResults = 10,
                        IsSeparateCc = true,
                        Remarks = "Tested-3",
                        NoAlertToOwner = false,
                        Source = string.Empty,
                        SubSiteId = 1,
                        IssueNumber = string.Empty,
                        SubSiteCode = SubSiteCode.LegalIntelligence,
                        IsOwner = false
                    },new CombinedAlertInfo
                    {
                       UserId = 11810,
                        UserName = "Amit Gupta",
                        EmailAddress = "amit.gupta@gatewaynintec.com",
                        AlertId = 1005,
                        AlertName = "Alert-3",
                        AlertType = "N",
                        SearchType = SearchType.CurrentContent,
                        NumberOfResults = 11,
                        IsSeparateCc = false,
                        Remarks = "Tested-4",
                        NoAlertToOwner = false,
                        Source = string.Empty,
                        SubSiteId = 1,
                        IssueNumber = string.Empty,
                        SubSiteCode = SubSiteCode.LegalIntelligence,
                        IsOwner = false
                    }
                    ,new CombinedAlertInfo
                    {
                       UserId = 11810,
                        UserName = "Amit Gupta",
                        EmailAddress = "amit.gupta@gatewaynintec.com",
                        AlertId = 1006,
                        AlertName = "Alert-5",
                        AlertType = "W",
                        SearchType = SearchType.ParliamentHistory,
                        NumberOfResults = 10,
                        IsSeparateCc = false,
                        Remarks = "Tested-5",
                        NoAlertToOwner = false,
                        Source = "NJF",
                        SubSiteId = 1,
                        IssueNumber = string.Empty,
                        SubSiteCode = SubSiteCode.LegalIntelligence,
                        IsOwner = false
                    },
                     new CombinedAlertInfo
                    {
                       UserId = 11810,
                        UserName = "Amit Gupta",
                        EmailAddress = "amit.gupta@gatewaynintec.com",
                        AlertId = 1007,
                        AlertName = "Alert-4",
                        AlertType = "W",
                        SearchType = SearchType.SourceAndCatalog,
                        NumberOfResults = 10,
                        IsSeparateCc = false,
                        Remarks = "Tested-5",
                        NoAlertToOwner = false,
                        Source = string.Empty,
                        SubSiteId = 1,
                        IssueNumber = string.Empty,
                        SubSiteCode = SubSiteCode.LegalIntelligence,
                        IsOwner = false
                    }

                };
                return combinedAlertInfo;
            }
        }
        #endregion
    }
}
