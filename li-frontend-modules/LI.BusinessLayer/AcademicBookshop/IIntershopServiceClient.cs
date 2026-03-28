using LI.BusinessLayer.AcademicBookshop.Data;
using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Intershop service client interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    public interface IIntershopServiceClient : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the basket.
        /// </summary>
        /// <returns>Return basket details with all products details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Basket GetBasket();

        /// <summary>
        /// Adds the product.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// Return status of add product
        /// </returns>
        string AddProduct(string productId);

        /// <summary>
        /// Removes the product.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Return status of remove product</returns>
        string RemoveProduct(string productId);

        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <returns>Returns bank list</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Bank> GetBanks();

        /// <summary>
        /// Pays the order.
        /// </summary>
        /// <param name="bankCode">The bank code.</param>
        /// <returns>
        /// Return order payment response
        /// </returns>
        InitializePaymentResponse PayOrder(string bankCode);

        /// <summary>
        /// Gets the orders information.
        /// </summary>
        /// <returns>Return orders information</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        BookshopOrderStatusInformation GetOrdersInformation(ICollection<string> intershopOrderIds);

        #endregion
    }
}