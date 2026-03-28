using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using LI.WebApi.Core.Constants;

namespace LI.WebApi.Core.Results
{
    /// <summary>
    /// Error result class
    /// </summary>
    public class ErrorResult : IHttpActionResult
    {
        #region Properties

        /// <summary>
        /// Gets or sets the request.
        /// </summary>
        /// <value>
        /// The request.
        /// </value>
        public HttpRequestMessage Request { get; set; }

        /// <summary>
        /// Gets or sets the content.
        /// </summary>
        /// <value>
        /// The content.
        /// </value>
        public ErrorMessage Content { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Creates an <see cref="T:System.Net.Http.HttpResponseMessage" /> asynchronously.
        /// </summary>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that, when completed, contains the <see cref="T:System.Net.Http.HttpResponseMessage" />.
        /// </returns>
        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            var response = Request.CreateResponse(HttpStatusCode.InternalServerError, Content);
            return Task.FromResult(response);
        }

        #endregion
    }

    /// <summary>
    /// Error message class
    /// </summary>
    [DataContract(Name = "Error", Namespace = ApiNamespace.ModelPrefix + "Error")]
    public class ErrorMessage
    {
        //NOTE: Don't use parameterize constructor, otherwise XML response not generated

        #region Properties

        /// <summary>
        /// Gets the error.
        /// </summary>
        /// <value>
        /// The error.
        /// </value>
        [DataMember(Name = "Code")]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the error description.
        /// </summary>
        /// <value>
        /// The error description.
        /// </value>
        [DataMember(Name = "Message")]
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the error identifier.
        /// </summary>
        /// <value>
        /// The error identifier.
        /// </value>
        [DataMember(Name = "ErrorId")]
        public string ErrorId { get; set; }

        #endregion
    }
}