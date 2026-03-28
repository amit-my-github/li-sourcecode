using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
	/// <summary>
	/// Interface for the user preferences service proxy.
	/// </summary>
	public interface IUserPreferencesServiceProxy : IServiceProxyBase
	{
		#region Methods

		/// <summary>
		/// Saves the source page sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		void SaveSourcePageSortingPreference(UserPreferenceRequest request);

		/// <summary>
		/// Gets the widgets on PHP list.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns User preference response
		/// </returns>
		UserPreferenceResponse GetWidgetsOnPhpList(int userId);

		/// <summary>
		/// Saves the dossier sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		void SaveDossierSortingPreference(UserPreferenceRequest request);

		/// <summary>
		/// Saves the alert sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		void SaveAlertSortingPreference(UserPreferenceRequest request);

		/// <summary>
		/// Saves the multi view option preference.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Response status
		/// </returns>
		string SaveMultiviewOptionPreference(UserPreferenceRequest request);

		/// <summary>
		/// Sets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		void SetWettenDocumentOpenPreference(int userId);

		/// <summary>
		/// Determines whether is wetten document open preference set for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		///   <c>true</c> if wetten document open preference is set for the specified user identifier; otherwise, <c>false</c>.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		bool IsWettenDocumentOpenPreferenceSet(int userId);

		/// <summary>
		/// Updates the wetten document open preference.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns status of update operation
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		string UpdateWettenDocumentOpenPreference(DocumentOpenPreferenceRequest request);

		/// <summary>
		/// Gets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns wetten document open preference of user.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		string GetWettenDocumentOpenPreference(int userId);

		/// <summary>
		/// Sets the field for unsubscribing nps email.   
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		string SetNpsEmailUnsubscribed(int userId);

		#endregion

	}
}