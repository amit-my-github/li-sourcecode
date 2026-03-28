using LI.BusinessLayer.Content;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Email status report provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class EmailStatusReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IEmailStatusReportProvider _target;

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
            _target = new EmailStatusReportProvider(SubSiteCode.DefaultSubSiteCode)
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
        /// Scenario: Test method to get byte for send email.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void EmailStatusReportFileTest()
        {
            //Act
            var actual = _target.EmailStatusReportFile(EmailsData, "Test");

            //Assert
            Assert.IsNotNull(actual, "Value is not null");
            Assert.AreEqual(3868, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for sent email status for valid and in valid users.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void EmailStatusReportTest()
        {
            //Act
            var actual = _target.EmailStatusReportFile(EmailsData, "Test");

            //Assert
            Assert.IsNotNull(actual, "Value is not null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the emails data.
        /// </summary>
        /// <value>
        /// The emails data.
        /// </value>
        public static DataTable EmailsData
        {
            get
            {
                var selectedData = new DataTable("Emails")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Columns.Add("Company name");
                selectedData.Columns.Add("Email address");
                selectedData.Columns.Add("Email status");
                selectedData.Rows.Add("GWN & Officiële  kantoor's..", "OK");
                selectedData.Rows.Add("test company", "test@test.com", "ERROR");
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the in valid users.
        /// </summary>
        /// <value>
        /// The in valid users.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid")]
        public static DataTable InValidUsers
        {
            get
            {
                var selectedData = new DataTable("Emails")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Columns.Add("UserId");
                selectedData.Columns.Add("Email");
                selectedData.Rows.Add("23", "test@test.com");
                return selectedData;
            }
        }

        #endregion
    }
}