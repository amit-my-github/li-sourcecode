using LI.BusinessLayer.Search.Data;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature provider interface class.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISpecialFeatureProvider : IBusinessBase
    {
        #region Properties
        
        /// <summary>
        /// Gets the solr documents.
        /// </summary>
        /// <value>
        /// The solr documents.
        /// </value>
        ICollection<SolrDocument> SolrDocuments { get; }

        /// <summary>
        /// Gets or sets a value indicating whether it is with filter query.
        /// </summary>
        /// <value>
        ///   <c>true</c> if it is with filter query; otherwise, <c>false</c>.
        /// </value>
        bool WithFilterQuery { get; set; }

        /// <summary>
        /// Gets or sets the display type of the link.
        /// </summary>
        /// <value>
        /// The display type of the link.
        /// </value>
        string LinkDisplayType { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        string LinkAction { get; set; }

        /// <summary>
        /// Gets or sets the extended result.
        /// </summary>
        /// <value>
        /// The extended result.
        /// </value>
        ExtendedResult ExtendedResult { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        IDictionary<string, ICollection<SpecialFeatureLink>> GetSpecialFeatures();

        /// <summary>
        /// Gets the version link special feature for documents.
        /// </summary>
        /// <returns>Returns version link special feature for documents.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        IDictionary<string, ICollection<SpecialFeatureLink>> GetVersionLinkSpecialFeatures();

        #endregion
    }
}