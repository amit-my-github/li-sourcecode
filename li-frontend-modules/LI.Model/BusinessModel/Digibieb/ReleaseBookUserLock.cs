using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Release book user lock class
    /// </summary>
    public class ReleaseBookUserLock
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReleaseBookUserLock"/> class.
        /// </summary>
        public ReleaseBookUserLock()
        {
            UserIds = new List<int>();
        }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public ICollection<int> UserIds { get; private set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }
    }
}
