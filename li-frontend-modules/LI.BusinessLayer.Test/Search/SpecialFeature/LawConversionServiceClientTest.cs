using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;
using System.Net;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Law conversion service client test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LawConversionServiceClientTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILawConversionServiceClient _target;

        /// <summary>
        /// The mock law conversion reader
        /// </summary>
        private Mock<ILawConversionReader> _mockLawConversionReader;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockLawConversionReader = new Mock<ILawConversionReader>();
            _target = new LawConversionServiceClient(subSiteCode, _mockLawConversionReader.Object)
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
        /// Scenario: Test "GetDataBySearchNumber" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetDataBySearchNumberTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Execute(It.IsAny<string>(), It.IsAny<string>())).Returns(LawConversionServiceResponse);

            //Act
            var actual = _target.GetDataBySearchNumber("BWBR0037552");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.NumberOfResults);
            Assert.AreEqual("BWBR0001842/54T", actual.Results.ElementAt(0).FromSearchNumber);
            Assert.AreEqual("onteigeningswet", actual.Results.ElementAt(0).FromLawName);
            Assert.AreEqual("Art. 54t OW", actual.Results.ElementAt(0).FromLabel);
            Assert.AreEqual("Omgevingswet", actual.Results.ElementAt(0).ToLawName);
            Assert.AreEqual(100, actual.Results.ElementAt(0).Id);
        }

        /// <summary>
        /// Scenario: Test "GetDataBySearchNumber" method when response is null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetDataBySearchNumberWithNullResponseTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Execute(It.IsAny<string>(), It.IsAny<string>())).Returns((LawConversionServiceResponse)null);

            //Act
            var actual = _target.GetDataBySearchNumber("BWBR0037552");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDataBySearchNumber" method when search number is empty.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetDataByEmptySearchNumberTest()
        {
            //Act
            var actual = _target.GetDataBySearchNumber(string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "Import" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ImportTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Import(It.IsAny<string>(), It.IsAny<string>())).Returns(ResponseStatus.Success);
            var request = "{\"entries\":[{\"fromSearchNumber\":\"BWBR0003245\",\"fromLawName\":\"Wet milieubeheer\",\"fromLabel\":\"Art. 1.1 lid 1 en 2 WMB\",\"fromType\":\"LAW\",\"toSearchNumber\":\"\",\"toLawName\":\"Omgevingswet\",\"toLabel\":\"Art. 1.1 Ow\",\"toType\":\"LAW\",\"subject\":\"Begripsbepaling\",\"comment\":\"Zie bijlage bij art 1.1 Ow\"},{\"fromSearchNumber\":\"BWBR0025458\",\"fromLawName\":\"Waterwet\",\"fromLabel\":\"Art. 10.6 Waterwet\",\"fromType\":\"LAW\",\"toSearchNumber\":\"\",\"toLawName\":\"Omgevingswet\",\"toLabel\":\"\",\"toType\":\"\",\"subject\":\"Citeertitel\",\"comment\":\"\"}]}";

            //Act
            var actual = _target.Import(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test "Import" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ImportFailureTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Import(It.IsAny<string>(), It.IsAny<string>())).Returns(ResponseStatus.Failure);
            var request = "{\"entries\":[{\"fromSearchNumber\":\"BWBR0003245\",\"fromLawName\":\"Wet milieubeheer\",\"fromLabel\":\"Art. 1.1 lid 1 en 2 WMB\",\"fromType\":\"LAW\",\"toSearchNumber\":\"\",\"toLawName\":\"Omgevingswet\",\"toLabel\":\"Art. 1.1 Ow\",\"toType\":\"LAW\",\"subject\":\"Begripsbepaling\",\"comment\":\"Zie bijlage bij art 1.1 Ow\"},{\"fromSearchNumber\":\"BWBR0025458\",\"fromLawName\":\"Waterwet\",\"fromLabel\":\"Art. 10.6 Waterwet\",\"fromType\":\"LAW\",\"toSearchNumber\":\"\",\"toLawName\":\"Omgevingswet\",\"toLabel\":\"\",\"toType\":\"\",\"subject\":\"Citeertitel\",\"comment\":\"\"}]}";

            //Act
            var actual = _target.Import(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test "Import" method when request is null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ImportWithNullRequestTest()
        {
            //Act
            var actual = _target.Import(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversions" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionsTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Execute(It.IsAny<string>(), It.IsAny<string>())).Returns(LawConversionServiceResponse);

            //Act
            var actual = _target.GetLawConversions(1, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.NumberOfResults);
            Assert.AreEqual("BWBR0001842/54T", actual.Results.ElementAt(0).FromSearchNumber);
            Assert.AreEqual("onteigeningswet", actual.Results.ElementAt(0).FromLawName);
            Assert.AreEqual("Art. 54t OW", actual.Results.ElementAt(0).FromLabel);
            Assert.AreEqual("Omgevingswet", actual.Results.ElementAt(0).ToLawName);
            Assert.AreEqual(100, actual.Results.ElementAt(0).Id);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversions" method when response is null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionsWithNullResponseTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Execute(It.IsAny<string>(), It.IsAny<string>())).Returns((LawConversionServiceResponse)null);

            //Act
            var actual = _target.GetLawConversions(1, string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversionById" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionByIdTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Execute(It.IsAny<string>(), It.IsAny<string>())).Returns(LawConversion);

            //Act
            var actual = _target.GetLawConversionById(100);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NumberOfResults);
            Assert.AreEqual("BWBR0001842/54T", actual.Results.ElementAt(0).FromSearchNumber);
            Assert.AreEqual("onteigeningswet", actual.Results.ElementAt(0).FromLawName);
            Assert.AreEqual("Art. 54t OW", actual.Results.ElementAt(0).FromLabel);
            Assert.AreEqual("Omgevingswet", actual.Results.ElementAt(0).ToLawName);
            Assert.AreEqual(100, actual.Results.ElementAt(0).Id);
        }

        /// <summary>
        /// Scenario: Test "GetLawConversionById" method when response is null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetLawConversionByIdWithNullResponseTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Execute(It.IsAny<string>(), It.IsAny<string>())).Returns((LawConversionServiceResponse)null);

            //Act
            var actual = _target.GetLawConversionById(100);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "DeleteLawConversion" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void DeleteLawConversionTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Execute(It.IsAny<string>(), It.IsAny<string>())).Returns(new LawConversionServiceResponse { Status = HttpStatusCode.NoContent });

            //Act
            var actual = _target.DeleteLawConversion(100);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test "Export" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            _mockLawConversionReader.Setup(x => x.Execute(It.IsAny<string>(), It.IsAny<string>())).Returns(new LawConversionServiceResponse { Status = HttpStatusCode.Created, LocationHeader = "http://files.li.comx/remote.php/webdav/lawconversions/excel/1678287590775.xlsx" });

            //Act
            var actual = _target.Export();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("http://files.li.comx/remote.php/webdav/lawconversions/excel/1678287590775.xlsx", actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the law conversion service response.
        /// </summary>
        /// <value>
        /// The law conversion service response.
        /// </value>
        private static LawConversionServiceResponse LawConversionServiceResponse => new LawConversionServiceResponse
        {
            Status = HttpStatusCode.OK,
            Data = Common.TestResourceHelper.GetFileData("LawConversionServiceResponse.json")
        };

        /// <summary>
        /// Gets the law conversion.
        /// </summary>
        /// <value>
        /// The law conversion.
        /// </value>
        private static LawConversionServiceResponse LawConversion => new LawConversionServiceResponse
        {
            Status = HttpStatusCode.OK,
            Data = Common.TestResourceHelper.GetFileData("LawConversionServiceGetResponse.json")
        };

        #endregion
    }
}