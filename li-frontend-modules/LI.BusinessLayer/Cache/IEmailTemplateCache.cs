using LI.Data.Entity.DTO;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the email template cache.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IEmailTemplateCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the template.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns Email template dto
        /// </returns>
        EmailTemplateDTO GetTemplate(string name, string cultureCode);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
