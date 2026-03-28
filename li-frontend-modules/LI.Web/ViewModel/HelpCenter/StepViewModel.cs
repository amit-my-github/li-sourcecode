using System.Collections.Generic;

namespace LI.Web.ViewModel.HelpCenter
{
    /// <summary>
    /// Step view model class
    /// </summary>
    public class StepViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="StepViewModel"/> class.
        /// </summary>
        public StepViewModel()
        {
            Steps = new List<StepDetailViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the steps.
        /// </summary>
        /// <value>
        /// The steps.
        /// </value>
        public ICollection<StepDetailViewModel> Steps { get; private set; }

        /// <summary>
        /// Gets or sets the subtopic title.
        /// </summary>
        /// <value>
        /// The subtopic title.
        /// </value>
        public string SubtopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the subtopic description.
        /// </summary>
        /// <value>
        /// The subtopic description.
        /// </value>
        public string SubtopicDescription { get; set; }

        /// <summary>
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        public string TopicTitle { get; set; }

        #endregion
    }
}