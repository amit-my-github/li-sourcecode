using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Internal document source repository class
    /// </summary>
    public class InternalDocumentSourceRepository : RepositoryBase, IInternalDocumentSourceRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified internal document source.
        /// </summary>
        /// <param name="internalDocumentSource">The internal document source.</param>
        public void Add(InternalDocumentSource internalDocumentSource)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.InternalDocumentSources.Where(x => x.DisplayCode == internalDocumentSource.DisplayCode && x.CompID == internalDocumentSource.CompID).Select(x => x).FirstOrDefault();
                if (data != null) return;
                ctx.InternalDocumentSources.Add(internalDocumentSource);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM InternalDocumentSources WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
