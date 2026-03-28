using System;
using System.Runtime.Serialization;

namespace LI.BusinessLayer.Exceptions
{
    /// <summary>
    /// Intershop service exception class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    [Serializable]
    public class IntershopServiceException : Exception
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the IntershopServiceException class.
        /// </summary>
        public IntershopServiceException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the IntershopServiceException class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public IntershopServiceException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the IntershopServiceException class.
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        public IntershopServiceException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the IntershopServiceException class.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
        public IntershopServiceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the IntershopServiceException class.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        protected IntershopServiceException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion
    }
}
