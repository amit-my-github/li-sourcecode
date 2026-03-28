using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Interface for the template.
    /// </summary>
    public interface ITemplate : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sets the template.
        /// </summary>
        /// <param name="templateKey">The template key.</param>
        /// <param name="templatePlaceholders">The template placeholders.</param>
        /// <param name="globalPlaceholders">The global placeholders.</param>
        Tuple<string, string> SetTemplate(string templateKey, Dictionary<string, string> templatePlaceholders, Dictionary<string, string> globalPlaceholders);

        /// <summary>
        /// Processes the EmailTemplate.Template.
        /// </summary>
        /// <param name="templateText">The template text.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="fixedPlaceholder">The fixed placeholder.</param>
        /// <param name="variablePlaceholder">The variable placeholder.</param>
        /// <param name="globalPlaceholder">The global placeholder.</param>
        Tuple<string, string> ProcessTemplate(string templateText, string subject, ICollection<Data.Entity.DTO.EmailPlaceholderDTO> fixedPlaceholder, Dictionary<string, string> variablePlaceholder, Dictionary<string, string> globalPlaceholder);


        #endregion
    }
}