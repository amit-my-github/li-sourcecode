using System.Collections.Generic;
using System.Threading;

namespace LI.AlertsSender.Common
{

    /// <summary>
    /// Non combined view identifier storage class
    /// </summary>
    public class NonCombinedViewIdentifierStorage : INonCombinedViewIdentifierStorage
    {
        #region Member variables

        /// <summary>
        /// The _view identifier storage
        /// </summary>
        private static readonly Dictionary<string, string> ViewIdStorage = new Dictionary<string, string>();

        /// <summary>
        /// The view identifier storage lock
        /// </summary>
        private static readonly ReaderWriterLockSlim ViewIdStorageLock = new ReaderWriterLockSlim();

        #endregion

        #region Methods

        /// <summary>
        /// Stores the view identifier.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void StoreViewId(string key, string value)
        {
            ViewIdStorageLock.EnterWriteLock();
            try
            {
                if (!ViewIdStorage.ContainsKey(key))
                {
                    ViewIdStorage.Add(key, value);
                }
            }
            finally
            {
                ViewIdStorageLock.ExitWriteLock();
            }
        }

        /// <summary>
        /// Get the view identifier.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns viewId
        /// </returns>
        public string GetViewId(string key)
        {
            var viewId = string.Empty;  
            if (ViewIdStorage.ContainsKey(key))
            {
                 viewId =ViewIdStorage[key];
            }
            return viewId;
        }

        #endregion
    }
}