namespace LI.BusinessApi.Common
{

    /// <summary>
    /// Custom response message class
    /// </summary>
    internal static class CustomResponseMessage
    {
        #region Member variables

        /// <summary>
        /// The null site code
        /// </summary>
        public const string NullSiteCode = "Site code cannot be null.";

        /// <summary>
        /// The parameter value can not be null
        /// </summary>
        public const string ParameterValueCannotBeNull = "Parameter {0} cannot be null.";

        /// <summary>
        /// The parameter value cannot be null or empty
        /// </summary>
        public const string ParameterValueCannotBeNullOrEmpty = "Parameter {0} cannot be null or empty.";

        /// <summary>
        /// The parameter value must be greater than zero
        /// </summary>
        public const string ParameterValueMustBeGreaterThanZero = "Value of Parameter {0} must be greater than zero.";

        /// <summary>
        /// The property value can not be null
        /// </summary>
        public const string PropertyValueCannotBeNull = "Property {0} cannot be null.";

        /// <summary>
        /// The collection property cannot be null or empty
        /// </summary>
        public const string CollectionPropertyCannotBeNullOrEmpty = "Collection property {0} cannot be null or empty.";

        /// <summary>
        /// The property value must be greater than zero
        /// </summary>
        public const string PropertyValueMustBeGreaterThanZero = "Value of Property {0} must be greater than zero.";

        /// <summary>
        /// The invalid request
        /// </summary>
        public const string InvalidRequest = "Invalid Request";

        #endregion
    }
}
