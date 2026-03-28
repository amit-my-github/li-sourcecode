using System;
using System.Runtime.Serialization;

namespace LI.SolrClient.Exceptions
{
    /// <summary>
    /// Solr client exception class
    /// </summary>
    [Serializable]
    public class SolrClientException : Exception
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientException"/> class.
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        public SolrClientException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientException"/> class.
        /// </summary>
        /// <param name="message">A message that describes the error.</param>
        public SolrClientException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientException"/> class.
        /// </summary>
        public SolrClientException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientException"/> class.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not a null reference, the current exception is raised in a catch block that handles the inner exception.</param>
        public SolrClientException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrClientException"/> class.
        /// </summary>
        /// <param name="info">The object that holds the serialized object data.</param>
        /// <param name="context">The contextual information about the source or destination.</param>
        protected SolrClientException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
