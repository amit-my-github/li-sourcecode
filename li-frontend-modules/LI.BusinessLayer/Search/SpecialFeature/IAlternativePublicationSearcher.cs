using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Alternative publication searcher interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlternativePublicationSearcher : IBusinessBase
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the excluded document identifier.
        /// </summary>
        /// <value>
        /// The excluded document identifier.
        /// </value>
        string ExcludedDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the search number query.
        /// </summary>
        /// <value>
        /// The search number query.
        /// </value>
        string SearchNumberQuery { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        /// <summary>
        /// Executes this instance.
        /// </summary>
        /// <returns>Returns alternative publications.</returns>
        ICollection<AlternativePublication> Execute();

        #endregion
    }
}