using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Extensions
{
    /// <summary>
    /// Business base extensions class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class BusinessBaseExtensions
    {
        /// <summary>
        /// Sets the parameter.
        /// </summary>
        /// <typeparam name="T">The type of object</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="businessParameter">The business parameter.</param>
        /// <returns>
        /// Returns object
        /// </returns>
        public static T SetParameter<T>(this T value, BusinessParameter businessParameter)
        {
            if (value != null && businessParameter != null)
            {
                ((IBusinessBase)value).UiCultureCode = businessParameter.UiCultureCode;
            }
            return value;
        }
    }
}
