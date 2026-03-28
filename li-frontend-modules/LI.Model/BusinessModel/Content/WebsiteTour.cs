using System;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// Website Tour class
    /// </summary>
    public class WebsiteTour
    {
        #region Property

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is new feature.
        /// </summary>
        /// <value>
        /// True if this instance is new feature; otherwise false.
        /// </value>
        public bool IsNewFeature { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic trigger.
        /// </summary>
        /// <value>
        /// True if automatic trigger; otherwise false.
        /// </value>
        public bool AutoTrigger { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        /// True if this instance is enabled; otherwise false.
        /// </value>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the log on user identifier.
        /// </summary>
        /// <value>
        /// The log on user identifier.
        /// </value>
        public int LogOnUserId { get; set; }

        /// <summary>
        /// Gets or sets the category text.
        /// </summary>
        /// <value>
        /// The category text.
        /// </value>
        public string CategoryText { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        #endregion
    }
}
