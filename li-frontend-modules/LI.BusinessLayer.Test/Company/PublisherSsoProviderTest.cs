using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Publisher sso provider test class
    /// </summary>
    [TestClass]
    public class PublisherSsoProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherSsoProvider _target;

        /// <summary>
        /// The mock company sso repository
        /// </summary>
        private Mock<ICompanySsoRepository> _mockCompanySsoRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCompanySsoRepository = new Mock<ICompanySsoRepository>();
            _mockCompanySsoRepository.SetupAllProperties();
            _target = new PublisherSsoProvider(SubSiteCode.LegalIntelligence, _mockCompanySsoRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Tests get company publisher sso details from db.
        /// Expectation: Returns company publisher sso details.
        /// </summary>
        [TestMethod]
        public void GetSsoTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.GetSso(It.IsAny<int>())).Returns(PublisherSso);

            //Act
            var actual = _target.GetSso(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("xc", actual.First().SessionRequestVariable,"SessionRequestVariable is not equal");
            Assert.AreEqual(PublisherSsoRequestProtocol.HttpGet, actual.First().Protocol,"Protocol is not equal");
            Assert.AreEqual(123, actual.First().SsoId,"SsoId is not equal");
            Assert.AreEqual("x2c", actual.Last().SessionRequestVariable, "SessionRequestVariable is not equal");
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.Last().Protocol, "Protocol is not equal");
            Assert.AreEqual(125, actual.Last().SsoId, "SsoId is not equal");
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Tests IsSessionVaribale exists.
        /// Expectation: Returns session variable exists true.
        /// </summary>
        [TestMethod]
        public void IsSessionVariableExitsTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariableByCompanyId(It.IsAny<int>())).Returns(PublisherSessionDetails);

            //Act
            var actual = _target.IsSessionVariableExits(1, ComapanyName);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual, "SessionVariable exists");
        }

        /// <summary>
        /// Scenario: Tests IsSessionvaribale not exists.
        /// Expectation: Returns session variable false.
        /// </summary>
        [TestMethod]
        public void IsSessionVariableNotExitsTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariableByCompanyId(It.IsAny<int>())).Returns(PublisherSessionDetails);

            //Act
            var actual = _target.IsSessionVariableExits(1, NotExistsComapanyName);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual, "SessionVariable not exists");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publisher sso.
        /// </summary>
        /// <value>
        /// The publisher sso.
        /// </value>
        private static DataSet PublisherSso
        {
            get
            {
                var sso = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("PublisherSso") {Locale = CultureInfo.InvariantCulture};
                    dataTable.Clear();

                    dataTable.Columns.Add("CompanyId", typeof(int));
                    dataTable.Columns.Add("SessionRequestVariable", typeof(string));
                    dataTable.Columns.Add("Id", typeof(long));
                    dataTable.Columns.Add("Protocol", typeof(string));
                    dataTable.Columns.Add("Name", typeof(string));
                    dataTable.Columns.Add("IsEnableForComp", typeof(int));
                    dataTable.Columns.Add("SessionRequestURL", typeof(string));
                    dataTable.Columns.Add("Enabled", typeof(bool));

                    var dataRow = dataTable.NewRow();

                    dataRow["CompanyId"] = 1;
                    dataRow["SessionRequestVariable"] = "xc";
                    dataRow["Id"] = 123;
                    dataRow["Protocol"] = PublisherSsoRequestProtocol.HttpGet;
                    dataRow["Name"] = "demo";
                    dataRow["IsEnableForComp"] = 1;
                    dataRow["SessionRequestURL"] = "cxc";
                    dataRow["Enabled"] = true;

                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();

                    dataRow["CompanyId"] = 10;
                    dataRow["SessionRequestVariable"] = "x2c";
                    dataRow["Id"] = 125;
                    dataRow["Protocol"] = PublisherSsoRequestProtocol.Saml;
                    dataRow["Name"] = "demo1";
                    dataRow["IsEnableForComp"] = 1;
                    dataRow["SessionRequestURL"] = "cxc";
                    dataRow["Enabled"] = true;

                    dataTable.Rows.Add(dataRow);
                    sso.Tables.Add(dataTable);
                }
                return sso;
            }
        }

        /// <summary>
        /// Gets the publisher session details.
        /// </summary>
        /// <value>
        /// The publisher session details.
        /// </value>
        private static DataSet PublisherSessionDetails
        {
            get
            {
                var sso = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("PublisherSso") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("SessionRequestVariable", typeof(string));

                    var dataRow = dataTable.NewRow();

                    dataRow["SessionRequestVariable"] = "xc";

                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();

                    dataRow["SessionRequestVariable"] = "x2c";

                    dataTable.Rows.Add(dataRow);
                    sso.Tables.Add(dataTable);
                }
                return sso;
            }
        }

        /// <summary>
        /// Gets the comapany name.
        /// </summary>
        private const string ComapanyName = "LI";


        /// <summary>
        /// Gets the not exist comapany name.
        /// </summary>
        private const string NotExistsComapanyName = "x2c";

        #endregion
    }
}
