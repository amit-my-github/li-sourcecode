using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for ITemplate WidgetPosition Repository
    /// </summary>
    public interface IHomepageTemplateWidgetPositionRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return template widget position collection of details</returns>
        ICollection<HomepageTemplateWidgetPositionDTO> GetHomepageWidgetsPositionByTemplateId(int templateId);

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <param name="homepageWidgetPositions">The homepage widget positions.</param>
        void SaveWidgetsPosition(int templateId, ICollection<TemplateWidgetPosition> homepageWidgetPositions);

        /// <summary>
        /// Deletes all widget position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        void DeleteAllWidgetPositionByTemplateId(int templateId);

        /// <summary>
        /// Deletes the template widget position by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteTemplateWidgetPositionByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}
