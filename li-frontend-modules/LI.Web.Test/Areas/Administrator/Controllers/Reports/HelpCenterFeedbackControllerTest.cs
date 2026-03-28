using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.HelpCenter;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Help center feedback controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class HelpCenterFeedbackControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private HelpCenterFeedbackController _target;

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
            _target = new HelpCenterFeedbackController
            {
                FeedbackService = MockHelpCenterFeedbackServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy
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
        /// Scenario: Test helpcenter feedback page.
        /// Expectation: Return Result and its viewmodel.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies()).Return(CompanyDataList).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as FeedbackViewModel;
            Assert.IsNotNull(model);
            Assert.IsTrue(model.FeedbackSort.HasItem());
            Assert.IsTrue(model.FeedbackType.HasItem());
            Assert.IsTrue(model.Companies.HasItem());
            Assert.AreEqual("1", model.Companies.FirstOrDefault()?.Value);
            Assert.AreEqual("test company 1", model.Companies.FirstOrDefault()?.Text);
            Assert.AreEqual("2", model.Companies.LastOrDefault()?.Value);
            Assert.AreEqual("test company 2", model.Companies.LastOrDefault()?.Text);
        }
        
        /// <summary>
        /// Scenario: Test method to get feedback list with null request.
        /// Expectation: Returns http bad request.
        /// </summary>
        [TestMethod]
        public void GetFeedbackWithNullRequestTest()
        {
            //Act
            var actual = _target.GetFeedback(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to get feedback list with null request.
        /// Expectation: Returns feedback list with total count.
        /// </summary>
        [TestMethod]
        public void GetFeedbackTest()
        {
            //Arrange
            var expectedCompanyName = FeedbackListResponse.FeedbackList.FirstOrDefault()?.CompanyName;
            MockHelpCenterFeedbackServiceProxy.Expect(x => x.GetFeedback(FeedbackListRequest)).Return(FeedbackListResponse).IgnoreArguments();

            //Act
            var actual = _target.GetFeedback(FeedbackListRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var feedbackResponse = (FeedbackListResponse) actual.Data;
            Assert.IsNotNull(feedbackResponse);
            Assert.AreEqual(5, feedbackResponse.TotalResult);
            Assert.IsTrue(feedbackResponse.FeedbackList.HasItem());
            Assert.IsTrue(feedbackResponse.FeedbackList.FirstOrDefault()?.FeedbackDate > feedbackResponse.FeedbackList.LastOrDefault()?.FeedbackDate);
            Assert.AreEqual(1, feedbackResponse.FeedbackList.Select(x => x.CompanyName).Distinct().Count());
            Assert.AreEqual(expectedCompanyName, feedbackResponse.FeedbackList.Select(x => x.CompanyName).Distinct().FirstOrDefault());
            Assert.AreEqual(1, feedbackResponse.FeedbackList.Select(x => x.IsHappy).Distinct().Count());
            Assert.IsTrue(feedbackResponse.FeedbackList.Select(x => x.IsHappy).Distinct().FirstOrDefault());
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the company data list.
        /// </summary>
        /// <value>
        /// The company data list.
        /// </value>
        private static ICollection<CompanyData> CompanyDataList
        {
            get
            {
                var companyDataList = new List<CompanyData>();
                var companyData = new CompanyData { CompanyId = 1, CompanyName = "test company 1" };
                companyDataList.Add(companyData);
                companyData = new CompanyData { CompanyId = 2, CompanyName = "test company 2" };
                companyDataList.Add(companyData);
                return companyDataList;
            }
        }
        
        /// <summary>
        /// Gets the feedback list request view model.
        /// </summary>
        /// <value>
        /// The feedback list request view model.
        /// </value>
        private static FeedbackListRequestViewModel FeedbackListRequestViewModel => new FeedbackListRequestViewModel
        {
            CompanyId = 1,
            IsHappy = false,
            SortOrder = FeedbackListSortOrder.FeedbackDate,
            StartOffset = 0
        };
        
        /// <summary>
        /// Gets the feedback list request.
        /// </summary>
        /// <value>
        /// The feedback list request.
        /// </value>
        private static FeedbackListRequest FeedbackListRequest => new FeedbackListRequest
        {
            CompanyId = 1,
            IsHappy = true,
            SortOrder = FeedbackListSortOrder.FeedbackDate,
            StartOffset = 0
        };

        /// <summary>
        /// Gets the feedback list response.
        /// </summary>
        /// <value>
        /// The feedback list response.
        /// </value>
        private static FeedbackListResponse FeedbackListResponse
        {
            get
            {
                var feedbackListResponse = new FeedbackListResponse{TotalResult = 5};
                feedbackListResponse.FeedbackList.Add(new Feedback{FeedbackDate = DateTime.Now, CompanyName = "Company 1", UserFullName = "User 1", EmailAddress = "User1@Company1.comx", IsHappy = true, TopicTitle = "Dossier", SubtopicTitle = "Create Sub-Dossier", FeedbackText = "I like this feature."});
                feedbackListResponse.FeedbackList.Add(new Feedback { FeedbackDate = DateTime.Now.AddDays(-1), CompanyName = "Company 1", UserFullName = "User 2", EmailAddress = "User2@Company1.comx", IsHappy = true, TopicTitle = "Dossier", SubtopicTitle = "Create Sub-Dossier", FeedbackText = "I like this feature." });
                feedbackListResponse.FeedbackList.Add(new Feedback { FeedbackDate = DateTime.Now.AddDays(-2), CompanyName = "Company 1", UserFullName = "User 3", EmailAddress = "User3@Company1.comx", IsHappy = true, TopicTitle = "Dossier", SubtopicTitle = "Create Sub-Dossier", FeedbackText = "I like this feature." });
                feedbackListResponse.FeedbackList.Add(new Feedback { FeedbackDate = DateTime.Now.AddDays(-3), CompanyName = "Company 1", UserFullName = "User 4", EmailAddress = "User4@Company1.comx", IsHappy = true, TopicTitle = "Dossier", SubtopicTitle = "Create Sub-Dossier", FeedbackText = "I like this feature." });
                feedbackListResponse.FeedbackList.Add(new Feedback { FeedbackDate = DateTime.Now.AddDays(-4), CompanyName = "Company 1", UserFullName = "User 5", EmailAddress = "User5@Company1.comx", IsHappy = true, TopicTitle = "Dossier", SubtopicTitle = "Create Sub-Dossier", FeedbackText = "I like this feature." });
                return feedbackListResponse;
            }
        }

        #endregion

    }
}
