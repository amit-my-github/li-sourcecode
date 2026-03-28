using System.Collections.Generic;

namespace WoltersKluwerAccessRightValidator
{
    /// <summary>
    /// Interface for the i processor.
    /// </summary>
    public interface IProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="commandLineArguments">The command line arguments.</param>
        void Process(IEnumerable<string> commandLineArguments);

        #endregion
    }
}
