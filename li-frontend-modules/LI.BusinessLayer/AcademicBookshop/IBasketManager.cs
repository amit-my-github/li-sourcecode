namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for basket manager class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBasketManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the product.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Return bookshop basket operation status</returns>
        string AddProduct(int userId, string productId);
        
        /// <summary>
        /// Removes the product.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Returns the status</returns>
        string RemoveProduct(int userId, string productId);

        #endregion
    }
}