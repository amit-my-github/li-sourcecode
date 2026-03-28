using System.Collections.Generic;

namespace WoltersKluwerAccessRightValidator.Data
{
    /// <summary>
    /// Customer external code class
    /// </summary>
    public class CustomerExternalCode
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerExternalCode"/> class.
        /// </summary>
        public CustomerExternalCode()
        {
            OldExternalCodes = new List<string>();
            NewExternalCodes = new List<string>();
        }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        /// <value>
        /// The customer identifier.
        /// </value>
        public string CustomerId { get; set; }

        /// <summary>
        /// Gets the ping federate external codes.
        /// </summary>
        /// <value>
        /// The ping federate external codes.
        /// </value>
        public ICollection<string> OldExternalCodes { get; private set; }
        
        /// <summary>
        /// Creates new external codes.
        /// </summary>
        /// <value>
        /// The new external codes.
        /// </value>
        public ICollection<string> NewExternalCodes { get; private set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

    }
}
