using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace LI.Web.Core.Annotations
{
    /// <summary>
    /// Validation attribute for validate Input Html Tag.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class InputValidationAttribute : ValidationAttribute, IClientValidatable
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether Html tag is allow or not (Allow all Html tag except "<a></a>","<script></script>" and "<iframe></iframe>" .
        /// </summary>
        /// <value>
        ///   <c>true</c> if [IsAllowHtml]; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowBasicHtml { get; set; }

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
            var rule = new ModelClientValidationRule { ValidationType = "inputval" };
            if (IsAllowBasicHtml)
            {
                rule.ErrorMessage = string.Format("{0} - {1}", metadata.DisplayName, TextResources.InputValidationForHtmlTag);
                rule.ValidationParameters.Add("pattern", HtmlRegex.RestrictedTag);
            }
            else
            {
                rule.ErrorMessage = string.Format("{0} - {1}", metadata.DisplayName, TextResources.HtmlTagErrorMessage);
                rule.ValidationParameters.Add("pattern", HtmlRegex.HtmlTag);
            }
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
            if (value != null && !string.IsNullOrWhiteSpace(value.ToString()))
            {
                if (IsAllowBasicHtml)
                {
                    var inputValidationRegex = new Regex(HtmlRegex.RestrictedTag, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                    if (inputValidationRegex.IsMatch(value.ToString().Trim()))
                    {
                        return new ValidationResult(string.Format(CultureInfo.InvariantCulture, "{0} - {1}", validationContext.DisplayName, TextResources.InputValidationForHtmlTag));
                    }
                }
                else
                {
                    var inputValidationRegex = new Regex(HtmlRegex.HtmlTag, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                    if (inputValidationRegex.IsMatch(value.ToString().Trim()))
                    {
                        return new ValidationResult(string.Format(CultureInfo.InvariantCulture, "{0} - {1}", validationContext.DisplayName, TextResources.HtmlTagErrorMessage));
                    }
                }
            }
            return ValidationResult.Success;
        }

        #endregion
    }
}