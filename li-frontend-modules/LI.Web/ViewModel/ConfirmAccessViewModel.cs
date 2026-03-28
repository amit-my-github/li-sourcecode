
namespace LI.Web.ViewModel
{
    /// <summary>
    /// Confirm access view model class
    /// </summary>
    public class ConfirmAccessViewModel
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the status message.
        /// </summary>
        /// <value>
        /// The status message.
        /// </value>
        public FrontEndActionMessageViewModel StatusMessage { get; set; }
    }
}