using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company list parser class
    /// </summary>
    [TestClass]
    public class CompanyListParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanyListParser _target;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _target = new CompanyListParser("LI")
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
        /// Scenario: Test method to parse the company list
        /// Expectation: Result should not null and contains list of companydata.
        /// </summary>
        [TestMethod]
        public void ParseTest()
        {
            //Act
            var actual = (List<CompanyData>)_target.Parse(CompanyListTestData.CompanyData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual[0].CompanyId, "CompanyId are not equal");
            Assert.AreEqual("Test A", actual[0].CompanyName, "CompanyName are not equal");
            Assert.AreEqual(new DateTime(2015, 07, 01, 00, 00, 00), actual[0].ContractStartDate, "ContractStartDate are not equal");
            Assert.AreEqual(new DateTime(2016, 07, 01, 00, 00, 00), actual[0].ContractEndDate, "ContractEndDate are not equal");
            Assert.AreEqual(100, actual[0].MaximumUser, "MaximumUser are not equal");
            Assert.AreEqual(50, actual[0].TotalPaidUser, "TotalPaidUser are not equal");
            Assert.AreEqual(5, actual[0].TotalFreeUser, "TotalFreeUser are not equal");
            Assert.AreEqual(CompanyType.Publisher, actual[0].CompanyType, "CompanyType are not equal");
        }

        #endregion
    }
}