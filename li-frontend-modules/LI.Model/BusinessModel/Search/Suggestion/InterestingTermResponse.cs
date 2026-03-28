using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.Suggestion
{
    /// <summary>
    /// Interesting term response class
    /// </summary>
    public class InterestingTermResponse
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="InterestingTermResponse"/> class.
        /// </summary>
        public InterestingTermResponse()
        {
            Terms = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the terms.
        /// </summary>
        /// <value>
        /// The terms.
        /// </value>
        public ICollection<string> Terms { get; private set; }

        #endregion
    }
}
