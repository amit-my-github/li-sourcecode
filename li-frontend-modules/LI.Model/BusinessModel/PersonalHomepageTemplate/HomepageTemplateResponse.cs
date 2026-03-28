using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template class
    /// </summary>
    public class HomepageTemplateResponse
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateResponse"/> class.
        /// </summary>
        public HomepageTemplateResponse()
        {
            SharingList = new List<TemplateSharingData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the template.
        /// </summary>
        /// <value>
        /// The name of the template.
        /// </value>
        public string TemplateName { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show three columns on PHP.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is show three columns on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowThreeColumnsOnPhp { get; set; }

        /// <summary>
        /// Gets or sets the sharing list.
        /// </summary>
        /// <value>
        /// The sharing list.
        /// </value>
        public ICollection<TemplateSharingData> SharingList { get; private set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}
