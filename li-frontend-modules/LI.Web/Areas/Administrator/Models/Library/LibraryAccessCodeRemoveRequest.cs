using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Library
{
    /// <summary>
    /// Library access code remove request class
    /// </summary>
    public class LibraryAccessCodeRemoveRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryAccessCodeRemoveRequest"/> class.
        /// </summary>
        public LibraryAccessCodeRemoveRequest()
        {
            AccessCodes = new List<CompanyAccessCode>();
            BookPurchase = new List<BookPurchase>();
            SourceIds = new List<int?>();
        }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<CompanyAccessCode> AccessCodes { get; private set; }
        
        /// <summary>
        /// Gets the book licenses.
        /// </summary>
        /// <value>
        /// The book licenses.
        /// </value>
        public ICollection<BookPurchase> BookPurchase { get; private set; }


        /// <summary>
        /// Gets the source ids.
        /// </summary>
        /// <value>
        /// The source ids.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<int?> SourceIds { get; private set; }
    }
}