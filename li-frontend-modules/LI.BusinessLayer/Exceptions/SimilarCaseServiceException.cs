using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;

namespace LI.BusinessLayer.Exceptions
{
    /// <summary>
    /// Similar case service exception class
    /// </summary>
    /// <seealso cref="Exception" />
    [Serializable]
    [ExcludeFromCodeCoverage]
    public class SimilarCaseServiceException : Exception
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the QueryAssistantException class.
        /// </summary>
        public SimilarCaseServiceException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the SimilarCaseServiceException class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public SimilarCaseServiceException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the SimilarCaseServiceException class.
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        public SimilarCaseServiceException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the SimilarCaseServiceException class.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
        public SimilarCaseServiceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the SimilarCaseServiceException class.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        protected SimilarCaseServiceException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion
    }
}
