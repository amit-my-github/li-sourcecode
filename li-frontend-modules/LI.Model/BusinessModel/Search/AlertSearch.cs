using System;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Alert search class
    /// </summary>
    public class AlertSearch
    {
        #region Properties

        /// <summary>
        /// Gets or sets the mode of the execution.
        /// </summary>
        /// <value>
        /// The mode of the execution.
        /// </value>
        public string ExecutionMode { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the last check date.
        /// </summary>
        /// <value>
        /// The last check date.
        /// </value>
        public DateTime? LastCheckDate { get; set; }
        
        /// <summary>
        /// Gets or sets the days.
        /// </summary>
        /// <value>
        /// The days.
        /// </value>
        public int? Days { get; set; }

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }


        /// <summary>
        /// Gets or sets the is call from PHP.
        /// </summary>
        /// <value>
        /// The is call from PHP.
        /// </value>
        public bool IsCallFromPhp { get; set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        #endregion
    }
}
