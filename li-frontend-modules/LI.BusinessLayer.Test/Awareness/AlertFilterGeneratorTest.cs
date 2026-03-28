using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert filter generator test class.
    /// </summary>
    [TestClass]
    public class AlertFilterGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertFilterGenerator _target;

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
            _target = new AlertFilterGenerator("LI")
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
        /// Scenario: Test the generate alert filter. 
        /// Expectation: simple xml string generated with excluded filter nofq and filter fq query.
        /// </summary>
        [TestMethod]
        public void GenerateAlertFilterTest()
        {
            //Arrange
            var filters = new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" };
            var excludedFilters = new List<string> { "IssuingInstitution_HF:0|000_Europese Parlement" };
            const string expectedResult = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|015_Europa|000_Internationaal]]></fq></query><query><nofq><![CDATA[IssuingInstitution_HF:0|000_Europese Parlement]]></nofq></query></filterqueries>";

            //Act
            var actual = _target.GenerateAlertFilter(filters, excludedFilters);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test the generate alert filter when no filter and excluded filter data. 
        /// Expectation: simple xml string generated without any record.
        /// </summary>
        [TestMethod]
        public void GenerateAlertFilterWithoutRecordTest()
        {
            //Arrange
            var filters = new List<string>();
            var excludedFilters = new List<string>();
            const string expectedResult = "<filterqueries />";

            //Act
            var actual = _target.GenerateAlertFilter(filters, excludedFilters);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test the generate alert filter when filter record exists. 
        /// Expectation: simple xml string generated with filter fq query.
        /// </summary>
        [TestMethod]
        public void GenerateAlertFilterWithFilterTest()
        {
            //Arrange
            var filters = new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal", "IssuingInstitution_HF:0|000_Europese Parlement" };
            var excludedFilters = new List<string>();
            const string expectedResult = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|015_Europa|000_Internationaal]]></fq></query><query><fq><![CDATA[IssuingInstitution_HF:0|000_Europese Parlement]]></fq></query></filterqueries>";

            //Act
            var actual = _target.GenerateAlertFilter(filters, excludedFilters);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test the generate alert filter when excluded filter record exists. 
        /// Expectation: simple xml string generated with excluded filter nofq query.
        /// </summary>
        [TestMethod]
        public void GenerateAlertFilterWithExcludedFilterTest()
        {
            //Arrange
            var filters = new List<string>();
            var excludedFilters = new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal", "IssuingInstitution_HF:0|000_Europese Parlement" };
            const string expectedResult = "<filterqueries><query><nofq><![CDATA[Jurisdiction_HF:1|015_Europa|000_Internationaal]]></nofq></query><query><nofq><![CDATA[IssuingInstitution_HF:0|000_Europese Parlement]]></nofq></query></filterqueries>";

            //Act
            var actual = _target.GenerateAlertFilter(filters, excludedFilters);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test the generate alert filter with customfilter. 
        /// Expectation: simple xml string generated of filter fq query without customfilter query.
        /// </summary>
        [TestMethod]
        public void GenerateAlertFilterWithCustomFilterTest()
        {
            //Arrange
            var filters = new List<string> { "CustomFilters:696$$697$$190", "Jurisdiction_HF:1|015_Europa|000_Internationaal" };
            const string expectedResult = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|015_Europa|000_Internationaal]]></fq></query></filterqueries>";

            //Act
            var actual = _target.GenerateAlertFilter(filters, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test the generate alert filter with only customfilter. 
        /// Expectation: simple xml string generated without any record.
        /// </summary>
        [TestMethod]
        public void GenerateAlertFilterWithOnlyCustomFilterTest()
        {
            //Arrange
            var filters = new List<string> { "CustomFilters:696$$697$$190" };
            const string expectedResult = "<filterqueries />";

            //Act
            var actual = _target.GenerateAlertFilter(filters, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test the generate alert filter with requested filter. 
        /// Expectation: simple xml string generated  filter fq query.
        /// </summary>
        [TestMethod]
        public void GenerateAlertFilterWithRequestedFilterTest()
        {
            //Arrange
            var filters = new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal", "IssuingInstitution_HF:0|000_Europese Parlement", "/*tag1,tag2*/Tags:210,201" };
            var excludedFilters = new List<string>();
            const string expectedResult = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|015_Europa|000_Internationaal]]></fq></query><query><fq><![CDATA[IssuingInstitution_HF:0|000_Europese Parlement]]></fq></query></filterqueries>";

            //Act
            var actual = _target.GenerateAlertFilter(filters, excludedFilters);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult, actual);
        }
        
        #endregion
    }
}
