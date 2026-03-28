using LI.BusinessLayer.Company.Cleanup;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Company list provider test class         
    /// </summary>
    [TestClass]
    public class CompanyStatusReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanyStatusReportProvider _target;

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
            _target = new CompanyStatusReportProvider(SubSiteCode.DefaultSubSiteCode)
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
        public void CompanyStatusReportFileTest()
        {
            //Act
            var actual = _target.CleanUpReportFile(EmailNotification);

            //Assert
            Assert.IsNotNull(actual, "Value is not null");
            Assert.IsTrue(actual.Length > 0);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the email norification.
        /// </summary>
        /// <value>
        /// The email norification.
        /// </value>
        public static CleanupEmailNotification EmailNotification
        {
            get
            {
                var objNotification = new CleanupEmailNotification
                {
                    Dossiers = Dossier,
                    Alerts = Alert,
                    CustomFilters = CustomFilter,
                    Company = CompanyData,
                    Users = User
                };
                return objNotification;
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The emails comapny.
        /// </value>
        public static ICollection<CleanupDetails> CompanyData
        {
            get
            {
                var objList = new List<CleanupDetails>();
                var data1 = new CleanupDetails
                {
                    CompanyId = 255,
                    CompanyName = "testCompany1",
                    UserId = 987,
                    UserEmail = "test@gmail.com",
                    DeletedType = "Harddeleted",
                    DeletedReason = "DeletedbyDate"
                };
                objList.Add(data1);
                var data2 = new CleanupDetails
                {
                    CompanyId = 275,
                    CompanyName = "testCompany2",
                    UserId = 987,
                    UserEmail = "test23@gmail.com",
                    DeletedType = "softdeleted",
                    DeletedReason = "Expire"
                };
                objList.Add(data2);
                return objList;
            }
        }

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// Returns change owner and deleted user tables.
        /// </value>
        public static ICollection<CleanupDetails> User
        {
            get
            {
                var objList = new List<CleanupDetails>();
                var data1 = new CleanupDetails
                {
                    CompanyId = 255,
                    CompanyName = "testCompany1",
                    UserId = 987,
                    UserEmail = "test@gmail.com",
                    DeletedType = "Harddeleted"
                };
                objList.Add(data1);
                var data2 = new CleanupDetails
                {
                    CompanyId = 255,
                    CompanyName = "testCompany2",
                    UserId = 987,
                    UserEmail = "test24@gmail.com",
                    DeletedType = "softdeleted"
                };
                objList.Add(data2);
                return objList;
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// Returns change owner and deleted dossier tables.
        /// </value>
        public static ICollection<CompanyCleanupDetail> Dossier
        {
            get
            {
                var objList = new List<CompanyCleanupDetail>();
                var data1 = new CompanyCleanupDetail
                {
                    Id = 255,
                    Name = "testDossier1",
                    OldOwnerId = 985,
                    OldOwnerEmail = "test@gmail.com",
                    NewUserId = 248,
                    NewOwnerEmail = "test2@gmail.com"
                };
                objList.Add(data1);
                var data2 = new CompanyCleanupDetail
                {
                    Id = 685,
                    Name = "testDossier2",
                    OldOwnerId = 913,
                    OldOwnerEmail = "test1@gmail.com",
                    NewUserId = 528,
                    NewOwnerEmail = "test12@gmail.com"
                };
                objList.Add(data2);
                return objList;
            }
        }

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <value>
        /// Returns change owner and deleted alert tables.
        /// </value>
        public static ICollection<CompanyCleanupDetail> Alert
        {
            get
            {
                var objList = new List<CompanyCleanupDetail>();
                var data1 = new CompanyCleanupDetail
                {
                    Id = 255,
                    Name = "tesAlert1",
                    OldOwnerId = 985,
                    OldOwnerEmail = "test@gmail.com",
                    NewUserId = 248,
                    NewOwnerEmail = "test2@gmail.com"
                };
                objList.Add(data1);
                var data2 = new CompanyCleanupDetail
                {
                    Id = 568,
                    Name = "tesAlert2",
                    OldOwnerId = 985,
                    OldOwnerEmail = "test1@gmail.com",
                    NewUserId = 248,
                    NewOwnerEmail = "test21@gmail.com"
                };
                objList.Add(data2);
                return objList;
            }
        }

        /// <summary>
        /// Gets the custom filter data.
        /// </summary>
        /// <value>
        /// Returns change owner and deleted filter tables.
        /// </value>
        public static ICollection<CompanyCleanupDetail> CustomFilter
        {
            get
            {
                var objList = new List<CompanyCleanupDetail>();
                var data1 = new CompanyCleanupDetail
                {
                    Id = 255,
                    Name = "testCustomFilter1",
                    OldOwnerId = 985,
                    OldOwnerEmail = "test@gmail.com",
                    NewUserId = 248,
                    NewOwnerEmail = "test2@gmail.com"
                };
                objList.Add(data1);
                var data2 = new CompanyCleanupDetail
                {
                    Id = 987,
                    Name = "testCustomFilter2",
                    OldOwnerId = 369,
                    OldOwnerEmail = "testd@gmail.com",
                    NewUserId = 758,
                    NewOwnerEmail = "tests2@gmail.com"
                };
                objList.Add(data2);
                return objList;
            }
        }

        #endregion
    }
}
