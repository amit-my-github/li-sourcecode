using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company statistic repository class
    /// </summary>
    public class CompanyStatisticsRepository : RepositoryBase, ICompanyStatisticsRepository
    {
        #region Methods

        /// <summary>
        /// Gets the company statistics.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="contractStartDate">The contract start date.</param>
        /// <param name="contractEndDate">The contract end date.</param>
        /// <returns>
        /// Returns company statistics.
        /// </returns>
        public List<CompanyStatisticsDTO> GetCompanyStatistics(int companyId, System.DateTime contractStartDate, System.DateTime? contractEndDate)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (contractEndDate.HasValue)
                {
                    return ctx.CompanyStatistics.Where(data => data.CompID.Equals(companyId) && (data.Year * 100 + data.Month) >= (contractStartDate.Year * 100 + contractStartDate.Month)
                           && (data.Year * 100 + data.Month) <= (contractEndDate.Value.Year * 100 + contractEndDate.Value.Month)).
                           Select(item => new CompanyStatisticsDTO { MaxUsers = item.MaxUsers, Month = item.Month, TotalFreeUsers = item.TotalFreeUsers, TotalPaidUsers = item.TotalPaidUsers, Year = item.Year })
                           .OrderBy(item => item.Year).ThenBy(item => item.Month).ToList();
                }
                return ctx.CompanyStatistics.Where(data => data.CompID.Equals(companyId) && (data.Year * 100 + data.Month) >= (contractStartDate.Year * 100 + contractStartDate.Month))
                          .Select(item => new CompanyStatisticsDTO { MaxUsers = item.MaxUsers, Month = item.Month, TotalFreeUsers = item.TotalFreeUsers, TotalPaidUsers = item.TotalPaidUsers, Year = item.Year })
                          .OrderBy(item => item.Year).ThenBy(item => item.Month).ToList();
            }
        }

        /// <summary>
        /// Gets the company statistics.
        /// </summary>
        /// <returns>Returns company statistics.</returns>
        public DataSet GetStatistics()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("WITH CTE1 AS ( ");
            sqlQuery.Append("SELECT DISTINCT Company.CompID,0 AS TotalPaidUsers ,0 AS 'TotalFreeUsers', Company.MaxUsers ");
            sqlQuery.Append("FROM Company ");
            sqlQuery.Append("WHERE Company.MarkDeleted <> 'Y' ");
            sqlQuery.Append("AND CAST(CONVERT(VARCHAR(10), Contract_Start, 101)   AS datetime) <= CAST(CONVERT(VARCHAR(10),  getdate(), 101)AS DATETIME)");
            sqlQuery.Append("AND CAST(CONVERT(VARCHAR(10), Contract_End, 101)   AS datetime) >= CAST(CONVERT(VARCHAR(10), getdate(), 101) AS datetime) ");
            sqlQuery.Append("), ");
            sqlQuery.Append("CTE2 AS ( ");
            sqlQuery.Append("SELECT CompID,SUM(TotalPaidUsers) TotalPaidUsers,SUM(TotalFreeUsers) TotalFreeUsers,MaxUsers FROM ( ");
            sqlQuery.Append("SELECT C.CompID,COUNT(U.UserID) TotalPaidUsers ,0 TotalFreeUsers ,ISNULL(U.StartDate,C.Contract_Start) AS StartDate , ");
            sqlQuery.Append("ISNULL(U.EndDate,C.Contract_End) AS EndDate,C.MaxUsers ");
            sqlQuery.Append("FROM Company C INNER JOIN AppUser U ON C.CompID=U.CompID ");
            sqlQuery.Append("WHERE U.MarkDeleted<>'Y' AND C.MarkDeleted <> 'Y' AND ISFree=0 GROUP BY C.CompID,C.MaxUsers,ISNULL(U.StartDate,C.Contract_Start),ISNULL(U.EndDate,C.Contract_End) ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT C.CompID,0 TotalPaidUsers,COUNT(U.UserID) TotalFreeUsers,ISNULL(U.StartDate,C.Contract_Start) AS StartDate , ");
            sqlQuery.Append("ISNULL(U.EndDate,C.Contract_End) AS EndDate,C.MaxUsers ");
            sqlQuery.Append("FROM Company C INNER JOIN AppUser U ON C.CompID=U.CompID WHERE U.MarkDeleted<>'Y' AND C.MarkDeleted <> 'Y' AND ISFree=1 ");
            sqlQuery.Append("GROUP BY C.CompID,C.MaxUsers,ISNULL(U.StartDate,C.Contract_Start),ISNULL(U.EndDate,C.Contract_End) ");
            sqlQuery.Append(") InnerQuery ");
            sqlQuery.Append("WHERE  CAST(CONVERT(VARCHAR(10), StartDate, 101)   AS datetime) <= CAST(CONVERT(VARCHAR(10),  getdate(), 101)AS DATETIME)  ");
            sqlQuery.Append("AND CAST(CONVERT(VARCHAR(10), EndDate, 101)   AS datetime) >= CAST(CONVERT(VARCHAR(10), getdate(), 101) AS datetime) ");
            sqlQuery.Append("GROUP BY CompID,MaxUsers ), ");
            sqlQuery.Append("CTE3 AS ( SELECT * FROM CTE1 UNION SELECT * FROM CTE2 )");
            sqlQuery.Append("SELECT MAX(CompID)AS CompID ,MAX(TotalPaidUsers) AS TotalPaidUsers,MAX(TotalFreeUsers) AS TotalFreeUsers,MAX(MaxUsers) AS MaxUsers  ");
            sqlQuery.Append("FROM CTE3 ");
            sqlQuery.Append("GROUP BY CompID ");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Save the company statistics.
        /// </summary>
        /// <param name="companyStatistic">The company identifier.</param>
        public void Save(CompanyStatistic companyStatistic)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.CompanyStatistics.FirstOrDefault(item => item.CompID == companyStatistic.CompID && item.Month == companyStatistic.Month && item.Year == companyStatistic.Year);
                if (data != null)
                {
                    data.TotalFreeUsers = companyStatistic.TotalFreeUsers;
                    data.TotalPaidUsers = companyStatistic.TotalPaidUsers;
                    data.MaxUsers = companyStatistic.MaxUsers;
                }
                else
                {
                    ctx.CompanyStatistics.Add(companyStatistic);
                }
                ctx.SaveChanges();
            }
        }

        #endregion
    }
}
