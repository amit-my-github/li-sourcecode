using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version1.Search.Source
{
    /// <summary>
    /// Source item
    /// </summary>
    [DataContract(Name = "Source", Namespace = ApiNamespace.ModelPrefix + "Version1/Search/Source")]
    public class SourceItem
    {
        /// <summary>
        /// Code of source.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        [DataMember(Order = 1)]
        public string DisplayCode { get; set; }

        /// <summary>
        /// Name of source.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [DataMember(Order = 2)]
        public string Title { get; set; }

        /// <summary>
        /// Name of publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        [DataMember(Order = 3)]
        public string Publisher { get; set; }

        /// <summary>
        /// List of source type.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        [DataMember(Order = 4)]
        public ICollection<string> SourceTypes { get; set; }

        /// <summary>
        /// Latest issue number of source.
        /// </summary>
        /// <value>
        /// The formatted issue number.
        /// </value>
        [DataMember(Order = 5)]
        public string IssueNumber { get; set; }

        /// <summary>
        /// Latest publication date of source.
        /// </summary>
        /// <value>
        /// The formatted publication date.
        /// </value>
        [DataMember(Order = 6)]
        public string PublicationDate { get; set; }

    }
}