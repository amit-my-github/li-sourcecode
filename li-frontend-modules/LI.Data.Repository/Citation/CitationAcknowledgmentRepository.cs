using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Citation
{
	/// <summary>
	/// Citation acknowledgment repository
	/// </summary>
	public class CitationAcknowledgmentRepository : RepositoryBase, ICitationAcknowledgmentRepository
	{
		#region Methods

		/// <summary>
		/// Adds the citation acknowledgment.
		/// </summary>
		/// <param name="citation">The citation.</param>
		/// <returns>
		/// Returns Acknowledgment Id
		/// </returns>
		public long CreateCitationAcknowledgment(CitationAcknowledgment citation)
		{
			var id = 0L;
			if (citation != null)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					ctx.CitationAcknowledgments.Add(citation);
					ctx.SaveChanges();
					id = citation.Id;
				}
			}
			return id;
		}

		/// <summary>
		/// Gets the acknowledgment.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="status">The status.</param>
		/// <returns>
		/// Return acknowledgment
		/// </returns>
		public CitationAcknowledgment GetAcknowledgment(string uniqueId, string status)
		{
			CitationAcknowledgment acknowledgment = null;
			if (!string.IsNullOrWhiteSpace(uniqueId))
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var query = ctx.CitationAcknowledgments.Where(x => x.UniqueId == uniqueId);
					if (!string.IsNullOrWhiteSpace(status))
					{
						query = query.Where(x => x.Status == status);
					}
					acknowledgment = query.Select(x => x).FirstOrDefault();
				}
			}
			return acknowledgment;
		}

		/// <summary>
		/// Acknowledged the specified unique identifier.
		/// </summary>
		/// <param name="acknowledgmentId">The acknowledgment identifier.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="status">The status.</param>
		public void Acknowledged(long acknowledgmentId, long? dossierId, string status)
		{
			if (acknowledgmentId > 0 && !string.IsNullOrWhiteSpace(status))
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var citationAcknowledgment = ctx.CitationAcknowledgments.Where(x => x.Id == acknowledgmentId).Select(x => x).FirstOrDefault();
					if (citationAcknowledgment != null)
					{
						if (dossierId.HasValue && dossierId.Value > 0)
						{
							citationAcknowledgment.DossierId = dossierId.Value;
						}
						citationAcknowledgment.Status = status;
						citationAcknowledgment.DateProcessed = DateTime.Now;
						ctx.SaveChanges();
					}
				}
			}
		}

		/// <summary>
		/// Deletes the citation acknowledgment by company ids.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		public void DeleteByCompanyIds(ICollection<int> companyIds)
		{
			if (companyIds != null && companyIds.Count > 0)
			{
				const string sqlQuery = "DELETE FROM CitationAcknowledgment WHERE UserId IN (select UserID from AppUser where CompID IN ({0}))";
				using (var db = new DatabaseHelper(ConnectionString))
				{
					var param = db.AddParameters("c", companyIds);
					db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
				}
			}
		}

		/// <summary>
		/// Deletes the citation acknowledgment by user ids.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteByUserIds(ICollection<int> userIds)
		{
			if (userIds != null && userIds.Count > 0)
			{
				const string sqlQuery = "DELETE FROM CitationAcknowledgment WHERE UserId IN ({0})";
				using (var db = new DatabaseHelper(ConnectionString))
				{
					var param = db.AddParameters("c", userIds);
					db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
				}
			}
		}

		/// <summary>
		/// Updates the email sent on.
		/// </summary>
		/// <param name="acknowledgmentId">The acknowledgment identifier.</param>
		public void UpdateEmailSentOn(long acknowledgmentId)
		{
			if (acknowledgmentId > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var citationAcknowledgment = ctx.CitationAcknowledgments.Where(x => x.Id == acknowledgmentId).Select(x => x).FirstOrDefault();
					if (citationAcknowledgment != null)
					{
						citationAcknowledgment.EmailSentOn = DateTime.Now;
						ctx.SaveChanges();
					}
				}
			}
		}

		/// <summary>
		/// Updates the original document deleted on.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		public void UpdateOriginalDocumentDeletedOn(string uniqueId)
		{
			if (!string.IsNullOrWhiteSpace(uniqueId))
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var citationAcknowledgment = ctx.CitationAcknowledgments.Where(x => x.UniqueId.Equals(uniqueId)).Select(x => x).FirstOrDefault();
					if (citationAcknowledgment != null)
					{
						citationAcknowledgment.OriginalDocumentDeletedOn = DateTime.Now;
						ctx.SaveChanges();
					}
				}
			}
		}

		/// <summary>
		/// Updates the highlighted document uploaded on.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		public void UpdateHighlightedDocumentUploadedOn(string uniqueId)
		{
			if (!string.IsNullOrWhiteSpace(uniqueId))
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var citationAcknowledgment = ctx.CitationAcknowledgments.Where(x => x.UniqueId.Equals(uniqueId)).Select(x => x).FirstOrDefault();
					if (citationAcknowledgment != null)
					{
						citationAcknowledgment.HighlightedDocumentUploadedOn = DateTime.Now;
						ctx.SaveChanges();
					}
				}
			}
		}

		/// <summary>
		/// Gets the acknowledgment details.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns Citation acknowledgment
		/// </returns>
		public CitationAcknowledgment GetAcknowledgmentDetails(string uniqueId, int userId)
		{
			if (!string.IsNullOrWhiteSpace(uniqueId) && userId > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					return ctx.CitationAcknowledgments.FirstOrDefault(x => x.UserId == userId && x.UniqueId.Equals(uniqueId));
				}
			}
			return null;
		}

		/// <summary>
		/// Updates the highlighted document deleted on.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		public void UpdateHighlightedDocumentDeletedOn(string uniqueId)
		{
			if (!string.IsNullOrWhiteSpace(uniqueId))
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var citationAcknowledgment = ctx.CitationAcknowledgments.Where(x => x.UniqueId.Equals(uniqueId)).Select(x => x).FirstOrDefault();
					if (citationAcknowledgment != null)
					{
						citationAcknowledgment.HighlightedDocumentDeletedOn = DateTime.Now;
						ctx.SaveChanges();
					}
				}
			}
		}

		/// <summary>
		/// Gets the acknowledgment data.
		/// </summary>
		/// <param name="hours">The hours.</param>
		/// <returns>
		/// Returns Citation acknowledgment
		/// </returns>
		public ICollection<CitationAcknowledgmentDto> GetHighlightedCitations(int hours)
		{
			var cleanupTimestamp = DateTime.Now.AddHours(-hours);
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.CitationAcknowledgments.Join(ctx.AppUsers, citation => citation.UserId, appuser => appuser.UserID, (citation, appuser) => new { Citation = citation, AppUser = appuser }).Where(x => x.Citation.HighlightedDocumentUploadedOn != null && x.Citation.HighlightedDocumentUploadedOn < cleanupTimestamp && x.Citation.HighlightedDocumentDeletedOn.Equals(null)).Select(x=> new CitationAcknowledgmentDto
				{
					UniqueId = x.Citation.UniqueId,
					CompanyId = x.AppUser.CompID,
				}).ToList();
			}
		}

		#endregion
	}
}
