namespace LI.SolrClient.Search
{
    /// <summary>
    /// Query string parameter class
    /// </summary>
    public static class QueryStringParameter
    {
        #region Common Parameters

        /// <summary>
        /// The query
        /// </summary>
        public const string Query = "q";

        /// <summary>
        /// The echo parameters
        /// </summary>
        public const string EchoParams = "echoParams";

        /// <summary>
        /// The response writer type
        /// </summary>
        public const string ResponseWriterType = "wt";

        /// <summary>
        /// The json named lists format
        /// </summary>
        public const string JsonNamedListsFormat = "json.nl";

        /// <summary>
        /// The request handler
        /// </summary>
        public const string RequestHandler = "qt";

        /// <summary>
        /// The default field
        /// </summary>
        public const string DefaultField = "df";

        /// <summary>
        /// The query parser
        /// </summary>
        public const string QueryParser = "defType";

        /// <summary>
        /// The query operator
        /// </summary>
        public const string QueryOperator = "q.op";

        /// <summary>
        /// The alternative query
        /// </summary>
        public const string AlternativeQuery = "q.alt";

        /// <summary>
        /// The query field
        /// </summary>
        public const string QueryField = "qf";

        /// <summary>
        /// The shards
        /// </summary>
        public const string Shards = "shards";

        /// <summary>
        /// The start index
        /// </summary>
        public const string Start = "start";

        /// <summary>
        /// The rows
        /// </summary>
        public const string Rows = "rows";

        /// <summary>
        /// The filter
        /// </summary>
        public const string Filter = "fq";

        /// <summary>
        /// The field
        /// </summary>
        public const string Field = "fl";

        /// <summary>
        /// The sort
        /// </summary>
        public const string Sort = "sort";

        #endregion

        #region Facet Parameters

        /// <summary>
        /// The facet
        /// </summary>
        public const string Facet = "facet";

        /// <summary>
        /// The facet field
        /// </summary>
        public const string FacetField = "facet.field";

        /// <summary>
        /// The facet query
        /// </summary>
        public const string FacetQuery = "facet.query";

        /// <summary>
        /// The facet prefix
        /// </summary>
        public const string FacetPrefix = "facet.prefix";

        /// <summary>
        /// The facet limit
        /// </summary>
        public const string FacetLimit = "facet.limit";

        /// <summary>
        /// The facet offset
        /// </summary>
        public const string FacetOffset = "facet.offset";

        /// <summary>
        /// The facet pivot
        /// </summary>
        public const string FacetPivot = "facet.pivot";

        /// <summary>
        /// The facet pivot minimum count
        /// </summary>
        public const string FacetPivotMinimumCount = "facet.pivot.mincount";

        /// <summary>
        /// The facet sort
        /// </summary>
        public const string FacetSort = "facet.sort";

        /// <summary>
        /// The facet minimum count
        /// </summary>
        public const string FacetMinimumCount = "facet.mincount";
        
        /// <summary>
        /// The json facet
        /// </summary>
        public const string JsonFacet = "json.facet";

        /// <summary>
        /// The facet range
        /// </summary>
        public const string FacetRange = "facet.range";

        /// <summary>
        /// The facet range start
        /// </summary>
        public const string FacetRangeStart = "facet.range.start";

        /// <summary>
        /// The facet range end
        /// </summary>
        public const string FacetRangeEnd = "facet.range.end";

        /// <summary>
        /// The facet range gap
        /// </summary>
        public const string FacetRangeGap = "facet.range.gap";

        /// <summary>
        /// The facet range hard end
        /// </summary>
        public const string FacetRangeHardEnd = "facet.range.hardend";

        /// <summary>
        /// The facet range include
        /// </summary>
        public const string FacetRangeInclude = "facet.range.include";

        /// <summary>
        /// The facet range other
        /// </summary>
        public const string FacetRangeOther = "facet.range.other";

        /// <summary>
        /// The facet range method
        /// </summary>
        public const string FacetRangeMethod = "facet.range.method";

        #endregion

        #region Group Parameters

        /// <summary>
        /// The group field
        /// </summary>
        public const string GroupField = "group.field";

        /// <summary>
        /// The group
        /// </summary>
        public const string Group = "group";

        /// <summary>
        /// The group limit
        /// </summary>
        public const string GroupLimit = "group.limit";

        /// <summary>
        /// The group sort
        /// </summary>
        public const string GroupSort = "group.sort";

        /// <summary>
        /// The group main
        /// </summary>
        public const string GroupMain = "group.main";

        /// <summary>
        /// The group format
        /// </summary>
        public const string GroupFormat = "group.format";

        /// <summary>
        /// The group offset
        /// </summary>
        public const string GroupOffset = "group.offset";

        /// <summary>
        /// The group query
        /// </summary>
        public const string GroupQuery = "group.query";

        /// <summary>
        /// The group function
        /// </summary>
        public const string GroupFunction = "group.func";

        /// <summary>
        /// The group n groups
        /// </summary>
        public const string GroupNGroups = "group.ngroups";

        /// <summary>
        /// The group truncate
        /// </summary>
        public const string GroupTruncate = "group.truncate";

        /// <summary>
        /// The group cache percent
        /// </summary>
        public const string GroupCachePercent = "group.cache.percent";

        #endregion

        #region Spellcheck Parameters

        /// <summary>
        /// The spellcheck
        /// </summary>
        public const string Spellcheck = "spellcheck";

        /// <summary>
        /// The spellcheck query
        /// </summary>
        public const string SpellcheckQuery = "spellcheck.q";

        /// <summary>
        /// The spellcheck build
        /// </summary>
        public const string SpellcheckBuild = "spellcheck.build";

        /// <summary>
        /// The spellcheck reload
        /// </summary>
        public const string SpellcheckReload = "spellcheck.reload";

        /// <summary>
        /// The spellcheck dictionary
        /// </summary>
        public const string SpellcheckDictionary = "spellcheck.dictionary";

        /// <summary>
        /// The spellcheck count
        /// </summary>
        public const string SpellcheckCount = "spellcheck.count";

        /// <summary>
        /// The spellcheck only more popular
        /// </summary>
        public const string SpellcheckOnlyMorePopular = "spellcheck.onlyMorePopular";

        /// <summary>
        /// The spellcheck extended results
        /// </summary>
        public const string SpellcheckExtendedResults = "spellcheck.extendedResults";

        /// <summary>
        /// The spellcheck collate
        /// </summary>
        public const string SpellcheckCollate = "spellcheck.collate";

        /// <summary>
        /// The spellcheck maximum collations
        /// </summary>
        public const string SpellcheckMaxCollations = "spellcheck.maxCollations";

        #endregion

        #region Expand Parameters

        /// <summary>
        /// The expand
        /// </summary>
        public const string Expand = "expand";

        /// <summary>
        /// The expand rows
        /// </summary>
        public const string ExpandRows = "expand.rows";

        /// <summary>
        /// The expand sort
        /// </summary>
        public const string ExpandSort = "expand.sort";

        /// <summary>
        /// The expand query
        /// </summary>
        public const string ExpandQuery = "expand.q";

        /// <summary>
        /// The expand filter
        /// </summary>
        public const string ExpandFilter = "expand.fq";

        #endregion

        #region Highlighting Parameters

        /// <summary>
        /// The highlighting
        /// </summary>
        public const string Highlighting = "hl";

        /// <summary>
        /// The highlighting query
        /// </summary>
        public const string HighlightingQuery = "hl.q";

        /// <summary>
        /// The highlighting query parser
        /// </summary>
        public const string HighlightingQueryParser = "hl.qparser";

        /// <summary>
        /// The highlighting fields
        /// </summary>
        public const string HighlightingFields = "hl.fl";

        /// <summary>
        /// The highlighting snippets
        /// </summary>
        public const string HighlightingSnippets = "hl.snippets";

        /// <summary>
        /// The highlighting fragment size
        /// </summary>
        public const string HighlightingFragmentSize = "hl.fragsize";

        /// <summary>
        /// The highlighting merge contiguous
        /// </summary>
        public const string HighlightingMergeContiguous = "hl.mergeContiguous";

        /// <summary>
        /// The highlighting require field match
        /// </summary>
        public const string HighlightingRequireFieldMatch = "hl.requireFieldMatch";

        /// <summary>
        /// The highlighting maximum analyzed chars
        /// </summary>
        public const string HighlightingMaxAnalyzedChars = "hl.maxAnalyzedChars";

        /// <summary>
        /// The highlighting maximum multi valued to examine
        /// </summary>
        public const string HighlightingMaxMultivaluedToExamine = "hl.maxMultiValuedToExamine";

        /// <summary>
        /// The highlighting maximum multi valued to match
        /// </summary>
        public const string HighlightingMaxMultivaluedToMatch = "hl.maxMultiValuedToMatch";

        /// <summary>
        /// The highlighting alternate field
        /// </summary>
        public const string HighlightingAlternateField = "hl.alternateField";

        /// <summary>
        /// The highlighting maximum alternate field length
        /// </summary>
        public const string HighlightingMaxAlternateFieldLength = "hl.maxAlternateFieldLength";

        /// <summary>
        /// The highlight alternate
        /// </summary>
        public const string HighlightAlternate = "hl.highlightAlternate";

        /// <summary>
        /// The highlighting formatter
        /// </summary>
        public const string HighlightingFormatter = "hl.formatter";

        /// <summary>
        /// The highlighting simple pre
        /// </summary>
        public const string HighlightingSimplePre = "hl.simple.pre";

        /// <summary>
        /// The highlighting simple post
        /// </summary>
        public const string HighlightingSimplePost = "hl.simple.post";

        /// <summary>
        /// The highlighting fragmenter
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Fragmenter")]
        public const string HighlightingFragmenter = "hl.fragmenter";

        /// <summary>
        /// The use phrase highlighter
        /// </summary>
        public const string UsePhraseHighlighter = "hl.usePhraseHighlighter";

        /// <summary>
        /// The highlight multiple term
        /// </summary>
        public const string HighlightMultipleTerm = "hl.highlightMultiTerm";

        /// <summary>
        /// The highlighting regex slop
        /// </summary>
        public const string HighlightingRegexSlop = "hl.regex.slop";

        /// <summary>
        /// The highlighting regex pattern
        /// </summary>
        public const string HighlightingRegexPattern = "hl.regex.pattern";

        /// <summary>
        /// The highlighting regex maximum analyzed chars
        /// </summary>
        public const string HighlightingRegexMaxAnalyzedChars = "hl.regex.maxAnalyzedChars";

        /// <summary>
        /// The highlighting preserve multiple
        /// </summary>
        public const string HighlightingPreserveMultiple = "hl.preserveMulti";

        /// <summary>
        /// The use fast vector highlighter
        /// </summary>
        public const string UseFastVectorHighlighter = "hl.useFastVectorHighlighter";

        /// <summary>
        /// The highlighting tag pre
        /// </summary>
        public const string HighlightingTagPre = "hl.tag.pre";

        /// <summary>
        /// The highlighting tag post
        /// </summary>
        public const string HighlightingTagPost = "hl.tag.post";

        /// <summary>
        /// The highlighting phrase limit
        /// </summary>
        public const string HighlightingPhraseLimit = "hl.phraseLimit";

        /// <summary>
        /// The highlighting frag list builder
        /// </summary>
        public const string HighlightingFragListBuilder = "hl.fragListBuilder";

        /// <summary>
        /// The highlighting fragments builder
        /// </summary>
        public const string HighlightingFragmentsBuilder = "hl.fragmentsBuilder";

        /// <summary>
        /// The highlighting tag ellipsis
        /// </summary>
        public const string HighlightingTagEllipsis = "hl.tag.ellipsis";

        /// <summary>
        /// The highlighting multi valued separator character
        /// </summary>
        public const string HighlightingMultivaluedSeparatorChar = "hl.multiValuedSeparatorChar";

        /// <summary>
        /// The highlighting default summary
        /// </summary>
        public const string HighlightingDefaultSummary = "hl.defaultSummary";

        /// <summary>
        /// The highlighting encoder
        /// </summary>
        public const string HighlightingEncoder = "hl.encoder";

        /// <summary>
        /// The highlighting score k1
        /// </summary>
        public const string HighlightingScoreK1 = "hl.score.k1";

        /// <summary>
        /// The highlighting score b
        /// </summary>
        public const string HighlightingScoreB = "hl.score.b";

        /// <summary>
        /// The highlighting score pivot
        /// </summary>
        public const string HighlightingScorePivot = "hl.score.pivot";

        /// <summary>
        /// The highlighting bs language
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Bs")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bs")]
        public const string HighlightingBsLanguage = "hl.bs.language";

        /// <summary>
        /// The highlighting bs country
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Bs")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bs")]
        public const string HighlightingBsCountry = "hl.bs.country";

        /// <summary>
        /// The highlighting bs variant
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Bs")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bs")]
        public const string HighlightingBsVariant = "hl.bs.variant";

        /// <summary>
        /// The highlighting bs type
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Bs")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bs")]
        public const string HighlightingBsType = "hl.bs.type";

        #endregion

        #region MoreLikeThis Parameters

        /// <summary>
        /// The more like this fields
        /// </summary>
        public const string MoreLikeThisFields = "mlt.fl";

        /// <summary>
        /// The more like this minimum term frequency
        /// </summary>
        public const string MoreLikeThisMinimumTermFrequency = "mlt.mintf";

        /// <summary>
        /// The more like this minimum document frequency
        /// </summary>
        public const string MoreLikeThisMinimumDocumentFrequency = "mlt.mindf";

        /// <summary>
        /// The more like this maximum document frequency
        /// </summary>
        public const string MoreLikeThisMaximumDocumentFrequency = "mlt.maxdf";

        /// <summary>
        /// The more like this minimum word length
        /// </summary>
        public const string MoreLikeThisMinimumWordLength = "mlt.minwl";

        /// <summary>
        /// The more like this maximum word length
        /// </summary>
        public const string MoreLikeThisMaximumWordLength = "mlt.maxwl";

        /// <summary>
        /// The more like this maximum number of query terms
        /// </summary>
        public const string MoreLikeThisMaximumNumberOfQueryTerms = "mlt.maxqt";

        /// <summary>
        /// The more like this maximum number of tokens to parse
        /// </summary>
        public const string MoreLikeThisMaximumNumberOfTokensToParse = "mlt.maxntp";

        /// <summary>
        /// The more like this boost
        /// </summary>
        public const string MoreLikeThisBoost = "mlt.boost";

        /// <summary>
        /// The more like this query fields
        /// </summary>
        public const string MoreLikeThisQueryFields = "mlt.qf";

        /// <summary>
        /// The more like this include match
        /// </summary>
        public const string MoreLikeThisIncludeMatch = "mlt.match.include";

        /// <summary>
        /// The more like this match offset
        /// </summary>
        public const string MoreLikeThisMatchOffset = "mlt.match.offset";

        /// <summary>
        /// The more like this interesting terms
        /// </summary>
        public const string MoreLikeThisInterestingTerms = "mlt.interestingTerms";

        #endregion

        #region Custom Parameters

        /// <summary>
        /// The excluded filter
        /// </summary>
        public const string ExcludedFilter = "li.nofq";

        /// <summary>
        /// The caller
        /// </summary>
        public const string Caller = "li.caller";

        /// <summary>
        /// The top result boost
        /// </summary>
        public const string TopResultBoost = "topresult.boost";

        /// <summary>
        /// The has access codes
        /// </summary>
        public const string HasAccessCodes = "hasAccessCodes";

        #endregion
    }
}
