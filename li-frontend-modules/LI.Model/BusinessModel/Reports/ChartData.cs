namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Chart data class.
    /// </summary>
    public class ChartData
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }
            
        /// <summary>
        /// Gets or sets a value indicating whether this  is drilldown.
        /// </summary>
        /// <value>
        ///   <c>true</c> if drilldown; otherwise, <c>false</c>.
        /// </value>
        public bool Drilldown { get; set; }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        public int Level { get; set; }

    }
}
