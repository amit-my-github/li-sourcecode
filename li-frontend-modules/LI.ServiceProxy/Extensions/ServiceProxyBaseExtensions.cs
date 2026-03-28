namespace LI.ServiceProxy.Extensions
{
    /// <summary>
    /// Service proxy base extensions class
    /// </summary>
    public static class ServiceProxyBaseExtensions
    {
        /// <summary>
        /// Sets the parameter.
        /// </summary>
        /// <typeparam name="T">The type of object</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="serviceProxyParameter">The service proxy parameter.</param>
        /// <returns>
        /// Returns object
        /// </returns>
        public static T SetParameter<T>(this T value, ServiceProxyParameter serviceProxyParameter)
        {
            if (value != null && serviceProxyParameter != null)
            {
                ((IServiceProxyBase)value).UiCultureCode = serviceProxyParameter.UiCultureCode;
            }
            return value;
        }
    }
}
