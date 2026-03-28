namespace LI.BusinessLayer.AccessRights.Data
{
    /// <summary>
    /// Wolters Kluwer Access Right Synchronize Request class
    /// </summary>
    public class WoltersKluwerAccessRightSynchronizeRequest
    {
        
        #region Properties
        
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        /// <value>
        /// The mode.
        /// </value>
        public string Mode { get; set; }

        /// <summary>
        /// Gets or sets the requested by.
        /// </summary>
        /// <value>
        /// The requested by.
        /// </value>
        public int? RequestedBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is file uploaded.
        /// </summary>
        /// <value>
        /// true means report successfully uploaded to own cloud.
        /// </value>
        public bool IsFileUploaded { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string  FileName { get; set; }
        
        /// <summary>
        /// Gets or sets the batch job run identifier.
        /// </summary>
        /// <value>
        /// The batch job run identifier.
        /// </value>
        public long? BatchJobRunId { get; set; }

        #endregion
    }
}
