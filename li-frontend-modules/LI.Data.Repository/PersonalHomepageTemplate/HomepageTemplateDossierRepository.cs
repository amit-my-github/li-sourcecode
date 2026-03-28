using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Class for the homepage template dossier repository.
    /// </summary>
    public class HomepageTemplateDossierRepository : RepositoryBase, IHomepageTemplateDossierRepository
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void AddHomepageTemplateDossier(HomepageTemplateDossier requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.HomepageTemplateDossiers.Add(requestData);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Check whether dossier already added.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns true if added else return false
        /// </returns>
        public bool IsDossierAlreadyAdded(HomepageTemplateDossier requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateDossiers.Count(s => s.HomepageTemplateId == requestData.HomepageTemplateId && s.DossierId == requestData.DossierId && (requestData.SubDossierDocId.HasValue && s.SubDossierDocId.Value == requestData.SubDossierDocId.Value)) > 0;
            }
        }

        /// <summary>
        /// Deletes the homepage template dossier.
        /// </summary>
        /// <param name="homepageTemplateDossierId">The homepage template dossier identifier.</param>
        public void DeleteHomepageTemplateDossier(int homepageTemplateDossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var result = ctx.HomepageTemplateDossiers.SingleOrDefault(s => s.Id == homepageTemplateDossierId);
                if (result == null) return;
                ctx.HomepageTemplateDossiers.Remove(result);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the homepage template dossier list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return homepage template dossier list
        /// </returns>
        public DataSet GetHomepageTemplateDossierList(int homepageTemplateId, int companyId)
        {
            DataSet dossierList;
            var sqlQuery = "SELECT HP.Id AS HomePageTemplateDossierId,HP.SubDossierDocId,DO.Id AS DossierId, CASE (ISNULL(HP.SubDossierDocId,0))  When 0 Then (SELECT NAME FROM Dossier WHERE Id = HP.DossierId) ";
            sqlQuery += "ELSE (SELECT NAME FROM DossierHeader WHERE Id = (SELECT DossierHeaderId FROM DossierDoc WHERE Id = HP.SubDossierDocId)) End AS Name ";
            sqlQuery += "FROM HomePageTemplateDossier HP INNER JOIN Dossier DO ON DO.Id = HP.DossierId INNER JOIN HomepageTemplate T ON T.Id = HP.HomepageTemplateId WHERE HP.HomepageTemplateId = @HomepageTemplateId And DO.markdeleted = 0 AND T.CompanyId=@CompanyId ORDER BY DO.Name ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@HomepageTemplateId", homepageTemplateId);
                objDb.AddParameter("@CompanyId", companyId);
                dossierList = objDb.ExecuteDataSet(sqlQuery);
            }
            return dossierList;
        }

        /// <summary>
        /// Gets the add to homepage template dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns> 
        /// Return list of add to homepage template dossier list
        /// </returns>
        public DataSet GetAddToHomepageTemplateDossierList(HomepageTemplateDossierDTO request)
        {
            var dossierListData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dossierData = GetDossierList(request);
            var subDossierData = GetSubDossierList(request);
            if (dossierData != null && dossierData.Tables[0].Rows.Count > 0)
            {
                dossierData.Tables[0].TableName = "DossierList";
                dossierListData.Tables.Add(dossierData.Tables[0].Copy());
                if (subDossierData != null && subDossierData.Tables[0].Rows.Count > 0)
                {
                    subDossierData.Tables[0].TableName = "SubDossierList";
                    dossierListData.Tables.Add(subDossierData.Tables[0].Copy());
                }
            }
            return dossierListData;
        }

        /// <summary>
        /// Gets the dossier count added on homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns added dossiers count
        /// </returns>
        public int GetDossiersCountAddedOnHomepageTemplate(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateDossiers.Count(item => item.HomepageTemplateId == homepageTemplateId);
            }
        }

        /// <summary>
        /// Gets the delete dossier count check.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateDossierId">The homepage template dossier identifier.</param>
        /// <returns>
        /// Returns dossier count
        /// </returns>
        public int GetDeleteDossierCountCheck(ICollection<long> dossierIds, int companyId, int homepageTemplateDossierId)
        {
            int dossierCount;
            var sqlQuery = "SELECT DISTINCT COUNT(DOSSIER.ID) FROM Dossier ";
            sqlQuery += "INNER JOIN AppUser ON AppUser.UserID = Dossier.UserID ";
            sqlQuery += "INNER JOIN HomepageTemplateDossier ON HomepageTemplateDossier.DossierId = Dossier.ID ";
            sqlQuery += "WHERE AppUser.CompID=@CompanyId AND Dossier.ID IN ({0}) AND Dossier.MarkDeleted = 0 ";
            sqlQuery += "AND HomepageTemplateDossier.DossierId IN ({0})  ";
            sqlQuery += "AND HomepageTemplateDossier.Id=@HomepageTemplateDossierId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@HomepageTemplateDossierId", homepageTemplateDossierId);
                var param = objDb.AddParameters("d", dossierIds.ToList());
                dossierCount = (int)objDb.ExecuteScalar(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            return dossierCount;
        }

        /// <summary>
        /// Gets the add to dossiers count.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dossier count
        /// </returns>
        public int GetAddToDossiersCount(ICollection<long> dossierIds, int companyId)
        {
            int dossierCount;
            const string sqlQuery = "SELECT DISTINCT COUNT(ID) FROM Dossier INNER JOIN AppUser ON AppUser.UserID = Dossier.UserID WHERE AppUser.CompID=@CompanyId AND Dossier.ID IN ({0}) AND Dossier.MarkDeleted = 0";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                var param = objDb.AddParameters("d", dossierIds.ToList());
                dossierCount = (int)objDb.ExecuteScalar(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            return dossierCount;
        }

        /// <summary>
        /// Gets the dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns dossier list
        /// </returns>
        private DataSet GetDossierList(HomepageTemplateDossierDTO request)
        {
            var sqlQuery = "SELECT DO.Id AS DossierId,DO.Name AS Name FROM  Dossier DO INNER JOIN AppUser U ON U.UserId=DO.UserId  ";
            sqlQuery += "INNER JOIN Company C ON C.CompId=U.CompId WHERE DO.Id NOT IN (SELECT DossierId FROM HomePageTemplateDossier where HomePageTemplateDossier.SubDossierDocId IS NULL ";
            sqlQuery += "AND HomePageTemplateDossier.HomepageTemplateId=@HomepageTemplateId) ";
            sqlQuery += "AND DO.MarkDeleted=0 AND U.MarkDeleted ='N'  AND DO.ParentNewsletterId IS NULL AND ( ";
            if (request.IsCompanyAdmin)
            {
                sqlQuery += "(DO.Type=@PrivateSharingType AND DO.UserId=@UserId) OR  ";
            }
            sqlQuery += "(DO.Type=@CompanySharingType AND C.CompId=@CompanyId) OR (DO.IsPublic=1 AND C.CompId=@CompanyId)) ";
            sqlQuery += "ORDER BY DO.Name";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanySharingType", SharingTypes.Company);
                objDb.AddParameter("@PrivateSharingType", SharingTypes.Private);
                objDb.AddParameter("@UserId", request.UserId);
                objDb.AddParameter("@CompanyId", request.CompanyId);
                objDb.AddParameter("@HomepageTemplateId", request.HomepageTemplateId);
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Gets the sub dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sub dossier list
        /// </returns>
        private DataSet GetSubDossierList(HomepageTemplateDossierDTO request)
        {
            var sqlQuery = "SELECT DO.Id AS DossierId,DO.Name AS Name,DH.Id AS DossierHeaderId,DH.Name AS DossierHeaderName,DD.SortingPrio,DD.Id AS DossierDocId,DH.Level, ";
            sqlQuery += "CASE ISNULL ((SELECT SubDossierDocId FROM HomePageTemplateDossier WHERE DossierId=DO.Id and SubDossierDocId=DD.Id and HomePageTemplateDossier.HomepageTemplateId=1),-1) WHEN -1 THEN NULL ELSE (SELECT ID FROM HomePageTemplateDossier WHERE DossierID=DO.ID AND SubDossierDocId = DD.ID AND HomePageTemplateDossier.HomepageTemplateId=1) END AS HomepageTemplateDossierId ";
            sqlQuery += "FROM DossierDoc DD INNER JOIN DossierHeader DH ON DH.Id = DD.DossierHeaderId INNER JOIN Dossier DO ";
            sqlQuery += "ON DO.Id = DD.DossierId WHERE DD.DossierHeaderId=DH.Id AND DD.DossierId IN (SELECT Dossier.Id  FROM  Dossier  ";
            sqlQuery += "INNER JOIN AppUser U ON U.UserId=Dossier.UserId INNER JOIN Company C ON C.CompId=U.CompId WHERE Dossier.Id NOT IN (SELECT DossierId FROM HomePageTemplateDossier WHERE  ";
            sqlQuery += "HomePageTemplateDossier.SubDossierDocId IS NULL AND HomePageTemplateDossier.HomepageTemplateId=@HomepageTemplateId) AND Dossier.MarkDeleted=0  AND U.MarkDeleted ='N' ";
            sqlQuery += "AND Dossier.ParentNewsletterId IS NULL AND ( ";
            if (request.IsCompanyAdmin)
            {
                sqlQuery += "(DO.Type=@PrivateSharingType AND DO.UserId=@UserId) OR  ";
            }
            sqlQuery += "(Dossier.Type=@CompanySharingType AND C.CompId=@CompanyId) OR (Dossier.IsPublic=1 AND C.CompId=@CompanyId))) ";
            sqlQuery += "AND DD.DossierHeaderId IS NOT NULL ORDER BY DO.Name,DD.sortingprio";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanySharingType", SharingTypes.Company);
                objDb.AddParameter("@PrivateSharingType", SharingTypes.Private);
                objDb.AddParameter("@UserId", request.UserId);
                objDb.AddParameter("@CompanyId", request.CompanyId);
                objDb.AddParameter("@HomepageTemplateId", request.HomepageTemplateId);
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageTemplateDossier WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageTemplateDossier WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN(select CompID from AppUser where UserID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the dossier by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteDossierByCompanyId(ICollection<int> companyIds)
        {
            const string sqlHomepageTemplateDossier = "DELETE FROM HomepageTemplateDossier where DossierID in (select ID from Dossier where userID in(select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlHomepageTemplateDossier, param));
            }
        }

        /// <summary>
        /// Deletes the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void Delete(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateDossiers = ctx.HomepageTemplateDossiers.Where(c => c.DossierId == dossierId);
                if (homepageTemplateDossiers.Any())
                {
                    foreach (var homePageDossier in homepageTemplateDossiers)
                    {
                        ctx.HomepageTemplateDossiers.Remove(homePageDossier);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierByUserId(ICollection<int> userIds)
        {
            const string sqlHomepageTemplateDossier = "DELETE FROM HomepageTemplateDossier where DossierID in (select ID from Dossier where userID  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlHomepageTemplateDossier, param));
            }
        }

        /// <summary>
        /// Delete by sub dossier document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierDocId">The sub dossier document identifier.</param>
        public void DeleteBySubDossierDocId(long dossierId, long subDossierDocId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateDossier = ctx.HomepageTemplateDossiers.FirstOrDefault(c => c.DossierId == dossierId && c.SubDossierDocId == subDossierDocId);
                if (homepageTemplateDossier != null)
                {
                    ctx.HomepageTemplateDossiers.Remove(homepageTemplateDossier);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
