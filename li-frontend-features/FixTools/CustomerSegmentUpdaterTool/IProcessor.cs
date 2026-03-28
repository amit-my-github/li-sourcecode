using System.Collections.Generic;

namespace CustomerSegmentUpdaterTool
{
    /// <summary>
    /// Interface for the processor.
    /// </summary>
    public interface IProcessor
    {
        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        void Process(IEnumerable<string> commandLineArguments);

        #endregion
    }
}
