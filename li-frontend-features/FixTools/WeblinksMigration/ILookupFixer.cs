using System.Collections.Generic;

namespace WeblinksMigration
{
    /// <summary>
    /// Interface for the  lookup fixer.
    /// </summary>
    public interface ILookupFixer
    {
        #region Methods

        /// <summary>
        /// Fixes the by lookup.
        /// </summary>
        void Run(List<long> dossierIds);

        #endregion
    }
}