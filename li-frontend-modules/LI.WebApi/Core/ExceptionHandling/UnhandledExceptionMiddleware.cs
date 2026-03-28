using LI.Resources.Localization;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Core.Logging;
using LI.WebApi.Core.Results;
using Microsoft.Owin;
using StructureMap;
using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using AppFunc = System.Func<System.Collections.Generic.IDictionary<string, object>, System.Threading.Tasks.Task>;
using OwinEnvironment = System.Collections.Generic.IDictionary<string, object>;

namespace LI.WebApi.Core.ExceptionHandling
{
    /// <summary>
    /// Unhandled exception middleware class
    /// </summary>
    public class UnhandledExceptionMiddleware
    {
        #region Member variables

        /// <summary>
        /// The next application function
        /// </summary>
        private readonly AppFunc _next;

        /// <summary>
        /// The logging manager
        /// </summary>
        private ILoggingManager _loggingManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UnhandledExceptionMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next.</param>
        /// <exception cref="ArgumentNullException">next</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public UnhandledExceptionMiddleware(AppFunc next)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingManager LoggingService
        {
            get { return _loggingManager ?? (_loggingManager = ObjectFactory.Container.GetInstance<ILoggingManager>()); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invokes the specified environment.
        /// </summary>
        /// <param name="environment">The environment.</param>
        /// <returns>Returns task</returns>
        public Task Invoke(OwinEnvironment environment)
        {
            return _next(environment).ContinueWith(appTask =>
            {
                if (!appTask.IsFaulted || appTask.Exception == null) return;
                var errorId = Guid.NewGuid().ToString();
                IOwinContext context = new OwinContext(environment);
                foreach (var innerException in appTask.Exception.InnerExceptions)
                {
                    innerException.Data.Add(ExceptionDataKeys.ErrorId, errorId);
                    HandleException(context.Request, innerException);
                }
                var cultureCode = CultureManager.GetCultureCode(context.Request.GetHeader(Headers.Language));
                context.Response.StatusCode = 500;
                context.Response.WriteAsync(GetResponse(context.Request, new ErrorMessage { Code = ErrorCodes.TechnicalFault, Message = TextResourceManager.GetResource(TextResourceKeys.ApplicationErrorMessage, cultureCode), ErrorId = errorId }));
            });
        }

        /// <summary>
        /// Handles the exception.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exception">The exception.</param>
        private void HandleException(IOwinRequest request, Exception exception)
        {
            LoggingService.LogException(exception, request);
        }

        /// <summary>
        /// Gets the response.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        private static string GetResponse(IOwinRequest request, ErrorMessage errorMessage)
        {
            var accept = request.GetHeader("Accept");
            if (!string.IsNullOrWhiteSpace(accept) && (string.Equals(accept, "text/xml") || string.Equals(accept, "application/xml")))
            {
                var serializer = new System.Xml.Serialization.XmlSerializer(errorMessage.GetType());
                var settings = new XmlWriterSettings {OmitXmlDeclaration = true};
                using (var textWriter = new StringWriter(CultureInfo.InvariantCulture))
                {
                    var xmlWriter = XmlWriter.Create(textWriter, settings);
                    serializer.Serialize(xmlWriter, errorMessage);
                    return textWriter.ToString();
                }
            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(errorMessage);
        }

        #endregion

    }
}