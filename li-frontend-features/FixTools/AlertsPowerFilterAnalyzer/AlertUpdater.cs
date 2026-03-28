using System.Collections.Generic;
using System.Text;
using LI.Common.General;
using LI.CommonAPI.Extensions;
using LI.DataAccess;

namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Alert updater class
    /// </summary>
    public class AlertUpdater : IAlertUpdater
    {
        /// <summary>
        /// Updates the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="oldFilterQueries">The old filter queries.</param>
        /// <param name="newFilterQueries">The new filter queries.</param>
        public void UpdateAlert(int alertId, List<string> oldFilterQueries, List<string> newFilterQueries)
        {
            if (alertId > 0 && newFilterQueries.HasItem())
            {
                foreach (var item in newFilterQueries)
                {
                    if (!oldFilterQueries.HasItem())
                    {
                        oldFilterQueries = new List<string> {item};
                    }
                    else if (!oldFilterQueries.Contains(item))
                    {
                        oldFilterQueries.Add(item);
                    }
                }
                var filterQuery = GenerateFilterQueries(oldFilterQueries);
                UpdateFilterQueries(alertId, filterQuery);
            }
        }

        /// <summary>
        /// Generates the filter queries.
        /// </summary>
        /// <param name="filterQueries">The filter queries.</param>
        /// <returns>
        /// Returns filter query
        /// </returns>
        private static string GenerateFilterQueries(IEnumerable<string> filterQueries)
        {
            var query = new StringBuilder();
            query.Append("<filterqueries>");
            foreach (var item in filterQueries)
            {
                query.Append("<query><fq>" + CommonFunctions.ToCData(item.Trim()) + "</fq></query>");
            }
            query.Append("</filterqueries>");
            return query.ToString();
        }

        /// <summary>
        /// Updates the filter queries.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="filterQuery">The filter query.</param>
        private static void UpdateFilterQueries(int alertId, string filterQuery)
        {
            const string sql = "UPDATE Alert SET FilterQueries=@FilterQueries WHERE ID=@AlertId";
            using (var db = new DatabaseHelper(Configuration.ApplicationSetting.DatabaseConnectionString))
            {
                db.AddParameter("@FilterQueries", filterQuery);
                db.AddParameter("@AlertId", alertId);
                db.ExecuteNonQuery(sql);
            }
        }
    }
}
