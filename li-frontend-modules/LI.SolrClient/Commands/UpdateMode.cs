namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Update mode class
    /// </summary>
    public static class UpdateMode
    {
        #region Member variables

        /// <summary>
        /// Adds the specified values to a multiValued field. May be specified as a single value, or as a list.
        /// </summary>
        public const string Add = "add";

        /// <summary>
        /// Set or replace the field value(s) with the specified value(s), or remove the values if 'null' or empty list is specified as the new value. May be specified as a single value, or as a list for multiValued fields
        /// </summary>
        public const string Set = "set";

        /// <summary>
        /// Increments a numeric value by a specific amount. Must be specified as a single numeric value.
        /// </summary>
        public const string Increment = "inc";

        /// <summary>
        /// Removes (all occurrences of) the specified values from a multiValued field. May be specified as a single value, or as a list.
        /// </summary>
        public const string Remove = "remove";

        /// <summary>
        /// Removes all occurrences of the specified regex from a multiValued field. May be specified as a single value, or as a list.
        /// </summary>
        public const string RemoveRegularExpression = "removeregex";

        #endregion

    }
}
