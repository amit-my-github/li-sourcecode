using System.Web;

namespace LI.Web.Infrastructure.ApplicationState
{
    /// <summary>
    /// Class implementing IApplicationFactory - For web application
    /// </summary>
    public class ApplicationFactory : IApplicationFactory
    {
        #region Methods

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">The Type - T</typeparam>
        /// <param name="key">The Application key.</param>
        /// <returns>Returns Application Data</returns>
        public T GetItem<T>(string key)
        {
            if (HttpContext.Current != null && HttpContext.Current.Application[key] != null)
                return (T)HttpContext.Current.Application[key];
            return default(T);
        }

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">The Type - T</typeparam>
        /// <param name="key">The Application key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>Returns Application Data</returns>
        public T GetItem<T>(string key, T defaultValue)
        {
            if (HttpContext.Current != null && HttpContext.Current.Application[key] != null)
                return (T)HttpContext.Current.Application[key];
            return defaultValue;
        }

        /// <summary>
        /// Sets the item.
        /// </summary>
        /// <typeparam name="T">The type T</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void SetItem<T>(string key, T value)
        {
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Application[key] = value;
            }
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        public void Remove(string key)
        {
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Application.Remove(key);
            }
        }

        /// <summary>
        /// Removes all Application key.
        /// </summary>
        public void RemoveAll()
        {
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Application.RemoveAll();
            }
        }

        #endregion
    }
}
