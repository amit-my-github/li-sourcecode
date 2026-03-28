using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Core.Annotations
{
    /// <summary>
    /// The custom attribute, backboned by Asp.Net MVC framework. It supports required field validation.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class MandatoryAttribute : ValidationAttribute, IClientValidatable
    {
        #region Methods

        /// <summary>
        /// When implemented in a class, returns client validation rules for that class.
        /// </summary>
        /// <param name="metadata">The model metadata.</param>
        /// <param name="context">The controller context.</param>
        /// <returns>
        /// Return client validation rules for this validator.
        /// </returns>
        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            var errorMessage = TextResources.MandatoryErrorMessage.Replace(ResourcePlaceholderKey.DisplayName, metadata.DisplayName);
            var rule = new ModelClientValidationRule { ErrorMessage = errorMessage, ValidationType = "required" };
            yield return rule;
        }

        /// <summary>
        /// Validates the specified value with respect to the current validation attribute.
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <param name="validationContext">Return context information about the validation operation.</param>
        /// <returns>
        ///  Return An instance of the <see cref="T:System.ComponentModel.DataAnnotations.ValidationResult" /> class.
        /// </returns>
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                var errorMessage = TextResources.MandatoryErrorMessage.Replace(ResourcePlaceholderKey.DisplayName, validationContext.DisplayName);
                return new ValidationResult(errorMessage);
            }
            return ValidationResult.Success;
        }

        #endregion
    }
}