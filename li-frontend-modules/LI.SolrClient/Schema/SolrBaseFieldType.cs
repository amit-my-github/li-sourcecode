namespace LI.SolrClient.Schema
{
    /// <summary>
    /// Solr base field type class
    /// </summary>
    public static class SolrBaseFieldType
    {
        #region Member variables

        /// <summary>
        /// The string field
        /// </summary>
        public const string StringField = "solr.StrField";

        /// <summary>
        /// The bool field
        /// </summary>
        public const string BoolField = "solr.BoolField";

        /// <summary>
        /// The sortable int field
        /// </summary>
        public const string SortableIntField = "solr.SortableIntField";

        /// <summary>
        /// The int field
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("LI.Naming", "LI004:StaticFieldNamesShouldBeInPascalCase")]
        public const string IntField = "solr.IntField";

        /// <summary>
        /// The trie int field
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        public const string TrieIntField = "solr.TrieIntField";

        /// <summary>
        /// The int point field
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("LI.Naming", "LI004:StaticFieldNamesShouldBeInPascalCase")]
        public const string IntPointField = "solr.IntPointField";

        /// <summary>
        /// The sortable long field
        /// </summary>
        public const string SortableLongField = "solr.SortableLongField";

        /// <summary>
        /// The long field
        /// </summary>
        public const string LongField = "solr.LongField";

        /// <summary>
        /// The trie long field
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        public const string TrieLongField = "solr.TrieLongField";

        /// <summary>
        /// The long point field
        /// </summary>
        public const string LongPointField = "solr.LongPointField";

        /// <summary>
        /// The sortable float field
        /// </summary>
        public const string SortableFloatField = "solr.SortableFloatField";

        /// <summary>
        /// The float field
        /// </summary>
        public const string FloatField = "solr.FloatField";

        /// <summary>
        /// The trie float field
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        public const string TrieFloatField = "solr.TrieFloatField";

        /// <summary>
        /// The float point field
        /// </summary>
        public const string FloatPointField = "solr.FloatPointField";

        /// <summary>
        /// The sortable double field
        /// </summary>
        public const string SortableDoubleField = "solr.SortableDoubleField";

        /// <summary>
        /// The double field
        /// </summary>
        public const string DoubleField = "solr.DoubleField";

        /// <summary>
        /// The trie double field
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        public const string TrieDoubleField = "solr.TrieDoubleField";

        /// <summary>
        /// The double point field
        /// </summary>
        public const string DoublePointField = "solr.DoublePointField";

        /// <summary>
        /// The date field
        /// </summary>
        public const string DateField = "solr.DateField";

        /// <summary>
        /// The trie date field
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Trie")]
        public const string TrieDateField = "solr.TrieDateField";

        /// <summary>
        /// The date point field
        /// </summary>
        public const string DatePointField = "solr.DatePointField";

        #endregion
    }
}
