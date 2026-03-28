using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Test.Settings
{
	/// <summary>
	/// Batch job report uploader test class.
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class BatchJobReportUploaderTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private IBatchJobReportUploader _target;

		/// <summary>
		/// The mock web dav request handler
		/// </summary>
		private Mock<IWebDavRequestHandler> _mockWebDavRequestHandler;

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Initialize the test.
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockWebDavRequestHandler = new Mock<IWebDavRequestHandler>();
			_target = new BatchJobReportUploader(SubSiteCode.LegalIntelligence, _mockWebDavRequestHandler.Object)
			{
				UiCultureCode = CultureCode.DutchNetherlands
			};
		}

		/// <summary>
		/// Clean up the test.
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Scenario: Test method to test upload method.
		/// Expectation: Result should be match with expectation.
		/// </summary>
		[TestMethod]
		public void UploadTest()
		{
			//Arrange
			var webDavUploadFileResponse = Task<bool>.Factory.StartNew(() => true);
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudWebDavBasePathForBatchJobReport, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/dav/files/li_fe_batch/BATCH_JOB_REPORT/DEV");
			_mockWebDavRequestHandler.Setup(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>())).Returns(webDavUploadFileResponse);
			_mockWebDavRequestHandler.Setup(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavUploadFileResponse);

			//Act
			_target.Upload(BatchJobReportDetails);

			//Assert
			_mockWebDavRequestHandler.Verify(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test upload method when it throws exception .
		/// Expectation: Result should be match with expectation.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(AggregateException))]
		public void UploadThrowsExceptionTest()
		{
			//Arrange
			var webDavUploadFileResponse = Task<bool>.Factory.StartNew(() => true);
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudWebDavBasePathForBatchJobReport, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/dav/files/li_fe_batch/BATCH_JOB_REPORT/DEV");
			_mockWebDavRequestHandler.Setup(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavUploadFileResponse);
			_mockWebDavRequestHandler.Setup(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>())).Throws(new AggregateException());

			//Act
			_target.Upload(BatchJobReportDetails);
		}

		#endregion

		#region Test Data  

		/// <summary>
		/// Gets the batch job run details.
		/// </summary>
		/// <value>
		/// The batch job run details.
		/// </value>
		private static BatchJobReportDetails BatchJobReportDetails =>
			new BatchJobReportDetails
			{
				BatchJobCode = BatchJobCodes.ActiveUserAccountsService,
				ReportData = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw=="),
				FileName = "activate.txt"
			};

		#endregion

	}
}