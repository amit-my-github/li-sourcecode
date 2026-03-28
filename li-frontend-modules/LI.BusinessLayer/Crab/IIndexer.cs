using LI.BusinessLayer.Crab.Data;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Crab
{
    /// <summary>
    /// Interface for the indexer.
    /// </summary>
    public interface IIndexer : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Posts the data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="action">The action.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns crab response
        /// </returns>
        string PostData(string data, string action, string customerName, int userId);

        /// <summary>
        /// Posts the data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="action">The action.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <returns>
        /// Returns the document id
        /// </returns>
        string PostData(string data, string action, ICollection<string> documentIds, string customerName);

        /// <summary>
        /// Posts the data.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        string PostData(string action, ICollection<string> documentIds, string customerName);

        /// <summary>
        /// Posts the data to crab service.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Crab service response
        /// </returns>
        [ExcludeFromCodeCoverage]
        CrabServiceResponse PostData(CrabServiceRequest request);

        #endregion
    }
}
