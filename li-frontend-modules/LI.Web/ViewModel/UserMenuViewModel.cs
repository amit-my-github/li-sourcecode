using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// User Menu ViewModel Class 
    /// </summary>
    public class UserMenuViewModel
    {
        /// <summary>
        /// Gets or sets the sub site information list.
        /// </summary>
        /// <value>
        /// The sub site information list.
        /// </value>
        public List<LI.Model.BusinessModel.SubSite.SubSiteInformation> SubSiteInformationList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show user profile link.
        /// </summary>
        /// <value>
        /// <c>true</c> if show user profile link; otherwise, <c>false</c>.
        /// </value>
        public bool ShowUserProfileLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show administrator link.
        /// </summary>
        /// <value>
        /// <c>true</c> if show administrator link; otherwise, <c>false</c>.
        /// </value>
        public bool ShowAdministratorLink { get; set; }

        /// <summary>
        /// Gets or sets the administrator link.
        /// </summary>
        /// <value>
        /// The administrator link.
        /// </value>
        public string AdministratorLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it shows public library catalog home link.
        /// </summary>
        /// <value>
        ///   <c>true</c> if it shows public library catalog home link; otherwise, <c>false</c>.
        /// </value>
        public bool ShowPublicLibraryCatalogHomeLink { get; set; }

        /// <summary>
        /// Gets or sets the public library catalog home link.
        /// </summary>
        /// <value>
        /// The public library catalog home link.
        /// </value>
        public string PublicLibraryCatalogHomeLink { get; set; }

    }
}