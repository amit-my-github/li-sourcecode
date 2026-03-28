using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace OspCustomFilterMigrationTool.Analysis
{
    /// <summary>
    /// Query converter class
    /// </summary>
    public static class QueryConverter
    {
        /// <summary>
        /// As is fields
        /// </summary>
        private static readonly List<string> AsIsFields = new List<string> {"Authors", "IssueNumber", "IssueYear", "IssuingInstitution", "LawArea", "LawName", "ParlDossierNumber", "PublicationDateYear", "Search_FC", "SearchNumber_2", "Source", "DateAdded", "EnactmentDate", "PublicationDate" };

        /// <summary>
        /// The ignore fields
        /// </summary>
        private static readonly List<string> IgnoreFields = new List<string> { "Authors_Search", "ID" };

        /// <summary>
        /// The date fields
        /// </summary>
        private static readonly List<string> DateFields = new List<string> { "DateAdded", "EnactmentDate", "PublicationDate" };

        /// <summary>
        /// The field value separator
        /// </summary>
        private const string FieldValueSeparator = ":";

        /// <summary>
        /// The multiple filter value separator
        /// </summary>
        private const string MultipleFilterValueSeparator = "$$";
        
        /// <summary>
        /// Converts the specified analyzed query.
        /// </summary>
        /// <param name="analyzedQuery">The analyzed query.</param>
        /// <param name="migrationDatas">The migration datas.</param>
        /// <returns>Returns Converted Query</returns>
        public static ConvertedQuery Convert(AnalyzedQuery analyzedQuery, ICollection<MigrationData> migrationDatas)
        {
            var result = new ConvertedQuery();
            if (analyzedQuery != null)
            {
                result.OldQuery = analyzedQuery.RawQuery;
                if (ConvertParlDossierFilter(result))
                {
                    result.Status = ConvertStatus.Success;
                    return result;
                }
                switch (analyzedQuery.QueryType)
                {
                    case "BOOLEANQUERY":
                        ConvertBooleanQuery(analyzedQuery, migrationDatas, result);
                        break;
                    case "TERMQUERY":
                        ConvertTermQuery(analyzedQuery, migrationDatas, result);
                        break;
                    case "TERMRANGEQUERY":
                        if (analyzedQuery.FieldValues != null && analyzedQuery.FieldValues.Count > 0)
                        {
                            var mapResult = GetMapping(analyzedQuery.FieldValues.First(), migrationDatas);
                            if (mapResult.Status == MapStatus.Success)
                            {
                                var isNegative = analyzedQuery.IsNegative;
                                ConvertRangeFilter(result, mapResult, isNegative);
                            }
                            else if (mapResult.Status == MapStatus.Ignored)
                            {
                                result.Status = ConvertStatus.Skiped;
                            }
                            else
                            {
                                result.Status = ConvertStatus.Failed;
                            }
                        }
                        break;
                    case "PREFIXQUERY":
                        result.Status = ConvertStatus.Skiped;
                        break;
                    case "MATCHALLDOCSQUERY":
                        result.Status = ConvertStatus.Skiped;
                        break;
                }
            }
            return result;
        }

        private static bool ConvertParlDossierFilter(ConvertedQuery result)
        {
            var status = false;
            var parlDossRegex = new Regex("^[\\(]*Jurisdiction\\:\"Nederland\" AND DocumentType\\:\"Officiële publicaties\"(?: AND DocumentSubType\\:\"Kamerstukken\")? AND ParlDossierNumber\\:(?<num>[0-9]{5})[\\*]*[\\)]*$");
            var matches = parlDossRegex.Matches(result.OldQuery);
            if (matches.Count > 0)
            {
                foreach (Match mt in matches)
                {
                    var param = mt.Groups["num"];
                    if (!string.IsNullOrWhiteSpace(param?.Value))
                    {
                        result.Queries.Add($"/*{param.Value}*/ParlDossierNumber:{param.Value}");
                        status = true;
                    }
                }
            }
            return status;
        }

        private static void ConvertTermQuery(AnalyzedQuery analyzedQuery, ICollection<MigrationData> migrationDatas, ConvertedQuery result)
        {
            if (analyzedQuery.FieldValues != null && analyzedQuery.FieldValues.Count > 0)
            {
                var mapResult = GetMapping(analyzedQuery.FieldValues.First(), migrationDatas);
                if (mapResult.Status == MapStatus.Success)
                {
                    result.Status = ConvertStatus.Success;
                    result.Queries.Add((analyzedQuery.IsNegative ? "-" : string.Empty) + GetQuery(mapResult.Field, new List<string> {mapResult.Value}));
                }
                else if (mapResult.Status == MapStatus.Ignored)
                {
                    result.Status = ConvertStatus.Skiped;
                }
                else
                {
                    result.Status = ConvertStatus.Failed;
                }
            }
        }

        private static void ConvertBooleanQuery(AnalyzedQuery analyzedQuery, ICollection<MigrationData> migrationDatas, ConvertedQuery result)
        {
            if (analyzedQuery.AnalyzedQueries != null && analyzedQuery.AnalyzedQueries.Count > 0)
            {
                var groups = analyzedQuery.AnalyzedQueries.GroupBy(x => x.QueryType).Select(x => new KeyValuePair<string, List<AnalyzedQuery>>(x.Key, x.ToList())).ToList();
                if (groups.Count == 1)
                {
                    var group = groups.First();
                    ProcessQueryGroup(analyzedQuery, migrationDatas, result, @group);
                }
                else
                {
                    if (string.Equals(analyzedQuery.QueryOperator, "AND", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (var group in groups)
                        {
                            ProcessQueryGroup(analyzedQuery, migrationDatas, result, @group);
                            if (result.Status == ConvertStatus.Failed)
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        var fields = new List<string>();
                        foreach (var group in groups)
                        {
                            GetFields(group, fields);
                        }
                        fields = fields.Distinct().ToList();
                        if (fields.Count == 1 && (DateFields.Contains(fields.First()) || IgnoreFields.Contains(fields.First())))
                        {
                            result.Status = ConvertStatus.Skiped;
                        }
                    }
                }
            }
        }

        private static void GetFields(KeyValuePair<string, List<AnalyzedQuery>> group, List<string> fields)
        {
            if (string.Equals(@group.Key, "TERMQUERY", StringComparison.OrdinalIgnoreCase) || string.Equals(@group.Key, "TERMRANGEQUERY", StringComparison.OrdinalIgnoreCase))
            {
                fields.AddRange(@group.Value.Select(x => x.FieldValues.First().Field).Distinct().ToList());
            }
        }

        private static void ProcessQueryGroup(AnalyzedQuery analyzedQuery, ICollection<MigrationData> migrationDatas, ConvertedQuery result, KeyValuePair<string, List<AnalyzedQuery>> @group)
        {
            if (string.Equals(@group.Key, "TERMQUERY", StringComparison.OrdinalIgnoreCase))
            {
                var fieldGroups = @group.Value.GroupBy(x => x.FieldValues.First().Field).Select(x => new KeyValuePair<string, List<FieldValue>>(x.Key, x.SelectMany(y => y.FieldValues).ToList())).ToList();
                if (fieldGroups.Count == 1)
                {
                    var output = fieldGroups.First().Value.Select(x => GetMapping(x, migrationDatas)).ToList();
                    if (output.Count(x => x.Status == MapStatus.Failed) == 0)
                    {
                        var values = output.Where(x => x.Status == MapStatus.Success).Select(x => x.Value).ToList();
                        if (values.Count > 0)
                        {
                            var isNagative = analyzedQuery.IsNegative || (@group.Value.Count == 1 && @group.Value.First().IsNegative);
                            result.Status = ConvertStatus.Success;
                            if (string.Equals(analyzedQuery.QueryOperator, "OR", StringComparison.OrdinalIgnoreCase))
                            {
                                result.Queries.Add((isNagative ? "-" : string.Empty) + GetQuery(output.First().Field, values));
                            }
                            else
                            {
                                foreach (var value in values)
                                {
                                    result.Queries.Add((isNagative ? "-" : string.Empty) + GetQuery(output.First().Field, new List<string> {value}));
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (string.Equals(analyzedQuery.QueryOperator, "AND", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (var termQuery in @group.Value)
                        {
                            ConvertTermQuery(termQuery, migrationDatas, result);
                            if (result.Status == ConvertStatus.Failed)
                            {
                                break;
                            }
                        }
                    }
                }
            }
            else if (string.Equals(@group.Key, "TERMRANGEQUERY", StringComparison.OrdinalIgnoreCase))
            {
                if (@group.Value.Count == 1 && @group.Value.First().FieldValues.Count > 0)
                {
                    var mapResult = GetMapping(@group.Value.First().FieldValues.First(), migrationDatas);
                    if (mapResult.Status == MapStatus.Success)
                    {
                        var isNegative = @group.Value.First().IsNegative;
                        ConvertRangeFilter(result, mapResult, isNegative);
                    }
                    else if (mapResult.Status == MapStatus.Ignored)
                    {
                        result.Status = ConvertStatus.Skiped;
                    }
                    else
                    {
                        result.Status = ConvertStatus.Failed;
                    }
                }
            }
            else if (string.Equals(@group.Key, "BOOLEANQUERY", StringComparison.OrdinalIgnoreCase))
            {
                if (@group.Value.Count == 1)
                {
                    if (@group.Value.First().AnalyzedQueries.Count > 0)
                    {
                        ConvertBooleanQuery(@group.Value.First(), migrationDatas, result);
                    }
                }
                else
                {
                    if (string.Equals(analyzedQuery.QueryOperator, "AND", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (var booleanQuery in @group.Value)
                        {
                            ConvertBooleanQuery(booleanQuery, migrationDatas, result);
                            if (result.Status == ConvertStatus.Failed)
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        var newAnalyzedQuery = new AnalyzedQuery {QueryOperator = "OR"};
                        foreach (var booleanQuery in @group.Value)
                        {
                            if (booleanQuery.AnalyzedQueries.Count > 0)
                            {
                                newAnalyzedQuery.AnalyzedQueries.AddRange(booleanQuery.AnalyzedQueries);
                            }
                        }
                        var groups = newAnalyzedQuery.AnalyzedQueries.GroupBy(x => x.QueryType).Select(x => new KeyValuePair<string, List<AnalyzedQuery>>(x.Key, x.ToList())).ToList();
                        if (groups.Count == 1 && string.Equals(groups.First().Key, "TERMQUERY", StringComparison.OrdinalIgnoreCase))
                        {
                            ProcessQueryGroup(newAnalyzedQuery, migrationDatas, result, groups.First());
                        }
                    }
                }
            }
            else if (string.Equals(@group.Key, "PREFIXQUERY", StringComparison.OrdinalIgnoreCase) || string.Equals(@group.Key, "MATCHALLDOCSQUERY", StringComparison.OrdinalIgnoreCase))
            {
                result.Status = ConvertStatus.Skiped;
            }
        }

        private static void ConvertRangeFilter(ConvertedQuery result, MapResult mapResult, bool isNegative)
        {
            result.Status = ConvertStatus.Success;
            if (string.Equals(mapResult.Field, "PublicationDate", StringComparison.OrdinalIgnoreCase) && (string.Equals(mapResult.Value, "[20100000 TO *]", StringComparison.OrdinalIgnoreCase) || string.Equals(mapResult.Value, "[20100101 TO *]", StringComparison.OrdinalIgnoreCase)))
            {
                result.Queries.Add((isNegative ? "-" : string.Empty) + GetQuery("PublicationYearGroup", new List<string> {"2010-heden"}));
            }
            else if (string.Equals(mapResult.Field, "PublicationDate", StringComparison.OrdinalIgnoreCase) && (string.Equals(mapResult.Value, "[20000000 TO 20091231]", StringComparison.OrdinalIgnoreCase) || string.Equals(mapResult.Value, "[20000101 TO 20091231]", StringComparison.OrdinalIgnoreCase)))
            {
                result.Queries.Add((isNegative ? "-" : string.Empty) + GetQuery("PublicationYearGroup", new List<string> {"2000-2009"}));
            }
            else if (string.Equals(mapResult.Field, "PublicationDate", StringComparison.OrdinalIgnoreCase) && (string.Equals(mapResult.Value, "[19900000 TO 19991231]", StringComparison.OrdinalIgnoreCase) || string.Equals(mapResult.Value, "[19900101 TO 19991231]", StringComparison.OrdinalIgnoreCase)))
            {
                result.Queries.Add((isNegative ? "-" : string.Empty) + GetQuery("PublicationYearGroup", new List<string> {"1990-1999"}));
            }
            else if (string.Equals(mapResult.Field, "PublicationDate", StringComparison.OrdinalIgnoreCase) && (string.Equals(mapResult.Value, "[19800000 TO 19891231]", StringComparison.OrdinalIgnoreCase) || string.Equals(mapResult.Value, "[19800101 TO 19891231]", StringComparison.OrdinalIgnoreCase)))
            {
                result.Queries.Add((isNegative ? "-" : string.Empty) + GetQuery("PublicationYearGroup", new List<string> {"1980-1989"}));
            }
            else if (string.Equals(mapResult.Field, "PublicationDate", StringComparison.OrdinalIgnoreCase) && string.Equals(mapResult.Value, "[* TO 19791231]", StringComparison.OrdinalIgnoreCase))
            {
                result.Queries.Add((isNegative ? "-" : string.Empty) + GetQuery("PublicationYearGroup", new List<string> {"<1980"}));
            }
            else
            {
                result.Status = ConvertStatus.Skiped;
                //var group = DateFields.Contains(mapResult.Field) ? "/*Datum*/" : "/*Filter*/";
                //result.Queries.Add((isNegative ? "-(" : string.Empty) + @group + GetQuery(mapResult.Field, new List<string> { mapResult.Value }) + (isNegative ? ")" : string.Empty));
            }
        }

        public static string GetQuery(string field, ICollection<string> list)
        {
            return field + FieldValueSeparator + string.Join(MultipleFilterValueSeparator, list.Distinct().Select(EscapeFieldValueSeparator).ToArray());
        }

        private static MapResult GetMapping(FieldValue fieldValue, ICollection<MigrationData> migrationDatas)
        {
            var mapResult = new MapResult();
            if (AsIsFields.Contains(fieldValue.Field))
            {
                mapResult.Status = MapStatus.Success;
                mapResult.Field = fieldValue.Field;
                mapResult.Value = fieldValue.Value;
            }
            else if (IgnoreFields.Contains(fieldValue.Field))
            {
                mapResult.Status = MapStatus.Ignored;
            }
            else if(string.Equals(fieldValue.Field, "Annotated"))
            {
                mapResult.Status = MapStatus.Success;
                mapResult.Field = fieldValue.Field;
                mapResult.Value = string.Equals(fieldValue.Value, "true", StringComparison.OrdinalIgnoreCase) ? "/*Geannoteerd*/True" : "/*Niet geannoteerd*/False";
            }
            else if (string.Equals(fieldValue.Field, "PublicationDateYear_Group", StringComparison.OrdinalIgnoreCase) && string.Equals(fieldValue.Value, "2000-heden", StringComparison.OrdinalIgnoreCase))
            {
                mapResult.Status = MapStatus.Success;
                mapResult.Field = "PublicationYearGroup";
                mapResult.Value = "2010-heden";
            }
            else if (string.Equals(fieldValue.Field, "LawSubArea"))
            {
                mapResult.Status = MapStatus.Failed;
            }
            else
            {
                var map = migrationDatas.FirstOrDefault(x => string.Equals(x.Field, fieldValue.Field, StringComparison.Ordinal) && string.Equals(x.Value, fieldValue.Value, StringComparison.OrdinalIgnoreCase));
                if (map != null)
                {
                    mapResult.Status = MapStatus.Success;
                    mapResult.Field = map.NspField;
                    mapResult.Value = map.NspValue;
                }
            }
            return mapResult;
        }

        private static string EscapeFieldValueSeparator(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? value : Regex.Replace(value, FieldValueSeparator, "\\" + FieldValueSeparator);
        }
    }
}
