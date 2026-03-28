using System;
using System.Runtime.Serialization;

namespace LI.SolrClient.Exceptions
{
    /// <summary>
    /// Solr connection exception class
    /// </summary>
    [Serializable]
    public class SolrConnectionException : SolrClientException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SolrConnectionException"/> class.
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public SolrConnectionException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrConnectionException"/> class.
        /// </summary>
        /// <param name="message">A message that describes the error.</param>
        public SolrConnectionException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrConnectionException"/> class.
        /// </summary>
        public SolrConnectionException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrConnectionException"/> class.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not a null reference, the current exception is raised in a catch block that handles the inner exception.</param>
        public SolrConnectionException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrConnectionException"/> class.
        /// </summary>
        /// <param name="info">The object that holds the serialized object data.</param>
        /// <param name="context">The contextual information about the source or destination.</param>
        protected SolrConnectionException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
