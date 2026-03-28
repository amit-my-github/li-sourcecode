using LI.Data.Entity;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Interface for the citation email sender.
	/// </summary>
	/// <seealso cref="IBusinessBase" />
	public interface ICitationEmailSender : IBusinessBase
	{
		#region methods		

		/// <summary>
		/// Sends the mail.
		/// </summary>
		/// <param name="citationAcknowledgment">The citation acknowledgment.</param>
		/// <param name="email">The email.</param>
		/// <param name="documentsCount">The documents count.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="templateKey">The template key.</param>
		void SendMail(CitationAcknowledgment citationAcknowledgment, string email, int documentsCount, long? dossierId, string templateKey);

		/// <summary>
		/// Sends the no citations found mail.
		/// </summary>
		/// <param name="toEmail">To email.</param>
		/// <param name="uiCultureCode">The UI culture code.</param>
		void SendNoCitationsFoundMail(string toEmail, string uiCultureCode);

		#endregion

	}
}
