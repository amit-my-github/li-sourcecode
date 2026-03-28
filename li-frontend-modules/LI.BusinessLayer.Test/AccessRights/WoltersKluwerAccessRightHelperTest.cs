using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Publisher.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Wolters kluwer access rights helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    [TestClass]
    public class WoltersKluwerAccessRightHelperTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IWoltersKluwerAccessRightHelper _target;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock subscription detail provider
        /// </summary>
        private Mock<ISubscriptionDetailProvider> _mockSubscriptionDetailProvider;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
        /// Initializes the test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockSubscriptionDetailProvider = new Mock<ISubscriptionDetailProvider>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockLogger = new Mock<ILogger>();
            InitializeTest();
            _target = new WoltersKluwerAccessRightHelper(subSiteCode, _mockBatchJobProvider.Object, _mockSubscriptionDetailProvider.Object, _mockAccessCodeCache.Object, _mockLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Check wolters kluwer access-rights deviation report job is active or not.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void IsBachJobActiveTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.KluwerAccessRightsDeviationReportService)).Returns(true);

            //Act
            var actual = _target.IsBachJobActive();

            //Assert
            Assert.IsTrue(actual);
        }


        /// <summary>
        /// Scenario: check subscription method when invalid company identifier set as argument.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void GetSubscriptionWithInvalidCompanyIdTest()
        {
            //Act
            var actual = _target.GetSubscription(0, "2275");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: check subscription method when invalid customer identifier set as argument.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void GetSubscriptionWithInvalidCustomerIdTest()
        {
            //Act
            var actual = _target.GetSubscription(729, string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: check subscription method.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void GetSubscriptionTest()
        {
            //Arrange 
            _mockSubscriptionDetailProvider.Setup(x => x.Provide(It.IsAny<int>(), It.IsAny<string>())).Returns(GetSubscriptionInformation());

            //Act
            var actual = _target.GetSubscription(729, "2272");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.SubscriptionCodes);
            Assert.AreEqual(16, actual.SubscriptionCodes.Count);
        }

        /// <summary>
        /// Scenario: Log application usage on access rights change
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void LogAccessCodeRightsChangeTest()
        {
            //Arrange
            var applicationUsageLog = new ApplicationUsageLog {EventId = EventType.ChangeCompanyAccessRights, AdministratorName = "Wolters kluwer access-rights deviation report", ChangesMade = "Change company access to source: [Subsite]:  LI  [Publisher name]: Kluwer, [Publication title]: AB Rechtspraak Bestuursrecht (incl. ABKort), [Access indicator]: access off, [Access excluded indicator]: access excluded off, [User default indicator]: user default off", ApplicationId = 1};

            //Act
            _target.LogAccessCodeRightsChange(applicationUsageLog);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Log application usage on access rights change
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void ExpireAccessCodeCachesTest()
        {
            //Act
            _target.ExpireAccessCodeCaches();

            //Assert
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Once);
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Once);
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Once);
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Once);
        }

        /// <summary>
        /// Scenario: Log application usage on access rights change
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void ExpireAccessCodeByCompanyTest()
        {
            //Arrange
            const int companyId = 791;

            //Act
            _target.ExpireAccessCodeByCompany(companyId);

            //Assert
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeCache(companyId), Times.Once);
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeSolrFilterCache(companyId), Times.Once);
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyExcludedAccessCodeCache(companyId), Times.Once);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Provides this instance.
        /// </summary>
        /// <returns>
        /// Return subscription information
        /// </returns>
        private static SubscriptionInformation GetSubscriptionInformation()
        {
            var subscriptionInformation = new SubscriptionInformation
            {
                Id = null,
                Email = "li0030002011@hybridkluwer.nlx",
                SubscriptionCodes = new List<SubscriptionCode>
                {
                    new SubscriptionCode {Code = "MPP-10061267", Titles = null},
                    new SubscriptionCode {Code = "MPP-10292400", Titles = null},
                    new SubscriptionCode {Code = "MPP-97052561", Titles = null},
                    new SubscriptionCode {Code = "PRD-97070347", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 6, Name = "Praktijkgids", DisplayCode = "Prg.", AccessCodeId = 357}}},
                    new SubscriptionCode {Code = "PRD-10028189", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 7, Name = "Tijdschrift voor Ambtenarenrecht", DisplayCode = "TAR", AccessCodeId = 546}}},
                    new SubscriptionCode {Code = "PRD-10069892", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 8, Name = "Vakstudie Nieuws", DisplayCode = "VN", AccessCodeId = 392}}},
                    new SubscriptionCode {Code = "PRD-10081519", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 544, Name = "NJ Feitenrechtspraak Strafzaken", DisplayCode = "NJFS", AccessCodeId = 289}}},
                    new SubscriptionCode {Code = "PRD-10105835", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 639, Name = "Pensioen Jurisprudentie", DisplayCode = "PJ", AccessCodeId = 356}}},
                    new SubscriptionCode {Code = "PRD-10114675", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 649, Name = "Rechtspraak Contractenrecht", DisplayCode = "RCR", AccessCodeId = 359}}},
                    new SubscriptionCode {Code = "PRD-10139216", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 656, Name = "Rechtspraak Vastgoedrecht", DisplayCode = "RVR", AccessCodeId = 365}}},
                    new SubscriptionCode {Code = "PRD-10048558", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 4262, Name = "Groene Serie - Erfrecht", DisplayCode = "Groene Serie - Erfrecht", AccessCodeId = 268}}},
                    new SubscriptionCode {Code = "PRD-10087987", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 770, Name = "Aansprakelijkheid, Verzekering & Schade", DisplayCode = "AV&S", AccessCodeId = 655 } }},
                    new SubscriptionCode {Code = "PRD-10125638", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 686, Name = "Tijdschrift Recht en Arbeid", DisplayCode = "TRA", AccessCodeId = 246 } }},
                    new SubscriptionCode {Code = "PRD-10102415", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 820, Name = "Module Bestuur en Management VO", DisplayCode = "Module Bestuur en Management VO", AccessCodeId = 400 } }},
                    new SubscriptionCode {Code = "PRD-96062702", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 2832, Name = "VS 04 - Loonbelasting en premieheffingen", DisplayCode = "VS 04 - Loonbelasting en premieheffingen", AccessCodeId = null } }},
                    new SubscriptionCode {Code = "PRD-10090256", Titles = new List<SubscriptionTitle> {new SubscriptionTitle {Id = 829, Name = "Module Horeca", DisplayCode = "Module Horeca", AccessCodeId = 411 } }}
                }
            };
            return subscriptionInformation;
        }

        #endregion

    }
}
