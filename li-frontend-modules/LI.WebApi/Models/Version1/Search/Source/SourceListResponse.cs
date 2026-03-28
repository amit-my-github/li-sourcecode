using LI.WebApi.Core.Constants;
using LI.WebApi.Models.Version1.Search.Navigation;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version1.Search.Source
{
    /// <summary>
    /// Source list response
    /// </summary>
    [DataContract(Name = "Response", Namespace = ApiNamespace.ModelPrefix + "Version1/Search/Source")]
    public class SourceListResponse
    {
        /// <summary>
        /// Total count of sources.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember(Order = 1)]
        public int Count { get; set; }

        /// <summary>
        /// List of Sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        [DataMember(Order = 2)]
        public ICollection<SourceItem> Sources { get; set; }

        /// <summary>
        /// List of navigation groups.
        /// </summary>
        /// <value>
        /// The navigation.
        /// </value>
        [DataMember(Order = 3)]
        public ICollection<NavigationGroup> NavigationGroups { get; set; }
    }
}