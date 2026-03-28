using HtmlTags;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.NpsDriverCode;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report
{
	/// <summary>
	/// Report utility class
	/// </summary>
	public static class ReportUtility
	{
		#region Member variables

		/// <summary>
		/// The start year
		/// </summary>
		public const string StartYear = "STARTYEAR";

		/// <summary>
		/// The end year
		/// </summary>
		public const string EndYear = "ENDYEAR";

		/// <summary>
		/// The start quarter
		/// </summary>
		public const string StartQuarter = "STARTQUARTER";

		/// <summary>
		/// The end quarter
		/// </summary>
		public const string EndQuarter = "ENDQUARTER";

		/// <summary>
		/// The start month
		/// </summary>
		public const string StartMonth = "STARTMONTH";

		/// <summary>
		/// The end month
		/// </summary>
		public const string EndMonth = "ENDMONTH";

		/// <summary>
		/// The start week
		/// </summary>
		public const string StartWeek = "STARTWEEK";

		/// <summary>
		/// The end week
		/// </summary>
		public const string EndWeek = "ENDWEEK";

		/// <summary>
		/// The hyphen
		/// </summary>
		private const string Hyphen = "-";

		/// <summary>
		/// The zero
		/// </summary>
		private const string Zero = "0";

		/// <summary>
		/// The font family
		/// </summary>
		private const string FontFamily = "Arial, Helvetica, sans-serif";

		/// <summary>
		/// The color code33
		/// </summary>
		private const string ColorCode33 = "#333333";

		#endregion

		#region Methods

		/// <summary>
		/// Fills the report data.
		/// </summary>
		/// <param name="parentPivotData">The parent pivot data.</param>
		/// <param name="facetItem">The facet item.</param>
		/// <param name="exportData">The export data.</param>
		/// <param name="subtype">The sub type.</param>
		public static void FillReportData(Dictionary<string, string> parentPivotData, JsonFacetBucket facetItem, ICollection<ExportData> exportData, string subtype)
		{
			if ((parentPivotData != null) && parentPivotData.Count > 0 && exportData != null)
			{
				var exportInfo = new ExportData { Year = Convert.ToInt32(parentPivotData["Year"], CultureInfo.InvariantCulture) };
				if (subtype == AppUsageIndex.Week)
				{
					exportInfo.Subtype = Convert.ToInt32(parentPivotData["Week"], CultureInfo.InvariantCulture);
				}
				if (subtype == AppUsageIndex.Month)
				{
					exportInfo.Subtype = Convert.ToInt32(parentPivotData["Month"], CultureInfo.InvariantCulture);
				}
				if (subtype == AppUsageIndex.Quarter)
				{
					exportInfo.Subtype = Convert.ToInt32(parentPivotData["Quarter"], CultureInfo.InvariantCulture);
				}
				exportInfo.SearchTypeId = Convert.ToInt32(parentPivotData["SearchTypeID"], CultureInfo.InvariantCulture);
				if (facetItem != null)
				{
					exportInfo.UniqueUsers = facetItem.SubFacets.First().Value.Value;
					exportInfo.SearchesTotal = facetItem.Count;
				}
				exportData.Add(exportInfo);
			}
		}

		/// <summary>
		/// Gets the month start point end point.
		/// </summary>
		/// <param name="parentValue">The parent value.</param>
		/// <param name="periodData">The period data.</param>
		/// <param name="endPoint">The end point.</param>
		/// <returns>
		/// Start and end period for month
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "1")]
		public static int GetMonthStartPointEndPoint(int parentValue, Dictionary<string, int> periodData, out int endPoint)
		{
			int startPoint;
			if (parentValue == periodData[StartYear])
			{
				startPoint = periodData[StartMonth];
				endPoint = parentValue == periodData[EndYear] ? periodData[EndMonth] : 12;
			}
			else if (parentValue == periodData[EndYear])
			{
				startPoint = 1;
				endPoint = periodData[EndMonth];
			}
			else
			{
				startPoint = 1;
				endPoint = 12;
			}
			return startPoint;
		}

		/// <summary>
		/// Gets the quarter start point end point.
		/// </summary>
		/// <param name="parentValue">The parent value.</param>
		/// <param name="periodData">The period data.</param>
		/// <param name="endPoint">The end point.</param>
		/// <returns>
		/// Start and end period for quarter
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "1")]
		public static int GetQuarterStartPointEndPoint(int parentValue, Dictionary<string, int> periodData, out int endPoint)
		{
			int startPoint;
			if (parentValue == periodData[StartYear])
			{
				startPoint = periodData[StartQuarter];
				endPoint = parentValue == periodData[EndYear] ? periodData[EndQuarter] : 4;
			}
			else if (parentValue == periodData[EndYear])
			{
				startPoint = 1;
				endPoint = periodData[EndQuarter];
			}
			else
			{
				startPoint = 1;
				endPoint = 4;
			}
			return startPoint;
		}

		/// <summary>
		/// Gets the week start point end point.
		/// </summary>
		/// <param name="parentValue">The parent value.</param>
		/// <param name="periodData">The period data.</param>
		/// <param name="endPoint">The end point.</param>
		/// <returns>
		/// Start and end period for week
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "1")]
		public static int GetWeekStartPointEndPoint(int parentValue, Dictionary<string, int> periodData, out int endPoint)
		{
			int startPoint;
			if (parentValue == periodData[StartYear])
			{
				startPoint = periodData[StartWeek];
				endPoint = parentValue == periodData[EndYear] ? periodData[EndWeek] : Core.Globalization.Calendar.WeekInYear(parentValue);
			}
			else if (parentValue == periodData[EndYear])
			{
				startPoint = 1;
				endPoint = periodData[EndWeek];
			}
			else
			{
				startPoint = 1;
				endPoint = Core.Globalization.Calendar.WeekInYear(parentValue);
			}
			return startPoint;
		}

		/// <summary>
		/// Gets the year wise chart data.
		/// </summary>
		/// <param name="facetPivots">The facet pivots.</param>
		/// <returns>
		/// Year wise total and unique user count data
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public static ICollection<Dictionary<string, string>> GetYearWiseChartData(Dictionary<string, JsonFacet> facetPivots)
		{
			var totalCount = new Dictionary<string, string>();
			var uniqueUserCount = new Dictionary<string, string>();
			if (facetPivots != null && facetPivots.Count > 0)
			{
				foreach (var facetYearItem in facetPivots.Keys.Where(facetKey => facetPivots[facetKey].Buckets.Count > 0).SelectMany(facetKey => facetPivots[facetKey].Buckets))
				{
					totalCount.Add(facetYearItem.Value, facetYearItem.Count > 0 ? facetYearItem.Count.ToString(CultureInfo.InvariantCulture) : Zero);
					if (facetYearItem.SubFacets != null && facetYearItem.SubFacets.ContainsKey(AppUsageIndex.UniqueUsers))
					{
						uniqueUserCount.Add(facetYearItem.Value, facetYearItem.SubFacets[AppUsageIndex.UniqueUsers].Value.ToString());
					}
					else
					{
						uniqueUserCount.Add(facetYearItem.Value, Zero);
					}
				}
			}
			var chartData = new List<Dictionary<string, string>> { totalCount, uniqueUserCount };
			return chartData;
		}

		/// <summary>
		/// Gets the period wise chart data.
		/// </summary>
		/// <param name="facetPivots">The facet pivots.</param>
		/// <returns>
		/// Period wise total and unique user count data
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public static ICollection<Dictionary<string, string>> GetPeriodWiseChartData(Dictionary<string, JsonFacet> facetPivots)
		{
			var totalCount = new Dictionary<string, string>();
			var uniqueUserCount = new Dictionary<string, string>();
			if (facetPivots.HasItem())
			{
				foreach (var facetKey in facetPivots.Keys)
				{
					if (!facetPivots[facetKey].Buckets.HasItem()) continue;
					foreach (var facetYearItem in facetPivots[facetKey].Buckets)
					{
						if (facetYearItem.SubFacets.HasItem()) { GetTotalAndUniqueUserCount(facetYearItem, ref totalCount, ref uniqueUserCount); }
					}
				}
			}
			var chartData = new List<Dictionary<string, string>> { totalCount, uniqueUserCount };
			return chartData;
		}

		/// <summary>
		/// Gets the total and unique user count.
		/// </summary>
		/// <param name="facetYearItem">The facet year item.</param>
		/// <param name="totalCount">The total count.</param>
		/// <param name="uniqueUserCount">The unique user count.</param>
		private static void GetTotalAndUniqueUserCount(JsonFacetBucket facetYearItem, ref Dictionary<string, string> totalCount, ref Dictionary<string, string> uniqueUserCount)
		{
			var item = facetYearItem;
			foreach (var period in facetYearItem.SubFacets.Keys.SelectMany(user => item.SubFacets[user].Buckets))
			{
				var key = string.Concat(facetYearItem.Value, Hyphen, period.Value != null ? period.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : Zero);
				if (period.Count > 0)
				{
					totalCount.Add(key, period.Count.ToString(CultureInfo.InvariantCulture));
					uniqueUserCount.Add(key, period.SubFacets != null && period.SubFacets.ContainsKey(AppUsageIndex.UniqueUsers) ? period.SubFacets[AppUsageIndex.UniqueUsers].Value.ToString() : Zero);
				}
				else
				{
					totalCount.Add(key, Zero);
					uniqueUserCount.Add(key, Zero);
				}
			}
		}

		/// <summary>
		/// Gets the json terms facet parameters.
		/// </summary>
		/// <param name="facet">The facet.</param>
		/// <returns>
		/// Returns Json terms facet parameters
		/// </returns>
		public static JsonTermsFacetParameters GetJsonTermsFacetParameters(string facet)
		{
			var jsonTerms = new JsonTermsFacetParameters(facet);
			if (!string.IsNullOrWhiteSpace(facet))
			{
				if (string.Equals(facet, "CustomerSegment", StringComparison.OrdinalIgnoreCase))
				{
					jsonTerms.Limit = -1;
					jsonTerms.SortBy = "index";
					jsonTerms.MinCount = 1;
					jsonTerms.Missing = true;
					jsonTerms.SortingDirection = SortingDirection.Asc;
				}
				else
				{
					jsonTerms.Limit = -1;
					jsonTerms.SortBy = "index";
					jsonTerms.SortingDirection = SortingDirection.Asc;
				}
			}
			return jsonTerms;
		}

		/// <summary>
		/// Gets the filter query for department and function.
		/// </summary>
		/// <param name="department">The department.</param>
		/// <param name="function">The function.</param>
		/// <returns>
		/// Returns filter query for department and function
		/// </returns>
		public static ICollection<ISolrQuery> GetFilterQueryForDepartmentAndFunction(string department, string function)
		{
			List<ISolrQuery> query = null;
			if (!string.IsNullOrWhiteSpace(department) && !string.IsNullOrWhiteSpace(function))
			{
				query = new List<ISolrQuery>();
				if (department.Equals("all", StringComparison.OrdinalIgnoreCase) && !function.Equals("allf", StringComparison.OrdinalIgnoreCase))
				{
					query.Add(function.Equals("-geen-", StringComparison.OrdinalIgnoreCase) ? new SolrRangeQuery<string>(AppUsageIndex.FunctionAreaSearch, "\"\"", null).Not() : new SolrFieldQuery(AppUsageIndex.FunctionAreaSearch, function));
				}
				else if (!department.Equals("all", StringComparison.OrdinalIgnoreCase) && function.Equals("allf", StringComparison.OrdinalIgnoreCase))
				{
					query.Add(department.Equals("-geen-", StringComparison.OrdinalIgnoreCase) ? new SolrRangeQuery<string>(AppUsageIndex.DepartmentSearch, "\"\"", null).Not() : new SolrFieldQuery(AppUsageIndex.DepartmentSearch, department));
				}
				else if (!department.Equals("all", StringComparison.OrdinalIgnoreCase) && !function.Equals("allf", StringComparison.OrdinalIgnoreCase))
				{
					query.Add(department.Equals("-geen-", StringComparison.OrdinalIgnoreCase) ? new SolrRangeQuery<string>(AppUsageIndex.DepartmentSearch, "\"\"", null).Not() : new SolrFieldQuery(AppUsageIndex.DepartmentSearch, department));
					query.Add(function.Equals("-geen-", StringComparison.OrdinalIgnoreCase) ? new SolrRangeQuery<string>(AppUsageIndex.FunctionAreaSearch, "\"\"", null).Not() : new SolrFieldQuery(AppUsageIndex.FunctionAreaSearch, function));
				}
			}
			return query;
		}

		/// <summary>
		/// Gets the filter query for date range.
		/// </summary>
		/// <param name="start">The start.</param>
		/// <param name="end">The end.</param>
		/// <returns>
		/// Returns date range query
		/// </returns>
		public static ISolrQuery GetFilterQueryForDateRange(int start, int end)
		{
			return new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, start, end);
		}

		/// <summary>
		/// Gets the filter query for date time range.
		/// </summary>
		/// <param name="startDateTime">The start date time.</param>
		/// <param name="endDateTime">The end date time.</param>
		/// <param name="reportOption">The report option.</param>
		/// <returns>
		/// Returns facet query for date time range.
		/// </returns>
		public static IEnumerable<ISolrQuery> GetFilterQueryForDateTimeRange(DateTime startDateTime, DateTime endDateTime, string reportOption)
		{
			var query = new List<ISolrQuery>();
			var startDate = startDateTime.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
			var endDate = endDateTime.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
			var isPreviousYearReportRequest = string.Equals(SearchReportGroup.PreviousYear, reportOption, StringComparison.OrdinalIgnoreCase);
			if (isPreviousYearReportRequest)
			{
				var previousStartDate = startDateTime.AddYears(-1);
				var previousEndDate = endDateTime.AddYears(-1);
				query.AddRange(new List<ISolrQuery>
				{
					new SolrMultipleCriteriaQuery(new[] {
						GetFilterQueryForDateRange(Convert.ToInt32(previousStartDate.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
							Convert.ToInt32(previousEndDate.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)),
						GetFilterQueryForDateRange(Convert.ToInt32(startDate, CultureInfo.InvariantCulture), Convert.ToInt32(endDate, CultureInfo.InvariantCulture)) } , QueryOperator.Or)
				});
			}
			else
			{
				query.Add(GetFilterQueryForDateRange(Convert.ToInt32(startDate, CultureInfo.InvariantCulture), Convert.ToInt32(endDate, CultureInfo.InvariantCulture)));
			}
			return query;
		}

		/// <summary>
		/// Gets the filter query for application identifier.
		/// </summary>
		/// <param name="applicationId">The application identifier.</param>
		/// <returns>
		/// Returns query for application id
		/// </returns>
		public static ISolrQuery GetFilterQueryForApplicationId(int applicationId)
		{
			return new SolrFieldQuery(AppUsageIndex.AppId, applicationId.ToString(CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// Gets the name of the filter query for segment.
		/// </summary>
		/// <param name="segmentName">Name of the segment.</param>
		/// <returns></returns>
		public static ISolrQuery GetFilterQueryForSegmentName(string segmentName)
		{
			return new SolrFieldQuery(AppUsageIndex.CustomerSegment, segmentName);
		}

		/// <summary>
		/// Gets the filter query for company ids.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		/// <returns>
		/// Returns query for company ids
		/// </returns>
		public static ISolrQuery GetFilterQueryForCompanyIds(IEnumerable<string> companyIds)
		{
			return new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, companyIds);
		}

		/// <summary>
		/// Filters the query for sites.
		/// </summary>
		/// <param name="siteIds">The site ids.</param>
		/// <returns>
		/// Returns query for sites
		/// </returns>
		public static ISolrQuery GetFilterQueryForSites(IEnumerable<string> siteIds)
		{
			return new SolrMultipleValueFieldQuery(AppUsageIndex.SiteId, siteIds);
		}

		/// <summary>
		/// Gets the chart facets.
		/// </summary>
		/// <param name="facetValue">The facet value.</param>
		/// <returns>
		/// Returns facets for chart
		/// </returns>
		public static ISolrFacet[] GetChartFacets(string facetValue)
		{
			return !string.Equals(facetValue, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase)
				? (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
						{
							TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
							SubFacet = new SolrJsonFacet(facetValue, JsonFacetType.Terms)
								{
									TermsFacetParameters = GetJsonTermsFacetParameters(facetValue),
									SubFacet = GetUniqueUserFacet()
								}
						}
				})
				: (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
						{
							TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
							SubFacet = GetUniqueUserFacet()
						}
				});
		}

		/// <summary>
		/// Gets the chart period query.
		/// </summary>
		/// <param name="reportPeriod">The report period.</param>
		/// <returns>
		/// Returns filter queries for time period
		/// </returns>
		public static ICollection<ISolrQuery> GetChartPeriodQuery(string reportPeriod)
		{
			var query = new List<ISolrQuery> { new SolrHasValueQuery(AppUsageIndex.Year) };
			if (string.Equals(reportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
			{
				return query;
			}
			query.Add(new SolrHasValueQuery(reportPeriod));
			return query;
		}

		/// <summary>
		/// Gets the drill down facets.
		/// </summary>
		/// <param name="reportPeriod">The report period.</param>
		/// <returns>
		/// Returns facet for drill down series
		/// </returns>
		public static ISolrFacet[] GetDrilldownFacets(string reportPeriod)
		{
			return new ISolrFacet[]
					{
						new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
							{
								TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
								SubFacet = new SolrJsonFacet(reportPeriod, JsonFacetType.Terms)
									{
										TermsFacetParameters = GetJsonTermsFacetParameters(reportPeriod),
										SubFacet = GetUniqueUserFacet()
									}
							}
					};
		}

		/// <summary>
		/// Get filters the query for report period.
		/// </summary>
		/// <param name="reportPeriod">The report period.</param>
		/// <param name="filterQueryData">The filter query data.</param>
		/// <returns>
		/// Returns filter queries for report period
		/// </returns>
		public static ICollection<ISolrQuery> GetFilterQueryForReportPeriod(string reportPeriod, ICollection<string> filterQueryData)
		{
			var query = new List<ISolrQuery>();
			if (filterQueryData != null && filterQueryData.Count > 0)
			{
				switch (reportPeriod)
				{
					case AppUsageIndex.Week:
						query.Add(new SolrFieldQuery(AppUsageIndex.Year, filterQueryData.ElementAt(0)));
						query.Add(new SolrHasValueQuery(AppUsageIndex.Week));
						query.Add(new SolrFieldQuery(AppUsageIndex.Month, filterQueryData.ElementAt(1)));
						break;
					case AppUsageIndex.Month:
						query.Add(new SolrFieldQuery(AppUsageIndex.Year, filterQueryData.ElementAt(0)));
						query.Add(new SolrHasValueQuery(AppUsageIndex.Month));
						query.Add(new SolrFieldQuery(AppUsageIndex.Quarter, filterQueryData.ElementAt(1)));
						break;
					case AppUsageIndex.Quarter:
						query.Add(new SolrFieldQuery(AppUsageIndex.Year, filterQueryData.ElementAt(0)));
						query.Add(new SolrHasValueQuery(AppUsageIndex.Quarter));
						break;
				}
				return query;
			}
			query.Add(new SolrHasValueQuery(AppUsageIndex.Year));
			query.Add(new SolrHasValueQuery(reportPeriod));
			return query;
		}

		/// <summary>
		/// Gets the unique user facet.
		/// </summary>
		/// <returns>
		/// Returns unique user facet
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public static SolrJsonFacet GetUniqueUserFacet()
		{
			return new SolrJsonFacet(AppUsageIndex.UniqueUsers, JsonFacetType.Function)
			{
				SolrFunction = "unique(UserID)"
			};
		}

		/// <summary>
		/// Gets facet field.
		/// </summary>
		/// <param name="facet">The facet.</param>
		/// <returns>
		/// Returns json facet
		/// </returns>
		public static SolrJsonFacet GetFacetField(string facet)
		{
			return new SolrJsonFacet(facet, JsonFacetType.Terms)
			{
				TermsFacetParameters = GetJsonTermsFacetParameters(facet)
			};
		}

		/// <summary>
		/// Transforms the name of to field.
		/// </summary>
		/// <param name="reportPeriod">The report period.</param>
		/// <returns>Returns transformed the name of to field.</returns>
		public static string TransformToFieldName(string reportPeriod)
		{
			switch (reportPeriod)
			{
				case ReportPeriod.Week:
					return AppUsageIndex.Week;
				case ReportPeriod.Month:
					return AppUsageIndex.Month;
				case ReportPeriod.Quarter:
					return AppUsageIndex.Quarter;
				case ReportPeriod.Year:
					return AppUsageIndex.Year;
				default:
					return AppUsageIndex.Month;
			}
		}

		/// <summary>
		/// Gets the start and end months.
		/// </summary>
		/// <param name="quarter">The quarter.</param>
		/// <returns>
		/// Returns the list of start and end months.
		/// </returns>
		public static ICollection<int> GetStartAndEndMonth(int quarter)
		{
			var startAndEndMonths = new List<int>();
			switch (quarter)
			{
				case 1:
					startAndEndMonths.Add(1);
					startAndEndMonths.Add(3);
					break;
				case 2:
					startAndEndMonths.Add(4);
					startAndEndMonths.Add(6);
					break;
				case 3:
					startAndEndMonths.Add(7);
					startAndEndMonths.Add(9);
					break;
				case 4:
					startAndEndMonths.Add(10);
					startAndEndMonths.Add(12);
					break;
			}
			return startAndEndMonths;
		}

		/// <summary>
		/// Gets the level.
		/// </summary>
		/// <param name="reportPeriod">The report period.</param>
		/// <returns>
		/// Returns the level.
		/// </returns>
		public static int GetLevel(string reportPeriod)
		{
			var level = 0;
			switch (reportPeriod)
			{
				case AppUsageIndex.Quarter:
					level = 3;
					break;
				case AppUsageIndex.Week:
					level = 1;
					break;
				case AppUsageIndex.Month:
					level = 2;
					break;
			}
			return level;
		}

		/// <summary>
		/// Gets the search type ids by given search type.
		/// </summary>
		/// <param name="searchType">Type of the search.</param>
		/// <returns>Returns search type ids</returns>
		public static ICollection<string> GetSearchIdsBySearchType(string searchType)
		{
			var searchTypeDetails = new Dictionary<string, string>
			{
				{ ReportSearchType.TextSearchType, ConfigurationParameter.SearchIdsForTextSearch },
				{ ReportSearchType.CrossReferenceType, ConfigurationParameter.SearchIdsForCrossReferenceSearch }
			};
			var searchTypeIds = new List<string>();
			if (!string.IsNullOrWhiteSpace(searchType) && searchTypeDetails.Keys.Contains(searchType))
			{
				foreach (var searchTypeId in searchTypeDetails.Where(x => x.Key.Equals(searchType)).Select(x => x.Value).Select(ids => ids.Split(',')))
				{
					searchTypeIds.AddRange(searchTypeId);
				}
			}
			else
			{
				searchTypeIds.Add("-1");
			}
			return searchTypeIds;
		}

		/// <summary>
		/// Parses the type of the sharing.
		/// </summary>
		/// <param name="sharingType">Type of the sharing.</param>
		/// <param name="uiCultureCode">The UI culture code.</param>
		/// <returns>
		/// Returns parsed sharing type
		/// </returns>
		public static string ParseSharingType(string sharingType, string uiCultureCode)
		{
			var sharing = string.Empty;
			if (!string.IsNullOrWhiteSpace(sharingType))
			{
				if (sharingType.Equals(SharingTypes.Company.ToString(CultureInfo.InvariantCulture)))
				{
					sharing = TextResourceManager.GetResource(TextResourceKeys.Company, uiCultureCode);
				}
				else if (sharingType.Equals(SharingTypes.Group.ToString(CultureInfo.InvariantCulture)))
				{
					sharing = TextResourceManager.GetResource(TextResourceKeys.Group, uiCultureCode);
				}
				else if (sharingType.Equals(SharingTypes.Private.ToString(CultureInfo.InvariantCulture)))
				{
					sharing = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, uiCultureCode);
				}
			}
			return sharing;
		}

		/// <summary>
		/// Gets the chart facets for search.
		/// </summary>
		/// <param name="facetValue">The facet value.</param>
		/// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
		/// <returns>
		/// Returns facets for chart
		/// </returns>
		public static ISolrFacet[] GetChartFacetsForSearch(string facetValue, bool isApplyUniqueUser)
		{
			return !string.Equals(facetValue, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase)
				? (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = new SolrJsonFacet(facetValue, JsonFacetType.Terms)
						{
							TermsFacetParameters = GetJsonTermsFacetParameters(facetValue),
							SubFacet = isApplyUniqueUser ? GetUniqueUserFacet() : null
						}
					}
				})
				: (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = isApplyUniqueUser ? GetUniqueUserFacet() : null
					}
				});
		}

		/// <summary>
		/// Gets the chart facets for auto complete.
		/// </summary>
		/// <param name="facetValue">The facet value.</param>
		/// <param name="autoCompleteFacetValue">The automatic complete facet value.</param>
		/// <returns>
		/// Returns facets for chart
		/// </returns>
		public static ISolrFacet[] GetChartFacetsForAutoComplete(string facetValue, string autoCompleteFacetValue)
		{
			return !string.Equals(facetValue, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase)
				? (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = new SolrJsonFacet(facetValue, JsonFacetType.Terms)
						{
							TermsFacetParameters = GetJsonTermsFacetParameters(facetValue),
							SubFacet = new SolrJsonFacet(autoCompleteFacetValue, JsonFacetType.Terms)
							{
								TermsFacetParameters = GetJsonTermsFacetParameters(autoCompleteFacetValue)
							}
						}
					}
				})
				: (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = new SolrJsonFacet(autoCompleteFacetValue, JsonFacetType.Terms)
						{
							TermsFacetParameters = GetJsonTermsFacetParameters(autoCompleteFacetValue),
						}
					}
				});
		}

		/// <summary>
		/// Gets the chart facets for automatic complete unique user.
		/// </summary>
		/// <param name="facetValue">The facet value.</param>
		/// <param name="autoCompleteFacetValue">The automatic complete facet value.</param>
		/// <returns>
		/// Returns facets for chart
		/// </returns>
		public static ISolrFacet[] GetChartFacetsForAutoCompleteUniqueUser(string facetValue, string autoCompleteFacetValue)
		{
			return !string.Equals(facetValue, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase)
				? (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = new SolrJsonFacet(facetValue, JsonFacetType.Terms)
						{
							TermsFacetParameters = GetJsonTermsFacetParameters(facetValue),
							SubFacet = new SolrJsonFacet(autoCompleteFacetValue, JsonFacetType.Terms)
							{
								TermsFacetParameters = GetJsonTermsFacetParameters(autoCompleteFacetValue),
								SubFacet = GetUniqueUserFacet()
							}
						}
					}
				})
				: (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = new SolrJsonFacet(autoCompleteFacetValue, JsonFacetType.Terms)
						{
								TermsFacetParameters = GetJsonTermsFacetParameters(autoCompleteFacetValue),
								SubFacet = GetUniqueUserFacet()
						}
					}
				});
		}

		/// <summary>
		/// Gets the chart facets for automatic complete with keystrokes saved.
		/// </summary>
		/// <param name="facetValue">The facet value.</param>
		/// <returns>
		/// Returns facets for chart
		/// </returns>
		public static ISolrFacet[] GetChartFacetsForAutoCompleteWithKeystrokesSaved(string facetValue)
		{
			return !string.Equals(facetValue, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase)
				? (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = new SolrJsonFacet(facetValue, JsonFacetType.Terms)
						{
							TermsFacetParameters = GetJsonTermsFacetParameters(facetValue),
							SubFacet = GetKeystrokesSavedFacet()
						}
					}
				})
				: (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = GetKeystrokesSavedFacet()
					}
				});
		}

		/// <summary>
		/// Gets the chart facets for search performance.
		/// </summary>
		/// <param name="facetValue">The facet value.</param>
		/// <returns>
		/// Returns facets for chart
		/// </returns>
		public static ISolrFacet[] GetChartFacetsForSearchPerformance(string facetValue)
		{
			return new ISolrFacet[]
			{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = !string.Equals(facetValue, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase) ? new SolrJsonFacet(facetValue, JsonFacetType.Terms) { TermsFacetParameters = GetJsonTermsFacetParameters(facetValue), SubFacet = GetAverageResponseTimeFacet() } : GetAverageResponseTimeFacet()
					}
			};
		}

		/// <summary>
		/// Gets the year wise average search performance chart data.
		/// </summary>
		/// <param name="facetPivots">The facet pivots.</param>
		/// <returns>Returns the year wise average search performance chart data.</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public static ICollection<Dictionary<string, string>> GetYearWiseAverageSearchPerformanceChartData(Dictionary<string, JsonFacet> facetPivots)
		{
			var averageResponseTimeCount = new Dictionary<string, string>();
			if (facetPivots.HasItem())
			{
				foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
				{
					averageResponseTimeCount.Add(facetYearItem.Value, facetYearItem.SubFacets[AppUsageIndex.AverageResponseTime].Value.ToString());
				}
			}
			return new List<Dictionary<string, string>> { averageResponseTimeCount };
		}

		/// <summary>
		/// Gets the period wise average search performance chart data.
		/// </summary>
		/// <param name="facetPivots">The facet pivots.</param>
		/// <returns>Returns the period wise average search performance chart data.</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public static ICollection<Dictionary<string, string>> GetPeriodWiseAverageSearchPerformanceChartData(Dictionary<string, JsonFacet> facetPivots)
		{
			var averageResponseTimeCount = new Dictionary<string, string>();
			if (facetPivots.HasItem())
			{
				foreach (var facetKey in facetPivots.Keys)
				{
					if (!facetPivots[facetKey].Buckets.HasItem()) continue;
					foreach (var facetYearItem in facetPivots[facetKey].Buckets)
					{
						if (facetYearItem.SubFacets.HasItem())
						{
							var item = facetYearItem;
							foreach (var period in facetYearItem.SubFacets.Keys.SelectMany(avg => item.SubFacets[avg].Buckets))
							{
								averageResponseTimeCount.Add(string.Concat(facetYearItem.Value, Hyphen, period.Value != null ? period.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : Zero), period.SubFacets.HasItem() && period.SubFacets.ContainsKey(AppUsageIndex.AverageResponseTime) ? period.SubFacets[AppUsageIndex.AverageResponseTime].Value.ToString() : Zero);
							}
						}
					}
				}
			}
			return new List<Dictionary<string, string>> { averageResponseTimeCount };
		}

		/// <summary>
		/// Gets the period data.
		/// </summary>
		/// <param name="startDate">The start date.</param>
		/// <param name="endDate">The end date.</param>
		/// <returns>
		/// Returns period data
		/// </returns>
		public static Dictionary<string, int> GetPeriodData(DateTime startDate, DateTime endDate)
		{
			var startPeriod = startDate.Date;
			var endPeriod = endDate.Date;
			return new Dictionary<string, int>
				{
				   { StartYear, startPeriod.Year }, { EndYear, endPeriod.Year },
				   { StartQuarter, Core.Globalization.Calendar.GetQuarter(startPeriod.Month) },
				   { EndQuarter, Core.Globalization.Calendar.GetQuarter(endPeriod.Month) },
				   { StartMonth, startPeriod.Month }, { EndMonth, endPeriod.Month },
				   { StartWeek, Core.Globalization.Calendar.GetWeek(startPeriod, DayOfWeek.Monday) },
				   { EndWeek, Core.Globalization.Calendar.GetWeek(endPeriod, DayOfWeek.Monday) }
				};
		}

		/// <summary>
		/// Gets the weeks for export.
		/// </summary>
		/// <param name="startDate">The start date.</param>
		/// <param name="endDate">The end date.</param>
		/// <param name="isApplyPadLeft">if set to true then apply pad left.</param>
		/// <returns>Returns the list of total search types week.</returns>
		public static ICollection<string> GetWeeksForExport(DateTime startDate, DateTime endDate, bool isApplyPadLeft)
		{
			var result = new List<string>();
			var startYear = startDate.Year;
			var endYear = endDate.Year;
			var startWeek = Core.Globalization.Calendar.GetWeek(startDate, DayOfWeek.Monday);
			var endWeek = Core.Globalization.Calendar.GetWeek(endDate, DayOfWeek.Monday);
			if (startYear == endYear)
			{
				for (var week = startWeek; week <= endWeek; week++)
				{
					result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", startYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? week.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : week.ToString(CultureInfo.InvariantCulture)));
				}
			}
			else
			{
				var currentYear = startYear;
				while (currentYear <= endYear)
				{
					var curEndWeek = Core.Globalization.Calendar.GetWeek(new DateTime(currentYear, 12, 31), DayOfWeek.Monday);
					if (currentYear == startYear)
					{
						for (var week = startWeek; week <= curEndWeek; week++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? week.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : week.ToString(CultureInfo.InvariantCulture)));
						}
					}
					else if (currentYear == endYear)
					{
						for (var week = 1; week <= endWeek; week++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? week.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : week.ToString(CultureInfo.InvariantCulture)));
						}
					}
					else
					{
						for (var week = 1; week <= curEndWeek; week++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? week.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : week.ToString(CultureInfo.InvariantCulture)));
						}
					}
					currentYear += 1;
				}
			}
			return result;
		}

		/// <summary>
		/// Gets the months for export.
		/// </summary>
		/// <param name="startDate">The start date.</param>
		/// <param name="endDate">The end date.</param>
		/// <param name="isApplyPadLeft">if set to true then apply pad left.</param>
		/// <returns>Returns the list of total search types month.</returns>
		public static ICollection<string> GetMonthsForExport(DateTime startDate, DateTime endDate, bool isApplyPadLeft)
		{
			var result = new List<string>();
			var startYear = startDate.Year;
			var endYear = endDate.Year;
			var startMonth = startDate.Month;
			var endMonth = endDate.Month;
			if (startYear == endYear)
			{
				for (var month = startMonth; month <= endMonth; month++)
				{
					result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", startYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? month.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : month.ToString(CultureInfo.InvariantCulture)));
				}
			}
			else
			{
				var currentYear = startYear;
				while (currentYear <= endYear)
				{
					if (currentYear == startYear)
					{
						for (var month = startMonth; month <= 12; month++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? month.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : month.ToString(CultureInfo.InvariantCulture)));
						}
					}
					else if (currentYear == endYear)
					{
						for (var month = 1; month <= endMonth; month++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? month.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : month.ToString(CultureInfo.InvariantCulture)));
						}
					}
					else
					{
						for (var month = 1; month <= 12; month++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? month.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : month.ToString(CultureInfo.InvariantCulture)));
						}
					}
					currentYear += 1;
				}
			}
			return result;
		}

		/// <summary>
		/// Gets the quarters for export.
		/// </summary>
		/// <param name="startDate">The start date.</param>
		/// <param name="endDate">The end date.</param>
		/// <param name="isApplyPadLeft">if set to true then apply pad left.</param>
		/// <returns>Returns the list of total search types quarter.</returns>
		public static ICollection<string> GetQuartersForExport(DateTime startDate, DateTime endDate, bool isApplyPadLeft)
		{
			var result = new List<string>();
			var startYear = startDate.Year;
			var endYear = endDate.Year;
			var startQuarter = Core.Globalization.Calendar.GetQuarter(startDate.Month);
			var endQuarter = Core.Globalization.Calendar.GetQuarter(endDate.Month);
			if (startYear == endYear)
			{
				for (var quarter = startQuarter; quarter <= endQuarter; quarter++)
				{
					result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", startYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? quarter.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : quarter.ToString(CultureInfo.InvariantCulture)));
				}
			}
			else
			{
				var currentYear = startYear;
				while (currentYear <= endYear)
				{
					var curEndQuarter = Core.Globalization.Calendar.GetQuarter(12);
					if (currentYear == startYear)
					{
						for (var quarter = startQuarter; quarter <= curEndQuarter; quarter++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? quarter.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : quarter.ToString(CultureInfo.InvariantCulture)));
						}
					}
					else if (currentYear == endYear)
					{
						for (var quarter = 1; quarter <= endQuarter; quarter++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? quarter.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : quarter.ToString(CultureInfo.InvariantCulture)));
						}
					}
					else
					{
						for (var quarter = 1; quarter <= curEndQuarter; quarter++)
						{
							result.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", currentYear.ToString(CultureInfo.InvariantCulture), "-", isApplyPadLeft ? quarter.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : quarter.ToString(CultureInfo.InvariantCulture)));
						}
					}
					currentYear += 1;
				}
			}
			return result;
		}

		/// <summary>
		/// Generates the yearly report period.
		/// </summary>
		/// <param name="startDate">The start date.</param>
		/// <param name="endDate">The end date.</param>
		/// <returns>
		/// Returns Generated the yearly report period.
		/// </returns>
		public static ICollection<string> GenerateYearlyReportPeriod(DateTime startDate, DateTime endDate)
		{
			var periods = new List<string>();
			for (var year = startDate.Year; year <= endDate.Year; year++)
			{
				periods.Add(year.ToString(CultureInfo.InvariantCulture));
			}
			return periods;
		}

		/// <summary>
		/// Gets the chart facets for users report unique user.
		/// </summary>
		/// <param name="facetValue">The facet value.</param>
		/// <param name="siteFacetValue">The site facet value.</param>
		/// <returns>
		/// Returns facets for chart
		/// </returns>
		public static ISolrFacet[] GetChartFacetsForUsersReportUniqueUser(string facetValue, string siteFacetValue)
		{
			return !string.Equals(facetValue, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase)
				? (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = new SolrJsonFacet(facetValue, JsonFacetType.Terms)
						{
							TermsFacetParameters = GetJsonTermsFacetParameters(facetValue),
							SubFacet = new SolrJsonFacet(siteFacetValue, JsonFacetType.Terms)
							{
								TermsFacetParameters = GetJsonTermsFacetParameters(siteFacetValue),
								SubFacet = GetUniqueUserFacet()
							}
						}
					}
				})
				: (new ISolrFacet[]
				{
					new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
					{
						TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.Year),
						SubFacet = new SolrJsonFacet(siteFacetValue, JsonFacetType.Terms)
						{
								TermsFacetParameters = GetJsonTermsFacetParameters(siteFacetValue),
								SubFacet = GetUniqueUserFacet()
						}
					}
				});
		}

		/// <summary>
		/// Gets the report period.
		/// </summary>
		/// <param name="reportPeriod">The report period.</param>
		/// <returns>
		/// Returns the report period.
		/// </returns>
		public static string GetReportPeriod(string reportPeriod)
		{
			switch (reportPeriod)
			{
				case ReportPeriod.Week:
				case ReportPeriod.Month:
				case ReportPeriod.Quarter:
				case ReportPeriod.Year:
					return reportPeriod;
				default:
					return ReportPeriod.Month;
			}
		}

		/// <summary>
		/// Gets the net promoter score.
		/// </summary>
		/// <param name="row">The row.</param>
		/// <returns>
		/// Returns Net promoter score.
		/// </returns>
		public static short GetNetPromoterScore(DataRow row)
		{
			var totalScore = Convert.ToInt32(row["Responses"], CultureInfo.InvariantCulture);
			var promoters = Convert.ToInt16(row["Promoters"], CultureInfo.InvariantCulture);
			var detractors = Convert.ToInt16(row["Detractors"], CultureInfo.InvariantCulture);
			double detractor = 0;
			double promoter = 0;
			if (detractors > 0)
			{
				detractor = (double)detractors * 100 / totalScore;
			}
			if (promoters > 0)
			{
				promoter = (double)promoters * 100 / totalScore;
			}
			return (short)Math.Round(promoter - detractor);
		}



		/// <summary>
		/// Gets the name of the nps driver.
		/// </summary>
		/// <param name="driverCode">The driver code.</param>
		/// <param name="uiCultureCode">The UI culture code.</param>
		/// <returns>
		/// Returns the nps driver name
		/// </returns>
		public static string GetNpsDriverName(string driverCode, string uiCultureCode)
		{
			var driverName = TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, driverCode), uiCultureCode);
			if (driverCode.Contains(NpsFeedbackCampaignDriverPrefix.Activation) && !string.Equals(driverCode, NpsFeedbackCampaignDriverPrefix.Activation, StringComparison.OrdinalIgnoreCase))
			{
				driverName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, NpsFeedbackCampaignDriverPrefix.Activation), uiCultureCode), TextResourceManager.GetResource(driverName, uiCultureCode));
			}
			else if (driverCode.Contains(NpsFeedbackCampaignDriverPrefix.Help) && !string.Equals(driverCode, NpsFeedbackCampaignDriverPrefix.Help, StringComparison.OrdinalIgnoreCase))
			{
				driverName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, NpsFeedbackCampaignDriverPrefix.Help), uiCultureCode), TextResourceManager.GetResource(driverName, uiCultureCode));
			}
			else if (driverCode.Contains(NpsFeedbackCampaignDriverPrefix.Content) && !string.Equals(driverCode, NpsFeedbackCampaignDriverPrefix.Content, StringComparison.OrdinalIgnoreCase) && (driverCode.Contains(NpsFeedbackCampaignDriverPrefix.PromoterRoot) || driverCode.Contains(NpsFeedbackCampaignDriverPrefix.DetractorRoot)))
			{
				driverName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, NpsFeedbackCampaignDriverPrefix.Content), uiCultureCode), TextResourceManager.GetResource(driverName, uiCultureCode));
			}
			else if (driverCode.Contains(NpsFeedbackCampaignDriverPrefix.Support) && !string.Equals(driverCode, NpsFeedbackCampaignDriverPrefix.Support, StringComparison.OrdinalIgnoreCase))
			{
				driverName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, NpsFeedbackCampaignDriverPrefix.Support), uiCultureCode), TextResourceManager.GetResource(driverName, uiCultureCode));
			}
			else if (driverCode.Contains(NpsFeedbackCampaignDriverPrefix.OverallExperience) && !string.Equals(driverCode, NpsFeedbackCampaignDriverPrefix.OverallExperience, StringComparison.OrdinalIgnoreCase))
			{
				driverName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, NpsFeedbackCampaignDriverPrefix.OverallExperience), uiCultureCode), TextResourceManager.GetResource(driverName, uiCultureCode));
			}
			else if (driverCode.StartsWith(NpsFeedbackCampaignDriverPrefix.ProductExperience, StringComparison.OrdinalIgnoreCase) && !string.Equals(driverCode, NpsFeedbackCampaignDriverPrefix.ProductExperience, StringComparison.OrdinalIgnoreCase))
			{
				driverName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, NpsFeedbackCampaignDriverPrefix.ProductExperience), uiCultureCode), TextResourceManager.GetResource(driverName, uiCultureCode));
			}
			else if (driverCode.Contains(NpsFeedbackCampaignDriverPrefix.Product) && !string.Equals(driverCode, NpsFeedbackCampaignDriverPrefix.Product, StringComparison.OrdinalIgnoreCase) && !driverCode.StartsWith(NpsFeedbackCampaignDriverPrefix.ProductExperience, StringComparison.OrdinalIgnoreCase))
			{
				driverName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, NpsFeedbackCampaignDriverPrefix.Product), uiCultureCode), TextResourceManager.GetResource(driverName, uiCultureCode));
			}
			return driverName;
		}

		/// <summary>
		/// Gets the first usage type nps driver codes.
		/// </summary>
		/// <returns>
		/// Returns the first usage type nps driver codes.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public static ICollection<string> GetNpsFirstUsageTypeDriverCodes()
		{
			return new List<string>
			{
				FirstUsageType.Activation,
				FirstUsageType.ActivationRegisterLogin,
				FirstUsageType.ActivationConfiguration,
				FirstUsageType.ActivationOthers,
				FirstUsageType.Help,
				FirstUsageType.HelpOnline,
				FirstUsageType.HelpQuality,
				FirstUsageType.HelpOthers,
				FirstUsageType.ProductExperience,
				FirstUsageType.ProductExperienceEase,
				FirstUsageType.ProductExperienceDesign,
				FirstUsageType.ProductExperienceSearch,
				FirstUsageType.ProductExperienceRelevance,
				FirstUsageType.ProductExperienceSpeed,
				FirstUsageType.ProductExperienceReliability,
				FirstUsageType.ProductExperienceResponsive,
				FirstUsageType.ProductExperienceContentQuality,
				FirstUsageType.ProductExperienceConfiguration,
				FirstUsageType.ProductExperienceDossierUsage,
				FirstUsageType.ProductExperienceAlertUsage,
				FirstUsageType.ProductExperienceSourceUsage,
				FirstUsageType.ProductExperienceAdvanceSearchUsage,
				FirstUsageType.ProductExperienceOthers
			};
		}

		/// <summary>
		/// Gets the promoters nps driver codes.
		/// </summary>
		/// <returns>
		/// Returns the promoters nps driver codes.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public static ICollection<string> GetNpsPromotersDriverCodes()
		{
			return new List<string>
			{
				PromoterUserType.OverallExperience,
				PromoterUserType.OverallExperienceBusiness,
				PromoterUserType.OverallExperienceEfficiency,
				PromoterUserType.OverallExperienceUsage,
				PromoterUserType.OverallExperienceAlternatives,
				PromoterUserType.Content,
				PromoterUserType.ContentReliability,
				PromoterUserType.ContentUpdated,
				PromoterUserType.ContentComplete,
				PromoterUserType.ContentRelevant,
				PromoterUserType.Product,
				PromoterUserType.ProductExpressive,
				PromoterUserType.ProductNavigate,
				PromoterUserType.ProductFilters,
				PromoterUserType.ProductDossiers,
				PromoterUserType.ProductAlerts,
				PromoterUserType.ProductSources,
				PromoterUserType.ProductResponse,
				PromoterUserType.ProductStability,
				PromoterUserType.ProductInnovative,
				PromoterUserType.Support,
				PromoterUserType.SupportAccessible,
				PromoterUserType.SupportService,
				PromoterUserType.SupportSolutions,
				PromoterUserType.SupportGuidance
			};
		}

		/// <summary>
		/// Gets the detractors nps driver codes.
		/// </summary>
		/// <returns>
		/// Returns the detractors nps driver codes.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public static ICollection<string> GetNpsDetractorsDriverCodes()
		{
			return new List<string>
			{
				DetractorUserType.OverallExperience,
				DetractorUserType.OverallExperienceBusiness,
				DetractorUserType.OverallExperienceEfficiency,
				DetractorUserType.OverallExperienceUsage,
				DetractorUserType.OverallExperienceAlternatives,
				DetractorUserType.Content,
				DetractorUserType.ContentReliability,
				DetractorUserType.ContentUpdated,
				DetractorUserType.ContentComplete,
				DetractorUserType.ContentRelevant,
				DetractorUserType.Product,
				DetractorUserType.ProductExpressive,
				DetractorUserType.ProductNavigate,
				DetractorUserType.ProductFilters,
				DetractorUserType.ProductDossiers,
				DetractorUserType.ProductAlerts,
				DetractorUserType.ProductSources,
				DetractorUserType.ProductResponse,
				DetractorUserType.ProductStability,
				DetractorUserType.ProductInnovative,
				DetractorUserType.Support,
				DetractorUserType.SupportAccessible,
				DetractorUserType.SupportService,
				DetractorUserType.SupportSolutions,
				DetractorUserType.SupportGuidance
			};
		}

		/// <summary>
		/// Gets the average response time facet.
		/// </summary>
		/// <returns>Returns Solr json facet</returns>
		private static SolrJsonFacet GetAverageResponseTimeFacet()
		{
			return new SolrJsonFacet(AppUsageIndex.AverageResponseTime, JsonFacetType.Function)
			{
				SolrFunction = "avg(ResponseTime)"
			};
		}

		/// <summary>
		/// Gets the keystrokes facet.
		/// </summary>
		/// <returns>
		/// Returns Solr json facet
		/// </returns>
		private static SolrJsonFacet GetKeystrokesSavedFacet()
		{
			return new SolrJsonFacet(AppUsageIndex.TotalKeystrokesSaved, JsonFacetType.Function)
			{
				SolrFunction = string.Format(CultureInfo.InvariantCulture, "sum({0})", AppUsageIndex.AutoCompleteKeystrokesSaved)
			};
		}

		/// <summary>
		/// Generates the HTML.
		/// </summary>
		/// <param name="scheduleName">Name of the schedule.</param>
		/// <param name="startDate">The start date.</param>
		/// <param name="endDate">The end date.</param>
		/// <param name="uiCultureCode">The UI culture code.</param>
		/// <returns>
		/// Returns string of generated HTML.
		/// </returns>
		public static string GenerateHtml(string scheduleName, DateTime? startDate, DateTime? endDate, string uiCultureCode)
		{
			var table = new HtmlTag("table");
			table.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
			var tbody = new HtmlTag("tbody");

			if (!string.IsNullOrWhiteSpace(scheduleName))
			{
				var trSpacer = new HtmlTag("tr");
				var spacerTableRowData = new HtmlTag("td").Attr("height", "10").Style("vertical-align", "top").Style("height", "10px").Style("font-size", "0").Style("line-height", "0");
				trSpacer.Append(spacerTableRowData);

				var tableRow1 = new HtmlTag("tr").Style("vertical-align", "top").Style("height", "50px").Style("font-size", "0").Style("line-height", "0").Style("width", "100%").Style("background", "#f0f0f0");
				var tableRowData2 = new HtmlTag("td").Attr("width", "100%");

				var table1 = new HtmlTag("table");
				table1.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
				var tbody1 = new HtmlTag("tbody");
				var tableRow2 = new HtmlTag("tr", tbody);
				var tableRowData3 = new HtmlTag("td").Style("vertical-align", "top").Style("height", "20px").Style("font-size", "0").Style("line-height", "0");
				tableRow2.Append(tableRowData3);
				tbody1.Append(tableRow2);

				var tableRow3 = new HtmlTag("tr").Style("vertical-align", "top").Style("height", "40px").Style("font-size", "0").Style("line-height", "0").Style("width", "100%").Style("background", "#f0f0f0");
				var tableRowData4 = new HtmlTag("td").Style("vertical-align", "top").Style("weight", "5%").Style("font-size", "0").Style("line-height", "0");
				var tableRowData5 = new HtmlTag("td").Attr("width", "20%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").Text(TextResourceManager.GetResource(TextResourceKeys.ScheduleNameText, uiCultureCode));
				var tableRowData6 = new HtmlTag("td").Style("vertical-align", "top").Style("weight", "5%").Style("font-size", "0").Style("line-height", "0");
				var tableRowData7 = new HtmlTag("td").Attr("width", "70%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("font-weight", "bold").Style("text-align", "left").Text(scheduleName);
				tableRow3.Append(tableRowData4).Append(tableRowData5).Append(tableRowData6).Append(tableRowData7);
				tbody1.Append(tableRow3);

				table1.Append(tbody1);
				tableRowData2.Append(table1);

				tableRow1.Append(tableRowData2);
				tbody.Append(tableRow1);

				tbody.Append(trSpacer);
				tbody.Append(trSpacer);
			}

			var tableRow = new HtmlTag("tr");
			var messageText = startDate.HasValue && endDate.HasValue ? string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.ScheduledReportAttachedFileText, uiCultureCode), CultureHelper.GetShortDate(uiCultureCode, startDate.Value), CultureHelper.GetShortDate(uiCultureCode, endDate.Value)) : string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.ScheduledReportGeneratedFileText, uiCultureCode), CultureHelper.GetShortDate(uiCultureCode, DateTime.Now));
			var tableRowData1 = new HtmlTag("td").Style("width", "100%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("vertical-align", "top").Text(messageText);
			tableRow.Append(tableRowData1);
			tbody.Append(tableRow);

			table.Append(tbody);
			return table.ToHtmlString();
		}

		#endregion
	}
}