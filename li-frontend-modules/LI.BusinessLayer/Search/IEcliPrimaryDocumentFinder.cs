using LI.BusinessLayer.Search.Data;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the i ecli primary document finder.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IEcliPrimaryDocumentFinder : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        ICollection<TransactionInformation> Transactions { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Finds the primary document of specified group values.
        /// </summary>
        /// <param name="groupValues">The group values.</param>
        /// <returns>
        /// Returns metadata of primary documents
        /// </returns>
        ICollection<GroupMetadata> Find(ICollection<string> groupValues);

        #endregion
    }
}
