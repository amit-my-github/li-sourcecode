using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.AlertsSender.Search
{
    /// <summary>
    /// Interface for the search handler.
    /// </summary>
    public interface ISearchManager
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user information.
        /// </summary>
        /// <value>
        /// The user information.
        /// </value>
        AppUserDTO UserInfo { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is combined.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is combined; otherwise, <c>false</c>.
        /// </value>
        bool IsCombined { get; set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        Alert AlertInfo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is collection.
        /// </summary>
        /// <value>
        /// true instance determine that it is a collection dossier otherwise not.
        /// </value>
        bool IsCollection { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is collection has catalog document.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is collection has catalog document; otherwise, <c>false</c>.
        /// </value>
        bool IsCollectionHasCatalogDocument { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the search.
        /// </summary>
        /// <returns>
        /// Returns combined alert info
        /// </returns>
        List<Common.CombinedAlertInfo> ProcessSearch();

        #endregion
    }
}