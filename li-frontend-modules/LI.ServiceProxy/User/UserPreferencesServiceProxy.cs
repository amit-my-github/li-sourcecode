using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.User
{
	/// <summary>
	/// User preferences service proxy class
	/// </summary>
	public class UserPreferencesServiceProxy : ServiceProxyBase, IUserPreferencesServiceProxy
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="UserPreferencesServiceProxy"/> class.
		/// </summary>
		/// <param name="siteCode">The site code.</param>
		public UserPreferencesServiceProxy(string siteCode)
		{
			ServiceUrlPrefix = "api/User/UserPreferences/";
			SubSiteCode = siteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Saves the source page sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		public void SaveSourcePageSortingPreference(UserPreferenceRequest request)
		{
			MakeRequest<object, UserPreferenceRequest>("SaveSourcePageSortingPreference", ServiceRequestType.Post, request);
		}


		/// <summary>
		/// Gets the widgets on PHP list.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns User preference response
		/// </returns>
		public UserPreferenceResponse GetWidgetsOnPhpList(int userId)
		{
			var queryParam = new Dictionary<string, string>
				{
					{"userId", userId.ToString(CultureInfo.InvariantCulture)}
				};
			return GetRequest<UserPreferenceResponse>("GetWidgetsOnPhpList", queryParam);
		}

		/// <summary>
		/// Saves the dossier sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		public void SaveDossierSortingPreference(UserPreferenceRequest request)
		{
			MakeRequest<object, UserPreferenceRequest>("SaveDossierSortingPreference", ServiceRequestType.Post, request);
		}

		/// <summary>
		/// Saves the alert sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		public void SaveAlertSortingPreference(UserPreferenceRequest request)
		{
			MakeRequest<object, UserPreferenceRequest>("SaveAlertSortingPreference", ServiceRequestType.Post, request);
		}

		/// <summary>
		/// Saves the multi view option preference.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Return response status
		/// </returns>
		public string SaveMultiviewOptionPreference(UserPreferenceRequest request)
		{
			return MakeRequest<string, UserPreferenceRequest>("SaveMultiviewOptionPreference", ServiceRequestType.Post, request);
		}

		/// <summary>
		/// Sets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		public void SetWettenDocumentOpenPreference(int userId)
		{
			MakeRequest<object, int>("SetWettenDocumentOpenPreference", ServiceRequestType.Post, userId);
		}

		/// <summary>
		/// Determines whether is wetten document open preference set for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		///   <c>true</c> if wetten document open preference is set for the specified user identifier; otherwise, <c>false</c>.
		/// </returns>
		public bool IsWettenDocumentOpenPreferenceSet(int userId)
		{
			return MakeRequest<bool, int>("IsWettenDocumentOpenPreferenceSet", ServiceRequestType.Post, userId);
		}

		/// <summary>
		/// Updates the wetten document open preference.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns status of update operation
		/// </returns>
		public string UpdateWettenDocumentOpenPreference(DocumentOpenPreferenceRequest request)
		{
			return MakeRequest<string, DocumentOpenPreferenceRequest>("UpdateWettenDocumentOpenPreference", ServiceRequestType.Post, request);
		}

		/// <summary>
		/// Gets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns wetten document open preference of user.
		/// </returns>
		public string GetWettenDocumentOpenPreference(int userId)
		{
			return MakeRequest<string, int>("GetWettenDocumentOpenPreference", ServiceRequestType.Post, userId);
		}

		/// <summary>
		/// Sets the field for unsubscribing nps email.   
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string SetNpsEmailUnsubscribed(int userId)
		{
			return MakeRequest<string, int>("SetNpsEmailUnsubscribed", ServiceRequestType.Post, userId);
		}

		#endregion
	}
}