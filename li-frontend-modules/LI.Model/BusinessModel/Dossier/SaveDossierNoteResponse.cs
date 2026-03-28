using LI.Core.Security;
using LI.Model.BusinessModel.Search;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Save dossier note response class
    /// </summary>
    public class SaveDossierNoteResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the note identifier.
        /// </summary>
        /// <value>
        /// The note identifier.
        /// </value>
        public long NoteId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the detached note.
        /// </summary>
        /// <value>
        /// The detached note.
        /// </value>
        public SearchV2.Document DetachedNote { get; set; }

        /// <summary>
        /// Gets or sets the attached note.
        /// </summary>
        /// <value>
        /// The attached note.
        /// </value>
        public DossierNote AttachedNote { get; set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash
        {
            get { return DataValidator.GetHash(NoteId.ToString(System.Globalization.CultureInfo.InvariantCulture)); }
        }

        #endregion
    }
}