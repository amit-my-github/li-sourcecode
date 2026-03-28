using LI.AlertsSender.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.AlertsSender.Test
{
    /// <summary>
    /// Company site access test class
    /// </summary>
    [TestClass]
    public class CompanySiteAccessTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private ICompanySiteAccess _target;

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
            _target = new CompanySiteAccess
            {
                AlertSenderCompanyProvider = MockAlertSenderCompanyProvider.Object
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
        /// Scenario: Method for verifying a retrieval of sub site code
        /// Expectation: Subsite code should be same.
        ///</summary>
        [TestMethod]
        public void SiteAccessTest()
        {
            //Arrange
            const int companyId = 2;
            MockAlertSenderCompanyProvider.Setup(x => x.GetCompanySiteAccessByCompanyId(Moq.It.IsAny<int>())).Returns(Common.TestData.SiteDetails);

            //Act
            _target.GetSiteAccess(companyId, SubSiteCode.LegalIntelligence);
            var actual = _target.GetSiteAccess(companyId, SubSiteCode.LegalIntelligence);

            //Assert
            Assert.AreEqual("LI", actual, "Sub site code should be same");
        }

        /// <summary>
        /// Scenario: Method for verifying a retrieval of sub site code when 
        /// site information not available.
        /// Expectation: Subsite code should be same.
        ///</summary>
        [TestMethod]
        public void VerifyForNullTest()
        {
            //Arrange
            const int companyId = 2;
            MockAlertSenderCompanyProvider.Setup(x => x.GetCompanySiteAccessByCompanyId(Moq.It.IsAny<int>())).Returns((List<Model.BusinessModel.SubSite.SubSiteInformation>)null);

            //Act
            _target.GetSiteAccess(companyId, SubSiteCode.LegalIntelligence);
            var actual = _target.GetSiteAccess(companyId, SubSiteCode.LegalIntelligence);

            //Assert
            Assert.AreEqual("LI", actual, "Sub site code should be same");
        }

        #endregion
    }
}
