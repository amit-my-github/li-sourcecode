using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.AuditTrail
{
    /// <summary>
    /// Interface for the filter generator.
    /// </summary>
    public interface IFilterGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified search text.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        List<ISolrQuery> Generate(AuditTrailRequest request);
        
        #endregion
    }
}
