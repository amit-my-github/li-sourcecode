using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Delete Digibieb Alert Request class
    /// </summary>
    public class DeleteDigibiebAlertRequest
    {
        /// <summary>
        /// Initializes a new instance of the DeleteDigibiebAlertRequest class.
        /// </summary>
        public DeleteDigibiebAlertRequest()
        {
            AlertIds = new List<int>();
        }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public ICollection<int> AlertIds { get; private set; }

    }
}