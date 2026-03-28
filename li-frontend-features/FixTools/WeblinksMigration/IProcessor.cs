using System.Collections.Generic;

namespace WeblinksMigration
{
    /// <summary>
    /// Interface for the  processor.
    /// </summary>
    public interface IProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        void Process(List<long> dossierIds);

        #endregion
    }
}