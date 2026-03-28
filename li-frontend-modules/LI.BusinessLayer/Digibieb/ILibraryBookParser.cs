using System.Collections.Generic;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Digibieb;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// library book parser
    /// </summary>
    public interface ILibraryBookParser : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the books purchased from shop.
        /// </summary>
        /// <value>
        /// The books purchased from shop.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<int?> BooksPurchasedFromShop { get; }

        /// <summary>
        /// Gets or sets the digibieb allotted books.
        /// </summary>
        /// <value>
        /// The digibieb allotted books.
        /// </value>
        ICollection<BookPurchaseDTO> DigibiebAllottedBooks { get; }

        /// <summary>
        /// Gets or sets the is sub site check required.
        /// </summary>
        /// <value>
        /// The is sub site check required.
        /// </value>
        bool IsSubSiteCheckRequired { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses result and get the book list item.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="response">The response.</param>
        /// <param name="digibiebAccessCodes">The digibieb access codes.</param>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        void Parse(int? companyId, SolrResult solrResult, DigibiebBookshopResponse response, ICollection<AccessCodesDTO> digibiebAccessCodes, ICollection<Data.Entity.AccessCode> companyAccessCodes, ICollection<Model.BusinessModel.SearchV2.Document> solrDocuments);

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        /// <summary>
        /// Gets list of purchased books by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        void GetBooks(int companyId, int? sourceId);

        #endregion

    }
}