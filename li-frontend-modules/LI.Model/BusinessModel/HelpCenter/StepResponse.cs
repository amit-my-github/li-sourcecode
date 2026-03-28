using System.Collections.Generic;

namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// Step response class
    /// </summary>
    public class StepResponse
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="StepResponse"/> class.
        /// </summary>
        public StepResponse()
        {
            Steps = new List<StepDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the steps.
        /// </summary>
        /// <value>
        /// The steps.
        /// </value>
        public ICollection<StepDetail> Steps { get; private set; }

        /// <summary>
        /// Gets or sets the total results.
        /// </summary>
        /// <value>
        /// The total results.
        /// </value>
        public int TotalResults { get; set; }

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
