using AutoMapper;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.OpenAI;
using LI.Model.BusinessModel.Settings;
using System;

namespace LI.BusinessLayer.Settings
{
	/// <summary>
	/// Query assistant configuration management class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="IQueryAssistantConfigurationManagement" />
	public class QueryAssistantConfigurationManagement : BusinessBase, IQueryAssistantConfigurationManagement
	{
		#region Member variables

		/// <summary>
		/// The query assistant configuration repository
		/// </summary>
		private readonly IQueryAssistantConfigurationRepository _queryAssistantConfigurationRepository;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="QueryAssistantConfigurationManagement"/> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="queryAssistantConfigurationRepository">The query assistant configuration repository.</param>
		public QueryAssistantConfigurationManagement(string subSiteCode, IQueryAssistantConfigurationRepository queryAssistantConfigurationRepository)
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
		/// Saves the specified request data.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns the status.
		/// </returns>
		public string Save(QueryAssistantConfigurationRequest requestData)
		{
			var status = ResponseStatus.Invalid;
			if(requestData != null)
			{
				if (requestData.Id > 0)
				{
					var configurationDetails = _queryAssistantConfigurationRepository.GetConfigurationDetails(requestData.Id);
					if (configurationDetails != null && string.Equals(requestData.ModelName, configurationDetails.ModelName, StringComparison.Ordinal) && configurationDetails.MaxTokens == requestData.MaxTokens && configurationDetails.Temperature == requestData.Temperature && configurationDetails.TopP == requestData.TopP && configurationDetails.FrequencyPenalty == requestData.PresencePenalty && configurationDetails.PresencePenalty == requestData.PresencePenalty &&
						 string.Equals(requestData.SystemContent, configurationDetails.SystemContent, StringComparison.Ordinal) && string.Equals(requestData.AssistantContent, configurationDetails.AssistantContent, StringComparison.Ordinal) && string.Equals(requestData.Remark, configurationDetails.Remark, StringComparison.Ordinal))
					{
						return ResponseStatus.AlreadyExist;
					}
				}
				var configuration = Mapper.Map<QueryAssistantConfigurationRequest, QueryAssistantConfiguration>(requestData);
				if (configuration != null)
				{
					if(configuration.IsActive)
					{
						_queryAssistantConfigurationRepository.UpdateStatus();
						configuration.LastActivatedOn = DateTime.Now;
					}
					configuration.CreatedOn = DateTime.Now;
					_queryAssistantConfigurationRepository.Save(configuration);
					status = ResponseStatus.Success;
				}
			}
			return status;
		}

		/// <summary>
		/// Changes the status.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns the status.
		/// </returns>
		public string ChangeStatus(QueryAssistantStatusUpdateRequest request)
		{
			var status = ResponseStatus.Invalid;
			if (request != null && request.Id > 0)
			{
				if (request.IsActive)
				{
					_queryAssistantConfigurationRepository.UpdateStatus();
				}
				else
				{
					var configurationDetails = _queryAssistantConfigurationRepository.GetConfigurationDetails(request.Id);
					if(configurationDetails != null && configurationDetails.IsActive)
					{
						return ResponseStatus.NotAllowed;
					}
				}
				_queryAssistantConfigurationRepository.ChangeStatus(request.Id, request.IsActive, request.UserId);
				status = ResponseStatus.Success;
			}
			return status;
		}

		#endregion

	}
}