using System.Collections.Generic;

namespace WeblinksMigration
{
    /// <summary>
    /// Processor class
    /// </summary>
    public class Processor : IProcessor
    {
        #region Member variables

        /// <summary>
        /// The database lookup fixer
        /// </summary>
        private readonly ILookupFixer _databaseLookupFixer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="databaseLookupFixer">The database lookup fixer.</param>
        public Processor(ILookupFixer databaseLookupFixer)
        {
            _databaseLookupFixer = databaseLookupFixer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        public void Process(List<long> dossierIds)
        {
            _databaseLookupFixer.Run(dossierIds);
        }

        #endregion


    }
}