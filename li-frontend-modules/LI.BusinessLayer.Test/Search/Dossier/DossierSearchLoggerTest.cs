using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Dossier search logger test class.
    /// </summary>
    [TestClass]
    public class DossierSearchLoggerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierSearchLogger _target;

        /// <summary>
        /// The mock application usage logger
        /// </summary>
        private Mock<BusinessLayer.Logging.ILogger> _mockApplicationUsageLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock breadcrumb generator
        /// </summary>
        private Mock<IBreadcrumbTextGenerator> _mockBreadcrumbGenerator;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            const string subSiteCode = "LI";
            _mockApplicationUsageLogger = new Mock<BusinessLayer.Logging.ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockBreadcrumbGenerator = new Mock<IBreadcrumbTextGenerator>();
            _mockBreadcrumbGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
            _target = new DossierSearchLogger(subSiteCode, _mockApplicationUsageLogger.Object, _mockSubSiteInformation.Object, _mockBreadcrumbGenerator.Object)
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

        #region TestMethods
        
        /// <summary>
        /// Scenario: When user open the dossier and log the required events.
        /// Expectation: Event will be log.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageTest()
        {
            //Arrange
            const int userId = 114754;
            const int companyId = 1;
            const long dossierId = 4250;
            var navigationFilters = new List<string>
            {
                "Publisher:Kluwer"
            };
            _target.UserId = userId;
            _target.SearchText = "recht";
            _target.SearchAction = SearchAction.Search;
            _target.SearchType = SearchType.Dossier;
            _target.DossierId = dossierId;
            _target.NavigationFilters.AddRange(navigationFilters);
            _target.TotalResult = 20;
            _target.UserData = new AppUserDTO { UserID = userId, CompID = companyId, Department = "Software", FunctionArea = "Development" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogUsage();

            //Assert
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(4));
        }

        /// <summary>
        /// Scenario: When user open the dossier, filter with advance navigation option and log the required events.
        /// Expectation: Event will be log.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageWithAdvanceNavigationTest()
        {
            //Arrange
            const int userId = 114754;
            const int companyId = 1;
            const long dossierId = 4250;
            var navigationFilters = new List<string>
            {
                "Publisher:Kluwer"
            };
            _target.UserId = userId;
            _target.SearchText = "recht";
            _target.SearchAction = SearchAction.AdvanceNavigation;
            _target.SearchType = SearchType.Basic;
            _target.DossierId = dossierId;
            _target.NavigationFilters.AddRange(navigationFilters);
            _target.TotalResult = 20;
            _target.UserData = new AppUserDTO { UserID = userId, CompID = companyId, Department = "Software", FunctionArea = "Development" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogUsage();

            //Assert
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When user open the dossier and perform search from result page test.
        /// Expectation: Event will be log.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LogUsageWithPerformSearchFromResultPageTest()
        {
            //Arrange
            const int userId = 114754;
            const int companyId = 1;
            const long dossierId = 4250;
            var navigationFilters = new List<string>
            {
                "Publisher:Kluwer"
            };
            _target.UserId = userId;
            _target.SearchText = "recht";
            _target.SearchAction = SearchAction.PerformSearchFromResultPage;
            _target.SearchType = SearchType.Basic;
            _target.DossierId = dossierId;
            _target.NavigationFilters.AddRange(navigationFilters);
            _target.TotalResult = 20;
            _target.UserData = new AppUserDTO { UserID = userId, CompID = companyId, Department = "Software", FunctionArea = "Development" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogUsage();

            //Assert
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(3));
        }

        #endregion
    }
}
