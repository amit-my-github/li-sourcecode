namespace LI.Core.Common.Constants.AcademicBookshop
{
    /// <summary>
    /// Operation status
    /// </summary>
    public static class OperationStatus
    {
        #region Constants

        /// <summary>
        /// Operation successfully completed
        /// </summary>
        public const string Success = "SUCCESS";
        
        /// <summary>
        /// The invalid request
        /// </summary>
        public const string InvalidRequest = "INVALID_REQUEST";

        /// <summary>
        /// The invalid response
        /// </summary>
        public const string InvalidResponse = "INVALID_RESPONSE";

        /// <summary>
        /// The book not found in either LI or Intershop environment.
        /// </summary>
        public const string BookNotFound = "BOOK_NOT_FOUND";
        
        /// <summary>
        /// Basket is empty
        /// </summary>
        public const string EmptyBasket = "EMPTY_BASKET";

        /// <summary>
        /// The no token found
        /// </summary>
        public const string TokenNotGenerated = "TOKEN_NOT_GENERATED";

        /// <summary>
        /// The order address not set
        /// </summary>
        public const string OrderAddressNotSet = "ORDER_ADDRESS_NOT_SET";

        /// <summary>
        /// The session timeout
        /// </summary>
        public const string SessionTimeout = "SESSION_TIMEOUT";

        /// <summary>
        /// The no user consent
        /// </summary>
        public const string NoUserConsent = "NO_USER_CONSENT";

        /// <summary>
        /// The user email not verified
        /// </summary>
        public const string UserEmailNotVerified = "USER_EMAIL_NOT_VERIFIED";

        /// <summary>
        /// The order tracking time expired
        /// </summary>
        public const string OrderTrackingTimeExpired = "ORDER_TRACKING_TIME_EXPIRED";

        /// <summary>
        /// The order already acknowledged
        /// </summary>
        public const string OrderAlreadyAcknowledged = "ORDER_ALREADY_ACKNOWLDEGE";
        
        /// <summary>
        /// The book already purchased
        /// </summary>
        public const string BookAlreadyPurchased = "BOOK_ALREADY_PURCHASED";

        /// <summary>
        /// The service not available
        /// </summary>
        public const string ServiceNotAvailable = "SERVICE_NOT_AVAILABLE";

        /// <summary>
        /// The book price not match
        /// </summary>
        public const string BookPriceNotMatch = "BOOK_PRICE_NOT_MATCH";
        
        #endregion
    }
}
