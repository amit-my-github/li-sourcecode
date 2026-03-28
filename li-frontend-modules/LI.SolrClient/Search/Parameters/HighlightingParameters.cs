using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Highlighting parameters class see: https://cwiki.apache.org/confluence/display/solr/Highlighting
    /// </summary>
    public class HighlightingParameters
    {
        #region Properties

        /// <summary>
        /// Gets or sets the query (solr querystring=hl.q).
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ISolrQuery Query { get; set; }

        /// <summary>
        /// Gets or sets the query parser (solr querystring=hl.qparser).
        /// </summary>
        /// <value>
        /// The query parser.
        /// </value>
        public string QueryParser { get; set; }

        /// <summary>
        /// Gets or sets the fields to retrieve (solr querystring=hl.fl).
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> Fields { get; set; }

        /// <summary>
        /// hl.snippets - Specifies maximum number of highlighted snippets to generate per field. It is possible for any number of snippets from zero to this value to be generated. 
        /// This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The snippets.
        /// </value>
        public int? Snippets { get; set; }

        /// <summary>
        /// hl.fragsize - Specifies the size, in characters, of fragments to consider for highlighting. 0 indicates that no fragmenting should be considered and the whole field value should be used. 
        /// This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The size of the fragment.
        /// </value>
        public int? FragmentSize { get; set; }

        /// <summary>
        /// hl.mergeContiguous - Instructs Solr to collapse contiguous fragments into a single fragment. A value of true indicates contiguous fragments will be collapsed into single fragment. This parameter accepts per-field overrides. 
        /// The default value, false, is also the backward-compatible setting.
        /// </summary>
        /// <value>
        /// The merge contiguous.
        /// </value>
        public bool? MergeContiguous { get; set; }

        /// <summary>
        /// hl.requireFieldMatch - If set to true, highlights terms only if they appear in the specified field. If false, terms are highlighted in all requested fields regardless of which field matched the query.
        /// </summary>
        /// <value>
        /// The require field match.
        /// </value>
        public bool? RequireFieldMatch { get; set; }

        /// <summary>
        /// hl.maxAnalyzedChars - Specifies the number of characters into a document that Solr should look for suitable snippets.
        /// </summary>
        /// <value>
        /// The maximum analyzed chars.
        /// </value>
        public int? MaxAnalyzedChars { get; set; }

        /// <summary>
        /// hl.maxMultiValuedToExamine - Specifies the maximum number of entries in a multi-valued field to examine before stopping. This can potentially return zero results if the limit is reached before any matches are found. 
        /// If used with the maxMultiValuedToMatch, whichever limit is reached first will determine when to stop looking.
        /// </summary>
        /// <value>
        /// The maximum multi valued to examine.
        /// </value>
        public int? MaxMultivaluedToExamine { get; set; }

        /// <summary>
        /// hl.maxMultiValuedToMatch - Specifies the maximum number of matches in a multi-valued field that are found before stopping. 
        /// If hl.maxMultiValuedToExamine is also defined, whichever limit is reached first will determine when to stop looking.
        /// </summary>
        /// <value>
        /// The maximum multi valued to match.
        /// </value>
        public int? MaxMultivaluedToMatch { get; set; }

        /// <summary>
        /// hl.alternateField - Specifies a field to be used as a backup default summary if Solr cannot generate a snippet (i.e., because no terms match). 
        /// This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The alternate field.
        /// </value>
        public string AlternateField { get; set; }

        /// <summary>
        /// hl.maxAlternateFieldLength - Specifies the maximum number of characters of the field to return. Any value less than or equal to 0 means the field's length is unlimited. 
        /// This parameter is only used in conjunction with the hl.alternateField parameter.
        /// </summary>
        /// <value>
        /// The maximum length of the alternate field.
        /// </value>
        public int? MaxAlternateFieldLength { get; set; }

        /// <summary>
        /// hl.highlightAlternate - If set to true, and hl.alternateFieldName is active, Solr will show the entire alternate field, with highlighting of occurrences. If hl.maxAlternateFieldLength=N is used, Solr returns max N characters surrounding the best matching fragment. 
        /// If set to false, or if there is no match in the alternate field either, the alternate field will be shown without highlighting.
        /// </summary>
        /// <value>
        /// The highlight alternate.
        /// </value>
        public bool? HighlightAlternate { get; set; }

        /// <summary>
        /// hl.formatter - Selects a formatter for the highlighted output. Currently the only legal value is simple, which surrounds a highlighted term with a customizable pre- and post-text snippet. 
        /// This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The formatter.
        /// </value>
        public string Formatter { get; set; }

        /// <summary>
        /// hl.simple.pre - Specifies the text that should appear before a highlighted term, when using the simple formatter. This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The simple pre formatter.
        /// </value>
        public string SimplePreFormatter { get; set; }

        /// <summary>
        /// hl.simple.post - Specifies the text that should appear after a highlighted term, when using the simple formatter. This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The simple post formatter.
        /// </value>
        public string SimplePostFormatter { get; set; }

        /// <summary>
        /// hl.fragmenter - Specifies a text snippet generator for highlighted text. 
        /// The standard fragmenter is gap, which creates fixed-sized fragments with gaps for multi-valued fields. Another option is regex, which tries to create fragments that resemble a specified regular expression. This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The fragmenter.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Fragmenter")]
        public string Fragmenter { get; set; }

        /// <summary>
        /// hl.usePhraseHighlighter - If set to true, Solr will highlight phrase queries (and other advanced position-sensitive queries) accurately. If false, the parts of the phrase will be highlighted everywhere instead of only when it forms the given phrase.
        /// </summary>
        /// <value>
        /// The use phrase highlighter.
        /// </value>
        public bool? UsePhraseHighlighter { get; set; }

        /// <summary>
        /// hl.highlightMultiTerm - If set to true, Solr will highlight wildcard queries (and other MultiTermQuery subclasses). If false, they won't be highlighted at all.
        /// </summary>
        /// <value>
        /// The highlight multi term.
        /// </value>
        public bool? HighlightMultipleTerm { get; set; }

        /// <summary>
        /// hl.regex.slop - When using the regex fragmenter (hl.fragmenter=regex), this parameter defines the factor by which the fragmenter can stray from the ideal fragment size (given by hl.fragsize) to accommodate a regular expression. 
        /// For instance, a slop of 0.2 with hl.fragsize=100 should yield fragments between 80 and 120 characters in length. It is usually good to provide a slightly smaller hl.fragsize value when using the regex fragmenter.
        /// </summary>
        /// <value>
        /// The regex slop.
        /// </value>
        public double? RegexSlop { get; set; }

        /// <summary>
        /// hl.regex.pattern - Specifies the regular expression for fragmenting. This could be used to extract sentences.
        /// </summary>
        /// <value>
        /// The regex pattern.
        /// </value>
        public string RegexPattern { get; set; }

        /// <summary>
        /// hl.regex.maxAnalyzedChars - Instructs Solr to analyze only this many characters from a field when using the regex fragmenter (after which, the fragmenter produces fixed-sized fragments). 
        /// Applying a complicated regex to a huge field is computationally expensive.
        /// </summary>
        /// <value>
        /// The regex maximum analyzed chars.
        /// </value>
        public int? RegexMaxAnalyzedChars { get; set; }

        /// <summary>
        /// hl.preserveMulti - If true, multi-valued fields will return all values in the order they were saved in the index. If false, only values that match the highlight request will be returned.
        /// </summary>
        /// <value>
        /// The preserve multiple.
        /// </value>
        public bool? PreserveMultiple { get; set; }

        /// <summary>
        /// hl.useFastVectorHighlighter - When set to true, enables the FastVector Highlighter.
        /// </summary>
        /// <value>
        /// The use fast vector highlighter.
        /// </value>
        public bool? UseFastVectorHighlighter { get; set; }

        /// <summary>
        /// hl.tag.pre - Specifies the text that should appear before a highlighted term. This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The tag pre.
        /// </value>
        public string TagPre { get; set; }

        /// <summary>
        /// hl.tag.post - Specifies the text that should appear after a highlighted term. This parameter accepts per-field overrides.
        /// </summary>
        /// <value>
        /// The tag post.
        /// </value>
        public string TagPost { get; set; }

        /// <summary>
        /// hl.phraseLimit - To improve the performance of the FastVectorHighlighter, you can set a limit on the number (int) of phrases to be analyzed for highlighting.
        /// </summary>
        /// <value>
        /// The phrase limit.
        /// </value>
        public int? PhraseLimit { get; set; }

        /// <summary>
        /// hl.fragListBuilder - The snippet fragmenting algorithm. The weighted fragListBuilder uses IDF-weights to order fragments. 
        /// Other options are single, which returns the entire field contents as one snippet, or simple. You can select a fragListBuilder with this parameter, or modify an existing implementation in solrconfig.xml to be the default by adding "default=true".
        /// </summary>
        /// <value>
        /// The frag list builder.
        /// </value>
        public string FragListBuilder { get; set; }

        /// <summary>
        /// hl.fragmentsBuilder - The fragments builder is responsible for formatting the fragments, which uses <em> and </em> markup (if hl.tag.pre and hl.tag.post are not defined). Another pre-configured choice is colored, which is an example of how to use the fragments builder to insert HTML into the snippets for colored highlights if you choose. 
        /// You can also implement your own if you'd like. You can select a fragments builder with this parameter, or modify an existing implementation in solrconfig.xml to be the default by adding "default=true".
        /// </summary>
        /// <value>
        /// The fragments builder.
        /// </value>
        public string FragmentsBuilder { get; set; }

        /// <summary>
        /// hl.tag.ellipsis - Specifies the text that should join two unconnected passages in the resulting snippet.
        /// </summary>
        /// <value>
        /// The tag ellipsis.
        /// </value>
        public string TagEllipsis { get; set; }

        /// <summary>
        /// hl.multiValuedSeparatorChar - Specifies the logical separator between multi-valued fields.
        /// </summary>
        /// <value>
        /// The multi valued separator character.
        /// </value>
        public string MultivaluedSeparatorChar { get; set; }

        /// <summary>
        /// hl.defaultSummary - If true, a field should have a default summary if highlighting finds no matching passages.
        /// </summary>
        /// <value>
        /// The default summary.
        /// </value>
        public bool? DefaultSummary { get; set; }

        /// <summary>
        /// hl.encoder - Defines the encoding for the resulting snippet. The value simple applies no escaping, while html will escape HTML characters in the text.
        /// </summary>
        /// <value>
        /// The encoder.
        /// </value>
        public string Encoder { get; set; }

        /// <summary>
        /// hl.score.k1 - Specifies BM25 term frequency normalization parameter 'k1'. For example, it can be set to "0" to rank passages solely based on the number of query terms that match.
        /// </summary>
        /// <value>
        /// The score k1.
        /// </value>
        public double? ScoreK1 { get; set; }

        /// <summary>
        /// hl.score.b - Specifies BM25 length normalization parameter 'b'. For example, it can be set to "0" to ignore the length of passages entirely when ranking.
        /// </summary>
        /// <value>
        /// The score b.
        /// </value>
        public double? ScoreB { get; set; }

        /// <summary>
        /// hl.score.pivot - Specifies BM25 average passage length in characters.
        /// </summary>
        /// <value>
        /// The score pivot.
        /// </value>
        public int? ScorePivot { get; set; }

        /// <summary>
        /// hl.bs.language - Specifies the breakiterator language for dividing the document into passages.
        /// </summary>
        /// <value>
        /// The bs language.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Bs"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bs")]
        public string BsLanguage { get; set; }

        /// <summary>
        /// hl.bs.country - Specifies the breakiterator country for dividing the document into passages.
        /// </summary>
        /// <value>
        /// The bs country.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Bs"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bs")]
        public string BsCountry { get; set; }

        /// <summary>
        /// hl.bs.variant - Specifies the breakiterator variant for dividing the document into passages.
        /// </summary>
        /// <value>
        /// The bs variant.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Bs"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bs")]
        public string BsVariant { get; set; }

        /// <summary>
        /// hl.bs.type - Specifies the breakiterator type for dividing the document into passages. Can be SENTENCE, WORD, CHARACTER, LINE, or WHOLE
        /// </summary>
        /// <value>
        /// The type of the bs.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Bs"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bs")]
        public string BsType { get; set; }

        #endregion
    }
}
