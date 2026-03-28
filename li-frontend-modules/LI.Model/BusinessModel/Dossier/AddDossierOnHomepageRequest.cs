using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Add dossier on homepage request class
    /// </summary>
    public class AddDossierOnHomepageRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddDossierOnHomepageRequest"/> class.
        /// </summary>
        public AddDossierOnHomepageRequest()
        {
            DossierItems = new List<long>();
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
        /// Gets or sets the dossier items.
        /// </summary>
        /// <value>
        /// The dossier items.
        /// </value>
        public ICollection<long> DossierItems { get; private set; }

        /// <summary>
        /// Gets or sets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        public int CompanyId { get; set; }
        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>

        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier document identifier.
        /// </summary>
        /// <value>
        /// The sub dossier document identifier.
        /// </value>
        public long? SubDossierDocId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is pin; otherwise, <c>false</c>.
        /// </value>
        public bool IsPinned { get; set; }

        /// <summary>
        /// Gets or sets the modify date.
        /// </summary>
        /// <value>
        /// The modify date.
        /// </value>
        public DateTime ModifiedDate { get; set; }

        #endregion
    }
}
