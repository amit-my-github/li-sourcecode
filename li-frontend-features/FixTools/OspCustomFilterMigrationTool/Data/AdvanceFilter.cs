using System.Collections.Generic;

namespace OspCustomFilterMigrationTool.Data
{
    /// <summary>
    /// Advance filter class
    /// </summary>
    public class AdvanceFilter
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AdvanceFilter"/> class.
        /// </summary>
        public AdvanceFilter()
        {
            Filters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

        #endregion
    }
}
