using DossierNoteUrlFixer.Logging;
using System;
using System.Collections.Generic;

namespace DossierNoteUrlFixer
{
    /// <summary>
    /// Processor class
    /// </summary>
    public class Processor :IProcessor
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The command line parser
        /// </summary>
        private readonly ICommandLineParser _commandLineParser;

        /// <summary>
        /// The solr lookup fixer
        /// </summary>
        private readonly ILookupFixer _solrLookupFixer;

        /// <summary>
        /// The database lookup fixer
        /// </summary>
        private readonly ILookupFixer _databaseLookupFixer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        /// <param name="solrLookupFixer">The solr lookup fixer.</param>
        /// <param name="databaseLookupFixer">The database lookup fixer.</param>
        public Processor(ILogger logger, ICommandLineParser commandLineParser, ILookupFixer solrLookupFixer, ILookupFixer databaseLookupFixer)
        {
            _logger = logger;
            _commandLineParser = commandLineParser;
            _solrLookupFixer = solrLookupFixer;
            _databaseLookupFixer = databaseLookupFixer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="commandLineArguments">The command line arguments.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To log error catch block needed.")]
        public void Process(IEnumerable<string> commandLineArguments)
        {
            _logger.InitializeLogging();
            try
            {
                if (!_commandLineParser.Parse(commandLineArguments))
                {
                    return;
                }
                var processedNoteIds = new List<long>();
                _solrLookupFixer.Run(processedNoteIds);
                _databaseLookupFixer.Run(processedNoteIds);
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        #endregion
    }
}
