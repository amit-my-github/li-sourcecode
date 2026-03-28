namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Json range facet parameters class
    /// </summary>
    public class JsonRangeFacetParameters
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonRangeFacetParameters" /> class.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <param name="gap">The gap.</param>
        public JsonRangeFacetParameters(string field, object start, object end, int gap)
        {
            Field = field;
            Start = start;
            End = end;
            Gap = gap;
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; private set; }

        /// <summary>
        /// Gets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public object Start { get; private set; }

        /// <summary>
        /// Gets the end.
        /// </summary>
        /// <value>
        /// The end.
        /// </value>
        public object End { get; private set; }

        /// <summary>
        /// Minimum document count for the bucket to be included in the response. Defaults to 0.
        /// </summary>
        /// <value>
        /// The minimum count.
        /// </value>
        public int? MinCount { get; set; }

        /// <summary>
        /// Size of each range bucket produced
        /// </summary>
        /// <value>
        /// The gap.
        /// </value>
        public int Gap { get; private set; }

        /// <summary>
        /// A boolean, which if true means that the last bucket will end at “end” even if it is less than “gap” wide. If false, the last bucket will be “gap” wide, which may extend past “end”.
        /// </summary>
        /// <value>
        /// The hard end.
        /// </value>
        public bool? HardEnd { get; set; }
        
        /// <summary>
        /// Gets or sets the domain.
        /// </summary>
        /// <value>
        /// The domain.
        /// </value>
        public JsonFacetDomainParameters Domain { get; set; }
        
        #endregion
    }
}
