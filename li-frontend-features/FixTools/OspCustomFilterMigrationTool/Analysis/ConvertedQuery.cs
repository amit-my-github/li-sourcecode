using System.Collections.Generic;

namespace OspCustomFilterMigrationTool.Analysis
{
    /// <summary>
    /// Converted query class
    /// </summary>
    public class ConvertedQuery
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConvertedQuery"/> class.
        /// </summary>
        public ConvertedQuery()
        {
            Status = ConvertStatus.Failed;
            Queries = new List<string>();
        }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public ConvertStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ICollection<string> Queries { get; set; }

        /// <summary>
        /// Gets or sets the old query.
        /// </summary>
        /// <value>
        /// The old query.
        /// </value>
        public string OldQuery { get; set; }
    }
}
