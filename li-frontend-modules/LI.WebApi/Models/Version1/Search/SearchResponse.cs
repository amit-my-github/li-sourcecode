using LI.WebApi.Core.Constants;
using LI.WebApi.Models.Version1.Search.Navigation;
using System.Collections.Generic;
using System.Runtime.Serialization;
using LI.WebApi.Models.Version2.Alert;

namespace LI.WebApi.Models.Version1.Search
{
    /// <summary>
    /// Search response
    /// </summary>
    [DataContract(Name = "Response", Namespace = ApiNamespace.ModelPrefix + "Version1/Search")]
    public class SearchResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SearchResponse"/> class.
        /// </summary>
        public SearchResponse()
        {
            AlertMetadata = new AlertMetadata();
        }

        /// <summary>
        /// Total number of documents found in search.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember(Order = 1)]
        public int Count { get; set; }

        /// <summary>
        /// Detail of alert.
        /// </summary>
        /// <value>
        /// The alert basic detail.
        /// </value>
        [DataMember(Order = 2)]
        public AlertMetadata AlertMetadata { get; set; }

        /// <summary>
        /// List of documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        [DataMember(Order = 3)]
        public ICollection<Document> Documents { get; set; }

        /// <summary>
        /// List of navigation groups.
        /// </summary>
        /// <value>
        /// The navigations.
        /// </value>
        [DataMember(Order = 4)]
        public ICollection<NavigationGroup> NavigationGroups { get; set; }

    }
}