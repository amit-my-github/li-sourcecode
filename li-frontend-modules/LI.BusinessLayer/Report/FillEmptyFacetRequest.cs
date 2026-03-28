using System.Collections.Generic;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Fill empty facet request
    /// </summary>
    public class FillEmptyFacetRequest
    {
        /// <summary>
        /// Gets or sets the type of the child.
        /// </summary>
        /// <value>
        /// The type of the child.
        /// </value>
        public string ChildType { get; set; }

        /// <summary>
        /// Gets or sets the parent value.
        /// </summary>
        /// <value>
        /// The parent value.
        /// </value>
        public int ParentValue { get; set; }

        /// <summary>
        /// Gets or sets the period data.
        /// </summary>
        /// <value>
        /// The period data.
        /// </value>
        public  Dictionary<string, int> PeriodData { get; set; }

        /// <summary>
        /// Gets or sets the parent data.
        /// </summary>
        /// <value>
        /// The parent data.
        /// </value>
        public Dictionary<string, int> ParentData { get; set; }
      
    }
}