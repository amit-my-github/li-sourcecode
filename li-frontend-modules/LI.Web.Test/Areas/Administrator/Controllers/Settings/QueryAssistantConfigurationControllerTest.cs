using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Settings;
using LI.ServiceProxy.Settings;
using LI.Web.Areas.Administrator.Controllers.Settings;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Settings
{
	/// <summary>
	/// Query assistant configuration controller test class
	/// </summary>
	[TestClass]
	public class QueryAssistantConfigurationControllerTest : TestBase
	{
		#region Member Variables

		/// <summary>
		/// The target controller
		/// </summary>
		private QueryAssistantConfigurationController _target;

		/// <summary>
		/// The mock query assistant service proxy
		/// </summary>
		private IQueryAssistantServiceProxy _mockQueryAssistantServiceProxy;

		#endregion

		#region Properties

		/// <summary>
		///Gets or sets the test context which provides information about and functionality for the current test run.
		///</summary>
		public TestContext TestContext { get; set; }

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Use TestInitialize to run code before running each test.
		/// </summary>
		[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockQueryAssistantServiceProxy = MockRepository.GenerateMock<IQueryAssistantServiceProxy>();
			_target = new QueryAssistantConfigurationController
			{
				QueryAssistantService = _mockQueryAssistantServiceProxy
			};
			InitializeController(_target);
		}

		/// <summary>
		/// Use TestCleanup to run code after running each test 
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
			_target.Dispose();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Scenario: Test Index action
		/// Expectation: Result should not be null
		/// </summary>
		[TestMethod]
		public void IndexTest()
		{
			//Act
			var actual = _target.Index() as ViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
		}

		/// <summary>
		/// Scenario: Test GetLawConversions action
		/// Expectation: Result should be same as expected
		/// </summary>
		[TestMethod]
		public void GetConfigurationsTest()
		{
			////Arrange
			_mockQueryAssistantServiceProxy.Expect(x => x.GetConfigurations(1)).Return(QueryAssistantConfigurationDetailsResponse()).IgnoreArguments();

			//Act
			var actual = _target.GetConfigurations(1) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var data = actual.Data as QueryAssistantConfigurationDetailViewModel;
			Assert.IsNotNull(data);
			Assert.AreEqual("Test", data.QueryAssistantConfigurationData.ElementAt(0).ModelName);
			Assert.AreEqual(0.12f, data.QueryAssistantConfigurationData.ElementAt(0).Temperature);
			Assert.AreEqual(1400, data.QueryAssistantConfigurationData.ElementAt(0).MaxTokens);
			Assert.AreEqual(0.3f, data.QueryAssistantConfigurationData.ElementAt(0).TopP);
			Assert.AreEqual(2, data.TotalResult);
			Assert.AreEqual("Test", data.QueryAssistantConfigurationData.ElementAt(0).Remark);
		}

		/// <summary>
		/// Scenario: Test LoadAddEditConfigurationParameters action
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void LoadAddEditConfigurationParametersTest()
		{
			//Arrange
			const int id = 1;
			_mockQueryAssistantServiceProxy.Expect(x => x.GetConfigurationById(id)).Return(new QueryAssistantConfigurationResponse
			{
				Id = 1,
				ModelName = "Test",
				Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = true,
				PresencePenalty = 0,
				Remark = "Test"
			}).IgnoreArguments();

			// Act
			var actual = _target.LoadConfiguration(id) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = actual.Model as QueryAssistantConfigurationViewModel;
			Assert.IsNotNull(model);
			Assert.AreEqual("Test", model.ModelName);
			Assert.AreEqual(0.12f, model.Temperature);
			Assert.AreEqual(1400, model.MaxTokens);
			Assert.AreEqual(0.3f, model.TopP);
			Assert.AreEqual("Test", model.SystemContent);
			Assert.AreEqual("Test", model.Remark);
		}

		/// <summary>
		/// Scenario: Test Save action
		/// Expectation: Result should be same as expected
		/// </summary>
		[TestMethod]
		public void SaveTest()
		{
			//Arrange
			var request = new QueryAssistantConfigurationRequest
			{
				ModelName = "Test",
				Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = true,
				PresencePenalty = 0,
				Remark = "Test"
			};
			_mockQueryAssistantServiceProxy.Expect(x => x.Save(request)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.Save(QueryAssistantConfigurationViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsTrue(actual.GetObject<bool>("success"));
			Assert.IsTrue(actual.GetObject<bool>("selfRedirect"));
			Assert.IsTrue(actual.GetObject<bool>("pageRefresh"));
		}

		/// <summary>
		/// Scenario: Test Save action for already existing configuration
		/// Expectation: Result should be same as expected
		/// </summary>
		[TestMethod]
		public void SaveForAlreadyExistConfigurationTest()
		{
			//Arrange
			var request = new QueryAssistantConfigurationRequest
			{
				ModelName = "Test",
				Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = true,
				PresencePenalty = 0,
				Remark = "Test"
			};
			_mockQueryAssistantServiceProxy.Expect(x => x.Save(request)).Return(ResponseStatus.AlreadyExist).IgnoreArguments();

			//Act
			var actual = _target.Save(QueryAssistantConfigurationViewModel) as JsonResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsTrue(actual.GetObject<bool>("success"));
			Assert.IsTrue(actual.GetObject<bool>("selfRedirect"));
			Assert.IsTrue(actual.GetObject<bool>("pageRefresh"));
		}

		/// <summary>
		/// Scenario: Test Save action
		/// Expectation: Result should be same as expected
		/// </summary>
		[TestMethod]
		public void SaveForUnsuccessfulResponseTest()
		{
			//Arrange
			var request = new QueryAssistantConfigurationRequest
			{
				ModelName = "Test",
				Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = true,
				PresencePenalty = 0,
				Remark = "Test"
			};
			_mockQueryAssistantServiceProxy.Expect(x => x.Save(request)).Return(ResponseStatus.Invalid).IgnoreArguments();

			//Act
			var actual = _target.Save(QueryAssistantConfigurationViewModel) as PartialViewResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			var model = actual.Model as QueryAssistantConfigurationViewModel;
			Assert.IsNotNull(model);
			Assert.AreEqual(TextResources.InvalidData, model.FrontEndActionMessageViewModel.Message);
		}

		/// <summary>
		/// Scenario: Test Save for invalid model
		/// Expectation: Result should be same as expected
		/// </summary>
		[TestMethod]
		public void SaveForInvalidModelTest()
		{
			//Arrange
			var request = new QueryAssistantConfigurationRequest
			{
				ModelName = "Test",
				Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = true,
				PresencePenalty = 0,
				Remark = "Test"
			};
			_target.ModelState.AddModelError("queryAssistantConfigurationViewModel.SystemContent", @"System content is  required");
			_mockQueryAssistantServiceProxy.Expect(x => x.Save(request)).Return(ResponseStatus.Invalid).IgnoreArguments();

			//Act
			var actual = _target.Save(QueryAssistantConfigurationViewModel) as HttpStatusCodeResult;

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
		}

		/// <summary>
		/// Scenario: Change query assistant configuration status. 
		/// Expectation:  Response should match the expectation.
		/// </summary>
		[TestMethod]
		public void ChangeStatusTest()
		{
			//Arrange
			var request = new QueryAssistantStatusUpdateRequest { IsActive = true, Id = 1, UserId = SessionManager.UserId ?? 0 };
			_mockQueryAssistantServiceProxy.Expect(x => x.ChangeStatus(request)).Return(ResponseStatus.Success).IgnoreArguments();

			//Act
			var actual = _target.ChangeStatus(true, 1);

			//Assert
			Assert.IsNotNull(actual);
			var model = actual.Data as QueryAssistantConfigurationChangeStatusViewModel;
			Assert.IsNotNull(model);
			Assert.AreEqual(TextResources.QueryAssistantConfigurationActivatedMessage, model.Message);
			_mockQueryAssistantServiceProxy.VerifyAllExpectations();
		}

		/// <summary>
		/// Scenario: Change query assistant configuration status when only one configuration is active.
		/// Expectation: Response should match the expectation.
		/// </summary>
		[TestMethod]
		public void ChangeStatusForNotAllowedTest()
		{
			//Arrange
			var request = new QueryAssistantStatusUpdateRequest { IsActive = false, Id = 1, UserId = SessionManager.UserId ?? 0 };
			_mockQueryAssistantServiceProxy.Expect(x => x.ChangeStatus(request)).Return(ResponseStatus.NotAllowed).IgnoreArguments();

			//Act
			var actual = _target.ChangeStatus(false, 1);

			//Assert
			Assert.IsNotNull(actual);
			var model = actual.Data as QueryAssistantConfigurationChangeStatusViewModel;
			Assert.IsNotNull(model);
			Assert.AreEqual(TextResources.QueryAssistantConfigurationDeactivationErrorMessage, model.Message);
			_mockQueryAssistantServiceProxy.VerifyAllExpectations();
		}

		/// <summary>
		/// Scenario: Change query assistant configuration status for invalid request.
		/// Expectation:  Response should match the expectation.
		/// </summary>
		[TestMethod]
		public void ChangeStatusForInvalidRequestTest()
		{
			//Arrange
			var request = new QueryAssistantStatusUpdateRequest { IsActive = true, Id = 1, UserId = SessionManager.UserId ?? 0 };
			_mockQueryAssistantServiceProxy.Expect(x => x.ChangeStatus(request)).Return(ResponseStatus.Invalid).IgnoreArguments();

			//Act
			var actual = _target.ChangeStatus(true, 1);

			//Assert
			Assert.IsNotNull(actual);
			var model = actual.Data as QueryAssistantConfigurationChangeStatusViewModel;
			Assert.IsNotNull(model);
			Assert.AreEqual(TextResources.InvalidData, model.Message);
			_mockQueryAssistantServiceProxy.VerifyAllExpectations();
		}

		/// <summary>
		/// Scenario: Change batch job status with invalid identifier.
		/// Expectation: Batch job status should not update. 
		/// </summary>
		[TestMethod]
		public void ChangeBatchJobStatusWithInvalidIdentifierTest()
		{
			//Arrange
			_mockQueryAssistantServiceProxy.Stub(x => x.ChangeStatus(null)).IgnoreArguments().Repeat.Times(0);

			//Act
			var actual = _target.ChangeStatus(true, 0);

			//Assert
			Assert.IsNotNull(actual);
			_mockQueryAssistantServiceProxy.VerifyAllExpectations();
		}

		#endregion

		#region Test Data

		/// <summary>
		/// Gets the query assistant configuration data.
		/// </summary>
		/// <value>
		/// The query assistant configuration data.
		/// </value>
		private static ICollection<QueryAssistantConfigurationData> QueryAssistantConfigurationData => new List<QueryAssistantConfigurationData>()
		{
			new QueryAssistantConfigurationData
			{
				Id = 1,
				ModelName = "Test",
				Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				IsActive = true,
				PresencePenalty = 0,
				Remark = "Test"
			},
			new QueryAssistantConfigurationData
			{
				Id = 1,
				ModelName = "Test",
				Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				IsActive = false,
				PresencePenalty = 0,
				Remark = "Test"
			},
		};

		/// <summary>
		/// Gets the query assistant configuration view model.
		/// </summary>
		/// <value>
		/// The query assistant configuration view model.
		/// </value>
		private static QueryAssistantConfigurationViewModel QueryAssistantConfigurationViewModel => new QueryAssistantConfigurationViewModel
		{
			Id = 1,
			ModelName = "Test",
			Temperature = 0.12f,
			MaxTokens = 1400,
			TopP = 0.3f,
			FrequencyPenalty = 0,
			AssistantContent = "Test",
			SystemContent = "Test",
			IsActive = false,
			PresencePenalty = 0,
			Remark = "Test"
		};

		/// <summary>
		/// Queries the assistant configuration details response.
		/// </summary>
		/// <returns>
		/// Returns Query assistant configuration details response
		/// </returns>
		private static QueryAssistantConfigurationDetailsResponse QueryAssistantConfigurationDetailsResponse()
		{
			var details = new QueryAssistantConfigurationDetailsResponse
			{
				TotalResult = 2
			};
			details.QueryAssistantConfigurationData.AddRange(QueryAssistantConfigurationData);
			return details;
		}

		#endregion
	}
}