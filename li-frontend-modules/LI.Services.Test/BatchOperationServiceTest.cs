using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Services.DataContracts;
using LI.Services.Implementation;
using LI.Services.ServiceContracts;
using LI.Services.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Web;
using ActivatedUser = LI.Services.DataContracts.ActivatedUser;

namespace LI.Services.Test
{
	/// <summary>
	/// Batch operation service test class
	/// </summary>
	[TestClass]
	public class BatchOperationServiceTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The mock batch operation manager
		/// </summary>
		private Mock<IBatchOperationManager> _mockBatchOperationManager;

		/// <summary>
		/// The target
		/// </summary>
		private IBatchOperationService _target;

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
			_mockBatchOperationManager = new Mock<IBatchOperationManager>();
			_target = new BatchOperationService(_mockBatchOperationManager.Object);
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

		#region Test methods

		/// <summary>
		/// Scenario: Method for verifying book purchased report to publisher.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void SendPurchasedBookReportTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.SendPurchasedBookReport(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.SendPurchasedBookReport(0, 0);

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Method for verifying book purchased report to publisher.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void CleanupCompaniesTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.CleanupCompanies(CleanupMode.Process)).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.CleanupCompanies(CleanupMode.Process);

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Method for handling exception occur during execution.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupCompaniesExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupCompanies(CleanupMode.Process)).Throws<Exception>();

			//Act
			_target.CleanupCompanies(CleanupMode.Process);
		}

		/// <summary>
		/// Scenario: Method for handling exception occur during execution.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendPurchasedBookReport(It.IsAny<int>(), It.IsAny<int>())).Throws<Exception>();

			//Act
			_target.SendPurchasedBookReport(0, 0);
		}

		/// <summary>
		/// Scenario: Method for handling exception occur during execution.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void FaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendPurchasedBookReport(It.IsAny<int>(), It.IsAny<int>())).Throws(new FaultException<ApplicationFault>(null, "hello"));

			//Act
			_target.SendPurchasedBookReport(0, 0);
		}

		/// <summary>
		/// Scenario: Method for handling exception occur during execution.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void FaultExceptionCleanupHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupCompanies(CleanupMode.Process)).Throws(new FaultException<ApplicationFault>(null, "hello"));

			//Act
			_target.CleanupCompanies(CleanupMode.Process);
		}

		/// <summary>
		/// Scenario: Cleanups the logs.
		/// Expectation: Should cleanup logs without any exception.
		/// </summary>
		[TestMethod]
		public void CleanupLogsTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupLogs()).Returns(ResponseStatus.Success);

			//Act
			var actualStatus = _target.CleanupLogs();

			//Assert
			Assert.IsNotNull(actualStatus);
			Assert.AreEqual(ResponseStatus.Success, actualStatus);
			_mockBatchOperationManager.Verify(x => x.CleanupLogs(), Times.Once);
		}

		/// <summary>
		/// Scenario: Cleanups the logs with application fault exception handling.
		/// Expectation: Should throw FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupLogsWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupLogs()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.CleanupLogs();
		}

		/// <summary>
		/// Scenario: Cleanups the logs with exception handling.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupLogsWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupLogs()).Throws<Exception>();

			//Act
			_target.CleanupLogs();
		}

		/// <summary>
		/// Scenario: Method for applying book contract.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void ApplyBookContractTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.ApplyBookContract()).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.ApplyBookContract();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Apply book contract with application fault exception handling.
		/// Expectation: Should throw FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ApplyBookContractWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ApplyBookContract()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.ApplyBookContract();
		}

		/// <summary>
		/// Scenario: Apply book contract with exception handling.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ApplyBookContractWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ApplyBookContract()).Throws<Exception>();

			//Act
			_target.ApplyBookContract();
		}

		/// <summary>
		/// Scenario: Test "ApplyPublisherContract" Method for applying publisher contract.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void ApplyPublisherContractTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.ApplyPublisherContract()).Returns(expectedStatus);

			//Act
			var actual = _target.ApplyPublisherContract();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Test "ApplyPublisherContract" Method Apply publisher contract with application fault exception handling.
		/// Expectation: Should throw FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ApplyPublisherContractWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ApplyPublisherContract()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.ApplyPublisherContract();
		}

		/// <summary>
		/// Scenario: Test "ApplyPublisherContract" Method Apply publisher contract with exception handling.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ApplyPublisherContractWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ApplyPublisherContract()).Throws<Exception>();

			//Act
			_target.ApplyPublisherContract();
		}

		/// <summary>
		/// Scenario: Test "DeactivateUserAccounts" Method Deactivate the user accounts.
		/// Expectation: Deactivates the user account.
		/// </summary>
		[TestMethod]
		public void DeactivateUserAccountsTest()
		{
			//Arrange
			var expected = DeactivatedUserAccountData();
			_mockBatchOperationManager.Setup(x => x.DeactivateUserAccounts()).Returns(DeactivatedUserAccountData());

			//Act
			var actual = _target.DeactivateUserAccounts();

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.DeactivatedUsers.Count > 0);
			Assert.AreEqual(expected.DeactivatedUsers.Count, actual.DeactivatedUsers.Count);
		}

		/// <summary>
		/// Scenario: Test "DeactivateUserAccounts" Method Deactivate User Accounts with application fault exception handling.
		/// Expectation: Should throw FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void DeactivateUserAccountsWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.DeactivateUserAccounts()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.DeactivateUserAccounts();
		}

		/// <summary>
		/// Scenario: Test "DeactivateUserAccounts" Method Deactivate User Accounts with exception handling.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void DeactivateUserAccountsWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.DeactivateUserAccounts()).Throws<Exception>();

			//Act
			_target.DeactivateUserAccounts();
		}

		/// <summary>
		/// Scenario: Method for verifying book purchased report to publisher.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void ActivateUserAccountsTest()
		{
			//Arrange
			var expected = ActivateUserData();
			_mockBatchOperationManager.Setup(x => x.ActivateUserAccounts()).Returns(expected);

			//Act
			var actual = _target.ActivateUserAccounts();

			//Assert
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Activate user accounts with exception handling.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ActivateUserAccountsWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ActivateUserAccounts()).Throws<Exception>();

			//Act
			_target.ActivateUserAccounts();
		}

		/// <summary>
		/// Scenario: Test Activate user accounts with application fault exception handling.
		/// Expectation: Should throw FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ActivateUserAccountsWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ActivateUserAccounts()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.ActivateUserAccounts();
		}

		/// <summary>
		/// Scenario: Method for verifying book purchased report to publisher.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void GetPilotUserMailingResponseTest()
		{
			//Arrange
			var pilotUserMailingResponse = PilotUserMailingResponse();
			_mockBatchOperationManager.Setup(x => x.GetPilotUserMailingResponse()).Returns(pilotUserMailingResponse);

			//Act
			var actual = _target.PilotUserMailing();

			//Assert
			Assert.AreEqual(ResponseStatus.Success, actual.Status);
			Assert.AreEqual(1, actual.SuccessCount);
			Assert.AreEqual(0, actual.FailureCount);
		}

		/// <summary>
		/// Scenario: Activate user accounts with exception handling.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void GetPilotUserMailingResponseWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.GetPilotUserMailingResponse()).Throws<Exception>();

			//Act
			_target.PilotUserMailing();
		}

		/// <summary>
		/// Scenario: Test Activate user accounts with application fault exception handling.
		/// Expectation: Should throw FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void GetPilotUserMailingResponseWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.GetPilotUserMailingResponse()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.PilotUserMailing();
		}

		/// <summary>
		/// Scenario: Tests for deactivated knowhow customers
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void DeactivateKnowhowCustomersTest()
		{
			//Arrange
			var expected = DeactivateKnowhowCustomersData();
			_mockBatchOperationManager.Setup(x => x.DeactivateKnowhowCustomers()).Returns(expected);

			//Act
			var actual = _target.DeactivateKnowhow();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test "DeactivateKnowhowCustomers" Method for Deactivating Knowhow with application fault exception handling.
		/// Expectation: Should throw FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void DeactivateKnowhowCustomersWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.DeactivateKnowhowCustomers()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.DeactivateKnowhow();
		}

		/// <summary>
		/// Scenario: Test "DeactivateKnowhowCustomers"Method for Deactivating Knowhow with exception handling test.
		/// Expectation: Should throw Exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void DeactivateKnowhowCustomersWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.DeactivateKnowhowCustomers()).Throws<Exception>();

			//Act
			_target.DeactivateKnowhow();
		}

		/// <summary>
		/// Scenario: Tests the pilot customer expiry report
		/// Expectation: Should respond the status of success
		/// </summary>
		[TestMethod]
		public void PilotCustomerExpiryReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			const int days = 6;
			_mockBatchOperationManager.Setup(x => x.PilotCustomerExpiryReport(It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.PilotCustomerExpiryReport(days);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Tests the Pilot customer expiry report with exception handling test.
		/// Expectation:Should throw the Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void PilotCustomerExpiryReportWithExceptionHandlingTest()
		{
			//Arrange
			const int days = 6;
			_mockBatchOperationManager.Setup(x => x.PilotCustomerExpiryReport(It.IsAny<int>())).Throws<Exception>();

			//Act
			_target.PilotCustomerExpiryReport(days);
		}

		/// <summary>
		/// Scenario: Test the pilot customer expiry report with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void PilotCustomerExpiryReportWithFaultExceptionHandlingTest()
		{
			//Arrange
			const int days = 6;
			_mockBatchOperationManager.Setup(x => x.PilotCustomerExpiryReport(It.IsAny<int>())).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.PilotCustomerExpiryReport(days);
		}

		/// <summary>
		/// Scenario: Tests the Customer expiry report
		/// Expectation: Should respond the status of success
		/// </summary>
		[TestMethod]
		public void CustomerExpiryReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			const int days = 7;
			_mockBatchOperationManager.Setup(x => x.CustomerExpiryReport(It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.CustomerExpiryReport(days);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Tests the Customer expiry report with exception handling test.
		/// Expectation:Should throw the Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CustomerExpiryReportWithExceptionHandlingTest()
		{
			//Arrange
			const int days = 7;
			_mockBatchOperationManager.Setup(x => x.CustomerExpiryReport(It.IsAny<int>())).Throws<Exception>();

			//Act
			_target.CustomerExpiryReport(days);
		}

		/// <summary>
		/// Scenario: Test the Customer expiry report with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CustomerExpiryReportWithFaultExceptionHandlingTest()
		{
			//Arrange
			const int days = 7;
			_mockBatchOperationManager.Setup(x => x.CustomerExpiryReport(It.IsAny<int>())).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.CustomerExpiryReport(days);
		}

		/// <summary>
		/// Scenario: Tests the Source Access Rights Change Report
		/// Expectation: Should respond the status of success
		/// </summary>
		[TestMethod]
		public void SourceAccessRightsChangeReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.SourceAccessRightsChangeReport()).Returns(expected);

			//Act
			var actual = _target.SourceAccessRightsChangeReport();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Tests the Source Access Rights Change Report with exception handling test.
		/// Expectation:Should throw the Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SourceAccessRightsChangeReportWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SourceAccessRightsChangeReport()).Throws<Exception>();

			//Act
			_target.SourceAccessRightsChangeReport();
		}

		/// <summary>
		/// Scenario: Test the Source Access Rights Change Report with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SourceAccessRightsChangeReportWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SourceAccessRightsChangeReport()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.SourceAccessRightsChangeReport();
		}

		/// <summary>
		/// Scenario: Method is verifying the FindLibraryBookMismatch service call.
		/// Expectation: Expected result should be successful.
		/// </summary>
		[TestMethod]
		public void FindLibraryBookDataMismatchTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.FindLibraryBookDataMismatch()).Returns(expected);

			//Act
			var actual = _target.FindLibraryBookDataMismatch();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Method is verifying the system exception handling of
		/// FindLibraryBookMismatch service call.
		/// Expectation: Exception should be handled properly.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void FindLibraryBookDataMismatchExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.FindLibraryBookDataMismatch()).Throws<Exception>();

			//Act
			_target.FindLibraryBookDataMismatch();
		}

		/// <summary>
		/// Scenario: Method is verifying the application fault exception handling of
		/// FindLibraryBookMismatch service call.
		/// Expectation: Exception should be handled properly.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void FindLibraryBookDataMismatchApplicationFaultTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.FindLibraryBookDataMismatch()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.FindLibraryBookDataMismatch();
		}

		/// <summary>
		/// Scenario: Tests Update the document ids method.
		/// Expectation: Should Update the document ids
		/// </summary>
		[TestMethod]
		public void UpdateDocumentIdsTest()
		{
			//Arrange
			var request = new DocumentIdUpdateRequest
			{
				DocumentIdMappings =
				{
					new DocumentIdMapping
					{
						NewId = "123",
						OldId = "456"
					}
				}
			};
			_mockBatchOperationManager.Setup(x => x.UpdateDocumentIds(It.IsAny<DocumentIdUpdateRequest>())).Verifiable();

			//Act
			_target.UpdateDocumentIds(request);

			//Assert
			_mockBatchOperationManager.Verify(x => x.UpdateDocumentIds(It.IsAny<DocumentIdUpdateRequest>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Tests the Update Document Ids with exception handling test.
		/// Expectation:Should throw the Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(WebFaultException<ApplicationFault>))]
		public void UpdateDocumentIdsWithExceptionHandlingTest()
		{
			//Arrange
			var request = new DocumentIdUpdateRequest
			{
				DocumentIdMappings =
				{
					new DocumentIdMapping
					{
						NewId = "123",
						OldId = "456"
					}
				}
			};
			_mockBatchOperationManager.Setup(x => x.UpdateDocumentIds(It.IsAny<DocumentIdUpdateRequest>())).Throws<Exception>();

			//Act
			_target.UpdateDocumentIds(request);
		}

		/// <summary>
		/// Scenario: Test the Update Document Ids with fault exception handling test.
		/// Expectation: Should throw the WebFaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(WebFaultException<ApplicationFault>))]
		public void UpdateDocumentIdsWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UpdateDocumentIds(It.IsAny<DocumentIdUpdateRequest>())).Throws(new WebFaultException<ApplicationFault>(null, HttpStatusCode.BadRequest));

			//Act
			_target.UpdateDocumentIds(null);
		}

		/// <summary>
		/// Scenario: Tests the wolters kluwer access-rights deviation report with default mode
		/// Expectation: Should respond the status of success
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
		[TestMethod]
		public void WoltersKluwerAccessRightsDeviationDefaultMode()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.WoltersKluwerAccessRightsDeviation(null, "readonly")).Returns(expected);

			//Act
			var actual = _target.WoltersKluwerAccessRightsDeviation();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Tests the wolters kluwer access-rights deviation report
		/// Expectation: Should respond the status of success
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
		[TestMethod]
		public void WoltersKluwerAccessRightsDeviation()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.WoltersKluwerAccessRightsDeviation(null, "readonly")).Returns(expected);

			//Act
			var actual = _target.WoltersKluwerAccessRightsDeviation(0, "readonly");

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Tests the wolters kluwer access-rights deviation report with exception handling test.
		/// Expectation:Should throw the Exception
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void WoltersKluwerAccessRightsDeviationWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.WoltersKluwerAccessRightsDeviation(null, "readonly")).Throws<Exception>();

			//Act
			_target.WoltersKluwerAccessRightsDeviation(0, "readonly");
		}

		/// <summary>
		/// Scenario: Test the wolters kluwer access-rights deviation report with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void WoltersKluwerAccessRightsDeviationWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.WoltersKluwerAccessRightsDeviation(null, "readonly")).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.WoltersKluwerAccessRightsDeviation(0, "readonly");
		}

		/// <summary>
		/// Scenario: Test method to test Sdu publication titles information report.
		/// Expectation: Should respond the status of success.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
		[TestMethod]
		public void SduPublicationTitlesInformationReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.SDUPublicationTitlesInformationReport()).Returns(expected);

			//Act
			var actual = _target.SDUPublicationTitlesInformationReport();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test Sdu publication titles information report with exception handling test.
		/// Expectation:Should throw the Exception.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SduPublicationTitlesInformationReportWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SDUPublicationTitlesInformationReport()).Throws<Exception>();

			//Act
			_target.SDUPublicationTitlesInformationReport();
		}

		/// <summary>
		/// Scenario: Test method to test Sdu publication titles information report with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SduPublicationTitlesInformationReportWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SDUPublicationTitlesInformationReport()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.SDUPublicationTitlesInformationReport();
		}

		/// <summary>
		/// Scenario: Test method to process dossier note.
		/// Expectation: Should respond the status of success.
		/// </summary>
		[TestMethod]

		public void ProcessDossierNoteTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.ProcessDossierNote()).Returns(expected);

			//Act
			var actual = _target.ProcessDossierNote();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to process dossier note with exception handling test.
		/// Expectation:Should throw the Exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ProcessDossierNoteWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ProcessDossierNote()).Throws<Exception>();

			//Act
			_target.ProcessDossierNote();
		}

		/// <summary>
		/// Scenario: Test method to process dossier note with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ProcessDossierNoteWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ProcessDossierNote()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.ProcessDossierNote();
		}

		/// <summary>
		/// Scenario: Test method to test UploadAcademicBookshopMetadata method.
		/// Expectation: Should respond the status of success.
		/// </summary>
		[TestMethod]
		public void UploadAcademicBookshopMetadataTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.UploadAcademicBookshopMetadata()).Returns(expected);

			//Act
			var actual = _target.UploadAcademicBookshopMetadata();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test UploadAcademicBookshopMetadata method with exception handling test.
		/// Expectation:Should throw the Exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UploadAcademicBookshopMetadataWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UploadAcademicBookshopMetadata()).Throws<Exception>();

			//Act
			_target.UploadAcademicBookshopMetadata();
		}

		/// <summary>
		/// Scenario: Test method to test SUploadAcademicBookshopMetadata method with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UploadAcademicBookshopMetadataWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UploadAcademicBookshopMetadata()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.UploadAcademicBookshopMetadata();
		}

		/// <summary>
		/// Scenario: Test "CleanupArchiveDossiers" Method for clean-up the archive dossiers.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void CleanupArchiveDossiersTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.CleanupArchiveDossiers()).Returns(expectedStatus);

			//Act
			var actual = _target.CleanupArchiveDossiers();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Test "CleanupArchiveDossiers" Method clean-up the archive dossiers with application fault exception handling.
		/// Expectation: Should throw FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupArchiveDossiersWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupArchiveDossiers()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.CleanupArchiveDossiers();
		}

		/// <summary>
		/// Scenario: Test "CleanupArchiveDossiers" Method clean-up the archive dossiers with exception handling.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupArchiveDossiersWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupArchiveDossiers()).Throws<Exception>();

			//Act
			_target.CleanupArchiveDossiers();
		}

		/// <summary>
		/// Scenario: Test method to test Upload Nps Results method.
		/// Expectation: Should respond the status of success.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void UploadNpsResultsTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			var fromDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2015, 04, 18, 14, 17, 04, DateTimeKind.Unspecified));
			var toDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2017, 04, 20, 14, 17, 04, DateTimeKind.Unspecified));
			_mockBatchOperationManager.Setup(x => x.UploadNpsFeedbackCampaignData(It.IsAny<string>(), It.IsAny<string>())).Returns(expected);

			//Act
			var actual = _target.UploadNPSResults(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test Upload Nps Results method with exception handling test.
		/// Expectation:Should throw the Exception.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UploadNpsResultsWithExceptionHandlingTest()
		{
			//Arrange
			var fromDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2015, 04, 18, 14, 17, 04, DateTimeKind.Unspecified));
			var toDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2017, 04, 20, 14, 17, 04, DateTimeKind.Unspecified));
			_mockBatchOperationManager.Setup(x => x.UploadNpsFeedbackCampaignData(It.IsAny<string>(), It.IsAny<string>())).Throws<Exception>();

			//Act
			_target.UploadNPSResults(fromDate, toDate);
		}

		/// <summary>
		/// Scenario: Test method to test Upload Nps Results method with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UploadNpsResultsWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UploadNpsFeedbackCampaignData(It.IsAny<string>(), It.IsAny<string>())).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.UploadNPSResults(string.Empty, string.Empty);
		}

		/// <summary>
		/// Scenario: Test method to update bookshop order status when no bookshop ids supplied.
		/// Expectation: Result should match with expectations.
		/// </summary>
		[TestMethod]
		public void UpdateBookshopOrderStatusWithoutAnyParameterTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UpdateBookshopOrderStatus(It.IsAny<string>())).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.UpdateBookshopOrderStatus(null);

			//Arrange
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
		}

		/// <summary>
		/// Scenario: Test method to update bookshop order status
		/// Expectation: Should throw the Exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UpdateBookshopOrderStatusWhenErrorOccurAtServerSideTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UpdateBookshopOrderStatus(It.IsAny<string>())).Throws<Exception>();

			//Act
			_target.UpdateBookshopOrderStatus(null);
		}

		/// <summary>
		/// Scenario: Test method to update bookshop order status
		/// Expectation: Should throw the Exception.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "FormatException")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UpdateBookshopOrderStatusWhenInvalidParametersSetTest()
		{
			//Arrange
			const string invalidParameterValue = "1,2,2,x";
			_mockBatchOperationManager.Setup(x => x.UpdateBookshopOrderStatus(It.IsAny<string>())).Throws(new FormatException("System.FormatException: 'Input string was not in a correct format."));

			//Act
			_target.UpdateBookshopOrderStatus(invalidParameterValue);
		}

		/// <summary>
		/// Scenario: Test method to update bookshop order status when service provider throw error.
		/// Expectation: Result should match with expectations.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UpdateBookshopOrderStatusWhenServiceProviderThrowErrorTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UpdateBookshopOrderStatus(It.IsAny<string>())).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.UpdateBookshopOrderStatus("1,2");
		}

		/// <summary>
		/// Scenario: Test method to test SendAcademicBookPurchasedReport method.
		/// Expectation: Should respond the status of success.
		/// </summary>
		[TestMethod]
		public void SendAcademicBookPurchasedReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.SendAcademicBookPurchasedReport(It.IsAny<int>(), It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.SendAcademicBookPurchasedReport(0, 0);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test SendAcademicBookPurchasedReport method with exception handling test.
		/// Expectation: Should throw the Exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SendAcademicBookPurchasedReportWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendAcademicBookPurchasedReport(It.IsAny<int>(), It.IsAny<int>())).Throws<Exception>();

			//Act
			_target.SendAcademicBookPurchasedReport(0, 0);
		}

		/// <summary>
		/// Scenario: Test method to test SendAcademicBookPurchasedReport method with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SendAcademicBookPurchasedReportWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendAcademicBookPurchasedReport(It.IsAny<int>(), It.IsAny<int>())).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.SendAcademicBookPurchasedReport(0, 0);
		}

		/// <summary>
		/// Scenario: Test method to test SendInternalAcademicBookPurchasedReport method.
		/// Expectation: Should respond the status of success.
		/// </summary>
		[TestMethod]
		public void SendInternalAcademicBookPurchasedReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.SendInternalAcademicBookPurchasedReport(It.IsAny<int>(), It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.SendInternalAcademicBookPurchasedReport(0, 0);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test SendInternalAcademicBookPurchasedReport method with exception handling test.
		/// Expectation: Should throw the Exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SendInternalAcademicBookPurchasedReportWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendInternalAcademicBookPurchasedReport(It.IsAny<int>(), It.IsAny<int>())).Throws<Exception>();

			//Act
			_target.SendInternalAcademicBookPurchasedReport(0, 0);
		}

		/// <summary>
		/// Scenario: Test method to test SendInternalAcademicBookPurchasedReport method with fault exception handling test.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SendInternalAcademicBookPurchasedReportWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendInternalAcademicBookPurchasedReport(It.IsAny<int>(), It.IsAny<int>())).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.SendInternalAcademicBookPurchasedReport(0, 0);
		}

		/// <summary>
		/// Scenario: Method for verifying execution of cleanup notifications.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void CleanupNotificationsTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.CleanupNotifications()).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.CleanupNotifications();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Method for handling exception occur during cleanup notifications execution.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupNotificationsExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupNotifications()).Throws<Exception>();

			//Act
			_target.CleanupNotifications();
		}

		/// <summary>
		/// Scenario: Method for handling fault exception occur during cleanup notifications execution.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupNotificationsFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupNotifications()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.CleanupNotifications();
		}

		/// <summary>
		/// Scenario: Test method to test CitationAcknowledgment when the service has some exception.
		/// Expectation: Result should match with all expectations. 
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CitationAcknowledgmentWhenExceptionThrowTest()
		{
			//Arrange 
			_mockBatchOperationManager.Setup(x => x.CitationAcknowledgment(It.IsAny<CitationAcknowledgmentRequest>())).Throws<Exception>();

			//Act
			_target.CitationAcknowledgment(CitationAcknowledgmentRequest());

			//Assert
			_mockBatchOperationManager.Verify(x => x.CitationAcknowledgment(It.IsAny<CitationAcknowledgmentRequest>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test CitationAcknowledgment when the service has some internal error.
		/// Expectation: Result should match with all expectations. 
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(WebFaultException<ApplicationFault>))]
		public void CitationAcknowledgmentWhenThereIsInternalErrorRequestTest()
		{
			//Arrange 
			_mockBatchOperationManager.Setup(x => x.CitationAcknowledgment(It.IsAny<CitationAcknowledgmentRequest>())).Throws(new WebFaultException<ApplicationFault>(null, HttpStatusCode.InternalServerError));

			//Act
			_target.CitationAcknowledgment(new CitationAcknowledgmentRequest { UniqueId = "3e7f6343-952a-4cc2-b96d-7e141ce2db7b" });

			//Assert
			_mockBatchOperationManager.Verify(x => x.CitationAcknowledgment(It.IsAny<CitationAcknowledgmentRequest>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test CitationAcknowledgment when the service has some internal error.
		/// Expectation: Result should match with all expectations. 
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(WebFaultException<ApplicationFault>))]
		public void CitationAcknowledgmentWithInvalidRequestTest()
		{
			//Arrange 
			_mockBatchOperationManager.Setup(x => x.CitationAcknowledgment(It.IsAny<CitationAcknowledgmentRequest>())).Throws(new WebFaultException<ApplicationFault>(null, HttpStatusCode.BadRequest));

			//Act
			_target.CitationAcknowledgment(new CitationAcknowledgmentRequest { UniqueId = " " });

			//Assert
			_mockBatchOperationManager.Verify(x => x.CitationAcknowledgment(It.IsAny<CitationAcknowledgmentRequest>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method to test CitationAcknowledgment.
		/// Expectation: Result should match with all expectations. 
		/// </summary>
		[TestMethod]
		public void CitationAcknowledgmentTest()
		{
			//Act
			_target.CitationAcknowledgment(CitationAcknowledgmentRequest());

			//Assert
			_mockBatchOperationManager.Verify(x => x.CitationAcknowledgment(It.IsAny<CitationAcknowledgmentRequest>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test CitationAcknowledgment method when no documents found on completion of citation process.
		/// Expectation: Result should match with all expectations. 
		/// </summary>
		[TestMethod]
		public void CitationAcknowledgmentWhenNoDocumentsFoundTest()
		{
			//Act
			_target.CitationAcknowledgment(new CitationAcknowledgmentRequest { UniqueId = "3e7f6343-952a-4cc2-b96d-7e141ce2db7b" });

			//Assert
			_mockBatchOperationManager.Verify(x => x.CitationAcknowledgment(It.IsAny<CitationAcknowledgmentRequest>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method for ProcessMoveToAlumniCompanyQueue.
		/// Expectation: Result should match with all expectations. 
		/// </summary>
		[TestMethod]
		public void ProcessMoveToAlumniCompanyQueueTest()
		{
			//Assert
			_mockBatchOperationManager.Setup(x => x.ProcessMoveToAlumniCompanyQueue()).Returns(ResponseStatus.Success);

			//Act
			_target.ProcessMoveToAlumniCompanyQueue();

			//Assert
			_mockBatchOperationManager.Verify(x => x.ProcessMoveToAlumniCompanyQueue(), Times.Once);
		}

		/// <summary>
		/// Scenario: Method for handling exception occur during execution.
		/// Expectation: Should throw the FaultException type exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ProcessMoveToAlumniCompanyQueueExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ProcessMoveToAlumniCompanyQueue()).Throws<Exception>();

			//Act
			_target.ProcessMoveToAlumniCompanyQueue();
		}

		/// <summary>
		/// Scenario: Method for handling fault exception occur during execution.
		/// Expectation: Should throw the FaultException type exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void ProcessMoveToAlumniCompanyQueueFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.ProcessMoveToAlumniCompanyQueue()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.ProcessMoveToAlumniCompanyQueue();
		}

		/// <summary>
		/// Scenario: Test method to test UpdateLibraryCatalogDocumentIds method.
		/// Expectation: Result should be success status.
		/// </summary>
		[TestMethod]
		public void UpdateLibraryCatalogDocumentIdsTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.UpdateLibraryCatalogDocumentIds(It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.UpdateLibraryCatalogDocumentIds(1);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test UpdateLibraryCatalogDocumentIds method with exception handling test.
		/// Expectation: Should throw the exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UpdateLibraryCatalogDocumentIdsWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UpdateLibraryCatalogDocumentIds(It.IsAny<int>())).Throws<Exception>();

			//Act
			_target.UpdateLibraryCatalogDocumentIds(1);
		}

		/// <summary>
		/// Scenario: Test method to test UpdateLibraryCatalogDocumentIds method with fault exception handling test.
		/// Expectation: Should throw the FaultException type exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void UpdateLibraryCatalogDocumentIdsWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.UpdateLibraryCatalogDocumentIds(It.IsAny<int>())).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.UpdateLibraryCatalogDocumentIds(1);
		}

		/// <summary>
		/// Scenario: Method for verifying execution of send NPS feedback.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void SendNpsFeedbackTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.SendNpsFeedback()).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.SendNpsFeedback();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Method for handling exception occur during send NPS feedback execution.
		/// Expectation: Should throw Exception type exception.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SendNpsFeedbackExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendNpsFeedback()).Throws<Exception>();

			//Act
			_target.SendNpsFeedback();
		}

		/// <summary>
		/// Scenario: Method for handling fault exception occur during send NPS feedback execution.
		/// Expectation: Should throw the FaultException type Exception
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SendNpsFeedbackFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendNpsFeedback()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.SendNpsFeedback();

		}

		/// <summary>
		/// Scenario: Test method to test SendScheduledReports method.
		/// Expectation: Result should be success status.
		/// </summary>
		[TestMethod]
		public void SendScheduledReportsTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.SendScheduledReports(It.IsAny<string>(), It.IsAny<string>())).Returns(expected);

			//Act
			var actual = _target.SendScheduledReports(ReportScheduleType.Monthly, null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test SendScheduledReports method with exception handling test.
		/// Expectation: Should throw the exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SendScheduledReportsWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendScheduledReports(It.IsAny<string>(), It.IsAny<string>())).Throws<Exception>();

			//Act
			_target.SendScheduledReports(ReportScheduleType.Monthly, null);
		}

		/// <summary>
		/// Scenario: Test method to test SendScheduledReports method with fault exception handling test.
		/// Expectation: Should throw the FaultException type exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void SendScheduledReportsWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.SendScheduledReports(It.IsAny<string>(), It.IsAny<string>())).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.SendScheduledReports(ReportScheduleType.Monthly, null);
		}

		/// <summary>
		/// Scenario: Test method to test CleanupCitationExtractionPdf method.
		/// Expectation: Result should be success status.
		/// </summary>
		[TestMethod]
		public void CleanupCitationExtractionPdfTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchOperationManager.Setup(x => x.CleanupCitationExtractionPdf()).Returns(expected);

			//Act
			var actual = _target.CleanupCitationExtractionPdf();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test CleanupCitationExtractionPdf method with exception handling test.
		/// Expectation: Should throw the exception.
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupCitationExtractionPdfWithExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupCitationExtractionPdf()).Throws<Exception>();

			//Act
			_target.CleanupCitationExtractionPdf();
		}

		/// <summary>
		/// Scenario: Test method to test CleanupCitationExtractionPdf method with fault exception handling test.
		/// Expectation: Should throw the FaultException type exception
		/// </summary>
		[TestMethod]
		[ExpectedException(typeof(FaultException<ApplicationFault>))]
		public void CleanupCitationExtractionPdfWithFaultExceptionHandlingTest()
		{
			//Arrange
			_mockBatchOperationManager.Setup(x => x.CleanupCitationExtractionPdf()).Throws(new FaultException<ApplicationFault>(null, "The server was unable to process the request due to an internal error."));

			//Act
			_target.CleanupCitationExtractionPdf();
		}

		#endregion

		#region TestData        

		/// <summary>
		/// Activates the user data.
		/// </summary>
		/// <returns>
		/// Returns Activate user response
		/// </returns>
		private static ActivatedUserResponse ActivateUserData()
		{
			var activateUser = new ActivatedUser
			{
				Email = "user@user.comx",
				CompanyName = "P Company",
				EmailStatus = "SUCCESS"
			};
			var activateUserResponse = new ActivatedUserResponse
			{
				Message = null
			};
			activateUserResponse.ActivateUsers.Add(activateUser);
			return activateUserResponse;
		}

		/// <summary>
		/// Deactivated the user account data.
		/// </summary>
		/// <returns>
		/// Returns Deactivated user account
		/// </returns>
		public static DeactivatedUserResponse DeactivatedUserAccountData()
		{
			var deactivatedUserAccount = new DeactivatedUserResponse();
			var deactivateUser = new DeactivatedUser
			{
				CompanyName = "xyz company",
				Email = "xyz@user.comx"
			};
			deactivatedUserAccount.DeactivatedUsers.Add(deactivateUser);
			deactivatedUserAccount.Message = null;
			return deactivatedUserAccount;
		}


		/// <summary>
		/// Deactivates the knowhow data.
		/// </summary>
		/// <returns>
		/// Returns Deactivated knowhow customers response
		/// </returns>
		private static DeactivatedKnowhowCustomersResponse DeactivateKnowhowCustomersData()
		{
			var deactivatedKnowhowCustomersResponse = new DeactivatedKnowhowCustomersResponse();
			deactivatedKnowhowCustomersResponse.DeactivatedKnowhowCustomers.Add(new DeactivatedKnowhowCustomer
			{
				CompanyName = "ABC",
				CompanyId = 7
			});
			return deactivatedKnowhowCustomersResponse;
		}

		/// <summary>
		/// Pilots the user mailing response.
		/// </summary>
		/// <returns>
		/// Returns Pilot user mailing response
		/// </returns>
		private static PilotUserMailingResponse PilotUserMailingResponse()
		{
			return new PilotUserMailingResponse
			{
				Status = ResponseStatus.Success,
				SuccessCount = 1,
				FailureCount = 0
			};
		}

		/// <summary>
		/// Citations the acknowledgment request.
		/// </summary>
		/// <returns>
		/// Returns Citation acknowledgment request
		/// </returns>
		private static CitationAcknowledgmentRequest CitationAcknowledgmentRequest()
		{
			var request = new CitationAcknowledgmentRequest
			{
				UniqueId = "5380b726-9d7e-4393-8d61-4fb70a9429ec"
			};
			request.Citations.AddRange(Citations);
			return request;
		}

		/// <summary>
		/// Gets the citations.
		/// </summary>
		/// <value>
		/// The citations.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "artikel")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Services.DataContracts.Citations.set_Text(System.String)")]
		private static ICollection<Citations> Citations => new List<Citations>
		{
			new Citations
			{
				Citation = "BWBR0014779/6",
				Text = new List<string>{"artikel 3:7", "artikel 3:8" },
				DocumentId = "4775088"
			},
			new Citations
			{
				Citation = "BWBR0014779/5",
				Text =  new List<string>{"ECLI:NL:HR:2014:2901" },
				DocumentId = "8554526"
			},
			new Citations
			{
				Citation = "BWBR0014789/8",
				Text =  new List<string>{"2006/54/EG", "BNB 2011/219"},
				DocumentId = "8744913"
			}
		};

		#endregion
	}
}