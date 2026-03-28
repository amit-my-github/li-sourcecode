using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// View log model class
    /// </summary>
    public class ViewLogModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the token.
        /// </summary>
        /// <value>
        /// The token.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ViewLogEnterToken))]
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the type of the log.
        /// </summary>
        /// <value>
        /// The type of the log.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ViewLogOutputType))]
        public string ViewLogType { get; set; }

        /// <summary>
        /// Gets or sets the view log type options.
        /// </summary>
        /// <value>
        /// The view log type options.
        /// </value>
        public List<SelectListItem> ViewLogTypeOptions { get; set; }
        
        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the log files.
        /// </summary>
        /// <value>
        /// The log files.
        /// </value>
        public List<LogFileModel> LogFiles { get; set; }


        /// <summary>
        /// Gets or sets the view file.
        /// </summary>
        /// <value>
        /// The view file.
        /// </value>
        public string ViewFile { get; set; }

        #endregion
    }
}