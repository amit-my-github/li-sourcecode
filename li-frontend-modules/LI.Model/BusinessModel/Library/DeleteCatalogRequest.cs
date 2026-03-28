using System.Collections.Generic;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Delete catalogs request class
    /// </summary>
    public class DeleteCatalogsRequest
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteCatalogsRequest"/> class.
        /// </summary>
        public DeleteCatalogsRequest()
        {
            DocumentIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public ICollection<string> DocumentIds { get; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        #endregion

    }
}
