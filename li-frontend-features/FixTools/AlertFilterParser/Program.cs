using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Xml;
using Lucene.Net.Analysis;
using Lucene.Net.QueryParsers;
using Lucene.Net.Search;
using Version = Lucene.Net.Util.Version;

namespace AlertFilterParser
{
    class Program
    {
        private static List<Report> reportData = new List<Report>();

        private const string Env = "DEV";

        static void Main(string[] args)
        {
            ParseAlerts();
            SaveInTable();
        }

        private static void ParseAlerts()
        {
            var alerts = GetDataSet("Select ID, FilterQueries From Alert Where MarkDeleted=0 AND IsNull(IsSaveFromNewSearch,0)=0 AND IsNull(FilterQueries,'') NOT LIKE '' AND FilterQueries NOT LIKE '<filterqueries></filterqueries>' AND FilterQueries NOT LIKE '<filterqueries />' AND FilterQueries NOT LIKE '<filterqueries/>'", ConfigurationManager.AppSettings["SqlConnectionStringRead"]);
            if (alerts != null && alerts.Tables.Count > 0)
            {
                foreach (DataRow dr in alerts.Tables[0].Rows)
                {
                    var queries = GetAlertFilterQueries(dr["FilterQueries"].ToString());
                    if (queries != null && queries.Count > 0)
                    {
                        foreach (var query in queries)
                        {
                            Parse(query, Convert.ToInt32(dr["ID"]));
                        }
                    }
                }
            }
        }

        private static void SaveInTable()
        {
            foreach (var data in reportData)
            {
                ExecuteNonQuery("INSERT INTO AlertMigrationFilterData ([Environment],[AlertId],[Field],[Value]) VALUES (@Environment,@AlertId,@Field,@Value)", ConfigurationManager.AppSettings["SqlConnectionStringWrite"], new List<SqlParameter> {new SqlParameter() {ParameterName = "@Environment", Value = Env }, new SqlParameter() {ParameterName = "@AlertId", Value = data.AlertId}, new SqlParameter() {ParameterName = "@Field", Value = data.Field}, new SqlParameter() {ParameterName = "@Value", Value = data.Value}});
            }
        }

        private static ICollection<string> GetAlertFilterQueries(string filterQuery)
        {
            if (!string.IsNullOrWhiteSpace(filterQuery))
            {
                var dsFilterQuery = new DataSet();
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(filterQuery);
                var xmlReader = new XmlNodeReader(xmlDoc);
                dsFilterQuery.ReadXml(xmlReader);
                if (dsFilterQuery.Tables.Count > 0 && dsFilterQuery.Tables[0].Columns.Contains("FQ"))
                {
                    return (from DataRow dr in dsFilterQuery.Tables[0].Rows where !string.IsNullOrWhiteSpace(dr["FQ"].ToString()) select WebUtility.UrlDecode(dr["FQ"].ToString().Trim())).ToList();
                }
            }
            return null;
        }

        private static void Parse(string rawQuery, int alertId)
        {
            Console.WriteLine("==================================================================================================");
            Console.WriteLine("Query: " + rawQuery);
            BooleanQuery.MaxClauseCount = 1000000;
            var qp = new QueryParser(Version.LUCENE_30, "ID", new KeywordAnalyzer());
            var q = qp.Parse(rawQuery);
            var analyzedQuery = ParseQuery(q);

            Print(analyzedQuery, string.Empty, alertId);
        }

        private static void Print(AnalyzedQuery analyzedQuery, string pad, int alertId)
        {
            Console.WriteLine(pad + "-------------------------");
            Console.WriteLine(pad + "QueryType: " + analyzedQuery.QueryType);
            if (!string.IsNullOrWhiteSpace(analyzedQuery.QueryOperator))
            {
                Console.WriteLine(pad + "QueryOperator: " + analyzedQuery.QueryOperator);
            }
            Console.WriteLine(pad + "IsNegative: " + analyzedQuery.IsNegative);
            foreach (var fieldValue in analyzedQuery.FieldValues)
            {
                Console.WriteLine(pad + "Field: " + fieldValue.Field);
                Console.WriteLine(pad + "Value: " + fieldValue.Value);
                reportData.Add(new Report { Field = fieldValue.Field, Value = fieldValue.Value, AlertId = alertId });
            }
            foreach (var aq in analyzedQuery.AnalyzedQueries)
            {
                Print(aq, pad + "    ", alertId);
            }
        }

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
                var query = (MatchAllDocsQuery)q;
            }
            else if (queryType == typeof(TermRangeQuery))
            {
                var query = (TermRangeQuery)q;
                var fv = new FieldValue { Field = query.Field };
                fv.Value = BuildRange(SerializeValue(query.LowerTerm),
                    SerializeValue(query.UpperTerm),
                    query.IncludesLower,
                    query.IncludesUpper
                    );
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
        /// <param name="inclusiveFrom">if set to <c>true</c> [inclusive from].</param>
        /// <param name="inclusiveTo">if set to <c>true</c> [inclusive to].</param>
        /// <returns>
        /// Returns rang query
        /// </returns>
        public static string BuildRange(string @from, string @to, bool inclusiveFrom, bool inclusiveTo)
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

        private static DataSet GetDataSet(string query, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                SqlCommand command = null;
                SqlDataAdapter adapter = null;
                try
                {
                    connection.Open();
                    command = new SqlCommand(query, connection) { CommandTimeout = 0 };
                    adapter = new SqlDataAdapter(command);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    return ds;
                }
                finally
                {
                    adapter?.Dispose();
                    command?.Dispose();
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        private static void ExecuteNonQuery(string query, string connectionString, List<SqlParameter> parameters)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                SqlCommand command = null;
                try
                {
                    connection.Open();
                    command = new SqlCommand(query, connection) { CommandTimeout = 0 };
                    if (parameters != null && parameters.Count > 0)
                    {
                        command.Parameters.AddRange(parameters.ToArray());
                    }
                    command.ExecuteNonQuery();
                }
                finally
                {
                    command?.Dispose();
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }
    }

    public class AnalyzedQuery
    {
        public AnalyzedQuery()
        {
            FieldValues = new List<FieldValue>();
            AnalyzedQueries = new List<AnalyzedQuery>();
        }

        public string QueryType { get; set; }

        public string QueryOperator { get; set; }

        public bool IsNegative { get; set; }

        public ICollection<FieldValue> FieldValues { get; set; }

        public ICollection<AnalyzedQuery> AnalyzedQueries { get; set; }
    }

    public class FieldValue
    {
        public string Field { get; set; }

        public string Value { get; set; }
    }

    public class Report
    {
        public int AlertId { get; set; }

        public string Field { get; set; }

        public string Value { get; set; }
    }
}
