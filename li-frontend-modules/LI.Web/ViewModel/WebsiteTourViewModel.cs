
namespace LI.Web.ViewModel
{
    /// <summary>
    /// Tours view model class.
    /// </summary>
    public class WebsiteTourViewModel
    {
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
        /// Gets or sets the tour link.
        /// </summary>
        /// <value>
        /// The tour link.
        /// </value>
        public string TourLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether tour is started.
        /// </summary>
        /// <value>
        /// <c>true, if tour is started; otherwise, false</c>.
        /// </value>
        public bool IsStarted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether tour is finished.
        /// </summary>
        /// <value>
        /// <c>true, if tour is finished; otherwise, false</c>.
        /// </value>
        public bool IsFinished { get; set; }

        /// <summary>
        /// Gets or sets the main category.
        /// </summary>
        /// <value>
        /// The main category.
        /// </value>
        public string MainCategory { get; set; }
    }
}