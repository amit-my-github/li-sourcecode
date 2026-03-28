using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Document open fault class
    /// </summary>
    [DataContract]
    public class DocumentOpenFault
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOpenFault"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        public DocumentOpenFault(string message)
        {
            Message = message;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [DataMember(EmitDefaultValue = false)]
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the redirect URL.
        /// </summary>
        /// <value>
        /// The redirect URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [DataMember(EmitDefaultValue = false)]
        public string RedirectUrl { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the machine.
        /// </summary>
        /// <value>
        /// The name of the machine.
        /// </value>
        [DataMember(EmitDefaultValue = false)]
        public string MachineName { get; set; }

        #endregion
    }
}
