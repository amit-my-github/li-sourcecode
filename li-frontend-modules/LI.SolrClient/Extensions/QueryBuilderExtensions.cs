using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;

namespace LI.SolrClient.Extensions
{
    /// <summary>
    /// Query builder extensions class
    /// </summary>
    public static class QueryBuilderExtensions
    {
        #region Methods

        /// <summary>
        /// Parses the query string.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="queryString">The query string.</param>
        public static void ParseQueryString(this QueryBuilder queryBuilder, string queryString)
        {
            if(string.IsNullOrWhiteSpace(queryString))
                return;
            var qs = HttpUtility.ParseQueryString(queryString);
            var keys = qs.AllKeys.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x).ToArray();
            var addedKeys = new List<string>();
            SetCommonParameters(queryBuilder, qs, addedKeys);
            SetAdvanceParameters(queryBuilder, qs, addedKeys);
            foreach (var key in keys)
            {
                if (!addedKeys.Contains(key, StringComparer.Ordinal))
                {
                    AddExtraParameter(queryBuilder, key, qs[key]);
                }
            }
        }

        /// <summary>
        /// Parses the sorting.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="value">The value.</param>
        public static void ParseSorting(this QueryBuilder queryBuilder, string value)
        {
            if(string.IsNullOrWhiteSpace(value) || queryBuilder == null)
                return;
            var sortItems = value.Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries);
            if(sortItems.Length >0)
            {
                queryBuilder.OrderBy = sortItems.Select(sortItem => sortItem.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)).Select(data => new SortOrder(data[0], string.Equals(data[1], SortingDirection.Asc.ToString(), StringComparison.OrdinalIgnoreCase) ? SortingDirection.Asc : SortingDirection.Desc)).ToList();
            }
        }

        /// <summary>
        /// Parses the field.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="value">The value.</param>
        public static void ParseField(this QueryBuilder queryBuilder, string value)
        {
            if (string.IsNullOrWhiteSpace(value) || queryBuilder == null)
                return;
            var fields = value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (fields.Length > 0)
            {
                queryBuilder.Fields = fields.Select(field => field.Trim()).ToArray();
            }
        }

        /// <summary>
        /// Adds the extra parameter.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        private static void AddExtraParameter(QueryBuilder queryBuilder, string key, string value)
        {
            if (!string.IsNullOrWhiteSpace(key) && !string.IsNullOrWhiteSpace(value) && !string.Equals(key, QueryStringParameter.EchoParams, StringComparison.OrdinalIgnoreCase))
            {
                if (queryBuilder.ExtraParams == null)
                {
                    queryBuilder.ExtraParams = new Collection<KeyValuePair<string, string>>();
                }
                queryBuilder.ExtraParams.Add(new KeyValuePair<string, string>(key, value));
            }
        }

        /// <summary>
        /// Sets the common parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="qs">The query string.</param>
        /// <param name="addedKeys">The added keys.</param>
        private static void SetCommonParameters(QueryBuilder queryBuilder, NameValueCollection qs, ICollection<string> addedKeys)
        {
            if (qs.AllKeys.Contains(QueryStringParameter.RequestHandler, StringComparer.Ordinal))
            {
                queryBuilder.RequestHandler = qs[QueryStringParameter.RequestHandler];
                addedKeys.Add(QueryStringParameter.RequestHandler);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.Query, StringComparer.Ordinal))
            {
                queryBuilder.ResetQuery(string.Equals(qs[QueryStringParameter.Query], "*:*", StringComparison.Ordinal) ? SolrQuery.All : new SolrQuery(qs[QueryStringParameter.Query]));
                addedKeys.Add(QueryStringParameter.Query);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.Start, StringComparer.Ordinal))
            {
                queryBuilder.Start = Convert.ToInt32(qs[QueryStringParameter.Start], CultureInfo.InvariantCulture);
                addedKeys.Add(QueryStringParameter.Start);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.Rows, StringComparer.Ordinal))
            {
                queryBuilder.Rows = Convert.ToInt32(qs[QueryStringParameter.Rows], CultureInfo.InvariantCulture);
                addedKeys.Add(QueryStringParameter.Rows);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.DefaultField, StringComparer.Ordinal))
            {
                queryBuilder.DefaultField = qs[QueryStringParameter.DefaultField];
                addedKeys.Add(QueryStringParameter.DefaultField);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.QueryParser, StringComparer.Ordinal))
            {
                queryBuilder.QueryParser = qs[QueryStringParameter.QueryParser];
                addedKeys.Add(QueryStringParameter.QueryParser);
            }
        }

        /// <summary>
        /// Sets the advance parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="qs">The query string.</param>
        /// <param name="addedKeys">The added keys.</param>
        private static void SetAdvanceParameters(QueryBuilder queryBuilder, NameValueCollection qs, ICollection<string> addedKeys)
        {
            if (qs.AllKeys.Contains(QueryStringParameter.Sort, StringComparer.Ordinal))
            {
                ParseSorting(queryBuilder, qs[QueryStringParameter.Sort]);
                addedKeys.Add(QueryStringParameter.Sort);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.Field, StringComparer.Ordinal))
            {
                ParseField(queryBuilder, qs[QueryStringParameter.Field]);
                addedKeys.Add(QueryStringParameter.Field);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.FacetMinimumCount, StringComparer.Ordinal))
            {
                if (queryBuilder.Facet == null)
                {
                    queryBuilder.Facet = new FacetParameters();
                }
                queryBuilder.Facet.MinCount = Convert.ToInt32(qs[QueryStringParameter.FacetMinimumCount], CultureInfo.InvariantCulture);
                addedKeys.Add(QueryStringParameter.FacetMinimumCount);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.FacetLimit, StringComparer.Ordinal))
            {
                if (queryBuilder.Facet == null)
                {
                    queryBuilder.Facet = new FacetParameters();
                }
                queryBuilder.Facet.Limit = Convert.ToInt32(qs[QueryStringParameter.FacetLimit], CultureInfo.InvariantCulture);
                addedKeys.Add(QueryStringParameter.FacetLimit);
            }
            if (qs.AllKeys.Contains(QueryStringParameter.QueryOperator, StringComparer.Ordinal))
            {
                if (string.Equals(qs[QueryStringParameter.QueryOperator], QueryOperator.And, StringComparison.Ordinal) || string.Equals(qs[QueryStringParameter.QueryOperator], QueryOperator.Or, StringComparison.Ordinal))
                {
                    queryBuilder.QueryOperator = qs[QueryStringParameter.QueryOperator];
                }
                addedKeys.Add(QueryStringParameter.QueryOperator);
            }
        }

        #endregion
    }
}
