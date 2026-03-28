using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Settings
{
    /// <summary>
    /// Law conversion manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LawConversionManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILawConversionManager _target;

        /// <summary>
        /// The mock law conversion service client
        /// </summary>
        private Mock<ILawConversionServiceClient> _mockLawConversionServiceClient;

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
            _mockLawConversionServiceClient = new Mock<ILawConversionServiceClient>();
            _target = new LawConversionManager(subSiteCode, _mockLawConversionServiceClient.Object)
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
        /// Scenario: Test "Import" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ImportTest()
        {
            //Arrange
            _mockLawConversionServiceClient.Setup(x => x.Import(It.IsAny<string>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.Import(LawConversionExcelData);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test "Import" method with null data.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ImportWithNullTest()
        {
            //Act
            var actual = _target.Import(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual);
            _mockLawConversionServiceClient.Verify(x => x.Import(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "UpdateLawConversion" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void UpdateLawConversionTest()
        {
            //Arrange
            _mockLawConversionServiceClient.Setup(x => x.Import(It.IsAny<string>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.UpdateLawConversion(Request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test "UpdateLawConversion" method with null data.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void UpdateLawConversionWithNullTest()
        {
            //Act
            var actual = _target.UpdateLawConversion(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual);
            _mockLawConversionServiceClient.Verify(x => x.Import(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "DeleteLawConversion" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void DeleteLawConversionTest()
        {
            //Arrange
            _mockLawConversionServiceClient.Setup(x => x.DeleteLawConversion(It.IsAny<int>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.DeleteLawConversion(1);

            //Assert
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
            const string locationHeader = "https://files.legalintelligence.com/remote.php/webdav/lawconversions/excel/1663585210369.xlsx";
            _mockLawConversionServiceClient.Setup(x => x.Export()).Returns(locationHeader);

            //Act
            var actual = _target.Export();

            //Assert
            Assert.AreEqual(locationHeader, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the law conversion excel data.
        /// </summary>
        /// <value>
        /// The law conversion excel data.
        /// </value>
        private static List<LawConversionExcelData> LawConversionExcelData => new List<LawConversionExcelData>
        {
            new LawConversionExcelData
            {
                Subject = "Overgangsrecht",
                Comment = "Komt te vervallen",
                FromSearchNumber = "BWBR0027431/5/5A",
                FromLabel = "Art. 5.5a Chw",
                FromLawName = "Crisis- en herstelwet",
                FromType = LawConversionType.Law,
                ToSearchNumber = "BWBR0027435/5",
                ToLabel = "Art. 5",
                ToLawName = "Omgevingswet",
                ToType = LawConversionType.Law
            },
            new LawConversionExcelData
            {
                Subject = "Overgangsrecht",
                Comment = "Komt te vervallen",
                FromSearchNumber = "BWBR0027431/5/5A",
                FromLabel = "Art. 5.5a Chw",
                FromLawName = "Crisis- en herstelwet",
                FromType = LawConversionType.Law,
                ToSearchNumber = "BWBR0027437/10",
                ToLabel = "Art. 10",
                ToLawName = "Omgevingswet",
                ToType = LawConversionType.Decree
            }
        };

        /// <summary>
        /// Gets the request.
        /// </summary>
        /// <value>
        /// The request.
        /// </value>
        private static SaveLawConversionRequest Request => new SaveLawConversionRequest
        {
            Subject = "Overgangsrecht",
            Comment = "Komt te vervallen",
            FromSearchNumber = "BWBR0027431/5/5A",
            FromLabel = "Art. 5.5a Chw",
            FromLawName = "Crisis- en herstelwet",
            FromType = LawConversionType.Law,
            ToSearchNumber = "BWBR0027435/5",
            ToLabel = "Art. 5",
            ToLawName = "Omgevingswet",
            ToType = LawConversionType.Law,
            Id = 1
        };

        #endregion
    }
}