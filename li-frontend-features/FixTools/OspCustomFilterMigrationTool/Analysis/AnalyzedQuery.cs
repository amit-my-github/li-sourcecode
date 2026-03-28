using System.Collections.Generic;

namespace OspCustomFilterMigrationTool.Analysis
{
    /// <summary>
    /// Analyzed query class
    /// </summary>
    public class AnalyzedQuery
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AnalyzedQuery"/> class.
        /// </summary>
        public AnalyzedQuery()
        {
            FieldValues = new List<FieldValue>();
            AnalyzedQueries = new List<AnalyzedQuery>();
        }

        /// <summary>
        /// Gets or sets the raw query.
        /// </summary>
        /// <value>
        /// The raw query.
        /// </value>
        public string RawQuery { get; set; }

        /// <summary>
        /// Gets or sets the type of the query.
        /// </summary>
        /// <value>
        /// The type of the query.
        /// </value>
        public string QueryType { get; set; }

        /// <summary>
        /// Gets or sets the query operator.
        /// </summary>
        /// <value>
        /// The query operator.
        /// </value>
        public string QueryOperator { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is negative.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is negative; otherwise, <c>false</c>.
        /// </value>
        public bool IsNegative { get; set; }

        /// <summary>
        /// Gets or sets the field values.
        /// </summary>
        /// <value>
        /// The field values.
        /// </value>
        public ICollection<FieldValue> FieldValues { get; set; }

        /// <summary>
        /// Gets or sets the analyzed queries.
        /// </summary>
        /// <value>
        /// The analyzed queries.
        /// </value>
        public ICollection<AnalyzedQuery> AnalyzedQueries { get; set; }
    }
}
