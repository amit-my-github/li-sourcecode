using LI.BusinessLayer.AcademicBookshop.Data;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface of Book metadata provider
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBookMetadataProvider : IBusinessBase
    {
        #region properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is open access book.
        /// </summary>
        /// <value>
        /// true instance indicate that this is open access book; otherwise not.
        /// </value>
        bool IsOpenAccessBook { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the books information.
        /// </summary>
        /// <param name="productIds">The product ids.</param>
        /// <returns>Return books metadata</returns>
        ICollection<BasketProductMetadata> GetBooksInformation(ICollection<string> productIds);

        #endregion
    }
}