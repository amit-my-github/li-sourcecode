using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template request class
    /// </summary>
    public class HomepageTemplateRequest
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateRequest"/> class.
        /// </summary>
        public HomepageTemplateRequest()
        {
            SharingList = new List<TemplateSharingData>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the homepage template identifier.
        /// </summary>
        /// <value>
        /// The homepage template identifier.
        /// </value>
        public int? HomepageTemplateId { get; set; }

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
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the sharing list.
        /// </summary>
        /// <value>
        /// The sharing list.
        /// </value>
        public ICollection<TemplateSharingData> SharingList { get; private set; }

        #endregion
    }
}
