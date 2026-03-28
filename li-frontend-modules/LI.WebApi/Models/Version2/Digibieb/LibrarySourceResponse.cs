using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Digibieb
{
    /// <summary>
    /// Library Sources response
    /// </summary>
    [DataContract(Name = "Response", Namespace = ApiNamespace.ModelPrefix + "Version2/Library")]
    public class LibrarySourceResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibrarySourceResponse"/> class.
        /// </summary>
        public LibrarySourceResponse()
        {
            Sources = new List<LibrarySource>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Total count of sources belonging to LI Library.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember(Order = 1)]
        public int Count { get; set; }

        /// <summary>
        /// List of sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        [DataMember(Order = 2)]
        public ICollection<LibrarySource> Sources { get; private set; }

        #endregion
    }
}