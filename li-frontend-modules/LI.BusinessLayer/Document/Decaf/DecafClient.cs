using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Document.Decaf
{
	/// <summary>
	/// Decisions, claims, arguments and facts related information client class.
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="IDecafClient" />
	public class DecafClient : BusinessBase, IDecafClient
	{
		#region Member variables

		/// <summary>
		/// The decaf reader
		/// </summary>
		private readonly IDecafReader _decafReader;

		/// <summary>
		/// The decaf empty response
		/// </summary>
		private const string DecafEmptyResponse = "{}";

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="DecafClient"/> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="decafReader">The decaf reader.</param>
		public DecafClient(string subSiteCode, IDecafReader decafReader)
		{
			_decafReader = decafReader;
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
			_decafReader.SubSiteCode = subSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_decafReader.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Gets the information.
		/// </summary>
		/// <param name="searchNumbers">The search numbers.</param>
		/// <param name="token">The token.</param>
		/// <returns>
		/// Return information about decisions, claims, arguments and facts.
		/// </returns>
		public DecafResponse GetInformation(ICollection<string> searchNumbers, string token)
		{
			DecafResponse response = null;
			var searchTerm = string.Empty;
			if (searchNumbers.HasItem())
			{
				searchTerm = string.Join(",", searchNumbers);
			}
			if (!string.IsNullOrWhiteSpace(searchTerm))
			{
				var requestUrl = string.Format(CultureInfo.InvariantCulture, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.DecafRequestUrl, SubSiteCode), searchTerm.ToUrlEncode());
				var data = _decafReader.DownloadData(requestUrl, token);
				if (!string.IsNullOrWhiteSpace(data) && !string.Equals(data, DecafEmptyResponse, StringComparison.OrdinalIgnoreCase))
				{
					response = JsonConvert.DeserializeObject<DecafResponse>(data);
				}
			}
			return response;
		}

		/// <summary>
		/// Gets the access token.
		/// </summary>
		/// <returns>
		/// Returns the access token.
		/// </returns>
		public string GetAccessToken()
		{
			var token = _decafReader.GetAccessToken();
			return !string.IsNullOrWhiteSpace(token) ? token : string.Empty;
		}

		#endregion

	}
}
