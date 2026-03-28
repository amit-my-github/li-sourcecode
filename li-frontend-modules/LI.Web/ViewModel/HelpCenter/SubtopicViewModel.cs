using System.Collections.Generic;

namespace LI.Web.ViewModel.HelpCenter
{
    /// <summary>
    /// Subtopic view model class
    /// </summary>
    public class SubtopicViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of class.
        /// </summary>
        public SubtopicViewModel()
        {
            Subtopics = new List<SubtopicDetailViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the subtopics.
        /// </summary>
        /// <value>
        /// The subtopics.
        /// </value>
        public ICollection<SubtopicDetailViewModel> Subtopics { get; private set; }

        /// <summary>
        /// Gets or sets the topic description.
        /// </summary>
        /// <value>
        /// The topic description.
        /// </value>
        public string TopicDescription { get; set; }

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