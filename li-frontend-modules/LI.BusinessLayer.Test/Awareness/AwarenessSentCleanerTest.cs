using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Awareness sent cleaner test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AwarenessSentCleanerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAwarenessSentCleaner _target;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;
             
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the text.
        /// </summary>
        /// <value>
        /// The content of the text.
        /// </value>
        public TextContent TextContent { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _target = new AwarenessSentCleaner(SubSiteCode.LegalIntelligence, _mockAwarenessSentRepository.Object);
        }

        /// <summary>
        ///  Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Test methods

        /// <summary>
        /// Scenario: Test "CleanUpRecord" method  when request is valid.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void MoveAndCleanTest()
        {
            //Arrange
            _mockAwarenessSentRepository.Setup(x => x.CleanUpRecord(It.IsAny<DateTime>())).Verifiable();

            //Act
            _target.CleanUpRecord(CleanupTillDateTime);

            //Assert
            _mockAwarenessSentRepository.Verify(x => x.CleanUpRecord(It.IsAny<DateTime>()), Times.Once);
        }

        #endregion

        #region Test data
        
        /// <summary>
        /// Gets the cleanup till date time.
        /// </summary>
        /// <value>
        /// The cleanup till date time.
        /// </value>
        private static DateTime CleanupTillDateTime => DateTime.Today.AddYears(-1);

        #endregion

    }
}
