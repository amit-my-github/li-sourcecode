using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Template Widget PositionRepository
    /// </summary>
    public class HomepageTemplateWidgetPositionRepository : RepositoryBase, IHomepageTemplateWidgetPositionRepository
    {

        #region Methods

        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return template widget position collection of details</returns>
        public ICollection<HomepageTemplateWidgetPositionDTO> GetHomepageWidgetsPositionByTemplateId(int templateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
               return ctx.TemplateWidgetPositions.Where(x=>x.TemplateId.Equals(templateId)).Select(item => new HomepageTemplateWidgetPositionDTO()
               {
                   Widget = item.Widget,
                   RowNumber = item.RowNumber,
                   ColumnNumber = item.ColumnNumber
               }).OrderBy(x => x.RowNumber).ThenBy(x => x.ColumnNumber).ToList();
            }
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <param name="homepageWidgetPositions">The homepage widget positions.</param>
        public void SaveWidgetsPosition(int templateId, ICollection<TemplateWidgetPosition> homepageWidgetPositions)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (homepageWidgetPositions != null)
                {
                    foreach (var homepageWidget in homepageWidgetPositions)
                    {
                        homepageWidget.TemplateId = templateId;
                        ctx.TemplateWidgetPositions.Add(homepageWidget);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes all widget position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        public void DeleteAllWidgetPositionByTemplateId(int templateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var widgets = ctx.TemplateWidgetPositions.Where(x => x.TemplateId.Equals(templateId)).ToList();
                foreach (var widget in widgets)
                {
                    if (widget != null)
                    {
                        ctx.TemplateWidgetPositions.Remove(widget);
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the template widget position by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteTemplateWidgetPositionByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM TemplateWidgetPosition WHERE TemplateId IN (SELECT Id FROM HomePageTemplate WHERE CompanyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
