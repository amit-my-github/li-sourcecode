using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Dossier
{
	/// <summary>
	/// Dossier document repository class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	public class DossierDocRepository : RepositoryBase, IDossierDocRepository
	{
		#region Methods

		/// <summary>
		/// Gets the dossier document count.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns document count
		/// </returns>
		public int GetDossierDocumentCount(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Count(item => item.DossierID == dossierId && item.DocType != DossierDocumentType.Header);
			}
		}

		/// <summary>
		/// Gets the total sub dossier count.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns total sub dossier count.
		/// </returns>
		public int GetTotalSubDossierCount(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Count(d => d.AddedBy == userId && d.DocType == DossierDocumentType.Header);
			}
		}

		/// <summary>
		/// Gets the minimum sorting priority for dossier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns minimum dossier sorting priority
		/// </returns>
		public int? GetMinimumSortingPriorityForDossier(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(item => item.DossierID == dossierId).Min(item => item.SortingPrio);
			}
		}

		/// <summary>
		/// Shifts the dossier document sorting priority.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="sortingPriority">The sorting prio.</param>
		public void ShiftDossierDocumentSortingPriority(long dossierId, int sortingPriority)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var dossierDocsForShift = ctx.DossierDocs.Where(item => item.DossierID == dossierId && item.SortingPrio > sortingPriority).ToList();
				if (dossierDocsForShift.HasItem())
				{
					foreach (var item in dossierDocsForShift)
					{
						item.SortingPrio = item.SortingPrio + 1;
					}
				}

				ctx.SaveChanges();
			}
		}

		/// <summary>
		/// Adds the dossier document.
		/// </summary>
		/// <param name="dossierDocument">The dossier document.</param>
		public void AddDossierDocument(DossierDoc dossierDocument)
		{
			if (dossierDocument != null)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					ctx.DossierDocs.Add(dossierDocument);
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Adds the dossier document.
		/// </summary>
		/// <param name="dossierDocuments">The dossier documents.</param>
		public void AddDossierDocument(ICollection<DossierDoc> dossierDocuments)
		{
			if (dossierDocuments != null && dossierDocuments.Count > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					ctx.DossierDocs.AddRange(dossierDocuments);
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Gets the documents by dossier.
		/// </summary>
		/// <param name="dossierDocumentCriteria">The dossier document criteria.</param>
		/// <param name="excludedTagIds">The excluded tag ids.</param>
		/// <param name="includedTagIds">The included tag ids.</param>
		/// <returns>
		/// Returns all documents of given dossier after applying filters.
		/// </returns>
		public DataSet GetDocumentsByDossier(DossierDocumentCriteria dossierDocumentCriteria, ICollection<long> excludedTagIds, ICollection<ICollection<long>> includedTagIds)
		{
			if (dossierDocumentCriteria != null)
			{
				using (var objDb = new DatabaseHelper(ConnectionString))
				{
					var sql = "SELECT * FROM ( ";
					sql += "SELECT DossierDoc.ID, DossierDoc.DocumentID, DossierDoc.DocAddedDate, IsNull(DossierDoc.SortingPrio, 0) AS SortingPrio FROM Dossier INNER JOIN DossierDoc on Dossier.ID=DossierDoc.DossierID ";
					var documentTypesWhereConditions = new List<string> { DossierDocumentType.Catalog };
					if (!dossierDocumentCriteria.IsRequestForCatalogDocuments)
					{
						documentTypesWhereConditions.AddRange(new[] { DossierDocumentType.ParliamentHistoryLaw, DossierDocumentType.DocRef, DossierDocumentType.General, DossierDocumentType.Source });
					}
					sql += "WHERE Dossier.MarkDeleted=0 and Dossier.ID=@DossierId and DossierDoc.DocType in (" + documentTypesWhereConditions.ToSingleQuotedSqlParameters() + ") ";
					sql += dossierDocumentCriteria.LastSearchDate.HasValue && !dossierDocumentCriteria.IsTimeCheck ? "AND (DocAddedDate > @FormattedLastSearchDate) " : string.Empty;
					sql += dossierDocumentCriteria.LastSearchDate.HasValue && dossierDocumentCriteria.IsTimeCheck ? "AND (cast(convert(varchar,DocAddedDate,120) as DATETIME) > @FormattedLastSearchCheckDate) " : string.Empty;
					sql += "UNION ";
					sql += "SELECT DossierDoc.ID, DossierNote.DocumentID, DossierDoc.DocAddedDate, IsNull(DossierDoc.SortingPrio, 0) AS SortingPrio FROM Dossier INNER JOIN DossierDoc on Dossier.ID=DossierDoc.DossierID LEFT OUTER JOIN DossierNote on DossierDoc.DossierNoteID=DossierNote.ID ";
					sql += "WHERE Dossier.MarkDeleted=0 and Dossier.ID=@DossierId and DossierDoc.DocType='" + DossierDocumentType.Note + "' and DossierNote.Status='" + DossierNoteStatus.Processed + "' ";
					sql += dossierDocumentCriteria.IsSendNewsletterCall ? "and (DossierNote.IsPublic <> 0)" : "and (DossierNote.IsPublic = 1 or DossierNote.UserID = @UserId)";
					sql += dossierDocumentCriteria.LastSearchDate.HasValue && !dossierDocumentCriteria.IsTimeCheck ? "AND (DocAddedDate > @FormattedLastSearchDate OR DossierNote.DateModified > @FormattedLastSearchDate OR DossierNote.DateAdded > @FormattedLastSearchDate) " : string.Empty;
					sql += dossierDocumentCriteria.LastSearchDate.HasValue && dossierDocumentCriteria.IsTimeCheck ? "AND (cast(convert(varchar,DocAddedDate,120) as DATETIME) > @FormattedLastSearchCheckDate OR cast(convert(varchar,DossierNote.DateModified,120) as DATETIME) > @FormattedLastSearchCheckDate OR cast(convert(varchar,DossierNote.DateAdded,120) as DATETIME) > @FormattedLastSearchCheckDate) " : string.Empty;
					sql += ") as T ";
					var queryFilter = GetTagFilterQuery(excludedTagIds, includedTagIds, objDb);

					var subDossierSortingPriorityFilter = GetSubDossierSortingPriorityFilter(dossierDocumentCriteria.MinSortingPriority, dossierDocumentCriteria.MaxSortingPriority);
					if (!string.IsNullOrWhiteSpace(subDossierSortingPriorityFilter))
					{
						queryFilter = !string.IsNullOrWhiteSpace(queryFilter) ? queryFilter + " AND " + subDossierSortingPriorityFilter : subDossierSortingPriorityFilter;
					}

					if (dossierDocumentCriteria.DocumentIds.HasItem())
					{
						var documentIdParam = string.Join(",", dossierDocumentCriteria.DocumentIds.Select(x => "'" + x.ToSafeSqlString() + "'"));
						queryFilter = !string.IsNullOrWhiteSpace(queryFilter) ? queryFilter + " AND DocumentID in (" + documentIdParam + ")" : " DocumentID in (" + documentIdParam + ")";
					}

					if (!string.IsNullOrWhiteSpace(queryFilter))
					{
						sql += "WHERE " + queryFilter;
					}

					if (string.Equals(dossierDocumentCriteria.SortBy, DossierSortOrder.DateAddedDesc, StringComparison.OrdinalIgnoreCase))
					{
						sql += " ORDER BY DocAddedDate DESC, ID DESC";
					}
					else
					{
						sql += " ORDER BY SortingPrio,ID DESC";
					}

					objDb.AddParameter("@DossierId", dossierDocumentCriteria.DossierId);
					objDb.AddParameter("@UserId", dossierDocumentCriteria.UserId);
					AddParameter(dossierDocumentCriteria.MinSortingPriority, dossierDocumentCriteria.MaxSortingPriority, dossierDocumentCriteria.LastSearchDate, dossierDocumentCriteria.IsTimeCheck, objDb);
					return objDb.ExecuteDataSet(sql);
				}
			}
			return null;
		}

		/// <summary>
		/// Adds the parameter.
		/// </summary>
		/// <param name="minSortingPriority">The minimum sorting priority.</param>
		/// <param name="maxSortingPriority">The maximum sorting priority.</param>
		/// <param name="lastSearchDate">The last search date.</param>
		/// <param name="isTimeCheck">if set to true, if is time check.</param>
		/// <param name="objDb">The object database.</param>
		private static void AddParameter(int? minSortingPriority, int? maxSortingPriority, DateTime? lastSearchDate, bool isTimeCheck, DatabaseHelper objDb)
		{
			if (minSortingPriority.HasValue)
			{
				objDb.AddParameter("@MinimumSortingPriority", minSortingPriority.Value);
			}

			if (maxSortingPriority.HasValue)
			{
				objDb.AddParameter("@MaximumSortingPriority", maxSortingPriority.Value);
			}

			if (lastSearchDate.HasValue && !isTimeCheck)
			{
				objDb.AddParameter("@FormattedLastSearchDate", lastSearchDate.Value);
			}

			if (lastSearchDate.HasValue && isTimeCheck)
			{
				objDb.AddParameter("@FormattedLastSearchCheckDate", lastSearchDate.Value.ToString(CultureInfo.InvariantCulture));
			}
		}

		/// <summary>
		/// Gets the documents having attached notes.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns dossier document
		/// </returns>
		public DataSet GetDocumentsHavingAttachedNotes(long dossierId, int userId)
		{
			DataSet attachedNoteDetails;
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var sql = "SELECT DD.DocumentID as DocumentId, DN.DocumentID as DossierNoteDocumentId, DD.SortingPrio ";
				sql += "FROM dossiernote DN INNER JOIN dossierdoc DD on DN.DossierDocID = DD.id ";
				sql += "WHERE DD.DossierID=@DossierId AND DN.status='PROCESSED' AND (DN.IsPublic=1 OR DN.UserID=@UserId)";
				objDb.AddParameter("@DossierId", dossierId);
				objDb.AddParameter("@UserId", userId);
				attachedNoteDetails = objDb.ExecuteDataSet(sql);
			}

			return attachedNoteDetails;
		}

		/// <summary>
		/// Gets the dossier document detail.
		/// </summary>
		/// <param name="documentIds">The document ids.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns dossier document details
		/// </returns>
		public ICollection<DossierDocDTO> GetDossierDocDetail(ICollection<string> documentIds, long dossierId)
		{
			List<DossierDocDTO> dossierDocumentDetail = null;
			if (documentIds.HasItem())
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					dossierDocumentDetail = ctx.DossierDocs.Where(item => item.DossierID == dossierId && documentIds.Contains(item.DocumentID)).Select(item => new DossierDocDTO { DocumentID = item.DocumentID, ID = item.ID, SortingPrio = item.SortingPrio, DocAddedDate = item.DocAddedDate }).ToList();
				}
			}

			return dossierDocumentDetail;
		}

		/// <summary>
		/// Gets the unassigned documents maximum sorting priority.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns sorting priority
		/// </returns>
		public int? GetUnassignedDocumentsMaximumSortingPriority(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(doc => doc.DossierID == dossierId && doc.DocType == DossierDocumentType.Header).OrderBy(doc => doc.SortingPrio).Select(doc => doc.SortingPrio).FirstOrDefault();
			}
		}

		/// <summary>
		/// Gets the next sub dossiers sorting priority.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="subDossierId">The sub dossier identifier.</param>
		/// <returns>
		/// Returns sorting priority
		/// </returns>
		public DataSet GetNextSubDossiersSortingPriority(long dossierId, long subDossierId)
		{
			DataSet sortingPriority;
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				const string sql = "SELECT SortingPrio FROM DossierDoc WHERE DossierID=@DossierId and DocType='" + DossierDocumentType.Header + "' and SortingPrio>=(SELECT SortingPrio FROM DossierDoc WHERE ID=@SubDossierId) order by SortingPrio";
				objDb.AddParameter("@DossierId", dossierId);
				objDb.AddParameter("@SubDossierId", subDossierId);
				sortingPriority = objDb.ExecuteDataSet(sql);
			}

			return sortingPriority;
		}

		/// <summary>
		/// Moves to archive dossier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="archiveDossierId">The archive dossier identifier.</param>
		public void MoveToArchiveDossier(long dossierId, long archiveDossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				// add documents except header
				var dossierDocuments = (from dossierDoc in ctx.DossierDocs
										where dossierDoc.DossierID == dossierId
										select dossierDoc).ToList();
				if (dossierDocuments.Count <= 0) return;
				var dossierDocItems = dossierDocuments.Where(doc => doc.DocType != DossierDocumentType.Header).ToList();
				if (dossierDocItems.Count > 0)
				{
					foreach (var dossierDocItem in dossierDocItems)
					{
						if (dossierDocItem.DocType == DossierDocumentType.Note)
						{
							var isNotePublic = ctx.DossierNotes.FirstOrDefault(x => x.ID == dossierDocItem.DossierNoteID);
							if (isNotePublic != null && isNotePublic.IsPublic)
							{
								dossierDocItem.DossierID = archiveDossierId;
							}
						}
						else
						{
							dossierDocItem.DossierID = archiveDossierId;
						}
					}
					ctx.SaveChanges();
				}

				// add headers
				var dossierDocHeaderItems = dossierDocuments.Where(doc => doc.DocType == DossierDocumentType.Header).ToList();
				if (dossierDocHeaderItems.Count <= 0) return;
				var dossierDocs = dossierDocHeaderItems.Select(dossierDocHeaderItem => new DossierDoc { DossierID = archiveDossierId, DocType = dossierDocHeaderItem.DocType, DocumentID = dossierDocHeaderItem.DocumentID, DocAddedDate = dossierDocHeaderItem.DocAddedDate, SortingPrio = dossierDocHeaderItem.SortingPrio, DossierHeaderID = dossierDocHeaderItem.DossierHeaderID, DossierNoteID = dossierDocHeaderItem.DossierNoteID, RefDossierHeaderAlertMappingID = dossierDocHeaderItem.RefDossierHeaderAlertMappingID }).ToList();
				if (dossierDocs.Count > 0)
				{
					ctx.DossierDocs.AddRange(dossierDocs);
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Copies to archive dossier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="archiveDossierId">The archive dossier identifier.</param>
		public void CopyToArchiveDossier(long dossierId, long archiveDossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var dossierDocuments = (from dossierDoc in ctx.DossierDocs where dossierDoc.DossierID == dossierId select dossierDoc).ToList();
				foreach (var dossierDocItem in dossierDocuments.Select(dossier => new DossierDoc { DossierID = archiveDossierId, DocType = dossier.DocType, DocumentID = dossier.DocumentID, DocAddedDate = dossier.DocAddedDate, SortingPrio = dossier.SortingPrio, DossierHeaderID = dossier.DossierHeaderID, DossierNoteID = dossier.DossierNoteID, RefDossierHeaderAlertMappingID = dossier.RefDossierHeaderAlertMappingID }))
				{
					if (string.Equals(dossierDocItem.DocType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase))
					{
						var note = ctx.DossierNotes.FirstOrDefault(x => x.ID == dossierDocItem.DossierNoteID);
						if (note != null && note.IsPublic)
						{
							ctx.DossierDocs.Add(dossierDocItem);
						}
					}
					else
					{
						ctx.DossierDocs.Add(dossierDocItem);
					}

					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Changes the public dossier note.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		public void ChangePublicDossierNote(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var dossierDocuments = (from dossierDoc in ctx.DossierDocs where dossierDoc.DossierID == dossierId && dossierDoc.DocType == DossierDocumentType.Note select dossierDoc).ToList();
				foreach (var dossierDocItem in dossierDocuments)
				{
					var note = ctx.DossierNotes.FirstOrDefault(x => x.ID == dossierDocItem.DossierNoteID);
					if (note != null && note.IsPublic)
					{
						note.UserID = dossierDocItem.AddedBy ?? 0;
						var dossierNoteId = CreateDossierNote(note);
						dossierDocItem.DossierNoteID = dossierNoteId;
					}

					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Creates the dossier note.
		/// </summary>
		/// <param name="note">The note.</param>
		/// <returns>
		/// Returns dossier note identifier
		/// </returns>
		private static long CreateDossierNote(DossierNote note)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var dossierNote = new DossierNote
				{
					Uuid = Guid.NewGuid().ToString(),
					Title = note.Title,
					Text = note.Text,
					DateAdded = note.DateAdded,
					DateModified = note.DateModified,
					IsPublic = true,
					Status = DossierNoteStatus.Pending,
					SortPrio = note.SortPrio,
					Authors = note.Authors,
					Url = note.Url,
					PublicationDate = note.PublicationDate,
					UserID = note.UserID
				};
				ctx.DossierNotes.Add(dossierNote);
				ctx.SaveChanges();
				return dossierNote.ID;
			}
		}

		/// <summary>
		/// Gets the document identifier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="documentType">Type of the document.</param>
		/// <returns>
		/// Returns list of documents Ids based on doc type value
		/// </returns>
		public ICollection<string> GetDocumentIds(long dossierId, string documentType)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(doc => doc.DocType == documentType && doc.DossierID == dossierId).Select(doc => doc.DocumentID).ToList();
			}
		}

		/// <summary>
		/// Gets the document ids.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns the document ids.
		/// </returns>
		public ICollection<string> GetDocumentIds(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(doc => doc.DossierID == dossierId && !doc.DocumentID.Equals(null)).Select(doc => doc.DocumentID).ToList();
			}
		}

		/// <summary>
		/// Gets the document ids.
		/// </summary>
		/// <param name="dossierIds">The dossier ids.</param>
		/// <returns>
		/// Returns document ids.
		/// </returns>
		public ICollection<string> GetDocumentIds(ICollection<long> dossierIds)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(x => dossierIds.Contains(x.DossierID) && x.DocType == DossierDocumentType.Source).Select(x => x.DocumentID).ToList();
			}
		}

		/// <summary>
		/// Gets the sub dossier sorting priority filter.
		/// </summary>
		/// <param name="minimumSortingPriority">The minimum sorting priority.</param>
		/// <param name="maximumSortingPriority">The maximum sorting priority.</param>
		/// <returns>
		/// Returns sub dossier sorting priority filter
		/// </returns>
		private static string GetSubDossierSortingPriorityFilter(int? minimumSortingPriority, int? maximumSortingPriority)
		{
			var subDossierSortingPriorityFilter = minimumSortingPriority.HasValue ? "SortingPrio >@MinimumSortingPriority" : string.Empty;
			if (maximumSortingPriority.HasValue)
			{
				subDossierSortingPriorityFilter = !string.IsNullOrWhiteSpace(subDossierSortingPriorityFilter) ? subDossierSortingPriorityFilter + " AND " : subDossierSortingPriorityFilter;
				subDossierSortingPriorityFilter += "SortingPrio <@MaximumSortingPriority";
			}

			return subDossierSortingPriorityFilter;
		}

		/// <summary>
		/// Gets the sub dossier identifier.
		/// </summary>
		/// <param name="documentId">The document identifier.</param>
		/// <returns>
		/// Returns sub dossier id
		/// </returns>
		public long GetSubDossierId(long documentId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(document => document.DocType == DossierDocumentType.Header && document.ID == documentId).Select(doc => doc.DossierHeaderID.Value).FirstOrDefault();
			}
		}

		/// <summary>
		/// Gets the identifier by document identifier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="documentId">The document identifier.</param>
		/// <returns>
		/// Returns identifier
		/// </returns>
		public long? GetIdByDocumentId(long dossierId, string documentId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(d => d.DossierID == dossierId && d.DocumentID == documentId).Select(d => d.ID).FirstOrDefault();
			}
		}

		/// <summary>
		/// Determines whether the specified dossier note identifier is exist in dossier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="noteId">The note identifier.</param>
		/// <returns>
		///   <c>true</c> if the specified dossier note identifier is exist in dossier; otherwise, <c>false</c>.
		/// </returns>
		public bool IsNoteExist(long dossierId, long noteId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Count(d => d.DossierID == dossierId && d.DossierNoteID == noteId) > 0;
			}
		}

		/// <summary>
		/// Determines whether the specified identifier is exist as sub dossier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		///   <c>true</c> if the specified identifier is exist as sub dossier; otherwise, <c>false</c>.
		/// </returns>
		public bool IsSubDossierExist(long id, long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Count(d => d.ID == id && d.DossierID == dossierId && d.DocType == DossierDocumentType.Header) > 0;
			}
		}

		/// <summary>
		/// Gets the sub dossiers.
		/// </summary>
		/// <param name="dossierDocId">The dossier document identifier.</param>
		/// <returns>
		/// Returns sub dossiers.
		/// </returns>
		public DataSet GetSubDossiers(long dossierDocId)
		{
			var sqlQuery = new StringBuilder();
			sqlQuery.Append("SELECT DD.ID,DD.DossierHeaderID,DH.Name AS SubDossierName, (SELECT COUNT (ID) from Alert where MarkDeleted = 0 AND ID IN (SELECT DISTINCT AlertID FROM DossierHeaderAlertMapping WHERE DossierHeaderID = DD.DossierHeaderID AND DossierId = DD.DossierID)) AS LinkedAlertCount FROM DossierDoc DD INNER JOIN DossierHeader DH  ON DD.DossierHeaderID=DH.ID AND DD.ID=@DossierDocId LEFT OUTER JOIN DossierHeaderAlertMapping DM ON DH.ID=DM.DossierHeaderID AND DD.DossierID=DM.DossierID LEFT OUTER JOIN Alert A ON DM.AlertID=A.ID ");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@DossierDocId", dossierDocId);
				return objDb.ExecuteDataSet(sqlQuery.ToString());
			}
		}

		/// <summary>
		/// Determines whether private note exist to the specified dossier identifier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// True, if private note exist to the specified dossier identifier; otherwise, false.
		/// </returns>
		public bool IsPrivateNoteExist(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Join(ctx.DossierNotes, dossierDoc => dossierDoc.DossierNoteID, dossierNote => dossierNote.ID, (dossierDoc, dossierNote) => new { dossierDoc, dossierNote }).Count(x => x.dossierDoc.DossierID == dossierId && x.dossierDoc.DocType == DossierDocumentType.Note && !x.dossierNote.IsPublic) > 0;
			}
		}

		/// <summary>
		/// Gets the documents by dossier identifier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns the documents by dossier identifier.
		/// </returns>
		public DataSet GetDocumentsByDossierId(long dossierId)
		{
			DataSet attachedNoteDetails;
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var sql = "SELECT ID,DocumentID,DossierHeaderID,SortingPrio FROM DossierDoc WHERE DossierID=@DossierID AND DocType<>'NOTE' ";
				sql += "UNION ";
				sql += "SELECT DossierDoc.ID,ISNULL(DossierNote.DocumentID,DossierNote.UUID) AS DocumentID,DossierHeaderID,SortingPrio FROM DossierDoc INNER ";
				sql += "JOIN DossierNote ON DossierDoc.DossierNoteID=DossierNote.ID WHERE DossierDoc.DossierID=@DossierID ";
				sql += "ORDER BY SortingPrio ";
				objDb.AddParameter("@DossierId", dossierId);
				attachedNoteDetails = objDb.ExecuteDataSet(sql);
			}

			return attachedNoteDetails;
		}

		/// <summary>
		/// Updates the dossier sorting priority.
		/// </summary>
		/// <param name="dossierDocuments">The dossier documents.</param>
		public void UpdateDossierSortingPriority(ICollection<DossierDoc> dossierDocuments)
		{
			if (dossierDocuments != null && dossierDocuments.Count > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					foreach (var dossierDocument in dossierDocuments)
					{
						var documentData = ctx.DossierDocs.FirstOrDefault(c => c.ID == dossierDocument.ID);
						if (documentData != null)
						{
							documentData.SortingPrio = dossierDocument.SortingPrio;
						}
					}

					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Delete the by company identifier.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		public void DeleteByCompanyId(ICollection<int> companyIds)
		{
			const string sqlDossierDoc = "DELETE FROM DossierDoc where DossierID in (select ID from Dossier where userID in(select UserID from AppUser where CompID IN ({0})))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)companyIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierDoc, param));
			}
		}

		/// <summary>
		/// Deletes the archive by company identifier.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		public void DeleteArchiveByCompanyId(ICollection<int> companyIds)
		{
			const string sqlQuery = "DELETE FROM DossierDoc where DossierID in (select ID from Dossier where ParentNewsletterID in(select ID FROM Dossier WHERE UserID IN (select UserID from AppUser where CompID IN ({0}))))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)companyIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		/// <summary>
		/// Deletes the archive by user identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteArchiveByUserId(ICollection<int> userIds)
		{
			const string sqlQuery = "DELETE FROM DossierDoc where DossierID in (select ID from Dossier where ParentNewsletterID in(select ID FROM Dossier WHERE UserID IN ({0})))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)userIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		/// <summary>
		/// Deletes the by user identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteByUserId(ICollection<int> userIds)
		{
			const string sqlDossierDoc = "DELETE FROM DossierDoc where DossierID in (select ID from Dossier where userID IN ({0}))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)userIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierDoc, param));
			}

		}

		/// <summary>
		/// Gets the dossier document detail.
		/// </summary>
		/// <param name="documentIds">The document ids.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns the dossier document detail.
		/// </returns>
		public ICollection<DossierDocDTO> GetDossierDocumentDetail(ICollection<string> documentIds, long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs
					.GroupJoin(ctx.DossierNotes, dd => dd.DossierNoteID, dn => dn.ID, (dd, dn) => new { dd, dn })
					.SelectMany(x => x.dn.DefaultIfEmpty(), (dossierDoc, dossierNote) => new { dossierDoc, dossierNote })
					.Where(y => y.dossierDoc.dd.DossierID.Equals(dossierId) && (documentIds.Contains(y.dossierDoc.dd.DocumentID) || documentIds.Contains(y.dossierNote.DocumentID)))
					.Select(item => new DossierDocDTO { DocumentID = item.dossierDoc.dd.DocumentID, DossNoteDocumentId = item.dossierNote.DocumentID, SortingPrio = item.dossierDoc.dd.SortingPrio }).ToList();
			}
		}

		/// <summary>
		/// Gets the dossier document detail.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>Return dossier document detail</returns>
		public DataSet GetDossierDocumentDetail(long dossierId)
		{
			var sqlQuery = new StringBuilder();
			sqlQuery.Append("SELECT ID,DocumentID,DossierHeaderID,SortingPrio FROM DossierDoc WHERE DossierID=@DossierID ");
			sqlQuery.Append("UNION ");
			sqlQuery.Append("SELECT DossierDoc.ID,ISNULL(DossierNote.DocumentID,DossierNote.UUID) AS DocumentID,DossierHeaderID,SortingPrio FROM DossierDoc INNER  ");
			sqlQuery.Append("JOIN DossierNote ON DossierDoc.DossierNoteID=DossierNote.ID WHERE DossierDoc.DossierID=@DossierID ");
			sqlQuery.Append("ORDER BY SortingPrio ");
			using (var db = new DatabaseHelper(ConnectionString))
			{
				db.AddParameter("@DossierID", dossierId);
				return db.ExecuteDataSet(sqlQuery.ToString());
			}
		}

		/// <summary>
		/// Gets the public pending notes title.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns list of titles
		/// </returns>
		public ICollection<string> GetPublicPendingNotesTitle(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Join(ctx.DossierNotes, dossierDoc => dossierDoc.DossierNoteID, dossierNote => dossierNote.ID, (dossierDoc, dossierNote) => new { dossierDoc, dossierNote }).Where(x => x.dossierDoc.DossierID == dossierId && x.dossierDoc.DocType == DossierDocumentType.Note && x.dossierNote.IsPublic && x.dossierNote.Status == "PENDING").Select(x => x.dossierNote.Title).ToList();
			}
		}

		/// <summary>
		/// Deletes the by archive created by.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteByArchiveCreatedBy(ICollection<int> userIds)
		{
			const string sqlDossierDoc = "DELETE from DossierDoc where DossierID in (select Id from dossier where ArchiveCreatedBy IN ({0}))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)userIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierDoc, param));
			}

		}

		/// <summary>
		/// Updates the dossier sorting priority by document identifier.
		/// </summary>
		/// <param name="dossierDocuments">The dossier documents.</param>
		public void UpdateDossierSortingPriorityByDocumentId(ICollection<DossierDoc> dossierDocuments)
		{
			if (dossierDocuments != null && dossierDocuments.Count > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					foreach (var dossierDocument in dossierDocuments)
					{
						var documentData = ctx.DossierDocs.FirstOrDefault(c => c.DossierID == dossierDocument.DossierID && c.DocumentID == dossierDocument.DocumentID);
						if (documentData != null)
						{
							documentData.SortingPrio = dossierDocument.SortingPrio;
						}
					}

					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Updates the dossier sorting priority by dossier note identifier.
		/// </summary>
		/// <param name="dossierDocuments">The dossier documents.</param>
		public void UpdateDossierSortingPriorityByDossierNoteId(ICollection<DossierDoc> dossierDocuments)
		{
			if (dossierDocuments != null && dossierDocuments.Count > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					foreach (var dossierDocument in dossierDocuments)
					{
						var documentData = ctx.DossierDocs.FirstOrDefault(c => c.DossierID == dossierDocument.DossierID && c.DossierNoteID == dossierDocument.DossierNoteID);
						if (documentData != null)
						{
							documentData.SortingPrio = dossierDocument.SortingPrio;
						}
					}

					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Gets the dossier header identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns the dossier header identifier.
		/// </returns>
		public long? GetDossierHeaderId(long id)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.FirstOrDefault(x => x.ID == id)?.DossierHeaderID;
			}
		}

		/// <summary>
		/// Update by identifier.
		/// </summary>
		/// <param name="dossierDocument">The dossier document.</param>
		public void UpdateById(DossierDoc dossierDocument)
		{
			if (dossierDocument != null)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var documentData = ctx.DossierDocs.FirstOrDefault(c => c.ID == dossierDocument.ID);
					if (documentData != null)
					{
						documentData.SortingPrio = dossierDocument.SortingPrio;
						documentData.DossierHeaderID = dossierDocument.DossierHeaderID;
					}

					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Adds the specified dossier document.
		/// </summary>
		/// <param name="dossierDocument">The dossier document.</param>
		/// <returns>
		/// Returns the identifier of the inserted record.
		/// </returns>
		public long? Add(DossierDoc dossierDocument)
		{
			long? id = null;
			if (dossierDocument != null)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					ctx.DossierDocs.Add(dossierDocument);
					ctx.SaveChanges();
					id = dossierDocument.ID;
				}
			}

			return id;
		}

		/// <summary>
		/// Deletes the Detached note record.
		/// </summary>
		/// <param name="dossierNoteId">The dossier note identifier.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns Boolean
		/// </returns>
		public void DeleteByNoteId(long dossierNoteId, long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var record = ctx.DossierDocs.FirstOrDefault(item => item.DossierNoteID == dossierNoteId && item.DossierID == dossierId);
				if (record != null)
				{
					ctx.DossierDocs.Remove(record);
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Deletes the dossier document by identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteDossierDocByUserId(ICollection<int> userIds)
		{
			const string sqlDossierDoc = "DELETE FROM DossierDoc WHERE ID IN (SELECT dd.ID FROM DossierDoc AS dd INNER JOIN DossierNote AS dn ON dd.DossierNoteID = dn.ID OR dd.ID = dn.DossierDocID WHERE dn.UserID IN ({0}))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)userIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierDoc, param));
			}
		}

		/// <summary>
		/// Deletes the dossier note reference by user identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteDossierStandaloneNoteReferenceByUserId(ICollection<int> userIds)
		{
			const string sqlDossierDoc = "DELETE FROM DossierNote where DossierDocID in(SELECT dd.ID FROM DossierDoc AS dd INNER JOIN DossierNote AS dn ON dd.DossierNoteID = dn.ID OR dd.ID = dn.DossierDocID WHERE dn.UserID IN ({0}))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)userIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierDoc, param));
			}
		}

		/// <summary>
		/// Deletes the dossier document tag reference by user identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteDossierDocTagReferenceByUserId(ICollection<int> userIds)
		{
			const string sqlDossierDoc = "DELETE FROM DossierDocTag where DossierDocID in(SELECT dd.ID FROM DossierDoc AS dd INNER JOIN DossierNote AS dn ON dd.DossierNoteID = dn.ID OR dd.ID = dn.DossierDocID WHERE dn.UserID IN ({0}))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)userIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierDoc, param));
			}
		}

		/// <summary>
		/// Deletes the dossier header by identifier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="dossierDocumentId">The dossier document identifier.</param>
		public void DeleteDossierHeaderById(long dossierId, long dossierDocumentId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var documentData = ctx.DossierDocs.FirstOrDefault(c => c.DossierID == dossierId && c.ID == dossierDocumentId && c.DocType == DossierDocumentType.Header);
				if (documentData != null)
				{
					ctx.DossierDocs.Remove(documentData);
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Gets the attached note data.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="deleteDossierItemIds">The delete dossier item ids.</param>
		/// <returns>
		/// Returns the attached note data.
		/// </returns>
		public ICollection<DossierDocDTO> GetAttachedNoteData(long dossierId, ICollection<string> deleteDossierItemIds)
		{
			var dossierDocumentDetail = new List<DossierDocDTO>();
			if (deleteDossierItemIds != null && deleteDossierItemIds.Count > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					dossierDocumentDetail = ctx.DossierDocs.Join(ctx.DossierNotes, dossierDoc => dossierDoc.ID, dossierNote => dossierNote.DossierDocID, (dossierDoc, dossierNote) => new { dossierDoc, dossierNote }).Where(x => x.dossierDoc.DossierID == dossierId && deleteDossierItemIds.Contains(x.dossierDoc.DocumentID) && x.dossierDoc.DocType != DossierDocumentType.Note).Select(item => new DossierDocDTO { DocumentID = item.dossierDoc.DocumentID, ID = item.dossierDoc.ID, DossierNoteID = item.dossierNote.ID }).ToList();
				}
			}

			return dossierDocumentDetail;
		}

		/// <summary>
		/// Delete by dossier note ids.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="noteIds">The note ids.</param>
		public void DeleteByDossierNoteIds(long dossierId, ICollection<long> noteIds)
		{
			if (noteIds != null && noteIds.Count > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var documentData = ctx.DossierDocs.Where(c => c.DossierID == dossierId && noteIds.Contains(c.DossierNoteID.Value)).ToList();
					if (documentData.Count > 0)
					{
						ctx.DossierDocs.RemoveRange(documentData);
						ctx.SaveChanges();
					}
				}
			}
		}

		/// <summary>
		/// Delete by document ids.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="documentIds">The document ids.</param>
		public void DeleteByDocumentIds(long dossierId, ICollection<string> documentIds)
		{
			if (documentIds != null && documentIds.Count > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					var documents = ctx.DossierDocs.Where(c => c.DossierID == dossierId && documentIds.Contains(c.DocumentID)).ToList();
					ctx.DossierDocs.RemoveRange(documents);
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Gets the existing dossier documents.
		/// </summary>
		/// <param name="documentIds">The document ids.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>Return dossier doc collection.</returns>
		public ICollection<DossierDocDTO> GetExistingDossierDocuments(ICollection<string> documentIds, long? dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(f => f.DossierID == dossierId && documentIds.Contains(f.DocumentID)).Select(f => new DossierDocDTO { ID = f.ID, DocumentID = f.DocumentID }).ToList();
			}
		}

		/// <summary>
		/// Gets the existing dossier notes.
		/// </summary>
		/// <param name="noteIds">The note ids.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>Return dossier doc collection.</returns>
		public ICollection<DossierDocDTO> GetExistingDossierNotes(ICollection<long> noteIds, long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(f => f.DossierID == dossierId && noteIds != null && noteIds.Count > 0 && noteIds.Contains(Convert.ToInt64(f.DossierNoteID))).Select(f => new DossierDocDTO() { ID = f.ID, DossierNoteID = f.DossierNoteID }).ToList();
			}
		}

		/// <summary>
		/// Gets the dossier document count by note identifier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="noteId">The note identifier.</param>
		/// <returns>Return dossier count</returns>
		public int GetDossierDocumentCountByNoteId(long dossierId, ICollection<long> noteId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Count(item => item.DossierID == dossierId && noteId.Count > 0 && noteId.Contains((long)item.DossierNoteID));
			}
		}

		/// <summary>
		/// Gets the dossier document count by document identifier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="documentId">The document identifier.</param>
		/// <returns>Return dossier count</returns>
		public int GetDossierDocumentCountByDocumentId(long dossierId, ICollection<string> documentId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Count(item => item.DossierID == dossierId && documentId.Count > 0 && documentId.Contains(item.DocumentID));
			}
		}

		/// <summary>
		/// Gets the sorting Priority.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns></returns>
		public DataSet GetSortingPriority(long dossierId)
		{
			const string sqlQuery = "select min(IsNull(SortingPrio,0)) as SortingPrio from DossierDoc where DossierID=@DossierID";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@DossierID", dossierId);
				return objDb.ExecuteDataSet(sqlQuery);
			}
		}

		/// <summary>
		/// Gets the sorting priority of document section.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>Return sorting priority</returns>
		public int GetSortingPriorityOfDocumentSection(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(item => item.ID.Equals(dossierId)).Select(x => x.SortingPrio).FirstOrDefault() ?? 0;
			}
		}

		/// <summary>
		/// Changes the sorting priority.
		/// </summary>
		/// <param name="dossierId">The dossierId identifier.</param>
		/// <param name="selectedSectionPriority">The selected section priority.</param>
		public void ChangeSortingPriority(long dossierId, int selectedSectionPriority)
		{
			const string sqlQuery = "Update DossierDoc Set SortingPrio= SortingPrio + 1 Where SortingPrio > @SelectedSectionPriority AND DossierID =@DossierID ";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@SelectedSectionPriority", selectedSectionPriority);
				objDb.AddParameter("@DossierID", dossierId);
				objDb.ExecuteNonQuery(sqlQuery);
			}
		}

		/// <summary>
		/// Saves the dossier document.
		/// </summary>
		/// <param name="dossierDoc">The dossier doc.</param>
		/// <returns>Return the save dossier doc id</returns>
		public long? SaveDossierDocument(DossierDoc dossierDoc)
		{
			long? id = null;
			if (dossierDoc != null)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					ctx.DossierDocs.Add(dossierDoc);
					ctx.SaveChanges();
					id = dossierDoc.ID;
				}
			}

			return id;
		}

		/// <summary>
		/// Checks the null and get document identifier.
		/// </summary>
		/// <param name="dossierDocId">The document identifier.</param>
		/// <returns>Return document Id</returns>
		public string CheckNullAndGetDocumentId(long dossierDocId)
		{
			const string sql = "SELECT ISNULL(DossierNote.DocumentID,DossierNote.UUID) AS DocumentID FROM DossierDoc INNER  JOIN DossierNote ON DossierDoc.DossierNoteID=DossierNote.ID WHERE DossierDoc.Id=@Id";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@Id", dossierDocId);
				return Convert.ToString(objDb.ExecuteScalar(sql), CultureInfo.InvariantCulture);
			}
		}

		/// <summary>
		/// Gets the document identifier for move header.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>Return the dossier header details</returns>
		public DataSet GetDocumentIdForMoveHeader(long dossierId)
		{
			var sqlQuery = "SELECT ID,DocumentID,DossierHeaderID,SortingPrio FROM DossierDoc WHERE DossierID=@DossierID AND DocType<>'NOTE' ";
			sqlQuery += "UNION ";
			sqlQuery += "SELECT DossierDoc.ID,ISNULL(DossierNote.DocumentID,DossierNote.UUID) AS DocumentID,DossierHeaderID,SortingPrio FROM DossierDoc INNER  ";
			sqlQuery += "JOIN DossierNote ON DossierDoc.DossierNoteID=DossierNote.ID WHERE DossierDoc.DossierID=@DossierID ";
			sqlQuery += "ORDER BY SortingPrio ";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@DossierID", dossierId);
				return objDb.ExecuteDataSet(sqlQuery);
			}
		}

		/// <summary>
		/// Updates the sorting priority.
		/// </summary>
		/// <param name="dataTable">The data table.</param>
		public void UpdateSortingPriority(DataTable dataTable)
		{
			var maxBatchLimit = dataTable.Rows.Count > 1000 ? 100 : 50;
			var bunchCounter = 0;
			var builder = new StringBuilder();
			foreach (DataRow data in dataTable.Rows)
			{
				builder.Append("UPDATE DossierDoc SET SortingPrio=" + Convert.ToString(data["SortingPrio"], CultureInfo.InvariantCulture) + " WHERE ID=" + Convert.ToString(data["ID"], CultureInfo.InvariantCulture) + "; ");
#pragma warning disable S2583 // Conditionally executed code should be reachable
				if (bunchCounter == maxBatchLimit)
				{
					using (var objDb = new DatabaseHelper(ConnectionString))
					{
						objDb.ExecuteNonQuery(builder.ToString());
					}

					bunchCounter = 0;
					builder = new StringBuilder();
				}
#pragma warning restore S2583 // Conditionally executed code should be reachable

				bunchCounter += 1;
			}

			if (builder.Length > 0)
			{
				using (var objDb = new DatabaseHelper(ConnectionString))
				{
					objDb.ExecuteNonQuery(builder.ToString());
				}
			}
		}

		/// <summary>
		/// Updates the sorting priority.
		/// </summary>
		/// <param name="sortingPriority">The sorting priority.</param>
		/// <param name="dossierDocId">The dossier document identifier.</param>
		public void UpdateSortingPriority(int sortingPriority, long dossierDocId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var documentData = ctx.DossierDocs.FirstOrDefault(c => c.ID == dossierDocId);
				if (documentData != null)
				{
					documentData.SortingPrio = sortingPriority;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Updates the document id.
		/// </summary>
		/// <param name="oldDocumentId">The old document identifier.</param>
		/// <param name="newDocumentId">The new document identifier.</param>
		public void UpdateDocumentId(string oldDocumentId, string newDocumentId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var documentData = ctx.DossierDocs.Where(c => c.DocumentID == oldDocumentId).ToList();
				if (documentData.Count > 0)
				{
					foreach (var data in documentData)
					{
						data.DocumentID = newDocumentId;
					}
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Gets the attached note detail.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="deleteDossierItemIds">The delete dossier item ids.</param>
		/// <returns>
		/// Returns the collection of attached note detail
		/// </returns>
		public ICollection<DossierDocDTO> GetAttachedNoteDetail(long dossierId, ICollection<string> deleteDossierItemIds)
		{
			var dossierDocumentDetail = new List<DossierDocDTO>();
			if (deleteDossierItemIds != null && deleteDossierItemIds.Count > 0)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					dossierDocumentDetail = ctx.DossierDocs.Join(ctx.DossierNotes, dossierDoc => dossierDoc.ID, dossierNote => dossierNote.DossierDocID, (dossierDoc, dossierNote) => new { dossierDoc, dossierNote }).Where(x => x.dossierDoc.DossierID == dossierId && deleteDossierItemIds.Contains(x.dossierDoc.DocumentID)).Select(item => new DossierDocDTO { DocumentID = item.dossierDoc.DocumentID, ID = item.dossierDoc.ID, DossierNoteID = item.dossierNote.ID }).ToList();
				}
			}
			return dossierDocumentDetail;
		}

		/// <summary>
		/// Gets the sorting priority of child sub dossier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="level">The level.</param>
		/// <param name="sortingPriority">The sorting priority.</param>
		/// <returns>
		/// Return child Sub-dossier priority.
		/// </returns>
		public int? GetSortingPriorityOfChildSubDossier(long dossierId, int level, int sortingPriority)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Join(ctx.DossierHeaders, dossierDoc => dossierDoc.DossierHeaderID, dossierHeader => dossierHeader.ID, (dossierDoc, dossierHeader) => new { dossierDoc, dossierHeader }).Where(item => item.dossierDoc.DossierID == dossierId && item.dossierHeader.Level <= level && item.dossierDoc.SortingPrio > sortingPriority).OrderBy(x => x.dossierDoc.SortingPrio).Select(item => item.dossierDoc.SortingPrio).FirstOrDefault();
			}
		}

		/// <summary>
		/// Determines whether has any catalog document.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		///   <c>true</c> if dossier has catalog document; otherwise, <c>false</c>.
		/// </returns>
		public bool HasCatalogDocument(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Count(doc => doc.DocType == DossierDocumentType.Catalog && doc.DossierID == dossierId) > 0;
			}
		}

		/// <summary>
		/// Gets the dossier ids with private note.
		/// </summary>
		/// <param name="dossierIds">The dossier ids.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns dossier ids
		/// </returns>
		public DataSet GetDossierIdsWithPrivateNote(ICollection<long> dossierIds, int userId)
		{
			DataSet dataSet = null;
			if (dossierIds != null && dossierIds.Count > 0)
			{
				var query = new StringBuilder();
				query.Append("SELECT DossierID FROM DossierDoc AS D Inner Join DossierNote AS N ON D.DossierNoteID=N.ID INNER JOIN AppUser ON AppUser.UserID = N.UserID ");
				query.Append("WHERE D.DossierID IN ({0}) AND N.IsPublic=0 AND N.UserID <> @UserID AND MarkDeleted <> 'Y' ");
				query.Append("UNION ");
				query.Append("SELECT DossierID FROM DossierDoc AS D Inner Join DossierNote AS N ON D.ID=N.DossierDocID INNER JOIN AppUser ON AppUser.UserID = N.UserID ");
				query.Append("WHERE D.DossierID IN ({0}) AND N.IsPublic=0 AND N.UserID <> @UserID AND MarkDeleted <> 'Y'");
				using (var objDb = new DatabaseHelper(ConnectionString))
				{
					objDb.AddParameter("@UserID", userId);
					var param = objDb.AddParameters("d", dossierIds);
					dataSet = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
				}
			}
			return dataSet;
		}

		/// <summary>
		/// Gets the dossier documents.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns collection of dossier documents.
		/// </returns>
		public ICollection<DossierDocDTO> GetDossierDocuments(long dossierId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.DossierDocs.Where(x => x.DossierID == dossierId).Select(x => new DossierDocDTO
				{
					ID = x.ID,
					DocumentID = x.DocumentID,
					DossierNoteID = x.DossierNoteID,
					DossierID = x.DossierID,
					DocType = x.DocType
				}).ToList();
			}
		}

		/// <summary>
		/// Gets the tag filter query.
		/// </summary>
		/// <param name="excludedTagIds">The excluded tag ids.</param>
		/// <param name="includedTagIds">The included tag ids.</param>
		/// <param name="objDb">The object database.</param>
		/// <returns>
		/// Returns tag filter query
		/// </returns>
		private static string GetTagFilterQuery(ICollection<long> excludedTagIds, ICollection<ICollection<long>> includedTagIds, DatabaseHelper objDb)
		{
			var tagFilterQuery = string.Empty;
			if (excludedTagIds.HasItem())
			{
				var excludeTagsParam = objDb.AddParameters("et", excludedTagIds.ToList());
				tagFilterQuery = "ID NOT IN (SELECT dossierdocid FROM dossierdoctag WHERE tagid in (" + excludeTagsParam + "))";
			}

			if (includedTagIds.HasItem())
			{
				var multipleClickedTagIds = new List<long>();
				var singleClickedTagIds = new List<long>();
				foreach (var tagIds in includedTagIds)
				{
					if (tagIds.HasItem() && tagIds.Count > 1)
					{
						foreach (var tagId in tagIds)
						{
							multipleClickedTagIds.Add(tagId);
						}
					}
					else
					{
						singleClickedTagIds.Add(tagIds.First());
					}
				}
				if (multipleClickedTagIds.HasItem())
				{
					objDb.AddParameter("@ClickedTagCount", multipleClickedTagIds.Count);
					tagFilterQuery += !string.IsNullOrWhiteSpace(tagFilterQuery) ? " AND " : string.Empty;
					tagFilterQuery += " ID IN (Select dossierdocid from (SELECT dossierdocid,COUNT(*) as Total FROM dossierdoctag WHERE tagid in (" + objDb.AddParameters("ct", multipleClickedTagIds.ToList()) + ") GROUP BY dossierdocid) as T where T.Total<=@ClickedTagCount )";
				}
				if (singleClickedTagIds.HasItem())
				{
					var tagQueries = GetTagFilterQueries(singleClickedTagIds);
					if (tagQueries.HasItem())
					{
						tagFilterQuery += !string.IsNullOrWhiteSpace(tagFilterQuery) ? " AND " : string.Empty;
						tagFilterQuery += " ID IN (" + string.Join(" INTERSECT ", tagQueries) + ")";
					}
				}
			}
			return tagFilterQuery;
		}

		/// <summary>
		/// Gets the tag filter queries.
		/// </summary>
		/// <param name="tagIds">The tag ids.</param>
		/// <returns>
		/// Returns tag filter queries
		/// </returns>
		private static ICollection<string> GetTagFilterQueries(ICollection<long> tagIds)
		{
			var tagQueries = new List<string>();
			if (tagIds.HasItem())
			{
				foreach (var tagId in tagIds)
				{
					tagQueries.Add("SELECT dossierdocid FROM dossierdoctag WHERE tagid =" + tagId.ToString(CultureInfo.InvariantCulture));
				}
			}
			return tagQueries;
		}

		#endregion
	}
}
