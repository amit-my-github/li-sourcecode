using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using AlertSearchInformation = LI.Core.Common.Constants.AlertSearchInformation;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert information provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]

    public class AlertInformationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertInformationProvider _target;

        /// <summary>
        /// The mock alert search information parser
        /// </summary>
        private Mock<IAlertSearchInformationParser> _mockAlertSearchInformationParser;

        /// <summary>
        /// The mock dossier alert mapping manager
        /// </summary>
        private Mock<IDossierAlertMappingManager> _mockDossierAlertMappingManager;

        /// <summary>
        /// The mock alert replay
        /// </summary>
        private Mock<IAlertReplay> _mockAlertReplay;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertSearchInformationParser = new Mock<IAlertSearchInformationParser>();
            _mockDossierAlertMappingManager = new Mock<IDossierAlertMappingManager>();
            _mockAlertReplay = new Mock<IAlertReplay>();
            _target = new AlertInformationProvider(SubSiteCode.LegalIntelligence, _mockAlertSearchInformationParser.Object, _mockDossierAlertMappingManager.Object, _mockAlertReplay.Object)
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
        /// Scenario: Test method to get alert search information when request parameter is invalid. 
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetAlertSearchInformationWithInvalidParameterValueTest()
        {
            //Act
            var actual = _target.GetAlertSearchInformation(null, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 0);
            _mockAlertSearchInformationParser.Verify(x => x.Parse(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get alert search information. 
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetAlertSearchInformationTest()
        {
            //Arrange
            const string searchInformation = "<all><searchtext>recht</searchtext><IsExtended>False</IsExtended><SortBy>rank</SortBy></all>";
            const string searchType = SearchType.Basic;
            _mockAlertSearchInformationParser.Setup(x => x.Parse(It.IsAny<string>(), It.IsAny<string>())).Returns(new Dictionary<string, ICollection<string>> { { AlertSearchInformation.SearchFor, new List<string> { "recht" } } });

            //Act
            var actual = _target.GetAlertSearchInformation(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 1);
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.SearchFor));
            Assert.AreEqual("recht", actual[AlertSearchInformation.SearchFor].ElementAt(0));
            _mockAlertSearchInformationParser.Verify(x => x.Parse(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get dossier-alert mappings when request parameter is invalid. 
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetDossierAlertMappingWithInvalidParametersTest()
        {
            //Act
            var actual = _target.GetDossierAlertMapping(0, 0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 0);
            _mockDossierAlertMappingManager.Verify(x => x.GetDossierAlertMapping(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get dossier-alert mappings. 
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetDossierAlertMappingTest()
        {
            //Arrange
            const int alertId = 1;
            const int userId = 114907;
            _mockDossierAlertMappingManager.Setup(x => x.GetDossierAlertMapping(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<DossierAlertMappingDetails> { new DossierAlertMappingDetails { DossierId = 1, DossierName = "Wk-Content" } });

            //Act
            var actual = _target.GetDossierAlertMapping(alertId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 1);
            _mockDossierAlertMappingManager.Verify(x => x.GetDossierAlertMapping(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get alert identifier associated with view identifier when request parameter is invalid. 
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetAlertIdByViewIdWithInvalidParameter()
        {
            //Act
            var actual = _target.GetAlertIdByViewId(null);

            //Assert
            Assert.IsNull(actual);
            _mockAlertReplay.Verify(x => x.GetAlertIdByViewId(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get alert identifier associated with view identifier. 
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetAlertIdByViewId()
        {
            //Arrange
            const int alertId = 101;
            const string viewId = "76bf800d-4f72-4584-926d-9bfb88c13478";
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(alertId);

            //Act
            var actual = _target.GetAlertIdByViewId(viewId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(101, actual);
            _mockAlertReplay.Verify(x => x.GetAlertIdByViewId(It.IsAny<string>()), Times.Once);
        }

        #endregion

    }
}
