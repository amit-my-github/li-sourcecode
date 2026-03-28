using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Query assistant configuration view model class
    /// </summary>
    public class QueryAssistantConfigurationViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the model.
        /// </summary>
        /// <value>
        /// The name of the model.
        /// </value>
        [Required]
        [InputValidation]
        [MaximumLength(QueryAssistantConfiguration.ModelName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationModelName))]
        public string ModelName { get; set; }

        /// <summary>
        /// Gets or sets the maximum tokens.
        /// </summary>
        /// <value>
        /// The maximum tokens.
        /// </value>
        [Required]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationMaxTokens))]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.QueryAssistantConfigurationInvalidNumber))]
        public int MaxTokens { get; set; }

        /// <summary>
        /// Gets or sets the temperature.
        /// </summary>
        /// <value>
        /// The temperature.
        /// </value>
        [Required]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationTemperature))]
        [RegularExpression(NumericRegex.Float, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.QueryAssistantConfigurationInvalidInput))]
        public float Temperature { get; set; }

        /// <summary>
        /// Gets or sets the top p.
        /// </summary>
        /// <value>
        /// The top p.
        /// </value>
        [Required]
        [InputValidation]
        [MaximumLength(QueryAssistantConfiguration.TopP)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationTopP))]
        [RegularExpression(NumericRegex.Float, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.QueryAssistantConfigurationInvalidInput))]
        public float TopP { get; set; }

        /// <summary>
        /// Gets or sets the frequency penalty.
        /// </summary>
        /// <value>
        /// The frequency penalty.
        /// </value>
        [Required]
        [InputValidation]
        [MaximumLength(QueryAssistantConfiguration.FrequencyPenalty)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationFrequencyPenalty))]
        [RegularExpression(NumericRegex.Float, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.QueryAssistantConfigurationInvalidInput))]
        public float FrequencyPenalty { get; set; }

        /// <summary>
        /// Gets or sets the presence penalty.
        /// </summary>
        /// <value>
        /// The presence penalty.
        /// </value>
        [Required]
        [InputValidation]
        [MaximumLength(QueryAssistantConfiguration.PresencePenalty)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationPresencePenalty))]
        [RegularExpression(NumericRegex.Float, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        public float PresencePenalty { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        /// True, if it is active; otherwise false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Active))]
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the content of the system.
        /// </summary>
        /// <value>
        /// The content of the system.
        /// </value>
        [Required]
        [InputValidation]
        [MaximumLength(QueryAssistantConfiguration.SystemContent)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationSystemContent))]
        public string SystemContent { get; set; }

        /// <summary>
        /// Gets or sets the content of the assistant.
        /// </summary>
        /// <value>
        /// The content of the assistant.
        /// </value>
        [MaximumLength(QueryAssistantConfiguration.AssistantContent)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationAssistantContent))]
        public string AssistantContent { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        [InputValidation]
        [MaximumLength(QueryAssistantConfiguration.Remark)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.QueryAssistantConfigurationRemark))]
        public string Remark { get; set; }

        #endregion
    }
}