using System.Collections.Generic;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Navigation parse result class
    /// </summary>
    public class DigibiebNavigationResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebNavigationResult"/> class.
        /// </summary>
        public DigibiebNavigationResult()
        {
            NavigationGroups = new List<DigibiebNavigationGroup>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <value>
        /// The navigation groups.
        /// </value>
        public ICollection<DigibiebNavigationGroup> NavigationGroups { get; private set; }

        #endregion
    }
}
