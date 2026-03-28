using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.OpenAI;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace LI.BusinessLayer.Test.Settings
{
	/// <summary>
	/// Query assistant configuration management test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class QueryAssistantConfigurationManagementTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private IQueryAssistantConfigurationManagement _target;

		/// <summary>
		/// The mock query assistant configuration repository
		/// </summary>
		private Mock<IQueryAssistantConfigurationRepository> _mockQueryAssistantConfigurationRepository;

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Initialize the test.
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockQueryAssistantConfigurationRepository = new Mock<IQueryAssistantConfigurationRepository>();
			_mockQueryAssistantConfigurationRepository.SetupAllProperties();
			_target = new QueryAssistantConfigurationManagement(SubSiteCode.LegalIntelligence, _mockQueryAssistantConfigurationRepository.Object)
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
		/// Scenario: Change query assistant configuration with invalid identifier request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void ChangeStatusWithInvalidIdentifierTest()
		{
			//Arrange
			var request = new QueryAssistantStatusUpdateRequest { Id = 0, IsActive = false, UserId = 34444 };
			_mockQueryAssistantConfigurationRepository.Setup(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();

			//Act
			var actual = _target.ChangeStatus(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Invalid, actual);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.ChangeStatus(request.Id, request.IsActive, request.UserId), Times.Never);
		}

		/// <summary>
		/// Scenario: Change query assistant configuration.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void ChangeStatusTest()
		{
			//Arrange
			var request = new QueryAssistantStatusUpdateRequest { Id = 7, IsActive = true, UserId = 34444 };
			_mockQueryAssistantConfigurationRepository.Setup(x => x.UpdateStatus()).Verifiable();
			_mockQueryAssistantConfigurationRepository.Setup(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();

			//Act
			var actual = _target.ChangeStatus(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.UpdateStatus(), Times.Once);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.ChangeStatus(request.Id, request.IsActive, request.UserId), Times.Once);
		}

		/// <summary>
		/// Scenario: Change query assistant configuration.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void ChangeStatusWhenDeactivationNotAllowedTest()
		{
			//Arrange
			var request = new QueryAssistantStatusUpdateRequest { Id = 7, IsActive = false, UserId = 34444 };
			var configurationDetails = new QueryAssistantConfiguration
			{
				Id = 7,
				ModelName = "Test",
                Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = true,
				PresencePenalty = 0
			};
			_mockQueryAssistantConfigurationRepository.Setup(x => x.GetConfigurationDetails(7)).Returns(configurationDetails);

			//Act
			var actual = _target.ChangeStatus(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.NotAllowed, actual);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.UpdateStatus(), Times.Never);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.ChangeStatus(request.Id, request.IsActive, request.UserId), Times.Never);
		}

		/// <summary>
		/// Scenario: Change query assistant configuration.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void ChangeStatusWhenForDeactivationTest()
		{
			//Arrange
			var request = new QueryAssistantStatusUpdateRequest { Id = 7, IsActive = false, UserId = 34444 };
			var configurationDetails = new QueryAssistantConfiguration
			{
				Id = 7,
				ModelName = "Test",
                Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = false,
				PresencePenalty = 0
			};
			_mockQueryAssistantConfigurationRepository.Setup(x => x.GetConfigurationDetails(7)).Returns(configurationDetails);

			//Act
			var actual = _target.ChangeStatus(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.UpdateStatus(), Times.Never);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.ChangeStatus(request.Id, request.IsActive, request.UserId), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test save configuration.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SaveConfigurationTest()
		{
			//Arrange
			var request = new QueryAssistantConfigurationRequest
			{
				Id = 7,
				ModelName = "Test",
                Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = true,
				PresencePenalty = 0
			};
			var configurationDetails = new QueryAssistantConfiguration
			{
				Id = 7,
				ModelName = "gpt-turbo",
                Temperature = 0.13f,
				MaxTokens = 1401,
				TopP = 0.5f,
				FrequencyPenalty = 1,
				AssistantContent = "Configuration",
				SystemContent = "Configurations",
				IsActive = false,
				PresencePenalty = 1
			};
			_mockQueryAssistantConfigurationRepository.Setup(x => x.GetConfigurationDetails(7)).Returns(configurationDetails);
			_mockQueryAssistantConfigurationRepository.Setup(x => x.Save(It.IsAny<QueryAssistantConfiguration>())).Verifiable();
			_mockQueryAssistantConfigurationRepository.Setup(x => x.UpdateStatus()).Verifiable();

			//Act
			var actual = _target.Save(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.UpdateStatus(), Times.Once);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.Save(It.IsAny<QueryAssistantConfiguration>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test save configuration.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SaveConfigurationForAlreadyExistResponseTest()
		{
			//Arrange
			var request = new QueryAssistantConfigurationRequest
			{
				Id = 7,
				ModelName = "Test",
                Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = true,
				PresencePenalty = 0
			};
			var configurationDetails = new QueryAssistantConfiguration
			{
				Id = 7,
				ModelName = "Test", 
                Temperature = 0.12f,
				MaxTokens = 1400,
				TopP = 0.3f,
				FrequencyPenalty = 0,
				AssistantContent = "Test",
				SystemContent = "Test",
				IsActive = false,
				PresencePenalty = 0
			};
			_mockQueryAssistantConfigurationRepository.Setup(x => x.GetConfigurationDetails(7)).Returns(configurationDetails);

			//Act
			var actual = _target.Save(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.UpdateStatus(), Times.Never);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.Save(It.IsAny<QueryAssistantConfiguration>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method to test save configuration when configuration has to be deactivated.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SaveConfigurationForDeactivationTest()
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
				IsActive = false,
				PresencePenalty = 0
			};
			_mockQueryAssistantConfigurationRepository.Setup(x => x.Save(It.IsAny<QueryAssistantConfiguration>())).Verifiable();
		
			//Act
			var actual = _target.Save(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.UpdateStatus(), Times.Never);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.Save(It.IsAny<QueryAssistantConfiguration>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test save configuration for invalid request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SaveConfigurationForInvalidRequestTest()
		{
			//Arrange
			_mockQueryAssistantConfigurationRepository.Setup(x => x.Save(It.IsAny<QueryAssistantConfiguration>())).Verifiable();

			//Act
			var actual = _target.Save(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Invalid, actual);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.UpdateStatus(), Times.Never);
			_mockQueryAssistantConfigurationRepository.Verify(x => x.Save(It.IsAny<QueryAssistantConfiguration>()), Times.Never);
		}

		#endregion
	}
}