namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Dossier alert mapping response class
    /// </summary>
    public class DossierAlertMappingResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        public Search.Document DocumentData { get; set; }

    }
}