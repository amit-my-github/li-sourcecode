using System.Collections.Generic;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Save wetten document open preference view model class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
    public class SaveWettenDocumentOpenPreferenceViewModel
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveWettenDocumentOpenPreferenceViewModel"/> class.
        /// </summary>
        public SaveWettenDocumentOpenPreferenceViewModel()
        {
            DocumentOpenPreferences = new Dictionary<string, string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document open preference.
        /// </summary>
        /// <value>
        /// The document open preference.
        /// </value>
        public string DocumentOpenPreference { get; set; }

        /// <summary>
        /// Gets the document open preferences.
        /// </summary>
        /// <value>
        /// The document open preferences.
        /// </value>
        public IDictionary<string, string> DocumentOpenPreferences { get; private set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}