using System;

namespace LI.Model.BusinessModel.Digibieb
{

    /// <summary>
    /// Digibieb book transaction history class
    /// </summary>
    public class DigibiebBookTransactionHistory
    {
        /// <summary>
        /// Gets or sets the name of the customer.
        /// </summary>
        /// <value>
        /// The name of the customer.
        /// </value>
        public string CustomerName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the license.
        /// </summary>
        /// <value>
        /// The license.
        /// </value>
        public int License { get; set; }

        /// <summary>
        /// Gets or sets the purchased date.
        /// </summary>
        /// <value>
        /// The purchased date.
        /// </value>
        public DateTime PurchasedDate { get; set; }

        /// <summary>
        /// Gets or sets the added from.
        /// </summary>
        /// <value>
        /// The added from.
        /// </value>
        public string AddedFrom { get; set; }

        /// <summary>
        /// Gets or sets the book price.
        /// </summary>
        /// <value>
        /// The book price.
        /// </value>
        public decimal BookPrice { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the reference.
        /// </summary>
        /// <value>
        /// The reference.
        /// </value>
        public string Reference { get; set; }

        /// <summary>
        /// Gets or sets the credit used.
        /// </summary>
        /// <value>
        /// The credit used.
        /// </value>
        public decimal CreditUsed { get; set; }

        /// <summary>
        /// Gets the total amount.
        /// </summary>
        /// <value>
        /// The total amount.
        /// </value>
        public decimal TotalAmount => License * BookPrice;

        /// <summary>
        /// Gets the net amount.
        /// </summary>
        /// <value>
        /// The net amount.
        /// </value>
        public decimal NetAmount => (License * BookPrice) - CreditUsed;
        
    }
}