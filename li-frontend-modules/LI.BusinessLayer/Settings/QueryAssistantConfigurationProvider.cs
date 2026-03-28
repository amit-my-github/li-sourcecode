using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.OpenAI;
using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Settings
{
	/// <summary>
	/// Query assistant configuration provider class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="IQueryAssistantConfigurationProvider" />
	public class QueryAssistantConfigurationProvider : BusinessBase, IQueryAssistantConfigurationProvider
	{
		#region Member variables

		/// <summary>
		/// The query assistant configuration repository
		/// </summary>
		private readonly IQueryAssistantConfigurationRepository _queryAssistantConfigurationRepository;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="QueryAssistantConfigurationProvider"/> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="queryAssistantConfigurationRepository">The query assistant configuration repository.</param>
		public QueryAssistantConfigurationProvider(string subSiteCode, IQueryAssistantConfigurationRepository queryAssistantConfigurationRepository)
		{
			_queryAssistantConfigurationRepository = queryAssistantConfigurationRepository;
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Called when sub site code changed.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		public override void OnSubSiteCodeChange(string subSiteCode)
		{
			base.OnSubSiteCodeChange(subSiteCode);
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
		}

		/// <summary>
		/// Gets the query assistant configurations.
		/// </summary>
		/// <param name="pageNumber">The page number.</param>
		/// <returns>
		/// Returns collection of configurations.
		/// </returns>
		public QueryAssistantConfigurationDetailsResponse GetQueryAssistantConfigurations(int pageNumber)
		{
			var response = new QueryAssistantConfigurationDetailsResponse();
			if (pageNumber > 0)
			{
				var pageSize = ConfigurationParameter.PageSizeForAdminModule;
				int startOffset = (pageNumber - 1) * pageSize;
				var configurationParameters = _queryAssistantConfigurationRepository.GetConfigurations(startOffset, pageSize);
				if (configurationParameters.HasItem())
				{
					var configurations = Mapper.Map<ICollection<QueryAssistantConfiguration>, ICollection<QueryAssistantConfigurationData>>(configurationParameters).ToList();
					response.QueryAssistantConfigurationData.AddRange(configurations);
					response.TotalResult = _queryAssistantConfigurationRepository.GetTotalConfigurations();
				}
			}
			return response;
		}

		/// <summary>
		/// Gets the configuration by identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns Query assistant configuration response
		/// </returns>
		public QueryAssistantConfigurationResponse GetConfigurationById(long id)
		{
			if (id > 0)
			{
				var queryAssistantConfigurationResponse = new QueryAssistantConfigurationResponse();
				var configuration = _queryAssistantConfigurationRepository.GetConfigurationDetails(id);
				if (configuration != null)
				{
					queryAssistantConfigurationResponse = Mapper.Map<QueryAssistantConfiguration, QueryAssistantConfigurationResponse>(configuration);
				}
				return queryAssistantConfigurationResponse;
			}
			return null;
		}

		#endregion
	}
}