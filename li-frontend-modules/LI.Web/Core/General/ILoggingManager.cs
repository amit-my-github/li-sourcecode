using System;
using System.Collections.Generic;
using System.Web;

namespace LI.Web.Core.General
{
    /// <summary>
    /// LoggingManager Interface
    /// </summary>
    public interface ILoggingManager
    {
        #region Properties

        /// <summary>
        /// Gets or sets the additional data.
        /// </summary>
        /// <value>
        /// The additional data.
        /// </value>
        Dictionary<string, string> AdditionalData { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the exception.
        /// </summary>
        /// <param name="ex">The ex.</param>
        /// <param name="context">The context.</param>
        void LogException(Exception ex, HttpContextBase context);

        /// <summary>
        /// Logs the error message.
        /// </summary>
        /// <param name="errorMessage">The error message.</param>
        /// <param name="context">The context.</param>
        /// <param name="errorId">The error identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
        void LogErrorMessage(string errorMessage, HttpContextBase context, string errorId = null);
        
        #endregion

    }
}
