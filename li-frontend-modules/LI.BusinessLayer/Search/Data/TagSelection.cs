using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Tag selection class
    /// </summary>
    public class TagSelection
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="TagSelection"/> class.
        /// </summary>
        public TagSelection()
        {
            IncludedTags = new List<ICollection<long>>();
            ExcludedTags = new List<long>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the included tags.
        /// </summary>
        /// <value>
        /// The included tags.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<ICollection<long>> IncludedTags { get; private set; }
        
        /// <summary>
        /// Gets or sets the excluded tags.
        /// </summary>
        /// <value>
        /// The excluded tags.
        /// </value>
        public ICollection<long> ExcludedTags { get; private set; }

        #endregion
    }
}
