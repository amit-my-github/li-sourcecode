using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace WeblinksMigration
{

    /// <summary>
    /// Interface for the crab processor.
    /// </summary>
    public interface ICrabProcessor
    {
        #region Methods

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        string Action { get; set; }

        /// <summary>
        /// Gets or sets the name of the customer.
        /// </summary>
        /// <value>
        /// The name of the customer.
        /// </value>
        string CustomerName { get; set; }


        /// <summary>
        /// Processes the specified records.
        /// </summary>
        /// <param name="records">The records.</param>
        void Process(List<DossierNoteDocument> records);

        #endregion
    }
}