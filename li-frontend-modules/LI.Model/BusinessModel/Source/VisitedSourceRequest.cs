using System.Collections.Generic;

namespace LI.Model.BusinessModel.Source
{
    /// <summary>
    /// Visited source request class
    /// </summary>
    public class VisitedSourceRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="VisitedSourceRequest"/> class.
        /// </summary>
        public VisitedSourceRequest()
        {
            Sources = new List<string>();
        }

        #endregion

        #region Properties


        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        #endregion
    }
}
