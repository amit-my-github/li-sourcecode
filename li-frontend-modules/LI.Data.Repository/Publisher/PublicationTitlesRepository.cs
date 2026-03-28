using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Publisher
{
	/// <summary>
	/// Publication titles class
	/// </summary>
	/// <seealso cref="RepositoryBase" />
	/// <seealso cref="IPublicationTitlesRepository" />
	public class PublicationTitlesRepository : RepositoryBase, IPublicationTitlesRepository
	{
		/// <summary>
		/// Gets the publication title details by publisher identifier.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="subSiteId">The sub site identifier.</param>
		/// <param name="isSubSiteCodeMapping">if set to <c>true</c> [is sub site code mapping].</param>
		/// <param name="ids">The ids.</param>
		/// <returns>
		/// Returns result set of publication title
		/// </returns>
		public DataSet GetPublicationTitleDetailsByPublisher(int companyId, int subSiteId, bool isSubSiteCodeMapping, ICollection<int> ids)
		{
			var query = new StringBuilder();
			if (isSubSiteCodeMapping)
			{
				query.Append("SELECT DISTINCT (SELECT AccessCode FROM AccessCodes WHERE AccessCodeId=PublicationTitles.AccessCodeId) AS AccessCode,AccessCodeID FROM Publicationtitles  ");
				query.Append("WHERE Status='Y' AND IsHiddenOnAccessRights=0 AND ExcludeFromAllInSubscription=0 AND  ");
				query.Append("AccessCodeId NOT IN (SELECT AccessCodeId FROM AccessCodes WHERE IsFree=1 OR AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') AND AccessCodeId NOT IN (SELECT AccessCodeID FROM CompanyAccess WHERE CompID=@CompID AND SiteID=@SiteID AND IsExcluded=1) ");
				query.Append("AND AccessCodeId IN (SELECT AccessCodeID FROM SiteAccessCodeMapping WHERE SiteID=@SiteID) ");
				if (ids != null && ids.Count > 0)
				{
					query.Append(" AND PublisherID IN (" + string.Join(",", ids) + ") ");
				}
			}
			else
			{
				query.Append("SELECT DISTINCT (SELECT AccessCode FROM AccessCodes WHERE AccessCodeId=PublicationTitles.AccessCodeId) AS AccessCode,AccessCodeID FROM Publicationtitles  ");
				query.Append("WHERE Status='Y' AND IsHiddenOnAccessRights=0 AND ExcludeFromAllInSubscription=0 AND  ");
				query.Append("AccessCodeId NOT IN (SELECT AccessCodeId FROM AccessCodes WHERE IsFree=1 OR AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%' OR AccessCode LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') AND AccessCodeId NOT IN (SELECT AccessCodeID FROM CompanyAccess WHERE CompID=@CompID AND SiteID=@SiteID AND IsExcluded=1) ");
				if (ids != null && ids.Count > 0)
				{
					query.Append("AND PublisherID IN (" + string.Join(",", ids) + ") ");
				}
			}

			using (var objDd = new DatabaseHelper(ConnectionString))
			{
				objDd.AddParameter("@CompID", companyId);
				objDd.AddParameter("@SiteID", subSiteId);
				return objDd.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Gets the publication title details by publisher.
		/// </summary>
		/// <param name="ids">The ids.</param>
		/// <param name="accessCodeIds">The access code ids.</param>
		/// <returns>
		/// Returns result set of publication title
		/// </returns>
		public DataSet GetPublicationTitleDetailsByPublisher(ICollection<int> ids, ICollection<int> accessCodeIds)
		{
			var query = new StringBuilder();
			query.Append("SELECT PublicationTitles.Name AS PublicationTitleName,PublicationTitles.PublisherID,AccessCodes.AccessCode,PublicationTitles.AccessCodeID,Publishers.Name AS PublisherName, PublicationTitles.Displaycode FROM PublicationTitles INNER JOIN AccessCodes ON PublicationTitles.AccessCodeID=AccessCodes.AccessCodeID LEFT OUTER JOIN Publishers ON PublicationTitles.PublisherID=Publishers.ID   ");
			query.Append("WHERE PublicationTitles.AccessCodeID IN (" + string.Join(",", accessCodeIds) + ") AND PublicationTitles.PublisherID IN (" + string.Join(",", ids) + ")  ");
			using (var objDd = new DatabaseHelper(ConnectionString))
			{
				return objDd.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Gets the export data.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="subSiteId">The sub site identifier.</param>
		/// <returns>
		/// Returns publication data for export
		/// </returns>
		public DataSet GetExportData(int id, int subSiteId)
		{
			var query = new StringBuilder();
			query.Append("SELECT ISNULL(Publishers.NAME, '--') AS Publisher,A.AccessCodeId,ISNULL(PT.PublisherId, 0) AS PublisherId, ");
			query.Append("ISNULL(CASE ISNULL(PT.DisplayCode, '--') WHEN ISNULL(PT.Name, '--') THEN ISNULL(PT.DisplayCode, '--') ELSE ISNULL(PT.DisplayCode, '--') + ' - ' + PT.Name END, '--') AS Title,A.AccessCode AS AccessCode, ");
			query.Append("PTC.StartDate AS StartDate,PTC.EndDate AS EndDate ");
			query.Append("FROM Publicationtitles PT RIGHT OUTER JOIN AccessCodes A ON PT.AccessCodeId = A.AccessCodeId LEFT OUTER JOIN PubTitleContract PTC ON A.AccessCodeId = PTC.AccessCodeId  ");
			query.Append("AND PTC.CompId =@CompID AND PTC.SiteId =@SiteID LEFT OUTER JOIN Publishers ON Publishers.Id = PT.PublisherId ");
			query.Append("WHERE A.AccessCodeId IN (SELECT AccessCodeId FROM  CompanyAccess WHERE  IsExcluded = 0 AND CompId =@CompID AND SiteId =@SiteID) AND A.AccessCode NOT LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix + "%' AND A.AccessCode NOT LIKE '" + DigibiebAccessCode.CollectionAccessCodePrefix + "%' ORDER  BY Publisher,Title ; ");
			using (var objDd = new DatabaseHelper(ConnectionString))
			{
				objDd.AddParameter("@CompID", id);
				objDd.AddParameter("@SiteID", subSiteId);
				return objDd.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Gets the publication names.
		/// </summary>
		/// <param name="ids">The ids.</param>
		/// <returns>
		/// Returns publication names
		/// </returns>
		public ICollection<string> GetPublicationNames(ICollection<int> ids)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.PublicationTitles.Where(x => ids.Contains(x.ID)).Select(x => x.Name).ToList();
			}
		}

		/// <summary>
		/// Gets the publication display codes.
		/// </summary>
		/// <param name="ids">The ids.</param>
		/// <returns>
		/// Returns publication display codes
		/// </returns>
		public ICollection<string> GetPublicationDisplayCodes(ICollection<int> ids)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.PublicationTitles.Where(x => x.Status == ActiveStatus.Yes && ids.Contains(x.ID)).Select(x => x.Displaycode).ToList();
			}
		}

		/// <summary>
		/// Gets the publication titles by company identifier.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="publisherId">The publisher identifier.</param>
		/// <returns>
		/// Returns publication titles.
		/// </returns>
		public DataSet GetPublicationTitlesByCompanyId(int companyId, int publisherId)
		{
			var query = new StringBuilder();
			query.Append("SELECT Id,Name,DisplayCode FROM PublicationTitles ");
			query.Append("WHERE Status='Y' AND PublisherId=@PublisherId AND AccessCodeId IN ");
			query.Append("(SELECT DISTINCT AccessCodeId FROM VW_AccessRightsWithContract WHERE UserId IS NULL AND CompId=@CompanyId) ");
			query.Append("ORDER BY DisplayCode");
			using (var objDd = new DatabaseHelper(ConnectionString))
			{
				objDd.AddParameter("@PublisherId", publisherId);
				objDd.AddParameter("@CompanyId", companyId);
				return objDd.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Gets the publications.
		/// </summary>
		/// <returns>Return publications title</returns>
		public ICollection<PublicationTitleDTO> GetPublications()
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.Publishers.Join(ctx.PublicationTitles, publisher => publisher.ID, publicationTitle => publicationTitle.PublisherID, (publisher, publicationTitle) => new { publisher, publicationTitle }).Select(item => new PublicationTitleDTO
				{
					Name = item.publicationTitle.Name,
					Displaycode = item.publicationTitle.Displaycode
				}).ToList();
			}
		}

		/// <summary>
		/// Gets the publication titles for current context.
		/// </summary>
		/// <param name="publicationTitleId">The publication title identifier.</param>
		/// <returns>
		/// Returns publication titles which are in current context
		/// </returns>
		public ICollection<string> GetPublicationTitlesForCurrentContent(ICollection<int> publicationTitleId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.PublicationTitles.Where(p => publicationTitleId.Contains(p.ID)).Select(x => x.Displaycode).ToList();
			}
		}

		/// <summary>
		/// Gets the unique publication titles by publisher.
		/// </summary>
		/// <param name="publicationIds">The publication ids.</param>
		/// <param name="accessCodeId">The access code identifier.</param>
		/// <param name="displayCode">The display code.</param>
		/// <returns>
		/// Returns Data set
		/// </returns>
		public DataSet GetUniquePublicationTitlesByPublisher(ICollection<int> publicationIds, int accessCodeId, string displayCode)
		{
			var query = new StringBuilder();
			query.Append("Select distinct PublicationTitles.Name,Publishers.Name as PubName,PublicationTitles.PublisherID From PublicationTitles ");
			query.Append("LEFT JOIN Publishers On PublicationTitles.PublisherID=Publishers.ID ");
			query.Append("Where PublicationTitles.Status='Y' AND PublisherID IN ({0}) ");
			query.Append("AND AccessCodeID=@AccessCodeId ");
			query.Append("AND Displaycode=@DisplayCode");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@AccessCodeId", accessCodeId);
				objDb.AddParameter("@DisplayCode", displayCode);
				var publisherIds = objDb.AddParameters("p", publicationIds.ToList());
				return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), publisherIds));
			}
		}

		/// <summary>
		/// Gets the publication titles details.
		/// </summary>
		/// <param name="publisherIds">The publisher ids.</param>
		/// <returns>
		/// Returns publication titles details.
		/// </returns>
		public DataSet GetPublicationTitlesDetails(ICollection<int> publisherIds)
		{
			var query = new StringBuilder();
			var param = string.Empty;
			query.Append("Select PublicationTitles.Name, AccessCodes.AccessCode, PublicationTitles.PublisherCode, [Type] From PublicationTitles ");
			query.Append("LEFT JOIN AccessCodes On PublicationTitles.AccessCodeID = AccessCodes.AccessCodeID ");
			query.Append("Where PublisherID IN ({0}) AND PublicationTitles.Status='Y' AND Type != 'DIGIBIEB' ");
			using (var db = new DatabaseHelper(ConnectionString))
			{
				if (publisherIds != null && publisherIds.Count > 0)
				{
					param = db.AddParameters("p", publisherIds.ToList());
				}
				return db.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
			}
		}

		/// <summary>
		/// Gets the decaf access code count.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <param name="siteId">The site identifier.</param>
		/// <returns>
		/// Returns the count of decaf access code
		/// </returns>
		public int GetDecafAccessCodeCount(int companyId, int userId, int siteId)
		{
			var query = new StringBuilder();
			query.Append("SELECT COUNT(*) FROM PublicationTitles WHERE DisplayCode LIKE 'InView % Zaakessentie'  ");
			query.Append("AND AccessCodeID IN");
			query.Append("(SELECT AccessCodeID FROM VW_AccessRightsWithContract WHERE CompID = @CompanyId AND UserId = @UserId AND SiteID = @SiteId)");
			using (var db = new DatabaseHelper(ConnectionString))
			{
				if (companyId > 0 && userId > 0 && siteId > 0)
				{
					db.AddParameter("@CompanyId", companyId);
					db.AddParameter("@UserId", userId);
					db.AddParameter("@SiteId", siteId);
				}
				return Convert.ToInt32(db.ExecuteScalar(query.ToString()), CultureInfo.InvariantCulture);
			}
		}

		/// <summary>
		/// Gets the library collection publication titles.
		/// </summary>
		/// <param name="publisherId">The publisher identifier.</param>
		/// <returns>
		/// Returns library collection publication titles
		/// </returns>
		public ICollection<string> GetLibraryCollectionPublicationTitles(int publisherId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.PublicationTitles.Where(x => x.PublisherID == publisherId && x.Type == SourceType.Collection && x.Status == ActiveStatus.Yes && x.Name.StartsWith(PublicationTitleName.LibraryCollectionNamePrefix)).OrderBy(x => x.Name).Select(x => x.Name).ToList();
			}
		}

		/// <summary>
		/// Gets the library collection publication titles.
		/// </summary>
		/// <param name="publicationTitleIds">The publication title ids.</param>
		/// <returns>
		/// Returns library collection publication titles
		/// </returns>
		public ICollection<PublicationTitleDTO> GetLibraryCollectionPublicationTitles(ICollection<int> publicationTitleIds)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return (from pt in ctx.PublicationTitles
						join a in ctx.AccessCodes on pt.AccessCodeID equals a.AccessCodeID
						join p in ctx.Publishers on pt.PublisherID equals p.ID
						where publicationTitleIds.Contains(pt.ID)
						&& pt.Type.Equals(SourceType.Collection)
						&& pt.Status.Equals(ActiveStatus.Yes)
						&& a.AccessCode1.StartsWith(DigibiebAccessCode.CollectionAccessCodePrefix)
						orderby p.Name
						select new PublicationTitleDTO { AccessCodeID = a.AccessCodeID, AccessCode = a.AccessCode1, Name = pt.Name, PublisherName = p.Name }).ToList();

			}
		}

		/// <summary>
		/// Gets the library collection publication titles.
		/// </summary>
		/// <param name="publisherName">Name of the publisher.</param>
		/// <returns>
		/// Returns library collection publication titles
		/// </returns>
		public ICollection<PublicationTitleDTO> GetLibraryCollectionPublicationTitles(string publisherName)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return (from pt in ctx.PublicationTitles
						join a in ctx.AccessCodes on pt.AccessCodeID equals a.AccessCodeID
						join p in ctx.Publishers on pt.PublisherID equals p.ID
						where p.Name.Equals(publisherName)
						&& pt.Type.Equals(SourceType.Collection)
						&& a.AccessCode1.StartsWith(DigibiebAccessCode.CollectionAccessCodePrefix)
						orderby p.Name
						select new PublicationTitleDTO { ID = pt.ID, Name = pt.Name, AccessCode = a.AccessCode1, Status = pt.Status }).ToList();

			}
		}

		/// <summary>
		/// Gets the library collection publication titles.
		/// </summary>
		/// <param name="publicationTitleId">The publication title identifier.</param>
		/// <returns>
		/// Returns library collection publication titles
		/// </returns>
		public PublicationTitleDTO GetLibraryCollectionPublicationTitlesById(int publicationTitleId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return (from pt in ctx.PublicationTitles
						join a in ctx.AccessCodes on pt.AccessCodeID equals a.AccessCodeID
						join p in ctx.Publishers on pt.PublisherID equals p.ID
						where pt.ID == publicationTitleId
						&& pt.Type.Equals(SourceType.Collection)
						&& pt.Status.Equals(ActiveStatus.Yes)
						&& a.AccessCode1.StartsWith(DigibiebAccessCode.CollectionAccessCodePrefix)
						orderby p.Name
						select new PublicationTitleDTO { AccessCode = a.AccessCode1, PublisherName = p.Name }).FirstOrDefault();

			}
		}

		/// <summary>
		/// Gets the publication titles data.
		/// </summary>
		/// <param name="publisherIds">The publisher ids.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="publicationTitleId">The publication title identifier.</param>
		/// <param name="subSiteId">The subSite identifier.</param>
		/// <returns>
		/// Returns publication tiles data.
		/// </returns>
		public DataSet GetPublicationTitlesData(ICollection<int> publisherIds, int companyId, int publicationTitleId, int subSiteId)
		{
			var query = new StringBuilder();
			query.Append("SELECT PT.Name, PT.ID, AC.AccessCode FROM PublicationTitles PT ");
			query.Append("JOIN AccessCodes AC ");
			query.Append("ON PT.AccessCodeID = AC.AccessCodeID  ");
			query.Append("WHERE PT.Type = @Type  ");
			using (var objDd = new DatabaseHelper(ConnectionString))
			{
				if (subSiteId > 0 || companyId > 0)
				{
					query.Append(" AND AC.AccessCode IN (SELECT DISTINCT AccessCode FROM VW_AccessRightsWithContract WHERE ");
					if (companyId > 0)
					{
						query.Append("CompID = @CompanyId ");
						objDd.AddParameter("@CompanyId", companyId);
					}
					if (subSiteId > 0)
					{
						query.Append("AND SiteID = @SubsiteId ");
						objDd.AddParameter("@SubsiteId", subSiteId);
					}
					query.Append(") ");
				}
				if (publicationTitleId > 0)
				{
					query.Append("AND PT.ID = @PublicationTitleId ");
					objDd.AddParameter("@PublicationTitleId", publicationTitleId);
				}
				var param = string.Empty;
				if (publisherIds != null && publisherIds.Count > 0)
				{
					query.Append("AND PT.PublisherID IN ({0}) ");
					param = objDd.AddParameters("p", publisherIds.ToList());
				}
				objDd.AddParameter("@Type", SourceType.Collection, DbType.AnsiString);
				return objDd.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
			}
		}

		/// <summary>
		/// Gets the name of the publication.
		/// </summary>
		/// <param name="publicationId">The publication identifier.</param>
		/// <returns>
		/// Returns publication name.
		/// </returns>
		public string GetPublicationName(int publicationId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.PublicationTitles.Where(x => x.ID == publicationId && x.Type == SourceType.Collection).Select(x => x.Name).FirstOrDefault();
			}
		}
	}
}