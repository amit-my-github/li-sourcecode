using LI.Model.BusinessModel.Dossier;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Dossier note response view model class
    /// </summary>
    public class DossierNoteResponseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is invalid date.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is invalid date; otherwise, <c>false</c>.
        /// </value>
        public bool IsInvalidDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is time out.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is time out; otherwise, <c>false</c>.
        /// </value>
        public bool IsTimeout { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is success.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is success; otherwise, <c>false</c>.
        /// </value>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the save dossier note response.
        /// </summary>
        /// <value>
        /// The save dossier note response.
        /// </value>
        public SaveDossierNoteResponse SaveDossierNoteResponse { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document annotation dossier note edit request.
        /// </summary>
        /// <value>
        /// True, if it is document annotation dossier note edit request; otherwise, false.
        /// </value>
        public bool IsDocumentAnnotationDossierNoteEditRequest { get; set; }

        #endregion
    }
}