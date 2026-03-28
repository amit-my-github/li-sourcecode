using LI.Core.Extensions;
using LI.Resources.Localization;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Core.Results;
using System.Web.Http.ExceptionHandling;

namespace LI.WebApi.Core.ExceptionHandling
{
    /// <summary>
    /// Application exception handler class
    /// </summary>
    public class ApplicationExceptionHandler : ExceptionHandler
    {
        #region Methods

        /// <summary>
        /// When overridden in a derived class, handles the exception synchronously.
        /// </summary>
        /// <param name="context">The exception handler context.</param>
        public override void Handle(ExceptionHandlerContext context)
        {
            if(context == null) return;
            var errorId = context.Exception.GetData(ExceptionDataKeys.ErrorId);
            var cultureCode = CultureManager.GetCultureCode(context.Request.GetHeader(Headers.Language));
            context.Result = new ErrorResult
            {
                Request = context.ExceptionContext.Request,
                Content = new ErrorMessage {Code = ErrorCodes.TechnicalFault, Message = TextResourceManager.GetResource(TextResourceKeys.ApplicationErrorMessage, cultureCode), ErrorId = errorId?.ToString()}
            };
        }

        /// <summary>
        /// Determines whether the exception should be handled.
        /// </summary>
        /// <param name="context">The exception handler context.</param>
        /// <returns>
        /// true if the exception should be handled; otherwise, false.
        /// </returns>
        public override bool ShouldHandle(ExceptionHandlerContext context)
        {
            return true;
        }

        #endregion
    }
}