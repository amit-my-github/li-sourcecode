using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Group information class
    /// </summary>
    public class GroupInformation
    {
        #region Properties

        /// <summary>
        /// Gets or sets the type of the group.
        /// </summary>
        /// <value>
        /// The type of the group.
        /// </value>
        public string GroupType { get; set; }

        /// <summary>
        /// Gets or sets the group value.
        /// </summary>
        /// <value>
        /// The group value.
        /// </value>
        public string GroupValue { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        /// <summary>
        /// Gets or sets the filter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        public string Filter { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the primary document identifier.
        /// </summary>
        /// <value>
        /// The primary document identifier.
        /// </value>
        public string PrimaryDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the group items.
        /// </summary>
        /// <value>
        /// The group items.
        /// </value>
        public ICollection<SearchV2.Document> GroupItems { get; set; }

        #endregion
    }
}
