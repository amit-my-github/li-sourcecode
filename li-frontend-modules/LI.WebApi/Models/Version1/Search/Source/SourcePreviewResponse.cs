using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version1.Search.Source
{
    /// <summary>
    /// Source detail response
    /// </summary>
    [DataContract(Name = "Source", Namespace = ApiNamespace.ModelPrefix + "Version1/Search/Source")]
    public class SourcePreviewResponse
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
        /// Title of source.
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
        /// The publisher.
        /// </value>
        [DataMember(Order = 3)]
        public string Publisher { get; set; }

        /// <summary>
        /// List of LawArea.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        [DataMember(Order = 4)]
        public ICollection<string> LawAreas { get; set; }

        /// <summary>
        /// Summary of source.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        [DataMember(Order = 5)]
        public string Summary { get; set; }

        /// <summary>
        /// Latest issue number of source
        /// </summary>
        /// <value>
        /// The issue number.
        /// </value>
        [DataMember(Order = 6)]
        public string IssueNumber { get; set; }

        /// <summary>
        /// Latest publication date of source.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        [DataMember(Order = 7)]
        public string PublicationDate { get; set; }

        /// <summary>
        /// Logical breadcrumb of source.
        /// </summary>
        /// <value>
        /// The hierarchy breadcrumb.
        /// </value>
        [DataMember(Order = 8)]
        public ICollection<string> HierarchyBreadcrumb { get; set; }

        /// <summary>
        /// Publication start information.
        /// </summary>
        /// <value>
        /// The publication start.
        /// </value>
        [DataMember(Order = 9)]
        public string PublicationStart { get; set; }

        /// <summary>
        /// Publication end information.
        /// </summary>
        /// <value>
        /// The publication end.
        /// </value>
        [DataMember(Order = 10)]
        public string PublicationEnd { get; set; }
        
    }
}