using LI.Web.Areas.Administrator.ViewModel;

namespace LI.Web.Core.Validators
{
    /// <summary>
    /// Interface for the  publisher sso validator.
    /// </summary>
    public interface IPublisherSsoValidator
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified model is valid.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        bool IsValid(SavePublisherSsoViewModel model);

        /// <summary>
        /// Determines whether saml parameter value is valid or not.
        /// </summary>
        /// <param name="samlParameterValue">The saml parameter value.</param>
        /// <returns>
        /// Return true if saml value is valid otherwise false.
        /// </returns>
        bool IsValidSamlParameterValue(string samlParameterValue);

        #endregion
    }
}
