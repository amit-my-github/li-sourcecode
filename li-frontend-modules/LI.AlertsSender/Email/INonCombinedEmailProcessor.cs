using LI.AlertsSender.Common;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Interface for the non combined email processor.
    /// </summary>
    public interface INonCombinedEmailProcessor
    {
        #region Methods
        
        /// <summary>
        /// Processes the non combined alert.
        /// </summary>
        /// <param name="emailBuilderParameters">The non combined parameters.</param>
        void ProcessNonCombinedAlert(EmailBuilderParameters emailBuilderParameters);
        
        #endregion
    }
}