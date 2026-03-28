using LI.WebApi.Core.Constants;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version1.Search.Navigation
{
    /// <summary>
    /// Navigation item
    /// </summary>
    [DataContract(Name = "Navigation", Namespace = ApiNamespace.ModelPrefix + "Version1/Search/Navigation")]
    public class NavigationItem
    {
        /// <summary>
        /// Display text of navigation.
        /// </summary>
        /// <value>
        /// The display text.
        /// </value>
        [DataMember(Order = 1)]
        public string Text { get; set; }

        /// <summary>
        /// Filter of navigation. Used in fq request parameter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        [DataMember(Order = 2)]
        public string Filter { get; set; }

        /// <summary>
        /// Total documents or sources
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember(Order = 3)]
        public int Count { get; set; }

    }
}
