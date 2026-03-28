using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Core.Annotations
{
    /// <summary>
    /// MaximumLength Attribute
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class MaximumLengthAttribute : ValidationAttribute, IClientValidatable
    {
        #region Member Variables

        private readonly int _maxLength;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the maximum length.
        /// </summary>
        /// <value>
        /// The maximum length.
        /// </value>
        public int MaxLength
        {
            get { return _maxLength; }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="MaximumLengthAttribute" /> class.
        /// </summary>
        /// <param name="maxLength">The maximum length.</param>
        public MaximumLengthAttribute(int maxLength)
        {
            _maxLength = maxLength;
        }

        #endregion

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
            var errorMessage = TextResources.MaximumLengthErrorMessage.Replace(ResourcePlaceholderKey.DisplayName, metadata.DisplayName).Replace(ResourcePlaceholderKey.MaxChar, _maxLength.ToString(CultureInfo.InvariantCulture));
            var rule = new ModelClientValidationRule { ErrorMessage = errorMessage };
            rule.ValidationParameters.Add("max", _maxLength);
            rule.ValidationType = "length";
            yield return rule;
        }

        /// <summary>
        /// Validates the specified value with respect to the current validation attribute.
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <param name="validationContext">The context information about the validation operation.</param>
        /// <returns>
        /// Return An instance of the <see cref="T:System.ComponentModel.DataAnnotations.ValidationResult" /> class.
        /// </returns>
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null && value.ToString().Length > _maxLength)
            {
                var errorMessage = TextResources.MaximumLengthErrorMessage.Replace(ResourcePlaceholderKey.DisplayName, validationContext.DisplayName).Replace(ResourcePlaceholderKey.MaxChar, _maxLength.ToString(CultureInfo.InvariantCulture));
                return new ValidationResult(errorMessage);
            }
            return ValidationResult.Success;
        }

        #endregion

    }
}