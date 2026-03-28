using LI.BusinessLayer.Ftp;
using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Data.Repository.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Nps
{
	/// <summary>
	/// Nps feedback campaign report uploader test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
	[TestClass]
	public class NpsFeedbackCampaignReportUploaderTest : TestBase
	{

		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private INpsFeedbackCampaignReportUploader _target;

		/// <summary>
		/// The mock batch job provider
		/// </summary>
		private Mock<IBatchJobProvider> _mockBatchJobProvider;

		/// <summary>
		/// The mock SFTP uploader
		/// </summary>
		private Mock<ISftpUploader> _mockSftpUploader;

		/// <summary>
		/// The mock NPS feedback campaign data generator
		/// </summary>
		private Mock<INpsFeedbackCampaignReportGenerator> _mockNpsFeedbackCampaignDataGenerator;

		/// <summary>
		/// The mock NPS feedback campaign repository
		/// </summary>
		private Mock<INpsFeedbackCampaignRepository> _mockNpsFeedbackCampaignRepository;

		/// <summary>
		/// The mock file wrapper
		/// </summary>
		private Mock<IFileWrapper> _mockFileWrapper;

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
			_mockBatchJobProvider = new Mock<IBatchJobProvider>();
			_mockSftpUploader = new Mock<ISftpUploader>();
			_mockNpsFeedbackCampaignDataGenerator = new Mock<INpsFeedbackCampaignReportGenerator>();
			_mockNpsFeedbackCampaignRepository = new Mock<INpsFeedbackCampaignRepository>();
			_mockFileWrapper = new Mock<IFileWrapper>();
			_target = new NpsFeedbackCampaignReportUploader(subSiteCode, _mockBatchJobProvider.Object, _mockSftpUploader.Object, _mockNpsFeedbackCampaignDataGenerator.Object, _mockNpsFeedbackCampaignRepository.Object, _mockFileWrapper.Object)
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
		/// Scenario: Determines whether batch job service to upload nps feedback campaign data is active.
		/// Expectation: Result should be as expected.
		/// </summary>
		[TestMethod]
		public void IsBatchJobActiveTest()
		{
			//Arrange
			_mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

			//Act
			var actual = _target.IsBatchJobActive();

			//Assert
			Assert.AreEqual(true, actual);
		}

		/// <summary>
		/// Scenario:Test method to test Upload method.
		/// Expectation: Response should be Success.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void UploadTest()
		{
			//Arrange
			const string fromDate = "20201019";
			const string toDate = "20210107";
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.TempDirectoryBasePath, It.IsAny<string>(), It.IsAny<string>())).Returns("D:\\Temp");
			_mockNpsFeedbackCampaignRepository.Setup(x => x.GetNpsFeedbackCampaignDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(NpsFeedbackCampaignDetails);
			_mockNpsFeedbackCampaignDataGenerator.Setup(x => x.GenerateReport(It.IsAny<DataSet>())).Returns(@"D:\\Temp\\Nps\\LI_Nps.zip");
			_mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
			_mockFileWrapper.Setup(x => x.Delete(It.IsAny<string>())).Verifiable();
			_mockFileWrapper.Setup(x => x.WriteAllText(It.IsAny<string>(), It.IsAny<string>()));

			//Act
			var actual = _target.Upload(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockFileWrapper.Verify(x => x.Delete(It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario:Test method to test Upload method when data is not available.
		/// Expectation: Response should be Success.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void UploadTestWhenNoDataFound()
		{
			//Arrange
			const string fromDate = "20201019";
			const string toDate = "20210107";
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.TempDirectoryBasePath, It.IsAny<string>(), It.IsAny<string>())).Returns("D:\\Temp");
			_mockNpsFeedbackCampaignRepository.Setup(x => x.GetNpsFeedbackCampaignDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
			_mockNpsFeedbackCampaignDataGenerator.Setup(x => x.GenerateReport(It.IsAny<DataSet>())).Returns(@"D:\\Temp\\Nps\\LI_Nps.zip");
			_mockFileWrapper.Setup(x => x.WriteAllText(It.IsAny<string>(), It.IsAny<string>()));

			//Act
			var actual = _target.Upload(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.NoDataFound, actual);
		}

		/// <summary>
		/// Scenario:Test method to test Upload method when file doesn't exist.
		/// Expectation: Response should be Success.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void UploadWhenFileNotAvailableTest()
		{
			//Arrange
			const string fromDate = "20201019";
			const string toDate = "20210107";
			_mockNpsFeedbackCampaignRepository.Setup(x => x.GetNpsFeedbackCampaignDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(NpsFeedbackCampaignDetails);
			_mockSftpUploader.Setup(x => x.Upload(It.IsAny<string>())).Verifiable();
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.TempDirectoryBasePath, It.IsAny<string>(), It.IsAny<string>())).Returns(string.Empty);
			_mockNpsFeedbackCampaignDataGenerator.Setup(x => x.GenerateReport(It.IsAny<DataSet>())).Returns(string.Empty);
			_mockFileWrapper.Setup(x => x.WriteAllText(It.IsAny<string>(), It.IsAny<string>()));

			//Act
			var actual = _target.Upload(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.NotFound, actual);
		}

		/// <summary>
		/// Scenario: Test method to test Upload method when invalid end date is there.
		/// Expectation: Response status should be success.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		[TestMethod]
		public void UploadWhenInvalidEndDateTest()
		{
			//Arrange
			const string fromDate = "20201019";
			const string toDate = "2021";
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.TempDirectoryBasePath, It.IsAny<string>(), It.IsAny<string>())).Returns("D:\\Temp");
			_mockNpsFeedbackCampaignRepository.Setup(x => x.GetNpsFeedbackCampaignDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(NpsFeedbackCampaignDetails);
			_mockNpsFeedbackCampaignDataGenerator.Setup(x => x.GenerateReport(It.IsAny<DataSet>())).Returns(@"test");
			_mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Throws(new Exception());

			//Act
			var actual = _target.Upload(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.InvalidEndDate, actual);
		}

		/// <summary>
		/// Scenario: Test method to test Upload method when invalid start date is there.
		/// Expectation: Response status should be success.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		[TestMethod]
		public void UploadWhenInvalidStartDateTest()
		{
			//Arrange
			const string fromDate = "2019";
			const string toDate = "20210107";
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.TempDirectoryBasePath, It.IsAny<string>(), It.IsAny<string>())).Returns("D:\\Temp");
			_mockNpsFeedbackCampaignRepository.Setup(x => x.GetNpsFeedbackCampaignDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(NpsFeedbackCampaignDetails);
			_mockNpsFeedbackCampaignDataGenerator.Setup(x => x.GenerateReport(It.IsAny<DataSet>())).Returns(@"test");
			_mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Throws(new Exception());

			//Act
			var actual = _target.Upload(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.InvalidStartDate, actual);
		}

		#endregion

		#region Test Data

		/// <summary>
		/// Gets the dossier note detail.
		/// </summary>
		/// <value>
		/// The dossier note detail.
		/// </value>
		private static DataSet NpsFeedbackCampaignDetails
		{
			get
			{
				var npsFeedbackCampaignDetails = new DataSet { Locale = CultureInfo.InvariantCulture };
				var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add("TrackingId", typeof(string));
				dataTable.Columns.Add("CampaignDate", typeof(DateTime));
				dataTable.Columns.Add("Score", typeof(short));
				dataTable.Columns.Add("Comment", typeof(string));
				dataTable.Columns.Add("CustomerSegment", typeof(string));
				dataTable.Columns.Add("CustomerSubsegment", typeof(string));
				dataTable.Columns.Add("CustomerName", typeof(string));
				dataTable.Columns.Add("Country", typeof(string));
				dataTable.Columns.Add("CampaignName", typeof(string));
				dataTable.Columns.Add("AllowContactToUser", typeof(bool));

				var row = dataTable.NewRow();
				row["TrackingId"] = "Ggh567uddd";
				row["CampaignDate"] = new DateTime(2018, 06, 05);
				row["Score"] = 9;
				row["Comment"] = "It is good";
				row["CustomerSegment"] = "Legal";
				row["CustomerSubsegment"] = "Reprorights";
				row["CustomerName"] = "Legal Intelligence";
				row["Country"] = "US";
				row["CampaignName"] = "NPS";
				row["AllowContactToUser"] = true;
				dataTable.Rows.Add(row);

				row = dataTable.NewRow();
				row["TrackingId"] = "Ggh567uddd";
				row["CampaignDate"] = new DateTime(2019, 06, 05);
				row["Score"] = 6;
				row["Comment"] = "Could be better";
				row["CustomerSegment"] = "Legal";
				row["CustomerSubsegment"] = "Reprorights";
				row["CustomerName"] = "Legal Intelligence";
				row["Country"] = "US";
				row["CampaignName"] = "NPS";
				row["AllowContactToUser"] = true;
				dataTable.Rows.Add(row);
				npsFeedbackCampaignDetails.Tables.Add(dataTable);
				return npsFeedbackCampaignDetails;
			}
		}

		#endregion

	}
}
