namespace OspCustomFilterMigrationTool.Analysis
{
    /// <summary>
    /// Map result class
    /// </summary>
    public class MapResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapResult"/> class.
        /// </summary>
        public MapResult()
        {
            Status = MapStatus.Failed;
        }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public MapStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        ///// <summary>
        ///// Gets or sets the query.
        ///// </summary>
        ///// <value>
        ///// The query.
        ///// </value>
        //public string Query { get; set; }
    }
}
