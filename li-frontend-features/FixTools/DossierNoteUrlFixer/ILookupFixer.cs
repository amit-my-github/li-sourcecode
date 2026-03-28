using System.Collections.Generic;

namespace DossierNoteUrlFixer
{
    /// <summary>
    /// Interface for the lookup fixer.
    /// </summary>
    public interface ILookupFixer
    {
        #region Methods

        /// <summary>
        /// Fixes the by lookup.
        /// </summary>
        /// <param name="processedNoteIds">The processed note ids.</param>
        void Run(List<long> processedNoteIds);

        #endregion
    }
}
