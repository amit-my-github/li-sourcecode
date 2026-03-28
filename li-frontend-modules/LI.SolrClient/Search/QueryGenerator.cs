using LI.SolrClient.Core;
using LI.SolrClient.Query;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Search.Facet.FacetSerializers;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.SolrClient.Search
{
    /// <summary>
    /// Query generator class
    /// </summary>
    public class QueryGenerator : IQueryGenerator
    {
        #region Member variables

        /// <summary>
        /// The query serializer
        /// </summary>
        private readonly ISolrQuerySerializer _querySerializer;

        /// <summary>
        /// The facet serializer
        /// </summary>
        private readonly ISolrFacetSerializer _facetSerializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryGenerator"/> class.
        /// </summary>
        /// <param name="querySerializer">The query serializer.</param>
        /// <param name="facetSerializer">The facet serializer.</param>
        public QueryGenerator(ISolrQuerySerializer querySerializer, ISolrFacetSerializer facetSerializer)
        {
            _querySerializer = querySerializer;
            _facetSerializer = facetSerializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets Solr parameters for all defined query options.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <returns>
        /// Returns solr parameters
        /// </returns>
        public IEnumerable<KeyValuePair<string, string>> GetAllParameters(QueryBuilder queryBuilder)
        {
            if (queryBuilder == null)
            {
                yield break;
            }
            if (!queryBuilder.EchoParams)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.EchoParams, "none");
            }
            if (!string.IsNullOrWhiteSpace(queryBuilder.RequestHandler))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.RequestHandler, queryBuilder.RequestHandler);
            }
            if (!string.IsNullOrWhiteSpace(queryBuilder.DefaultField))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.DefaultField, queryBuilder.DefaultField);
            }
            if (!string.IsNullOrWhiteSpace(queryBuilder.QueryParser))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.QueryParser, queryBuilder.QueryParser);
            }
            if (!string.IsNullOrWhiteSpace(queryBuilder.QueryOperator) && (string.Equals(queryBuilder.QueryOperator, QueryOperator.And, StringComparison.Ordinal) || string.Equals(queryBuilder.QueryOperator, QueryOperator.Or, StringComparison.Ordinal)))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.QueryOperator, queryBuilder.QueryOperator);
            }
            if (queryBuilder.ShardParameters != null && queryBuilder.ShardParameters.Shards.Count > 0)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.Shards, queryBuilder.ShardParameters.ToString());
            }
            yield return GetQueryParameter(queryBuilder);

            foreach (var p in GetQueryField(QueryStringParameter.QueryField, queryBuilder.QueryFields))
            {
                yield return p;
            }

            if (queryBuilder.Start.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.Start, queryBuilder.Start.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (queryBuilder.Rows.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.Rows, queryBuilder.Rows.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (queryBuilder.OrderBy != null && queryBuilder.OrderBy.Count > 0)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.Sort, string.Join(",", queryBuilder.OrderBy.Select(x => x.ToString()).ToArray()));
            }
            if (queryBuilder.Fields != null && queryBuilder.Fields.Count > 0)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.Field, string.Join(",", queryBuilder.Fields));
            }

            foreach (var p in GetFilterQueries(QueryStringParameter.Filter, queryBuilder.FilterQueries))
            {
                yield return p;
            }

            foreach (var p in GetFilterQueries(QueryStringParameter.ExcludedFilter, queryBuilder.ExcludedFilterQueries))
            {
                yield return p;
            }

            foreach (var p in GetFacetFieldOptions(queryBuilder.Facet))
            {
                yield return p;
            }

            foreach (var p in GetGroupingQueryOptions(queryBuilder.Grouping))
            {
                yield return p;
            }

            foreach (var p in GetSpellcheckQueryOptions(queryBuilder.Spellchecking))
            {
                yield return p;
            }

            foreach (var p in GetResultCollapsingQueryOptions(queryBuilder.ResultCollapsing))
            {
                yield return p;
            }

            foreach (var p in GetResultExpandingQueryOptions(queryBuilder.ResultExpanding))
            {
                yield return p;
            }

            foreach (var p in GetHighlightingQueryOptions(queryBuilder.Highlighting))
            {
                yield return p;
            }
            foreach (var p in GetMoreLikeThisQueryOptions(queryBuilder.MoreLikeThis))
            {
                yield return p;
            }
            if (!string.IsNullOrWhiteSpace(queryBuilder.Caller))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.Caller, queryBuilder.Caller);
            }
            if (queryBuilder.ExtraParams != null)
            {
                foreach (var p in queryBuilder.ExtraParams)
                {
                    yield return p;
                }
            }
            if (queryBuilder.ExtraQueries != null)
            {
                foreach (var p in GetExtraQueries(queryBuilder.ExtraQueries))
                {
                    yield return p;
                }
            }
        }

        /// <summary>
        /// Gets the query parameter.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <returns>
        /// Returns query parameter
        /// </returns>
        private KeyValuePair<string, string> GetQueryParameter(QueryBuilder queryBuilder)
        {
            var query = _querySerializer.Serialize(queryBuilder.Query);
            return (string.Equals(queryBuilder.QueryParser, QueryParser.DisMax, StringComparison.Ordinal) || string.Equals(queryBuilder.QueryParser, QueryParser.ExtendedDisMax, StringComparison.Ordinal)) && string.Equals(query, "*:*", StringComparison.Ordinal)
                ? KeyValuePairHelper.Create(QueryStringParameter.AlternativeQuery, query)
                : KeyValuePairHelper.Create(QueryStringParameter.Query, query);
        }

        /// <summary>
        /// Gets Solr parameters for defined filter queries.
        /// </summary>
        /// <param name="parameter">The parameter.</param>
        /// <param name="filterQueries">The filter queries.</param>
        /// <returns>
        /// Returns filter queries
        /// </returns>
        private IEnumerable<KeyValuePair<string, string>> GetFilterQueries(string parameter, ICollection<ISolrQuery> filterQueries)
        {
            if (filterQueries == null || filterQueries.Count == 0)
            {
                yield break;
            }
            foreach (var fq in filterQueries)
            {
                yield return new KeyValuePair<string, string>(parameter, _querySerializer.Serialize(fq));
            }
        }

        /// <summary>
        /// ets Solr parameters for facet queries
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns facet queries
        /// </returns>
        private IEnumerable<KeyValuePair<string, string>> GetFacetFieldOptions(FacetParameters parameters)
        {
            if (parameters == null)
            {
                yield break;
            }
            if (parameters.Facets == null || parameters.Facets.Count == 0)
            {
                yield break;
            }

            yield return KeyValuePairHelper.Create(QueryStringParameter.Facet, true.ToString().ToLowerInvariant());

            foreach (var fq in parameters.Facets)
            {
                foreach (var fqv in _facetSerializer.Serialize(fq))
                {
                    yield return fqv;
                }
            }

            if (!string.IsNullOrWhiteSpace(parameters.Prefix))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.FacetPrefix, parameters.Prefix);
            }
            if (!string.IsNullOrWhiteSpace(parameters.Sort))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.FacetSort, parameters.Sort.ToLowerInvariant());
            }
            if (parameters.Limit.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.FacetLimit, parameters.Limit.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.Offset.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.FacetOffset, parameters.Offset.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MinCount.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.FacetMinimumCount, parameters.MinCount.Value.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the grouping query options.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns grouping query options
        /// </returns>
        private IEnumerable<KeyValuePair<string, string>> GetGroupingQueryOptions(GroupingParameters parameters)
        {
            if (parameters == null)
            {
                yield break;
            }

            yield return KeyValuePairHelper.Create(QueryStringParameter.Group, true.ToString().ToLowerInvariant());

            if (parameters.Fields != null)
            {
                foreach (var groupfield in parameters.Fields)
                {
                    if (string.IsNullOrWhiteSpace(groupfield))
                        continue;
                    yield return KeyValuePairHelper.Create(QueryStringParameter.GroupField, groupfield);
                }
            }

            if (parameters.Limit.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.GroupLimit, parameters.Limit.ToString());

            if (parameters.Offset.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.GroupOffset, parameters.Offset.ToString());

            if (parameters.Main.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.GroupMain, parameters.Main.ToString().ToLowerInvariant());

            if (parameters.Query != null)
            {
                foreach (var query in parameters.Query.Where(query => query != null))
                {
                    yield return KeyValuePairHelper.Create(QueryStringParameter.GroupQuery, _querySerializer.Serialize(query));
                }
            }

            if (!string.IsNullOrWhiteSpace(parameters.Func))
                yield return KeyValuePairHelper.Create(QueryStringParameter.GroupFunction, parameters.Func);

            if (parameters.OrderBy != null && parameters.OrderBy.Count > 0)
                yield return KeyValuePairHelper.Create(QueryStringParameter.GroupSort, string.Join(",", parameters.OrderBy.Select(x => x.ToString()).ToArray()));

            if (parameters.Ngroups.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.GroupNGroups, parameters.Ngroups.ToString().ToLowerInvariant());

            if (parameters.Truncate.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.GroupTruncate, parameters.Truncate.ToString().ToLowerInvariant());

            if (parameters.CachePercent.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.GroupCachePercent, parameters.CachePercent.ToString());

            yield return KeyValuePairHelper.Create(QueryStringParameter.GroupFormat, parameters.Format.ToString().ToLowerInvariant());
        }

        /// <summary>
        /// Gets the spellcheck query options.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns spellcheck query options
        /// </returns>
        private static IEnumerable<KeyValuePair<string, string>> GetSpellcheckQueryOptions(SpellcheckParameters parameters)
        {
            if (parameters == null)
            {
                yield break;
            }

            yield return KeyValuePairHelper.Create(QueryStringParameter.Spellcheck, true.ToString().ToLowerInvariant());
            if (!string.IsNullOrWhiteSpace(parameters.Query))
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckQuery, parameters.Query);
            if (parameters.Build.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckBuild, parameters.Build.ToString().ToLowerInvariant());
            if (parameters.Collate.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckCollate, parameters.Collate.ToString().ToLowerInvariant());
            if (parameters.Count.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckCount, parameters.Count.ToString());
            if (!string.IsNullOrWhiteSpace(parameters.Dictionary))
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckDictionary, parameters.Dictionary);
            if (parameters.OnlyMorePopular.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckOnlyMorePopular, parameters.OnlyMorePopular.ToString().ToLowerInvariant());
            if (parameters.Reload.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckReload, parameters.Reload.ToString().ToLowerInvariant());
            if (parameters.ExtendedResults.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckExtendedResults, parameters.ExtendedResults.ToString().ToLowerInvariant());
            if (parameters.MaxCollations.HasValue)
                yield return KeyValuePairHelper.Create(QueryStringParameter.SpellcheckMaxCollations, parameters.MaxCollations.ToString());
        }

        /// <summary>
        /// Gets the result collapsing query options.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns result collapsing query options
        /// </returns>
        private static IEnumerable<KeyValuePair<string, string>> GetResultCollapsingQueryOptions(ResultCollapsingParameters parameters)
        {
            if (parameters == null)
            {
                yield break;
            }
            yield return new KeyValuePair<string, string>(QueryStringParameter.Filter, SerializeResultCollapsingParameters(parameters));
        }

        /// <summary>
        /// Gets the result expanding query options.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns result expanding query options
        /// </returns>
        private IEnumerable<KeyValuePair<string, string>> GetResultExpandingQueryOptions(ResultExpandingParameters parameters)
        {
            if (parameters == null)
            {
                yield break;
            }

            yield return KeyValuePairHelper.Create(QueryStringParameter.Expand, true.ToString().ToLowerInvariant());
            if (parameters.Rows.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.ExpandRows, parameters.Rows.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.OrderBy != null && parameters.OrderBy.Count > 0)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.ExpandSort, string.Join(",", parameters.OrderBy.Select(x => x.ToString()).ToArray()));
            }
            if (parameters.Query != null)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.ExpandQuery, _querySerializer.Serialize(parameters.Query));
            }
            if (parameters.FilterQueries != null && parameters.FilterQueries.Count > 0)
            {
                foreach (var query in parameters.FilterQueries.Where(query => query != null))
                {
                    yield return KeyValuePairHelper.Create(QueryStringParameter.ExpandFilter, _querySerializer.Serialize(query));
                }
            }
        }

        /// <summary>
        /// Gets the highlighting query options.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns highlighting query options
        /// </returns>
        private IEnumerable<KeyValuePair<string, string>> GetHighlightingQueryOptions(HighlightingParameters parameters)
        {
            if (parameters == null)
            {
                yield break;
            }

            yield return KeyValuePairHelper.Create(QueryStringParameter.Highlighting, true.ToString().ToLowerInvariant());
            if (parameters.Query != null)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingQuery, _querySerializer.Serialize(parameters.Query));
            }
            if (!string.IsNullOrWhiteSpace(parameters.QueryParser))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingQueryParser, parameters.QueryParser);
            }
            if (parameters.Fields != null && parameters.Fields.Count > 0)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingFields, string.Join(",", parameters.Fields));
            }
            if (parameters.Snippets.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingSnippets, parameters.Snippets.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.FragmentSize.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingFragmentSize, parameters.FragmentSize.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MergeContiguous.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingMergeContiguous, parameters.MergeContiguous.ToString().ToLowerInvariant());
            }
            if (parameters.RequireFieldMatch.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingRequireFieldMatch, parameters.RequireFieldMatch.ToString().ToLowerInvariant());
            }
            if (parameters.MaxAnalyzedChars.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingMaxAnalyzedChars, parameters.MaxAnalyzedChars.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MaxMultivaluedToExamine.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingMaxMultivaluedToExamine, parameters.MaxMultivaluedToExamine.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MaxMultivaluedToMatch.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingMaxMultivaluedToMatch, parameters.MaxMultivaluedToMatch.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrWhiteSpace(parameters.AlternateField))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingAlternateField, parameters.AlternateField);
            }
            if (parameters.MaxAlternateFieldLength.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingMaxAlternateFieldLength, parameters.MaxAlternateFieldLength.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.HighlightAlternate.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightAlternate, parameters.HighlightAlternate.ToString().ToLowerInvariant());
            }
            if (!string.IsNullOrWhiteSpace(parameters.Formatter))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingFormatter, parameters.Formatter);
            }
            if (!string.IsNullOrWhiteSpace(parameters.SimplePreFormatter))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingSimplePre, parameters.SimplePreFormatter);
            }
            if (!string.IsNullOrWhiteSpace(parameters.SimplePostFormatter))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingSimplePost, parameters.SimplePostFormatter);
            }
            if (!string.IsNullOrWhiteSpace(parameters.Fragmenter))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingFragmenter, parameters.Fragmenter);
            }
            if (parameters.UsePhraseHighlighter.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.UsePhraseHighlighter, parameters.UsePhraseHighlighter.ToString().ToLowerInvariant());
            }
            if (parameters.HighlightMultipleTerm.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightMultipleTerm, parameters.HighlightMultipleTerm.ToString().ToLowerInvariant());
            }
            if (parameters.RegexSlop.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingRegexSlop, parameters.RegexSlop.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrWhiteSpace(parameters.RegexPattern))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingRegexPattern, parameters.RegexPattern);
            }
            if (parameters.RegexMaxAnalyzedChars.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingRegexMaxAnalyzedChars, parameters.RegexMaxAnalyzedChars.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.PreserveMultiple.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingPreserveMultiple, parameters.PreserveMultiple.ToString().ToLowerInvariant());
            }
            if (parameters.UseFastVectorHighlighter.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.UseFastVectorHighlighter, parameters.UseFastVectorHighlighter.ToString().ToLowerInvariant());
            }
            if (!string.IsNullOrWhiteSpace(parameters.TagPre))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingTagPre, parameters.TagPre);
            }
            if (!string.IsNullOrWhiteSpace(parameters.TagPost))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingTagPost, parameters.TagPost);
            }
            if (parameters.PhraseLimit.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingPhraseLimit, parameters.PhraseLimit.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrWhiteSpace(parameters.FragListBuilder))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingFragListBuilder, parameters.FragListBuilder);
            }
            if (!string.IsNullOrWhiteSpace(parameters.FragmentsBuilder))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingFragmentsBuilder, parameters.FragmentsBuilder);
            }
            if (!string.IsNullOrWhiteSpace(parameters.TagEllipsis))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingTagEllipsis, parameters.TagEllipsis);
            }
            if (!string.IsNullOrWhiteSpace(parameters.MultivaluedSeparatorChar))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingMultivaluedSeparatorChar, parameters.MultivaluedSeparatorChar);
            }
            if (parameters.DefaultSummary.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingDefaultSummary, parameters.DefaultSummary.ToString().ToLowerInvariant());
            }
            if (!string.IsNullOrWhiteSpace(parameters.Encoder))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingEncoder, parameters.Encoder);
            }
            if (parameters.ScoreK1.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingScoreK1, parameters.ScoreK1.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.ScoreB.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingScoreB, parameters.ScoreB.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.ScorePivot.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingScorePivot, parameters.ScorePivot.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrWhiteSpace(parameters.BsLanguage))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingBsLanguage, parameters.BsLanguage);
            }
            if (!string.IsNullOrWhiteSpace(parameters.BsCountry))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingBsCountry, parameters.BsCountry);
            }
            if (!string.IsNullOrWhiteSpace(parameters.BsVariant))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingBsVariant, parameters.BsVariant);
            }
            if (!string.IsNullOrWhiteSpace(parameters.BsType))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.HighlightingBsType, parameters.BsType);
            }
        }

        /// <summary>
        /// Gets the more like this query options.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>Returns more like this query options</returns>
        private IEnumerable<KeyValuePair<string, string>> GetMoreLikeThisQueryOptions(MoreLikeThisParameters parameters)
        {
            if (parameters == null)
            {
                yield break;
            }
            if (parameters.Fields != null && parameters.Fields.Count > 0)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisFields, string.Join(",", parameters.Fields));
            }
            if (parameters.MinimumTermFrequency.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMinimumTermFrequency, parameters.MinimumTermFrequency.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MinimumDocumentFrequency.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMinimumDocumentFrequency, parameters.MinimumDocumentFrequency.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MaximumDocumentFrequency.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMaximumDocumentFrequency, parameters.MaximumDocumentFrequency.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MinimumWordLength.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMinimumWordLength, parameters.MinimumWordLength.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MaximumWordLength.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMaximumWordLength, parameters.MaximumWordLength.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MaximumNumberOfQueryTerms.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMaximumNumberOfQueryTerms, parameters.MaximumNumberOfQueryTerms.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.MaximumNumberOfTokensToParse.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMaximumNumberOfTokensToParse, parameters.MaximumNumberOfTokensToParse.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (parameters.Boost.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisBoost, parameters.Boost.ToString().ToLowerInvariant());
            }
            foreach (var p in GetQueryField(QueryStringParameter.MoreLikeThisQueryFields, parameters.QueryFields))
            {
                yield return p;
            }
            if (parameters.IncludeMatch.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisIncludeMatch, parameters.IncludeMatch.ToString().ToLowerInvariant());
            }
            if (parameters.MatchOffset.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMatchOffset, parameters.MatchOffset.Value.ToString(CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrWhiteSpace(parameters.InterestingTerms))
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisInterestingTerms, parameters.InterestingTerms);
            }
        }
        
        /// <summary>
        /// Gets the extra queries.
        /// </summary>
        /// <param name="extraQueries">The extra queries.</param>
        /// <returns>
        /// Returns queries
        /// </returns>
        private IEnumerable<KeyValuePair<string, string>> GetExtraQueries(ICollection<KeyValuePair<string, ISolrQuery>> extraQueries)
        {
            if (extraQueries == null || extraQueries.Count == 0)
            {
                yield break;
            }
            foreach (var fq in extraQueries)
            {
                yield return new KeyValuePair<string, string>(fq.Key, _querySerializer.Serialize(fq.Value));
            }
        }

        /// <summary>
        /// Gets the query field.
        /// </summary>
        /// <param name="parameter">The parameter.</param>
        /// <param name="queryFields">The query fields.</param>
        /// <returns>
        /// Returns query field
        /// </returns>
        private static IEnumerable<KeyValuePair<string, string>> GetQueryField(string parameter, ICollection<QueryField> queryFields)
        {
            if (queryFields == null || queryFields.Count == 0)
            {
                yield break;
            }
            yield return KeyValuePairHelper.Create(parameter, SerializeQueryFields(queryFields));
        }

        /// <summary>
        /// Serializes the result collapsing parameters.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns serialized string
        /// </returns>
        private static string SerializeResultCollapsingParameters(ResultCollapsingParameters parameters)
        {
            var query = new StringBuilder();
            if (parameters.Tags != null && parameters.Tags.Count > 0)
            {
                query.Append(string.Format(CultureInfo.InvariantCulture, "{{!tag={0}}}", string.Join(",", parameters.Tags)));
            }
            query.Append("{!collapse");
            query.Append(string.Format(CultureInfo.InvariantCulture, " field={0}", parameters.Field));
            if (!string.IsNullOrWhiteSpace(parameters.Min))
            {
                query.Append(string.Format(CultureInfo.InvariantCulture, " min={0}", parameters.Min));
            }
            if (!string.IsNullOrWhiteSpace(parameters.Max))
            {
                query.Append(string.Format(CultureInfo.InvariantCulture, " max={0}", parameters.Max));
            }
            if (parameters.NullPolicy.HasValue)
            {
                query.Append(string.Format(CultureInfo.InvariantCulture, " nullPolicy={0}", parameters.NullPolicy.Value.ToString().ToLower(CultureInfo.CurrentCulture)));
            }
            if (!string.IsNullOrWhiteSpace(parameters.Hint))
            {
                query.Append(string.Format(CultureInfo.InvariantCulture, " hint={0}", parameters.Hint));
            }
            if (parameters.Size.HasValue)
            {
                query.Append(string.Format(CultureInfo.InvariantCulture, " size={0}", parameters.Size.Value.ToString(CultureInfo.InvariantCulture)));
            }
            if (parameters.OrderBy != null && parameters.OrderBy.Count > 0)
            {
                query.Append(string.Format(CultureInfo.InvariantCulture, " sort='{0}'", string.Join(",", parameters.OrderBy.Select(x => x.ToString()).ToArray())));
            }
            query.Append("}");
            return query.ToString();
        }

        /// <summary>
        /// Serializes the query field.
        /// </summary>
        /// <param name="queryFields">The query fields.</param>
        /// <returns>
        /// Returns serialized query field
        /// </returns>
        private static string SerializeQueryFields(IEnumerable<QueryField> queryFields)
        {
            return string.Join(" ", queryFields.Select(f => f.ToString()).ToArray());
        }

        #endregion
        
    }
}
