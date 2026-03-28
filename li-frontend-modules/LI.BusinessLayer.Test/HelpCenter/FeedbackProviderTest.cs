using LI.BusinessLayer.HelpCenter;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.HelpCenter
{
    /// <summary>
    /// Feedback provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class FeedbackProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFeedbackProvider _target;

        /// <summary>
        /// The mock helpcenter feedback repository
        /// </summary>
        private Mock<IHelpCenterFeedbackRepository> _mockHelpcenterFeedbackRepository;

        #endregion

        #region Properties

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
            _mockHelpcenterFeedbackRepository = new Mock<IHelpCenterFeedbackRepository>();
            _mockHelpcenterFeedbackRepository.SetupAllProperties();
            _target = new FeedbackProvider(SubSiteCode.LegalIntelligence, _mockHelpcenterFeedbackRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetHelpCenterFeedbackWithNullRequestTest()
        {
            //Act
            var actual = _target.GetHelpCenterFeedback(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with default request.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetHelpCenterFeedbackRequestWithDefaultSetupTest()
        {
            //Arrange
            const string expectedDefaultSortingOrder = "HelpCenterFeedback.DateAdded desc";
            _mockHelpcenterFeedbackRepository.Setup(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>())).Returns(FeedbackDefaultDataSet);

            //Act
            var actual = _target.GetHelpCenterFeedback(FeedbackListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.TotalResult);
            Assert.IsNotNull(actual.FeedbackList);
            Assert.IsTrue(actual.FeedbackList.HasItem());
            Assert.IsTrue(actual.FeedbackList?.FirstOrDefault()?.FeedbackDate > actual.FeedbackList?.LastOrDefault()?.FeedbackDate);
            _mockHelpcenterFeedbackRepository.Verify(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.Is<string>(o => string.Equals(expectedDefaultSortingOrder, o, StringComparison.OrdinalIgnoreCase)), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method with request having with order by feedback type.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetHelpCenterFeedbackRequestWithOrderByFeedbackTypeTest()
        {
            //Arrange
            var request = FeedbackListRequest;
            request.SortOrder = FeedbackListSortOrder.FeedbackType;
            const string expectedDefaultSortingOrder = "HelpCenterFeedback.IsHappy desc";
            _mockHelpcenterFeedbackRepository.Setup(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>())).Returns(FeedbackDataSetOrderByType);

            //Act
            var actual = _target.GetHelpCenterFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.TotalResult);
            Assert.IsNotNull(actual.FeedbackList);
            Assert.IsTrue(actual.FeedbackList.HasItem());
            Assert.AreEqual(1, actual.FeedbackList.Take(3).Select(x => x.IsHappy).Distinct().Count());
            Assert.IsTrue(actual.FeedbackList.Take(3).Select(x => x.IsHappy).Distinct().FirstOrDefault());
            _mockHelpcenterFeedbackRepository.Verify(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.Is<string>(o => string.Equals(expectedDefaultSortingOrder, o, StringComparison.OrdinalIgnoreCase)), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method with request having with order by user email address.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetHelpCenterFeedbackRequestWithOrderByUserEmailAddressTest()
        {
            //Arrange
            var request = FeedbackListRequest;
            request.SortOrder = FeedbackListSortOrder.EmailAddress;
            const string expectedDefaultSortingOrder = "AppUser.Email";
            _mockHelpcenterFeedbackRepository.Setup(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>())).Returns(FeedbackDataSetOrderByUserEmailAddress);

            //Act
            var actual = _target.GetHelpCenterFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.TotalResult);
            Assert.IsNotNull(actual.FeedbackList);
            Assert.IsTrue(actual.FeedbackList.HasItem());
            _mockHelpcenterFeedbackRepository.Verify(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.Is<string>(o => string.Equals(expectedDefaultSortingOrder, o, StringComparison.OrdinalIgnoreCase)), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }


        /// <summary>
        /// Scenario: Test method with request having with specific company.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetHelpCenterFeedbackRequestWithSpecificCompanyTest()
        {
            //Arrange
            var request = FeedbackListRequest;
            request.CompanyId = 1;
            const string expectedDefaultSortingOrder = "HelpCenterFeedback.DateAdded desc";
            const int expectedCompanyId = 1;
            _mockHelpcenterFeedbackRepository.Setup(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>())).Returns(FeedbackDataSetFilteredWithCompanyId);

            //Act
            var actual = _target.GetHelpCenterFeedback(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.TotalResult);
            Assert.IsNotNull(actual.FeedbackList);
            Assert.IsTrue(actual.FeedbackList.HasItem());
            Assert.IsTrue(actual.FeedbackList?.FirstOrDefault()?.FeedbackDate > actual.FeedbackList?.LastOrDefault()?.FeedbackDate);
            _mockHelpcenterFeedbackRepository.Verify(x => x.GetFeedback(It.Is<int?>(c => c != null && c.Value == expectedCompanyId), It.IsAny<long?>(), It.IsAny<bool?>(), It.Is<string>(o => string.Equals(expectedDefaultSortingOrder, o, StringComparison.OrdinalIgnoreCase)), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method GetHelpCenterFeedback when no feedback data found.
        /// Expectation: Result should same as expected.
        /// </summary>
        [TestMethod]
        public void GetHelpCenterFeedbackWhenNoFeedbackDataFoundTest()
        {
            //Arrange
            const string expectedDefaultSortingOrder = "HelpCenterFeedback.DateAdded desc";
            _mockHelpcenterFeedbackRepository.Setup(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetHelpCenterFeedback(FeedbackListRequest);

            //Assert
            Assert.IsNull(actual);
            _mockHelpcenterFeedbackRepository.Verify(x => x.GetFeedback(It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.Is<string>(o => string.Equals(expectedDefaultSortingOrder, o, StringComparison.OrdinalIgnoreCase)), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Setup feedback data based on the criteria.
        /// </summary>
        /// <param name="feedbackData">The feedback data.</param>
        private delegate void SetupFeedbackData(DataTable feedbackData);

        /// <summary>
        /// Gets the feedback list request.
        /// </summary>
        /// <value>
        /// The feedback list request.
        /// </value>
        private static FeedbackListRequest FeedbackListRequest => new FeedbackListRequest();

        /// <summary>
        /// Gets the feedback data table signature.
        /// </summary>
        /// <value>
        /// The feedback data table signature.
        /// </value>
        private static DataTable FeedbackDataTableSignature
        {
            get
            {
                var feedbackDataTable = new DataTable("HelpcenterFeedback")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                feedbackDataTable.Columns.Add("Id", typeof(long));
                feedbackDataTable.Columns.Add("DateAdded", typeof(DateTime));
                feedbackDataTable.Columns.Add("Email", typeof(string));
                feedbackDataTable.Columns.Add("IsHappy", typeof(bool));
                feedbackDataTable.Columns.Add("UserFullName", typeof(string));
                feedbackDataTable.Columns.Add("CompanyName", typeof(string));
                feedbackDataTable.Columns.Add("TopicTitle", typeof(string));
                feedbackDataTable.Columns.Add("SubtopicTitle", typeof(string));
                feedbackDataTable.Columns.Add("FeedbackText", typeof(string));
                return feedbackDataTable;
            }
        }

        /// <summary>
        /// Gets the total result data table.
        /// </summary>
        /// <param name="recordCount">The record count.</param>
        /// <returns>
        /// Returns Data table
        /// </returns>
        private static DataTable GetTotalResultDataTable(int recordCount)
        {
            var totalResultTable = new DataTable("TotalResult")
            {
                Locale = CultureInfo.InvariantCulture
            };
            totalResultTable.Columns.Add("TotalCount", typeof(int));
            totalResultTable.Rows.Add(recordCount);
            return totalResultTable;
        }

        /// <summary>
        /// Gets the feedback data set.
        /// </summary>
        /// <param name="setFeedbackData">The set feedback data.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GetFeedbackDataSet(SetupFeedbackData setFeedbackData)
        {
            var feedbackDataSet = new DataSet("Feedback")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var feedbackDataTable = FeedbackDataTableSignature;
            setFeedbackData(feedbackDataTable);
            feedbackDataSet.Tables.Add(feedbackDataTable);
            feedbackDataSet.Tables.Add(GetTotalResultDataTable(feedbackDataTable.Rows.Count));
            return feedbackDataSet;
        }

        /// <summary>
        /// Gets the feedback default data set.
        /// </summary>
        /// <value>
        /// The feedback default data set.
        /// </value>
        private static DataSet FeedbackDefaultDataSet => GetFeedbackDataSet(SetDefaultFeedbackData);

        /// <summary>
        /// Sets the default feedback data.
        /// </summary>
        /// <param name="feedbackDataTable">The feedback data table.</param>
        private static void SetDefaultFeedbackData(DataTable feedbackDataTable)
        {
            feedbackDataTable.Rows.Add(6, new DateTime(2019, 07, 01, 00, 00, 00), "user6@company4.comx", 1, "User 6", "Company 4", "Dossier", "Sub-Dossier", "This is good feature, I like it most.");
            feedbackDataTable.Rows.Add(5, new DateTime(2018, 07, 01, 00, 00, 00), "user5@company1.comx", 0, "User 5", "Company 1", "Dossier", "Sub-Dossier", "This is not good feature.");
            feedbackDataTable.Rows.Add(4, new DateTime(2017, 07, 01, 00, 00, 00), "user4@company4.comx", 0, "User 4", "Company 4", "Dossier", "Sub-Dossier", "This is not good feature.");
            feedbackDataTable.Rows.Add(3, new DateTime(2016, 07, 01, 00, 00, 00), "user3@company3.comx", 0, "User 3", "Company 3", "Dossier", "Sub-Dossier", "This is not good feature.");
            feedbackDataTable.Rows.Add(2, new DateTime(2015, 07, 01, 00, 00, 00), "user2@company2.comx", 1, "User 2", "Company 2", "Dossier", "Sub-Dossier", "This is nice feature, but could be better.");
            feedbackDataTable.Rows.Add(1, new DateTime(2014, 07, 01, 00, 00, 00), "user1@company1.comx", 1, "User 1", "Company 1", "Dossier", "Sub-Dossier", "This is nice feature.");
        }

        /// <summary>
        /// Gets the type of the feedback data set order by.
        /// </summary>
        /// <value>
        /// The type of the feedback data set order by.
        /// </value>
        private static DataSet FeedbackDataSetOrderByType => GetFeedbackDataSet(SetFeedbackDataOrderByType);

        /// <summary>
        /// Sets the type of the feedback data order by.
        /// </summary>
        /// <param name="feedbackDataTable">The feedback data table.</param>
        /// <returns>Returns true</returns>
        private static void SetFeedbackDataOrderByType(DataTable feedbackDataTable)
        {
            feedbackDataTable.Rows.Add(1, new DateTime(2014, 07, 01, 00, 00, 00), "user1@company1.comx", 1, "User 1", "Company 1", "Dossier", "Sub-Dossier", "This is nice feature.");
            feedbackDataTable.Rows.Add(2, new DateTime(2015, 07, 01, 00, 00, 00), "user2@company2.comx", 1, "User 2", "Company 2", "Dossier", "Sub-Dossier", "This is nice feature, but could be better.");
            feedbackDataTable.Rows.Add(6, new DateTime(2018, 07, 01, 00, 00, 00), "user6@company4.comx", 1, "User 6", "Company 4", "Dossier", "Sub-Dossier", "This is good feature, I like it most.");
            feedbackDataTable.Rows.Add(3, new DateTime(2016, 07, 01, 00, 00, 00), "user3@company3.comx", 0, "User 3", "Company 3", "Dossier", "Sub-Dossier", "This is not good feature.");
            feedbackDataTable.Rows.Add(4, new DateTime(2017, 07, 01, 00, 00, 00), "user4@company4.comx", 0, "User 4", "Company 4", "Dossier", "Sub-Dossier", "This is not good feature.");
            feedbackDataTable.Rows.Add(5, new DateTime(2019, 07, 01, 00, 00, 00), "user5@company1.comx", 0, "User 5", "Company 1", "Dossier", "Sub-Dossier", "This is not good feature.");

        }

        /// <summary>
        /// Gets the feedback data set order by user email address.
        /// </summary>
        /// <value>
        /// The feedback data set order by user email address.
        /// </value>
        private static DataSet FeedbackDataSetOrderByUserEmailAddress => GetFeedbackDataSet(SetFeedbackDataOrderByUserEmailAddress);

        /// <summary>
        /// Sets the feedback data order by user email address.
        /// </summary>
        /// <param name="feedbackDataTable">The feedback data table.</param>
        private static void SetFeedbackDataOrderByUserEmailAddress(DataTable feedbackDataTable)
        {
            feedbackDataTable.Rows.Add(1, new DateTime(2014, 07, 01, 00, 00, 00), "user1@company1.comx", 1, "User 1", "Company 1", "Dossier", "Sub-Dossier", "This is nice feature.");
            feedbackDataTable.Rows.Add(2, new DateTime(2015, 07, 01, 00, 00, 00), "user2@company2.comx", 1, "User 2", "Company 2", "Dossier", "Sub-Dossier", "This is nice feature, but could be better.");
            feedbackDataTable.Rows.Add(3, new DateTime(2016, 07, 01, 00, 00, 00), "user3@company3.comx", 0, "User 3", "Company 3", "Dossier", "Sub-Dossier", "This is not good feature.");
            feedbackDataTable.Rows.Add(4, new DateTime(2017, 07, 01, 00, 00, 00), "user4@company4.comx", 0, "User 4", "Company 4", "Dossier", "Sub-Dossier", "This is not good feature.");
            feedbackDataTable.Rows.Add(5, new DateTime(2019, 07, 01, 00, 00, 00), "user5@company1.comx", 0, "User 5", "Company 1", "Dossier", "Sub-Dossier", "This is not good feature.");
            feedbackDataTable.Rows.Add(6, new DateTime(2018, 07, 01, 00, 00, 00), "user6@company4.comx", 1, "User 6", "Company 4", "Dossier", "Sub-Dossier", "This is good feature, I like it most.");
        }

        /// <summary>
        /// Gets the feedback data set filtered with company identifier.
        /// </summary>
        /// <value>
        /// The feedback data set filtered with company identifier.
        /// </value>
        private static DataSet FeedbackDataSetFilteredWithCompanyId => GetFeedbackDataSet(SetFeedbackDataFilteredWithCompanyId);

        /// <summary>
        /// Sets the feedback data filtered with company identifier.
        /// </summary>
        /// <param name="feedbackDataTable">The feedback data table.</param>
        private static void SetFeedbackDataFilteredWithCompanyId(DataTable feedbackDataTable)
        {
            feedbackDataTable.Rows.Add(6, new DateTime(2018, 07, 01, 00, 00, 00), "user6@company4.comx", 1, "User 6", "Company 4", "Dossier", "Sub-Dossier", "This is good feature, I like it most.");
            feedbackDataTable.Rows.Add(4, new DateTime(2017, 07, 01, 00, 00, 00), "user4@company4.comx", 0, "User 4", "Company 4", "Dossier", "Sub-Dossier", "This is not good feature.");
        }

        #endregion

    }
}