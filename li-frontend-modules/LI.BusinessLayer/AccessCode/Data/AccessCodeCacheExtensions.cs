using LI.Core.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Access code cache data extensions class
    /// </summary>
    public static class AccessCodeCacheExtensions
    {
        #region Methods

        /// <summary>
        /// Get all type of access codes
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Return access codes</returns>
        public static ICollection<string> All(this AccessCache value)
        {
            ICollection<string> all = new List<string>();
            if (value != null)
            {
                if (value.AccessCodes != null && value.AccessCodes.Count > 0)
                {
                    all = value.AccessCodes;
                }
                if (value.InternalKnowhowAccessCodes != null && value.InternalKnowhowAccessCodes.Count > 0)
                {
                    all.AddRange(value.InternalKnowhowAccessCodes);
                }
                if (value.UserLevelAccessCodes != null && value.UserLevelAccessCodes.Count > 0)
                {
                    all.AddRange(value.UserLevelAccessCodes);
                }
            }
            return all.Distinct().ToList();
        }

        #endregion
    }
}
