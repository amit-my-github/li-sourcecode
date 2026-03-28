using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template dossier widget processor
    /// </summary>
    public interface IHomepageTemplateDossierWidgetProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Apply the changes for dossier widget.
        /// </summary>
        /// <param name="dsDossierItems">The ds dossier items.</param>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        void ApplyChangesForDossierWidget(DataSet dsDossierItems, List<int> userIdList, int sharingType);

        #endregion
    }
}
