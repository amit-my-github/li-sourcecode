using System.Collections.Generic;

namespace DossierNoteUrlFixer
{
    /// <summary>
    /// Interface for the crab manager.
    /// </summary>
    public interface ICrabManager
    {
        #region Methods

        /// <summary>
        /// Updates the specified records.
        /// </summary>
        /// <param name="records">The records.</param>
        void Update(List<DossierNoteBatchRecord> records);

        #endregion

    }
}
