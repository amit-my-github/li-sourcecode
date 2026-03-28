using LI.BusinessLayer.Document.Decaf;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Document.Decaf
{
	/// <summary>
	/// Decaf client test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
    public class DecafClientTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDecafClient _target;

        /// <summary>
        /// The mock decaf reader
        /// </summary>
        private Mock<IDecafReader> _mockDecafReader;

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
            _mockDecafReader = new Mock<IDecafReader>();
            _target = new DecafClient(subSiteCode, _mockDecafReader.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        /// <summary>
        /// Scenario: Test method to test get information method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetInformationTest()
        {
			//Arrange
			var searchNumbers = new List<string> { "ECLI:NL:RBMNE:2020:2705", "ECLI:NL:RBMNE:2021:5784" };
			const string token = "KdyJhbGciOiJSUzIKKjHd1NiIs";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DecafRequestUrl, It.IsAny<string>(), It.IsAny<string>())).Returns("https://legalanalytics-topresults.dev.api.wolterskluwer.cloud");
            _mockDecafReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>())).Returns(Common.TestResourceHelper.GetFileData("DecafResponse.json"));

            //Act
            var actual = _target.GetInformation(searchNumbers, token);

            //Assert
            Assert.IsNotNull(actual);
			Assert.AreEqual(2, actual.DecafData.Count);
			Assert.AreEqual(1, actual.DecafData.ElementAt(0).Claims.Count);
			Assert.AreEqual(1, actual.DecafData.ElementAt(0).Claims.ElementAt(0).LegalGrounds.Count);
			Assert.AreEqual("de wettelijke bewijsregels zijn in beginsel van overeenkomstige toepassing in ontbindingsprocedures.", actual.DecafData.ElementAt(0).Claims.ElementAt(0).LegalGrounds.ElementAt(0).CustomAttributes.ElementAt(2).Value);
			Assert.AreEqual("slapend dienstverband", actual.DecafData.ElementAt(0).Particularities.ElementAt(0).CustomAttributes.ElementAt(2).Value);
			Assert.AreEqual(2, actual.DecafData.ElementAt(1).LegalGrounds.Count);
			Assert.AreEqual(1, actual.DecafData.ElementAt(0).Particularities.Count);
			_mockDecafReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>()), Times.AtLeast(1));
        }

        /// <summary>
        /// Scenario: Test method to test get information method with only claims in the response.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetInformationWithClaimsTest()
        {
            //Arrange
            var searchNumbers = new List<string> { "ECLI:NL:RBMNE:2020:2705", "ECLI:NL:RBMNE:2021:5784" };
            const string token = "KdyJhbGciOiJSUzIKKjHd1NiIs";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DecafRequestUrl, It.IsAny<string>(), It.IsAny<string>())).Returns("https://legalanalytics-topresults.dev.api.wolterskluwer.cloud");
            _mockDecafReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>())).Returns(Common.TestResourceHelper.GetFileData("DecafClaimResponse.json"));

            //Act
            var actual = _target.GetInformation(searchNumbers, token);

            //Assert
            Assert.IsNotNull(actual);
			Assert.AreEqual(2, actual.DecafData.Count);
			Assert.AreEqual(1, actual.DecafData.ElementAt(0).Claims.Count);
			Assert.AreEqual("ontbinding arbeidsovereenkomst", actual.DecafData.ElementAt(0).Claims.ElementAt(0).CustomAttributes.ElementAt(5).Value);
			Assert.AreEqual(1, actual.DecafData.ElementAt(0).Claims.ElementAt(0).LegalGrounds.Count);
			Assert.AreEqual(3, actual.DecafData.ElementAt(1).Claims.Count);
			_mockDecafReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>()), Times.AtLeast(1));
        }

        /// <summary>
        /// Scenario: Test method to test get information method with only legal grounds in the response.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetInformationWithLegalGroundsTest()
        {
			//Arrange
			var searchNumbers = new List<string> { "ECLI:NL:RBMNE:2020:2705", "ECLI:NL:RBMNE:2021:5784" };
			const string token = "KdyJhbGciOiJSUzIKKjHd1NiIs";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DecafRequestUrl, It.IsAny<string>(), It.IsAny<string>())).Returns("https://legalanalytics-topresults.dev.api.wolterskluwer.cloud");
            _mockDecafReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>())).Returns(Common.TestResourceHelper.GetFileData("DecafLegalGroundsResponse.json"));

            //Act
            var actual = _target.GetInformation(searchNumbers, token);

            //Assert
            Assert.IsNotNull(actual);
			Assert.AreEqual(3, actual.DecafData.Count);
			Assert.AreEqual(2, actual.DecafData.ElementAt(2).LegalGrounds.Count);
			Assert.AreEqual("BWBR0005291&a=253&l=1&g=1992-01-01", actual.DecafData.ElementAt(2).LegalGrounds.ElementAt(1).CustomAttributes.ElementAt(5).Value);
			_mockDecafReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>()), Times.AtLeast(1)); 
        }

        /// <summary>
        /// Scenario: Test method to test get information method when there is no data.
        /// Expectation: Result should not  null.
        /// </summary>
        [TestMethod]
        public void GetInformationForNoDataTest()
        {
			//Arrange
			var searchNumbers = new List<string> { "ECLI:NL:RBMNE:2020:2705", "ECLI:NL:RBMNE:2021:5784" };
			const string token = "KdyJhbGciOiJSUzIKKjHd1NiIs";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DecafRequestUrl, It.IsAny<string>(), It.IsAny<string>())).Returns("https://legalanalytics-topresults.dev.api.wolterskluwer.cloud");
            _mockDecafReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>())).Returns(string.Empty);

            //Act
            var actual = _target.GetInformation(searchNumbers, token);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test get information method when search number is empty.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetInformationForEmptySearchNumberTest()
        {
            //Arrange
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.DecafRequestUrl, It.IsAny<string>(), It.IsAny<string>())).Returns("https://legalanalytics-topresults.dev.api.wolterskluwer.cloud");
            _mockDecafReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>()));

            //Act
            var actual = _target.GetInformation(new List<string>(), string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test get authentication token method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetAccessToken()
        {
            //Arrange
            _mockDecafReader.Setup(x => x.GetAccessToken()).Returns("KdyJhbGciOiJSUzIKKjHd1NiIs");

            //Act
            var actual = _target.GetAccessToken();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test get authentication token method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetEmptyAccessToken()
        {
            //Arrange
            _mockDecafReader.Setup(x => x.GetAccessToken());

            //Act
            var actual = _target.GetAccessToken();

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion
    }
}
