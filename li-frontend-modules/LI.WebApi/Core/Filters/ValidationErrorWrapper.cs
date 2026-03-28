using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http.ModelBinding;

namespace LI.WebApi.Core.Filters
{
    /// <summary>
    /// Validation error wrapper class
    /// </summary>
    public static class ValidationErrorWrapper
    {
        #region Member variables

        /// <summary>
        /// The missing property error
        /// </summary>
        private const string MissingPropertyError = "Undefined error.";

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the state of the model.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="modelState">State of the model.</param>
        /// <returns>Returns validation object</returns>
        public static ValidationError SerializeModelState(string message, ModelStateDictionary modelState)
        {
            var validationError = new ValidationError {Message = message, Errors = new Dictionary<string, List<string>>()};
            if (modelState != null)
            {
                foreach (var keyModelStatePair in modelState)
                {
                    var key = keyModelStatePair.Key;
                    var errors = keyModelStatePair.Value.Errors;
                    if (errors == null || errors.Count <= 0) continue;
                    var errorMessages = errors.Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? MissingPropertyError : error.ErrorMessage).ToList();
                    validationError.Errors.Add(key, errorMessages);
                }
            }
            return validationError;
        }

        #endregion
    }

    /// <summary>
    /// Validation error class
    /// </summary>
    [DataContract(Name = "Error", Namespace = ApiNamespace.ModelPrefix + "Filters")]
    public class ValidationError
    {
        #region Properties

        /// <summary>
        /// Gets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [DataMember(Name = "Message")]
        public string Message { get; set; }

        /// <summary>
        /// Gets the errors.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [DataMember(Name = "ModelState")]
        public Dictionary<string, List<string>> Errors { get; set; }

        #endregion
    }
}