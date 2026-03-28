using LI.Model.BusinessModel.Search;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GroupMaximumLengthValue = LI.Core.Database.Tables.PreSelectionProfileGroup;
using MaximumLengthValue = LI.Core.Database.Tables.PreSelectionProfiles;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Custom Filter View Model Class
    /// </summary>
    public class CustomFilterViewModel
    {

        /// <summary>
        /// Gets or Sets the Custom Filter Identifier
        /// </summary>
        /// <value>
        /// Custom Filter Identifier
        /// </value>
        public int? CustomFilterId { get; set; }

        /// <summary>
        /// Gets or Sets the Name of Custom Filter
        /// </summary>
        /// <value>
        /// Name of Custom Filter
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.Name)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or Sets the Existing Custom Filter List.
        /// </summary>
        /// <value>
        /// ExistingCustom Filter List
        /// </value>
        public Dictionary<int, string> CustomFilterList { get; set; }

        /// <summary>
        /// Gets or Sets the Remarks of Custom Filter
        /// </summary>
        /// <value>
        /// Remarks of Custom Filter.
        /// </value>
        [MaximumLength(MaximumLengthValue.Remarks)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Note))]
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or Sets the Site Selection Items View Model
        /// </summary>
        /// <value>
        /// Site Selection items view model.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Sites))]
        public List<SelectionItemsViewModel> SiteSelectionItemsViewModels { get; set; }

        /// <summary>
        /// Gets or Sets the Sorting Priority of Custom Filter
        /// </summary>
        /// <value>
        /// Sorting Priority of Custom Filter.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CustomFilterSorting))]
        public int? SortingPriority { get; set; }

        /// <summary>
        /// Gets or Sets the Group Name of the Custom Filter.
        /// </summary>
        /// <value>
        /// Group Name of the custom filter.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CustomFilterGroupName))]
        [MaximumLength(GroupMaximumLengthValue.Name)]
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or Sets the existing group list
        /// </summary>
        /// <value>
        /// Existing Group List.
        /// </value>
        public List<CustomFilterGroupViewModel> ExistingGroupList { get; set; }

        /// <summary>
        /// Gets or Sets the Group identifier of the custom filter
        /// </summary>
        /// <value>
        /// Group identifier of the custom filter.
        /// </value>
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or Sets the sorting priority of the group of custom filter
        /// </summary>
        /// <value>
        /// The sorting priority of the group of custom filter.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CustomFilterSortingGroup))]
        public int? GroupSortingPriority { get; set; }

        /// <summary>
        /// Gets or sets the text filter data.
        /// </summary>
        /// <value>
        /// The text filter data.
        /// </value>
        public List<TextFilter> TextFilterData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is edit.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is edit; otherwise, <c>false</c>.
        /// </value>
        public bool IsEdit { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }
        

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the profile data from new search.
        /// </summary>
        /// <value>
        /// The profile data from new search.
        /// </value>
        public string ProfileDataFromNewSearch { get; set; }

    }
}