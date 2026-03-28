using System.Collections.Generic;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Result collapsing parameters class
    /// </summary>
    public class ResultCollapsingParameters
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultCollapsingParameters"/> class.
        /// </summary>
        /// <param name="field">The field.</param>
        public ResultCollapsingParameters(string field)
        {
            Field = field;
            Tags = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// The field that is being collapsed on. The field must be a single valued String, Int or Float.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; private set; }

        /// <summary>
        /// Selects the group head document for each group based on which document has the min value of the specified numeric field or function query.
        /// At most only one of the min, max, or sort (see below) parameters may be specified.
        /// If none are specified, the group head document of each group will be selected based on the highest scoring document in that group. Default: none
        /// </summary>
        /// <value>
        /// The minimum.
        /// </value>
        public string Min { get; set; }

        /// <summary>
        /// Selects the group head document for each group based on which document has the max value of the specified numeric field or function query.
        /// At most only one of the min, max, or sort (see below) parameters may be specified.
        /// If none are specified, the group head document of each group will be selected based on the highest scoring document in that group. Default: none
        /// </summary>
        /// <value>
        /// The maximum.
        /// </value>
        public string Max { get; set; }

        /// <summary>
        /// Selects the group head document for each group based on which document comes first according to the specified sort.
        /// At most only one of the min, max, (see above) or sort parameters may be specified. Default: none
        /// </summary>
        /// <value>
        /// The order by.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<SortOrder> OrderBy { get; set; }

        /// <summary>
        /// There are three null policies: ignore, expand and collapse.
        /// </summary>
        /// <value>
        /// The null policy.
        /// </value>
        public ResultCollapsingNullPolicy? NullPolicy { get; set; }

        /// <summary>
        /// Currently there is only one hint available "top_fc", which stands for top level FieldCache. 
        /// The top_fc hint is only available when collapsing on String fields. top_fc provides the best query time speed but takes the longest to warm on startup or following a commit. 
        /// top_fc also will result in having the collapsed field cached in memory twice if the it's used for faceting or sorting. Default: none
        /// </summary>
        /// <value>
        /// The hint.
        /// </value>
        public string Hint { get; set; }

        /// <summary>
        /// Sets the initial size of the collapse data structures when collapsing on a numeric field only. The data structures used for collapsing grow dynamically when collapsing on numeric fields. 
        /// Setting the size above the number of results expected in the result set will eliminate the resizing cost. Default: 100000
        /// </summary>
        /// <value>
        /// The size.
        /// </value>
        public int? Size { get; set; }

        /// <summary>
        /// Gets the tags.
        /// </summary>
        /// <value>
        /// The tags.
        /// </value>
        public ICollection<string> Tags { get; private set; }

        #endregion

    }
}
