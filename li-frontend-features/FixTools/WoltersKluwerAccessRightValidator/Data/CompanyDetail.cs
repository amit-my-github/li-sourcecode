using System.Collections.Generic;

namespace WoltersKluwerAccessRightValidator.Data
{

    /// <summary>
    /// Company product class
    /// </summary>
    public class CompanyDetail
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyDetail"/> class.
        /// </summary>
        public CompanyDetail()
        {
            Products = new List<Product>();            
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        /// <value>
        /// The customer identifier.
        /// </value>
        public string CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets the products.
        /// </summary>
        /// <value>
        /// The products.
        /// </value>
        public ICollection<Product> Products{ get;private set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance has deviation.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has deviation; otherwise, <c>false</c>.
        /// </value>
        public bool HasDeviation { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        #endregion
    }
}
