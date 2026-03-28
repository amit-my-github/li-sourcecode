using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Home page widget position repository class
    /// </summary>
    public class HomepageWidgetPositionRepository : RepositoryBase, IHomepageWidgetPositionRepository
    {
        #region Methods

        /// <summary>
        /// Gets the homepage widgets position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the widgets position
        /// </returns>
        public ICollection<HomepageWidgetPositionDTO> GetHomepageWidgetsPositionByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageWidgetPositions.Where(x => x.UserId.Equals(userId))
                    .Select(item => new HomepageWidgetPositionDTO()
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
        /// <param name="userId">The user identifier.</param>
        /// <param name="homepageWidgetPositions">The homepage widget positions.</param>
        public void SaveWidgetsPosition(int userId, ICollection<HomepageWidgetPosition> homepageWidgetPositions)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (homepageWidgetPositions != null)
                {
                    foreach (var homepageWidget in homepageWidgetPositions)
                    {
                        homepageWidget.UserId = userId;
                        ctx.HomepageWidgetPositions.Add(homepageWidget);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether is widget exist with the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="widgetName">Name of the widget.</param>
        /// <returns>
        /// True if widget exist with the specified user identifier; otherwise, false.
        /// </returns>
        public bool IsWidgetExist(int userId, string widgetName)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageWidgetPositions.Any(x => x.UserId == userId && x.Widget.Equals(widgetName));
            }
        }

        /// <summary>
        /// Deletes the widget position by user identifier and widget identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="widget">The widget.</param>
        public void DeleteWidgetPositionByUserIdAndWidgetId(int userId, string widget)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var widgets = ctx.HomepageWidgetPositions.FirstOrDefault(x => x.UserId.Equals(userId) && x.Widget.Equals(widget));
                if (widgets != null)
                {
                    ctx.HomepageWidgetPositions.Remove(widgets);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adds the homepage widget position.
        /// </summary>
        /// <param name="widgetPosition">The widget position.</param>
        public void AddHomepageWidgetPosition(HomepageWidgetPosition widgetPosition)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageWidgetPostion = ctx.HomepageWidgetPositions.FirstOrDefault(x => x.UserId.Equals(widgetPosition.UserId) && x.Widget.Equals(widgetPosition.Widget));
                if (homepageWidgetPostion != null)
                {
                    homepageWidgetPostion.Widget = widgetPosition.Widget;
                    homepageWidgetPostion.UserId = widgetPosition.UserId;
                    homepageWidgetPostion.ColumnNumber = widgetPosition.ColumnNumber;
                    homepageWidgetPostion.RowNumber = widgetPosition.RowNumber;
                    ctx.SaveChanges();
                }
                else
                {
                    ctx.HomepageWidgetPositions.Add(widgetPosition);
                    ctx.SaveChanges();
                }
            }
        }


        /// <summary>
        /// Updates the homepage widget position.
        /// </summary>
        /// <param name="widgetPosition">The widget position.</param>
        public void UpdateHomepageWidgetPosition(HomepageWidgetPositionDTO widgetPosition)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageWidgetPostion = ctx.HomepageWidgetPositions.FirstOrDefault(x => x.UserId.Equals(widgetPosition.UserId) && x.Widget.Equals(widgetPosition.Widget));
                if (homepageWidgetPostion != null)
                {
                    homepageWidgetPostion.Widget = widgetPosition.Widget;
                    homepageWidgetPostion.UserId = widgetPosition.UserId;
                    homepageWidgetPostion.ColumnNumber = widgetPosition.ColumnNumber;
                    homepageWidgetPostion.RowNumber = widgetPosition.RowNumber;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes all widget position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteAllWidgetPositionByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var widgets = ctx.HomepageWidgetPositions.Where(x => x.UserId.Equals(userId)).ToList();
                foreach (var widget in widgets)
                {
                    if (widget != null)
                    {
                        ctx.HomepageWidgetPositions.Remove(widget);
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the widget position by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteWidgetPositionByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageWidgetPosition WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the widget position by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteWidgetPositionByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageWidgetPosition WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}