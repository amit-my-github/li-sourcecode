using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Custom filter search navigation view model
    /// </summary>
    public class CustomFilterSearchNavigationViewModel
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterSearchNavigationViewModel"/> class.
        /// </summary>
        public CustomFilterSearchNavigationViewModel()
        {
            Filters = new List<CustomFilterSearchNavigation>();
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
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the is group.
        /// </summary>
        /// <value>
        /// The is group.
        /// </value>
        public bool? IsGroup { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public List<CustomFilterSearchNavigation> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; set; }

        #endregion
    }
}