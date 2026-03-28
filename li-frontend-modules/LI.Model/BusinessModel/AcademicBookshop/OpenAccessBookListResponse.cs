using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Open access book list response class
    /// </summary>
    public class OpenAccessBookListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAccessBookListResponse"/> class.
        /// </summary>
        public OpenAccessBookListResponse()
        {
            OpenAccessBooks = new List<OpenAccessBook>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the open access books.
        /// </summary>
        /// <value>
        /// The open access books.
        /// </value>
        public ICollection<OpenAccessBook> OpenAccessBooks { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        #endregion
    }
}
