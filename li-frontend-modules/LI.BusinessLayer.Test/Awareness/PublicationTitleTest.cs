using LI.BusinessLayer.Awareness.SourceSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Publication title test class
    /// </summary>
    [TestClass]
    public class PublicationTitleTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        /// <summary>
        /// The _target
        /// </summary>
        private IPublicationTitle _target;

        /// <summary>
        /// The mock publiation titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPubliationTitlesRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockPubliationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _target = new PublicationTitle("LI", _mockPubliationTitlesRepository.Object)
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
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Method for verifying the retreval of publication titles. 
        /// Expectation: Publication title from database should be return. 
        ///</summary>
        [TestMethod]
        public void GetPublicationTitlesTest()
        {
            //Act
            _mockPubliationTitlesRepository.Setup(x => x.GetPublications()).Returns(Common.TestData.PublicationTitles);
            var actual = _target.GetPublicationTitles();

            //Assert
            Assert.AreEqual("NJ", actual.ElementAt(0).Displaycode);
            Assert.AreEqual("IER", actual.ElementAt(1).Displaycode);
            Assert.AreEqual(4, actual.Count);
            
        }

        #endregion
    }
}