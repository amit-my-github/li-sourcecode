namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr range query class
    /// </summary>
    public class SolrRangeQuery<T> : BaseSolrQuery, ISolrRangeQuery
    {
        #region Member variables

        /// <summary>
        /// The field name
        /// </summary>
        private readonly string _fieldName;

        /// <summary>
        /// From
        /// </summary>
        private readonly T _from;

        /// <summary>
        /// To
        /// </summary>
        private readonly T _to;

        /// <summary>
        /// The inclusive from
        /// </summary>
        private readonly bool _inclusiveFrom;

        /// <summary>
        /// The inclusive to
        /// </summary>
        private readonly bool _inclusiveTo;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrRangeQuery{T}"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        public SolrRangeQuery(string fieldName, T @from, T to) : this(fieldName, @from, to, true) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrRangeQuery{T}"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <param name="inclusive">if set to <c>true</c> [inclusive].</param>
        public SolrRangeQuery(string fieldName, T @from, T to, bool inclusive) : this(fieldName, @from, to, inclusive, inclusive) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrRangeQuery{T}"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <param name="inclusiveFrom">if set to <c>true</c> [inclusive from].</param>
        /// <param name="inclusiveTo">if set to <c>true</c> [inclusive to].</param>
        public SolrRangeQuery(string fieldName, T @from, T to, bool inclusiveFrom, bool inclusiveTo)
        {
            _fieldName = fieldName;
            _from = @from;
            _to = to;
            _inclusiveFrom = inclusiveFrom;
            _inclusiveTo = inclusiveTo;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        public string FieldName
        {
            get { return _fieldName; }
        }

        /// <summary>
        /// Gets from.
        /// </summary>
        /// <value>
        /// From.
        /// </value>
        public T From
        {
            get { return _from; }
        }

        /// <summary>
        /// Gets from.
        /// </summary>
        /// <value>
        /// From.
        /// </value>
        object ISolrRangeQuery.From
        {
            get { return _from; }
        }

        /// <summary>
        /// Gets to.
        /// </summary>
        /// <value>
        /// To.
        /// </value>
        public T To
        {
            get { return _to; }
        }

        /// <summary>
        /// Gets to.
        /// </summary>
        /// <value>
        /// To.
        /// </value>
        object ISolrRangeQuery.To
        {
            get { return _to; }
        }

        /// <summary>
        /// Is lower bound <see cref="From"/> inclusive
        /// </summary>
        public bool InclusiveFrom
        {
            get { return _inclusiveFrom; }
        }

        /// <summary>
        /// Is upper bound <see cref="To"/> inclusive
        /// </summary>
        public bool InclusiveTo
        {
            get { return _inclusiveTo; }
        }

        #endregion
        
    }
}
