using LI.Web.Core.Annotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company sso saml data view model class
    /// </summary>
    public class CompanySsoSamlDataViewModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the parameter.
        /// </summary>
        /// <value>
        /// The name of the parameter.
        /// </value>
        [InputValidation]
        public string ParameterName { get; set; }

        /// <summary>
        /// Gets or sets the parameter value.
        /// </summary>
        /// <value>
        /// The parameter value.
        /// </value>
        [InputValidation]
        public string ParameterValue { get; set; }
    }
}