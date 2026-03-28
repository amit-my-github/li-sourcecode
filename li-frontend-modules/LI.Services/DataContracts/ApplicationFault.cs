using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Application fault class
    /// </summary>
    [DataContract]
    public class ApplicationFault
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationFault"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        public ApplicationFault(string message)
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
        /// Gets or sets the fault detail.
        /// </summary>
        /// <value>
        /// The fault detail.
        /// </value>
        [DataMember(EmitDefaultValue = false)]
        public string FaultDetail { get; set; }

        #endregion
    }
}
