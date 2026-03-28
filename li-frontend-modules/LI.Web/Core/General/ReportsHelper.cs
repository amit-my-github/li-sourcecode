using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Library;
using LI.Core.Common.Constants.Report;
using LI.Web.Core.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Report helper class.
    /// </summary>
    public static class ReportsHelper
    {
        #region Method

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <returns>Return the collection of report period</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SelectListItem> GetReportPeriods()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerWeek,
                    Value = ReportPeriod.Week
                },
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerMonth,
                    Value = ReportPeriod.Month
                },
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerQuarter,
                    Value = ReportPeriod.Quarter
                },
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerYear,
                    Value = ReportPeriod.Year
                }
            };
        }

        /// <summary>
        /// Gets the report periods for publisher.
        /// </summary>
        ///  <returns>Return the collection of publisher report period</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SelectListItem> GetReportPeriodsForPublisher()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerQuarter,
                    Value = ReportPeriod.Quarter
                },
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerYear,
                    Value = ReportPeriod.Year
                }
            };
        }

        /// <summary>
        /// Gets the report periods for automatic complete.
        /// </summary>
        /// <returns>
        ///  Return the collection of automatic complete report period.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SelectListItem> GetReportPeriodsForAutoComplete() => new List<SelectListItem>
        {
            new SelectListItem
            {
                Text = TextResources.AdminReportTotalPerWeek,
                Value = ReportPeriod.Week
            },
            new SelectListItem
            {
                Text = TextResources.AdminReportTotalPerMonth,
                Value = ReportPeriod.Month
            },
            new SelectListItem
            {
                Text = TextResources.AdminReportTotalPerYear,
                Value = ReportPeriod.Year
            }
        };

        /// <summary>
        /// Gets the library order types.
        /// </summary>
        /// <returns>
        ///  Return the collection of library order types.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SelectListItem> GetLibraryOrderTypes() => new List<SelectListItem>
        {
            new SelectListItem
            {
                Text = TextResources.OrderTypeShopping,
                Value = DigibiebAddedFromType.Shopping
            },
            new SelectListItem
            {
                Text = TextResources.OrderTypeShoppingCredit,
                Value = DigibiebAddedFromType.ShoppingCredit
            },
            new SelectListItem
            {
                Text = TextResources.OrderTypeAccessAllIn,
                Value = DigibiebAddedFromType.AccessAllIn
            },
            new SelectListItem
            {
                Text = TextResources.OrderTypeOverview,
                Value = DigibiebAddedFromType.Overview
            },
            new SelectListItem
            {
                Text = TextResources.OrderTypeAccess,
                Value = DigibiebAddedFromType.Access
            },
            new SelectListItem
            {
                Text = TextResources.OrderTypeAnnualPackage,
                Value = DigibiebAddedFromType.AnnualPackage
            }
        };

        /// <summary>
        /// Gets the catalog transaction types.
        /// </summary>
        /// <returns>
        /// Returns collection of catalog transaction types as SelectListItems
        /// </returns>
        public static ICollection<SelectListItem> GetCatalogTransactionTypes => new List<SelectListItem>
        {
            new SelectListItem{ Text = TextResources.CatalogReportCheckInCheckOut, Value = string.Empty },
            new SelectListItem{ Text = TextResources.CatalogReportCheckIn, Value = LibraryCatalogBorrowAction.CheckIn },
            new SelectListItem{ Text = TextResources.CatalogReportCheckOut, Value = LibraryCatalogBorrowAction.Checkout }
        };

        /// <summary>
        /// Gets the get public sources.
        /// </summary>
        /// <value>
        /// The get public sources.
        /// </value>
        public static ICollection<SelectListItem> GetPublicSources => new List<SelectListItem>
        {
            new SelectListItem{ Text = TextResources.SourceUsageAllPublicPublicationTitles, Value =  PublicationTitleFilter.Public }
        };

        /// <summary>
        /// Gets the NPS usage types for all.
        /// </summary>
        /// <param name="includeAll">if set to true then show all.</param>
        /// <returns>
        /// Returns list of user types
        /// </returns>
        public static ICollection<SelectListItem> GetNpsUsageTypes(bool includeAll)
        {
            var npsUsageTypeList = new List<SelectListItem>();
            if (includeAll)
            {
                npsUsageTypeList.Add(new SelectListItem { Text = TextResources.All, Value = NpsUsageType.All });
            }
            npsUsageTypeList.AddRange(new List<SelectListItem>
            {
                new SelectListItem {Text = TextResources.NpsUsageTypeFirst, Value = NpsUsageType.First},
                new SelectListItem {Text = TextResources.NpsUsageTypeIntermediate, Value = NpsUsageType.Intermediate},
                new SelectListItem {Text = TextResources.NpsUsageTypeMature, Value = NpsUsageType.Mature},
            });
            return npsUsageTypeList;
        }

        /// <summary>
        /// Gets the NPS user types.
        /// </summary>
        /// <param name="includeAll">if set to true then show all.</param>
        /// <returns>
        /// Returns list of NPS user types
        /// </returns>
        public static ICollection<SelectListItem> GetNpsUserTypes(bool includeAll)
        {
            var npsUserTypeList = new List<SelectListItem>();
            if (includeAll)
            {
                npsUserTypeList.Add(new SelectListItem { Text = TextResources.All, Value = NpsUserType.All });
            }
            npsUserTypeList.AddRange(new List<SelectListItem>
            {
                new SelectListItem { Text = TextResources.NpsUserTypePromoter, Value = NpsUserType.Promoter },
                new SelectListItem { Text = TextResources.NpsUserTypePassive, Value = NpsUserType.Passive },
                new SelectListItem { Text = TextResources.NpsUserTypeDetractor, Value = NpsUserType.Detractor }
            });
            return npsUserTypeList;
        }

        /// <summary>
        /// Gets the scheduled for.
        /// </summary>
        /// <param name="fromSalesReportPage">Set to true, if it is from sales report page.</param>
        /// <returns>
        /// Returns scheduled for
        /// </returns>
        public static string GetScheduledFor(bool fromSalesReportPage)
        {
            var scheduledFor = UserRole.CompanyAdministrator;
            if (SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator, StringComparer.OrdinalIgnoreCase) && !fromSalesReportPage)
            {
                scheduledFor = UserRole.LegalIntelligenceAdministrator;
            }
            else if (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator, StringComparer.OrdinalIgnoreCase) && fromSalesReportPage)
            {
                scheduledFor = UserRole.SalesAdministrator;
            }
            return scheduledFor;
        }

        #endregion
    }
}