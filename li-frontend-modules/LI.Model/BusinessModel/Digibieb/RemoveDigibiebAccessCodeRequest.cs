using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Digibieb access code removal request class
    /// </summary>
    public class RemoveDigibiebAccessCodeRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveDigibiebAccessCodeRequest"/> class.
        /// </summary>
        public RemoveDigibiebAccessCodeRequest()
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
        /// Gets or sets the admin user identifier.
        /// </summary>
        /// <value>
        /// The admin user identifier.
        /// </value>
        public int AdminUserId { get; set; }

        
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
