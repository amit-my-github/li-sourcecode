using LI.Model.BusinessModel.Language;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Help center topics view model.
    /// </summary>
    public class HelpCenterTopicsViewModel
    {
        #region Constructor and Finalizer 

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpCenterTopicsViewModel"/> class.
        /// </summary>
        public HelpCenterTopicsViewModel()
        {
            Languages = new List<LanguageDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        public string CultureCode { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public ICollection<LanguageDetail> Languages { get; }

        #endregion
    }
}