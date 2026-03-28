namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Intersting term view model class
    /// </summary>
    public class InterestingTermViewModel
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        #endregion
    }
}