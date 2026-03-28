using Microsoft.Owin;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace LI.WebApi.Core.Logging
{
    /// <summary>
    /// Interface for the logging manager.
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
        /// <param name="exception">The exception.</param>
        /// <param name="request">The request.</param>
        void LogException(Exception exception, HttpRequestMessage request);
        
        /// <summary>
        /// Logs the exception.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="request">The request.</param>
        void LogException(Exception exception, IOwinRequest request);
        
        #endregion
    }
}
