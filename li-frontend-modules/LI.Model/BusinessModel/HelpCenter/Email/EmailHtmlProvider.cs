using System.Collections.Generic;

namespace LI.Model.BusinessModel.HelpCenter.Email
{
    /// <summary>
    /// Email html provider model class
    /// </summary>
    public class EmailHtmlProvider
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailHtmlProvider"/> class.
        /// </summary>
        public EmailHtmlProvider()
        {
            GeneratedHtmlList = new List<EmailHtmlDetails>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the generated HTML list.
        /// </summary>
        /// <value>
        /// The generated HTML list.
        /// </value>
        public ICollection<EmailHtmlDetails> GeneratedHtmlList { get; private set; }

        #endregion
    }
}
