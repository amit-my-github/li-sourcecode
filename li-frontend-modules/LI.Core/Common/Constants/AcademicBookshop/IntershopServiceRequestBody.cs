namespace LI.Core.Common.Constants.AcademicBookshop
{
    /// <summary>
    /// Intershop service request body
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    public static class IntershopServiceRequestBody
    {
        #region Constants

        /// <summary>
        /// The empty request
        /// </summary>
        public const string EmptyRequest = "{\"request\":{}}";
        
        /// <summary>
        /// The add item to basket
        /// </summary>
        public const string AddItemToBasket = "{{\"request\":{{\"ProductId\":\"{0}\",\"Quantity\":1}}}}";

        /// <summary>
        /// The remove item from basket
        /// </summary>
        public const string RemoveItemFromBasket = "{{\"request\":{{\"ProductId\":\"{0}\"}}}}";

        /// <summary>
        /// The set payment option
        /// </summary>
        public const string SetPaymentOption = "{{\"request\":{{\"PaymentMethod\":{0}}}}}";

        /// <summary>
        /// The update order address
        /// </summary>
        public const string UpdateOrderAddress = "{\"BillingAddress\":{\"FirstName\":\"Legal\",\"LastName\":\"Intelligence\",\"Email\":\"info@legalintelligence.com\",\"CompanyName\":\"WoltersKluwer\",\"CountryIso\":\"NL\",\"CountryName\":\"Nederland\",\"City\":\"Alphen aan den Rijn\",\"AddressLine\":\"Zuidpoolsingel\",\"AddressLine2\":\"12\",\"ZipCode\":\"2408 ZE\",\"OrganizationTypeValue\":1},\"BasketSource\": \"LI\",\"ShippingAddress\":{\"FirstName\":\"Legal\",\"LastName\":\"Intelligence\",\"Email\":\"info@legalintelligence.com\",\"CompanyName\":\"WoltersKluwer\",\"CountryIso\":\"NL\",\"CountryName\":\"Nederland\",\"City\":\"Alphen aan den Rijn\",\"AddressLine\":\"Zuidpoolsingel\",\"AddressLine2\":\"12\",\"ZipCode\":\"2408 ZE\",\"OrganizationTypeValue\":1},\"ContactInfo\":{\"FirstName\":\"Legal\",\"LastName\":\"Intelligence\",\"Email\":\"info@legalintelligence.com\"}}";

        #endregion
    }
}
