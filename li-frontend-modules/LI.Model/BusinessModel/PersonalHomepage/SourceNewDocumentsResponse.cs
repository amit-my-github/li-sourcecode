using System;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Source new documents response class.
    /// </summary>
    public class SourceNewDocumentsResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the new documents since date.
        /// </summary>
        /// <value>
        /// The new documents since date.
        /// </value>
        public DateTime? NewDocumentsSinceDate { get; set; }

        #endregion
    }
}
