using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.WoltersKluwerCollections;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
	/// <summary>
	/// Export wolters kluwer collections report event processor test class
	/// </summary>
	[TestClass]
	public class ExportWoltersKluwerCollectionsReportEventProcessorTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private ExportWoltersKluwerCollectionsReportEventProcessor _target;

		/// <summary>
		/// The mock wolters kluwer collections report sender
		/// </summary>
		private Mock<IWoltersKluwerCollectionsReportSender> _mockWoltersKluwerCollectionsReportSender;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the test context.
		/// </summary>
		/// <value>
		/// The test context.
		/// </value>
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
			_mockWoltersKluwerCollectionsReportSender = new Mock<IWoltersKluwerCollectionsReportSender>();
			_target = new ExportWoltersKluwerCollectionsReportEventProcessor("LI", _mockWoltersKluwerCollectionsReportSender.Object)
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
		/// Scenario: Test method for verifying nullable. 
		/// Expectation: Result should not be null and response as expected.
		///</summary>
		[TestMethod]
		public void ProcessNullTest()
		{
			//Act
			_target.Process(null);

			//Assert
			_mockWoltersKluwerCollectionsReportSender.Verify(x => x.Send(It.IsAny<WoltersKluwerCollectionsReportRequest>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method for process to send wolters kluwer collections report.
		/// Expectation: Result should be match with expected result. 
		/// </summary>
		[TestMethod]
		public void ProcessToSendWoltersKluwerCollectionsReportTest()
		{
			//Arrange
			_mockWoltersKluwerCollectionsReportSender.Setup(x => x.Send(It.IsAny<WoltersKluwerCollectionsReportRequest>())).Verifiable();

			//Act
			_target.Process(ExportWoltersKluwerCollectionsReportEvent);

			//Assert
			_mockWoltersKluwerCollectionsReportSender.Verify(x => x.Send(It.IsAny<WoltersKluwerCollectionsReportRequest>()), Times.Once);
		}

		#endregion

		#region TestData

		/// <summary>
		/// Gets the export wolters kluwer collections report event.
		/// </summary>
		/// <value>
		/// The export wolters kluwer collections report event.
		/// </value>
		private static ExportWoltersKluwerCollectionsReportEvent ExportWoltersKluwerCollectionsReportEvent =>
			new ExportWoltersKluwerCollectionsReportEvent
			{
				PublicationTitleId = 1,
				SubSiteId = 1,
			};

		#endregion
	}
}
