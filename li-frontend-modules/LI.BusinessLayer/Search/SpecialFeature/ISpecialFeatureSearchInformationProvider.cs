using LI.BusinessLayer.Search.Data;
using LI.Model.BusinessModel.Search.SpecialFeature;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature search information provider interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISpecialFeatureSearchInformationProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the special feature search.
        /// </summary>
        /// <value>
        /// The special feature search.
        /// </value>
        SpecialFeatureSearch SpecialFeatureSearch { get; set; }
        
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether prevent metadata.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent metadata; otherwise, <c>false</c>.
        /// </value>
        bool PreventMetadata { get; set; }
        
        #endregion

        #region Methods

        /// <summary>
        /// Gets the information.
        /// </summary>
        /// <returns>
        /// Returns cross reference search data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        SpecialFeatureSearchData GetInformation();

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        #endregion
    }
}