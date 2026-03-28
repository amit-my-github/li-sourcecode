namespace LI.Core.Common.Constants.AcademicBookshop
{
    /// <summary>
    /// Intershop service endpoint
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    public static class IntershopServiceEndpoint
    {
        #region Constants

        /// <summary>
        /// The create anonymous session
        /// </summary>
        public const string CreateAnonymousSession = "CustomerAdministration_CreateAnonymousSession";

        /// <summary>
        /// The add product to basket
        /// </summary>
        public const string AddProductToBasket = "BasketAdministration_AddOrderLine?$expand=Order_orderLines/Product";

        /// <summary>
        /// The remove product from basket
        /// </summary>
        public const string RemoveProductFromBasket = "BasketAdministration_RemoveOrderLine?$expand=Order_orderLines/Product";

        /// <summary>
        /// The get basket detail
        /// </summary>
        public const string GetBasketDetail = "BasketAdministration_GetCurrentOrderForCustomer?$expand=Order_orderLines/Product";

        /// <summary>
        /// The update order address
        /// </summary>
        public const string UpdateOrderAddress = "Orders('{0}')";

        /// <summary>
        /// The get payment methods
        /// </summary>
        public const string GetPaymentMethods = "BasketAdministration_GetPaymentMethods";

        /// <summary>
        /// The set payment method
        /// </summary>
        public const string SetPaymentMethod = "BasketAdministration_SetPaymentMethod";

        /// <summary>
        /// The submit order
        /// </summary>
        public const string SubmitOrder = "OrderAdministration_SubmitOrder";

        /// <summary>
        /// The initialize payment
        /// </summary>
        public const string InitializePayment = "OrderAdministration_InitializePayment";
        
        /// <summary>
        /// The get product information
        /// </summary>
        public const string GetProductInformation = "ProductVariants('{0}')?$select=Id,PriceInfo";

        /// <summary>
        /// The get order status
        /// </summary>
        public const string GetOrderStatus = "Orders?$select=Id,OrderStatus&$filter={0}";
        
        #endregion
    }
}
