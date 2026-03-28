using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
	/// <summary>
	/// Interface for the user preferences manager.
	/// </summary>
	public interface IUserPreferencesManager : IBusinessBase
	{
		#region Methods

		/// <summary>
		/// Saves the source page sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		void SaveSourcePageSortingPreference(UserPreferenceRequest request);

		/// <summary>
		/// Saves the user preferences.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		void SaveUserPreferences(int userId);

		/// <summary>
		/// Gets the widgets on PHP list.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns User preference response
		/// </returns>
		UserPreferenceResponse GetWidgetsOnPhpList(int userId);

		/// <summary>
		/// Gets the user profile.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns detail of user by given user identifier.
		/// </returns>
		UserProfileResponse GetUserProfile(int userId);

		/// <summary>
		/// Updates the specified request data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>Returns the status after updating the user preferences</returns>
		UpdateUserProfileResponse Update(UpdateUserProfileRequest request);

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
		/// Return response status
		/// </returns>
		string SaveMultiviewOptionPreference(UserPreferenceRequest request);

		/// <summary>
		/// Updates the user email.
		/// </summary>
		/// <param name="emailVerificationData">The email verification data.</param>
		/// <returns>
		/// Return user status
		/// </returns>
		string UpdateUserEmail(EmailVerificationRequest emailVerificationData);

		/// <summary>
		/// Sets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		void SetWettenDocumentOpenPreference(int userId);

		/// <summary>
		/// Updates the wetten document open preference.
		/// </summary>
		/// <param name="documentOpenPreferenceRequest">The document open preference request.</param>
		/// <returns>
		/// Returns status of update operation
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		string UpdateWettenDocumentOpenPreference(DocumentOpenPreferenceRequest documentOpenPreferenceRequest);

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