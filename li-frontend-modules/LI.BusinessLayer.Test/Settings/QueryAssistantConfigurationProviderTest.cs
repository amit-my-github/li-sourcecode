using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.OpenAI;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Settings
{
	/// <summary>
	/// Query assistant configuration provider test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class QueryAssistantConfigurationProviderTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private IQueryAssistantConfigurationProvider _target;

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
			_target = new QueryAssistantConfigurationProvider(SubSiteCode.LegalIntelligence, _mockQueryAssistantConfigurationRepository.Object)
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
		/// Scenario: When user load the query assistant configurations.
		/// Expectation: Result should not be null and must contain list of query assistant configurations.
		/// </summary>
		[TestMethod]
		public void GetQueryAssistantConfigurationsTest()
		{
			//Arrange
			_mockQueryAssistantConfigurationRepository.Setup(x => x.GetConfigurations(0, ConfigurationParameter.PageSizeForAdminModule)).Returns(QueryAssistantConfigurationDetails);

			//Act
			var actual = _target.GetQueryAssistantConfigurations(1);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(QueryAssistantConfigurationDetails.ElementAt(0).Id, actual.QueryAssistantConfigurationData.ElementAt(0).Id);
			Assert.AreEqual(QueryAssistantConfigurationDetails.ElementAt(0).ModelName, actual.QueryAssistantConfigurationData.ElementAt(0).ModelName);
            Assert.AreEqual(QueryAssistantConfigurationDetails.ElementAt(0).Temperature, actual.QueryAssistantConfigurationData.ElementAt(0).Temperature);
			Assert.AreEqual(QueryAssistantConfigurationDetails.ElementAt(0).TopP, actual.QueryAssistantConfigurationData.ElementAt(0).TopP);
			Assert.IsTrue(QueryAssistantConfigurationDetails.ElementAt(0).IsActive);
		}

		/// <summary>
		/// Scenario: When user load the query assistant configurations for editing.
		/// Expectation: Result should not be null and must contain list of query assistant configurations.
		/// </summary>
		[TestMethod]
		public void GetConfigurationByIdTest()
		{
			//Arrange
			_mockQueryAssistantConfigurationRepository.Setup(x => x.GetConfigurationDetails(1)).Returns(ConfigurationDetails);

			//Act
			var actual = _target.GetConfigurationById(1);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ConfigurationDetails.Id, actual.Id);
			Assert.AreEqual(ConfigurationDetails.ModelName, actual.ModelName);
            Assert.AreEqual(ConfigurationDetails.Temperature, actual.Temperature);
			Assert.AreEqual(ConfigurationDetails.TopP, actual.TopP);
			Assert.AreEqual(ConfigurationDetails.SystemContent, actual.SystemContent);
			Assert.IsFalse(ConfigurationDetails.IsActive);
		}
		/// <summary>
		/// Scenario: When user load the query assistant configurations for editing.
		/// Expectation: Result should not be null and must contain list of query assistant configurations.
		/// </summary>
		[TestMethod]
		public void GetConfigurationByIdForNullRequestTest()
		{
			//Arrange
			_mockQueryAssistantConfigurationRepository.Setup(x => x.GetConfigurationDetails(1)).Returns(ConfigurationDetails);

			//Act
			var actual = _target.GetConfigurationById(0);

			//Assert
			Assert.IsNull(actual);
		}

		#endregion

		#region Test data

		/// <summary>
		/// Sets the query assistant configuration details.
		/// </summary>
		/// <value>
		/// The query assistant configuration details.
		/// </value>
		private static ICollection<QueryAssistantConfiguration> QueryAssistantConfigurationDetails => new List<QueryAssistantConfiguration>
		{
			new QueryAssistantConfiguration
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
				PresencePenalty = 0
			},
			new QueryAssistantConfiguration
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
				PresencePenalty = 0
			},
		};

		/// <summary>
		/// Gets the configuration details.
		/// </summary>
		/// <value>
		/// The configuration details.
		/// </value>
		private static QueryAssistantConfiguration ConfigurationDetails => new QueryAssistantConfiguration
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
			PresencePenalty = 0
		};

		#endregion
	}
}
