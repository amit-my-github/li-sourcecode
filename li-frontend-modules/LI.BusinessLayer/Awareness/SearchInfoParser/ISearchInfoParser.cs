using LI.BusinessLayer.Awareness.Data;
using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness.SearchInfoParser
{
    /// <summary>
    /// Search Info Parser Interface.
    /// </summary>
    public interface ISearchInfoParser : IBusinessBase
    {
        #region Properties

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
        /// Parses the specified search type.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        /// <param name="alert">The alert.</param>
        /// <returns>
        /// Parse and returns alert meta data object based on search criteria
        /// </returns>
        AlertMetadata Parse(AlertSearchInformation searchInformation, AlertDataRowToObjectModel alert);

        #endregion 
    }
}