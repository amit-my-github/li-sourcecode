using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version1.Search.Navigation
{
    /// <summary>
    /// Navigation group
    /// </summary>
    [DataContract(Namespace = ApiNamespace.ModelPrefix + "Version1/Search/Navigation")]
    public class NavigationGroup
    {
        /// <summary>
        /// Name of field.
        /// </summary>
        /// <value>
        /// The type of the group.
        /// </value>
        [DataMember(Order = 3, EmitDefaultValue = false)]
        public string Field { get; set; }

        /// <summary>
        /// Display text of group.
        /// </summary>
        /// <value>
        /// The display text.
        /// </value>
        [DataMember(Order = 1)]
        public string Text { get; set; }

        /// <summary>
        /// List of Navigation.
        /// </summary>
        /// <value>
        /// The navigations.
        /// </value>
        [DataMember(Order = 2)]
        public ICollection<NavigationItem> Navigations { get; set; }

    }
}