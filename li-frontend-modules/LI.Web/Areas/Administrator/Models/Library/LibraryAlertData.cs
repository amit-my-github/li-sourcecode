using System;

namespace LI.Web.Areas.Administrator.Models.Library
{
    /// <summary>
    /// Library alert data
    /// </summary>
    public class LibraryAlertData
    {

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
        /// Gets or sets the date created.
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        public DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the last send date.
        /// </summary>
        /// <value>
        /// The last send date.
        /// </value>
        public DateTime? LastSendDate { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is shared library alert.
        /// </summary>
        /// <value>
        /// True, if is shared library alert; otherwise, false.
        /// </value>
        public bool IsSharedLibraryAlert { get; set; }
    }
}