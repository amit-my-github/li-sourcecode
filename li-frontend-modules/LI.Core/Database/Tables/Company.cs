namespace LI.Core.Database.Tables
{
    /// <summary>
    /// The company class.
    /// </summary>
    public static class Company
    {
        /// <summary>
        /// Gets the name.
        /// </summary>
        public const int Name = 100;

        /// <summary>
        /// Gets the contact person name.
        /// </summary>
        public const int ContactPersonName = 100;

        /// <summary>
        /// Gets the post code.
        /// </summary>
        public const int Postcode = 15;

        /// <summary>
        /// Gets the place.
        /// </summary>
        public const int Place = 100;

        /// <summary>
        /// Gets the phone no.
        /// </summary>
        public const int PhoneNo = 30;

        /// <summary>
        /// Gets the help desk email address.
        /// </summary>
        public const int HelpdeskEmail = 50;

        /// <summary>
        /// Gets the contact person email address.
        /// </summary>
        public const int ContactPersonEmailAddress = 100;

        /// <summary>
        /// Gets the theme color.
        /// </summary>
        public const int ThemeColor = 7;

        /// <summary>
        /// The maximum user
        /// </summary>
        public const int MaxUsers = 7;

        /// <summary>
        /// The function area
        /// </summary>
        public const int FunctionArea = 200;
        
        /// <summary>
        /// The feedback text
        /// </summary>
        public const int FeedbackText = 500;
        
        /// <summary>
        /// The email address
        /// </summary>
        public const int EmailAddress = 100;

        /// <summary>
        /// The address
        /// </summary>
        public const int Address = 250;

        /// <summary>
        /// The whitelisted ip address for publisher subscription API
        /// </summary>
        public const int WhitelistedIpAddressForPublisherSubscriptionApi = 300;

        /// <summary>
        /// The self service email suffix
        /// </summary>
        public const int SelfServiceEmailSuffix = 200;

        /// <summary>
        /// The send user mails after days
        /// </summary>
        public const int SendUserMailsAfterDays = 4;

        /// <summary>
        /// The billing emailAddress
        /// </summary>
        public const int BillingEmailAddress = 200;

        /// <summary>
        /// The billing method
        /// </summary>
        public const int BillingMethod = 8;

        /// <summary>
        /// The book code start value
        /// </summary>
        public const int BookCodeStartValue = 9;

        /// <summary>
        /// The sap identifier sold to
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public const int SapIdSoldTo = 10;

        /// <summary>
        /// The sapId billing
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public const int SapIdBilling = 10;

        /// <summary>
        /// The sapId holding
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public const int SapIdHolding = 10;

        /// <summary>
        /// The sap identifier contact person
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public const int SapIdContactPerson = 10;

        /// <summary>
        /// The invoice address
        /// </summary>
        public const int InvoiceAddress = 250;

        /// <summary>
        /// The invoice post code
        /// </summary>
        public const int InvoicePostcode = 15;

        /// <summary>
        /// The invoice city
        /// </summary>
        public const int InvoiceCity = 100;

        /// <summary>
        /// The invoice email address
        /// </summary>
        public const int InvoiceEmailAddress = 100;
    }
}