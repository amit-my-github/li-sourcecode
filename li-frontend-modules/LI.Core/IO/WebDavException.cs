using System;
using System.Runtime.Serialization;

namespace LI.Core.IO
{
    /// <summary>
    /// Web dav exception class
    /// </summary>
    /// <seealso cref="Exception" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2237:MarkISerializableTypesWithSerializable")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
    [Serializable]
    public class WebDavException : Exception
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the CrabException class.
        /// </summary>
        public WebDavException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the WebDavException class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public WebDavException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the WebDavException class.
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public WebDavException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the WebDavException class.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
        public WebDavException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the WebDavException class.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        protected WebDavException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion
    }
}
