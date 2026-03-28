using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Book contract management test class
    /// </summary>
    [TestClass]
    public class BookContractManagementTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookContractManagement _target;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock book access manager
        /// </summary>
        private Mock<IBookAccessManager> _mockBookAccessManager;

        /// <summary>
        /// The mock book collection access manager
        /// </summary>
        private Mock<IBookCollectionAccessManager> _mockBookCollectionAccessManager;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBookAccessManager = new Mock<IBookAccessManager>();
            _mockBookCollectionAccessManager = new Mock<IBookCollectionAccessManager>();
            InitializeTest();
            _target = new BookContractManagement(SubSiteCode.LegalIntelligence, _mockBookAccessManager.Object, _mockBookCollectionAccessManager.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object)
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
        /// Scenario: Test method to apply book contract.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyBookContractTest()
        {
            //Arrange
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBookAccessManager.Setup(x => x.ApplyBookAccess(It.IsAny<BatchJobRunData>())).Returns(ResponseStatus.Success);
            _mockBookCollectionAccessManager.Setup(x => x.ApplyLibraryBookCollectionAccess()).Returns(ResponseStatus.Success);
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyBookContract();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to check the service is active or not.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyBookContractServiceDeactivatedTest()
        {
            //Arrange
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyBookContract();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region Test Data


        #endregion
    }
}