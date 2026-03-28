using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Shopping Cart Service Proxy Class
    /// </summary>
    public class ShoppingCartServiceProxy : ServiceProxyBase, IShoppingCartServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ShoppingCartServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/ShoppingCart/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the product.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status whether book is added in cart or not.
        /// </returns>
        public string AddProduct(ProductRequest request)
        {
            return MakeRequest<string, ProductRequest>("AddProduct", ServiceRequestType.Post, request);
        }

        #endregion
        
    }
}