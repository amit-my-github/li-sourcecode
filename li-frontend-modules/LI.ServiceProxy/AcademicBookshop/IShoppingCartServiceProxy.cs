using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{

    /// <summary>
    /// Shopping Cart Service Proxy Interface
    /// </summary>
    public interface IShoppingCartServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Adds the product.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status whether book is added in cart or not.
        /// </returns>
        string AddProduct(ProductRequest request);

        #endregion
    }
}