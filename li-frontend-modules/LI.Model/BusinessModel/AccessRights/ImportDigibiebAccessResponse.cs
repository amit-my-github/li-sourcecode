using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Import digibieb access response class
    /// </summary>
    public class ImportDigibiebAccessResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportDigibiebAccessResponse"/> class.
        /// </summary>
        public ImportDigibiebAccessResponse()
        {
            FailedDigibiebAccesses = new List<string>();
            NotSavedDigibiebAccesses=new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the failed digibieb accesses.
        /// </summary>
        /// <value>
        /// The failed digibieb accesses.
        /// </value>
        public ICollection<string> FailedDigibiebAccesses { get; private set; }

        /// <summary>
        /// Gets the not save digibieb accesses.
        /// </summary>
        /// <value>
        /// The not save digibieb accesses.
        /// </value>
        public ICollection<string> NotSavedDigibiebAccesses { get; private set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}
