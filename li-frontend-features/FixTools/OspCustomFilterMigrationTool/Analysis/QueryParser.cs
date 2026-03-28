using System;
using System.Globalization;
using System.Linq;
using Lucene.Net.Analysis;
using Lucene.Net.Search;
using Version = Lucene.Net.Util.Version;

namespace OspCustomFilterMigrationTool.Analysis
{
    /// <summary>
    /// Query parser class
    /// </summary>
    public static class QueryParser
    {
        /// <summary>
        /// Parses the specified raw query.
        /// </summary>
        /// <param name="rawQuery">The raw query.</param>
        /// <returns>Return analyzed query</returns>
        public static AnalyzedQuery Parse(string rawQuery)
        {
            BooleanQuery.MaxClauseCount = 1000000;
            var qp = new Lucene.Net.QueryParsers.QueryParser(Version.LUCENE_30, "ID", new KeywordAnalyzer());
            var q = qp.Parse(rawQuery);
            var analyzedQuery = ParseQuery(q);
            analyzedQuery.RawQuery = rawQuery;
            return analyzedQuery;
        }

        /// <summary>
        /// Parses the query.
        /// </summary>
        /// <param name="q">The q.</param>
        /// <returns>Return analyzed query</returns>
        /// <exception cref="System.Exception">Unable to parse</exception>
        private static AnalyzedQuery ParseQuery(Query q)
        {
            var analyzedQuery = new AnalyzedQuery();

            var queryType = q.GetType();
            analyzedQuery.QueryType = queryType.Name.ToUpper(CultureInfo.InvariantCulture);

            if (queryType == typeof(TermQuery))
            {
                var query = (TermQuery)q;
                var fv = new FieldValue { Field = query.Term.Field, Value = query.Term.Text };
                analyzedQuery.FieldValues.Add(fv);
            }
            else if (queryType == typeof(BooleanQuery))
            {
                var query = (BooleanQuery)q;
                if (query.Clauses != null && query.Clauses.Count > 0)
                {
                    foreach (var queryClause in query.Clauses)
                    {
                        var data = ParseQuery(queryClause.Query);
                        data.IsNegative = queryClause.IsProhibited;
                        analyzedQuery.AnalyzedQueries.Add(data);
                    }
                    analyzedQuery.QueryOperator = query.Clauses.First().IsRequired ? "AND" : "OR";
                }
            }
            else if (queryType == typeof(PrefixQuery))
            {
                var query = (PrefixQuery)q;
                var term = query.Prefix;
                if (term != null)
                {
                    var fv = new FieldValue { Field = term.Field, Value = term.Text };
                    analyzedQuery.FieldValues.Add(fv);
                }
            }
            else if (queryType == typeof(MatchAllDocsQuery))
            {
                //*:*
                //var query = (MatchAllDocsQuery)q;
            }
            else if (queryType == typeof(TermRangeQuery))
            {
                var query = (TermRangeQuery)q;
                var fv = new FieldValue
                {
                    Field = query.Field,
                    Value = BuildRange(SerializeValue(query.LowerTerm),
                        SerializeValue(query.UpperTerm),
                        query.IncludesLower,
                        query.IncludesUpper
                        )
                };
                analyzedQuery.FieldValues.Add(fv);
            }
            else
            {
                throw new Exception("Unable to parse");
            }
            return analyzedQuery;
        }

        /// <summary>
        /// Builds the range.
        /// </summary>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <param name="inclusiveFrom">if set to <c>true</c> inclusive from.</param>
        /// <param name="inclusiveTo">if set to <c>true</c> inclusive to.</param>
        /// <returns></returns>
        private static string BuildRange(string @from, string @to, bool inclusiveFrom, bool inclusiveTo)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}{1} TO {2}{3}", inclusiveFrom ? "[" : "{", @from, to, inclusiveTo ? "]" : "}");
        }

        /// <summary>
        /// Serializes the value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns serialized value
        /// </returns>
        private static string SerializeValue(object value)
        {
            return value?.ToString() ?? "*";
        }
    }
}
