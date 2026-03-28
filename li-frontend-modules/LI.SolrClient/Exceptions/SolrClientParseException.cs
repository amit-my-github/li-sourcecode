using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;

namespace LI.SolrClient.Exceptions
{
    /// <summary>
    /// Solr client parse exception class
    /// </summary>
    /// <seealso cref="Exception" />
    [Serializable]
    [ExcludeFromCodeCoverage]
    public class SolrClientParseException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientParseException"/> class.
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        public SolrClientParseException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientParseException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public SolrClientParseException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientParseException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="textToParse">The text to parse.</param>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "TextToParse")]
        public SolrClientParseException(string message, string textToParse)
            : base(message + (!string.IsNullOrWhiteSpace(textToParse) ? " => [TextToParse]: " + textToParse : string.Empty))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientParseException"/> class.
        /// </summary>
        public SolrClientParseException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientParseException"/> class.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
        public SolrClientParseException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientParseException"/> class.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        protected SolrClientParseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
