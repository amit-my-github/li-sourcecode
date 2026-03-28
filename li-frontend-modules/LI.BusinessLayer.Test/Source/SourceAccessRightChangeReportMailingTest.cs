using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Source access right change report mailing test class.
    /// </summary>
    [TestClass]
    public class SourceAccessRightChangeReportMailingTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceAccessRightChangeReportMailing _target;

        /// <summary>
        /// The mock source access right change processor
        /// </summary>
        private Mock<ISourceAccessRightChangeProcessor> _mockSourceAccessRightChangeProcessor;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSourceAccessRightChangeProcessor = new Mock<ISourceAccessRightChangeProcessor>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _target = new SourceAccessRightChangeReportMailing(SubSiteCode.LegalIntelligence, _mockCompanyRepository.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object)
            {
                SourceAccessRightChangeProcessor = _mockSourceAccessRightChangeProcessor.Object,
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
        /// Scenario: Test method to perform user-wise process on source access rights change data.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyIdsForSendSourceAccessRightsChangeReport()).Returns(CompanyIds);
            _mockSourceAccessRightChangeProcessor.Setup(x => x.ProcessSourceAccessRightChange(It.IsAny<int>()));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Process();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to perform user-wise process on source access rights change data with no found user data.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessWithNoUserDataTest()
        {
            //Arrange
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyIdsForSendSourceAccessRightsChangeReport()).Returns((ICollection<int>)null);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Process();

            //Assert
            Assert.IsNotNull(actual);
            _mockSourceAccessRightChangeProcessor.Verify(x => x.ProcessSourceAccessRightChange(It.IsAny<int>()), Times.Never);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Method for verifying an exception handling.  
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ExceptionHandlingTest()
        {
            //Arrange
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            var innerException = new Exception("Test");
            _mockCompanyRepository.Setup(x => x.GetCompanyIdsForSendSourceAccessRightsChangeReport()).Throws(new Exception("", innerException));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Process();

            //Assert
            Assert.IsNotNull(actual);
            _mockSourceAccessRightChangeProcessor.Verify(x => x.ProcessSourceAccessRightChange(It.IsAny<int>()), Times.Never);
            Assert.AreEqual(ResponseStatus.Failure, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to perform user-wise process on source access rights change data when batch job is not active.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessForBatchJobNotActiveTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Process();

            //Assert
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
            _mockCompanyRepository.Verify(x => x.GetCompanyIdsForSendSourceAccessRightsChangeReport(), Times.Never);
            _mockSourceAccessRightChangeProcessor.Verify(x => x.ProcessSourceAccessRightChange(It.IsAny<int>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to perform user-wise process on source access rights change data with no cc email exist test.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessWithNoCcEmailExistTest()
        {
            //Arrange
            var batchJobDetails = BatchJobDetails;
            batchJobDetails.CcRecipients = string.Empty;
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyIdsForSendSourceAccessRightsChangeReport()).Returns(CompanyIds);
            _mockSourceAccessRightChangeProcessor.Setup(x => x.ProcessSourceAccessRightChange(It.IsAny<int>()));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Process();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to throw exception while perform user-wise process on source access rights change data.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ProcessExceptionHandlingTest()
        {
            //Arrange
            var exception = new Exception();
            var extraMessage = string.Format(CultureInfo.InvariantCulture, "Error while processing source access rights change for companyid: {0}.", 1) + Environment.NewLine;
            exception.Data.Add("SourceAccessRights", extraMessage);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyIdsForSendSourceAccessRightsChangeReport()).Returns(CompanyIds);
            _mockSourceAccessRightChangeProcessor.Setup(x => x.ProcessSourceAccessRightChange(It.IsAny<int>())).Throws(exception);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Process();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public static ICollection<int> CompanyIds => new Collection<int>
        {
            1,
            2
        };

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <value>
        /// The batch job details.
        /// </value>
        private static BatchJob BatchJobDetails => new BatchJob
        {
            Id = 1,
            JobCode = BatchJobCodes.SourceAccessRightsChangeReportService,
            Description = "Source access rights change report.",
            CcRecipients = "abc@gmail.comx"
        };
        #endregion

    }
}
