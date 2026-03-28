using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Citation
{
	/// <summary>
	/// Citation acknowledgment repository interface
	/// </summary>
	public interface ICitationAcknowledgmentRepository
	{
		#region Properties

		/// <summary>
		/// Gets or sets the connection string.
		/// </summary>
		/// <value>
		/// The connection string.
		/// </value>
		string ConnectionString { get; set; }

		#endregion

		#region Methods

		/// <summary>        
		/// Adds the citation acknowledgment.
		/// </summary>
		/// <param name="citation">The citation.</param>
		/// <returns>
		/// Returns Citation Acknowledgment Id
		/// </returns>
		long CreateCitationAcknowledgment(CitationAcknowledgment citation);

		/// <summary>
		/// Gets the acknowledgment.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="status">The status.</param>
		/// <returns>
		/// Return acknowledgment
		/// </returns>
		CitationAcknowledgment GetAcknowledgment(string uniqueId, string status);

		/// <summary>
		/// Acknowledged the specified unique identifier.
		/// </summary>
		/// <param name="acknowledgmentId">The acknowledgment identifier.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="status">The status.</param>
		void Acknowledged(long acknowledgmentId, long? dossierId, string status);

		/// <summary>
		/// Deletes the citation acknowledgment by company ids.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		void DeleteByCompanyIds(ICollection<int> companyIds);

		/// <summary>
		/// Deletes the citation acknowledgment by user ids.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		void DeleteByUserIds(ICollection<int> userIds);

		/// <summary>
		/// Updates the email sent on.
		/// </summary>
		/// <param name="acknowledgmentId">The acknowledgment identifier.</param>
		void UpdateEmailSentOn(long acknowledgmentId);

		/// <summary>
		/// Updates the original document deleted on.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		void UpdateOriginalDocumentDeletedOn(string uniqueId);

		/// <summary>
		/// Gets the acknowledgment details.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns Citation acknowledgment
		/// </returns>
		CitationAcknowledgment GetAcknowledgmentDetails(string uniqueId, int userId);

		/// <summary>
		/// Updates the highlighted document uploaded on.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		void UpdateHighlightedDocumentUploadedOn(string uniqueId);

		/// <summary>
		/// Updates the highlighted document deleted on.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		void UpdateHighlightedDocumentDeletedOn(string uniqueId);

		/// <summary>
		/// Gets the highlighted citations.
		/// </summary>
		/// <param name="hours">The hours.</param>
		/// <returns>
		/// Returns collection of the highlighted citations.
		/// </returns>
		ICollection<CitationAcknowledgmentDto> GetHighlightedCitations(int hours);

		#endregion
	}
}