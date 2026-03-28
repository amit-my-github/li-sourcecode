using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{

    /// <summary>
    /// Custom filter preview response class
    /// </summary>
   public class CustomFilterPreviewResponse
    {

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterPreviewResponse"/> class.
        /// </summary>
        public CustomFilterPreviewResponse()
        {
            MainFilters = new List<string>();
            AdvancePreSelectionFilters = new List<CustomFilterPreviewMetadata>();
            MainShareInfoUserList = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the text filter data.
        /// </summary>
        /// <value>
        /// The text filter data.
        /// </value>
        public string TextFilterData { get; set; }

        /// <summary>
        /// Gets or sets the custom filter user identifier.
        /// </summary>
        /// <value>
        /// The custom filter user identifier.
        /// </value>
        public int CustomFilterUserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public string Owner { get; set; }
        
        /// <summary>
        /// Gets or sets the main filters.
        /// </summary>
        /// <value>
        /// The main filters.
        /// </value>
        public ICollection<string> MainFilters { get; private set; }

        /// <summary>
        /// Gets or sets the advance preSelection filters.
        /// </summary>
        /// <value>
        /// The advance preSelection filters.
        /// </value>
        public ICollection<CustomFilterPreviewMetadata> AdvancePreSelectionFilters { get; private set; }

        /// <summary>
        /// Gets or sets the main share information user list.
        /// </summary>
        /// <value>
        /// The main share information user list.
        /// </value>
        public ICollection<string> MainShareInfoUserList { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether show sharing link.
        /// </summary>
        /// <value>
        /// <c>true</c> if it shows sharing link; otherwise, <c>false</c>.
        /// </value>
        public bool ShowSharingLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is preSelection profile shared.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is preSelection profile shared; otherwise, <c>false</c>.
        /// </value>
        public bool IsPreSelectionProfileShared { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show change owner link or not.
        /// </summary>
        /// <value>
        /// if true show change owner link otherwise do not show.
        /// </value>
        public bool ShowChangeOwnerLink { get; set; }

        #endregion

    }
}
