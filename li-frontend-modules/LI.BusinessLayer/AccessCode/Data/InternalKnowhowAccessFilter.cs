using System;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Internal knowhow access filter class
    /// </summary>
    [Serializable]
    public class InternalKnowhowAccessFilter
    {
        #region Properties

        /// <summary>
        /// Gets or sets the attribute.
        /// </summary>
        /// <value>
        /// The attribute.
        /// </value>
        public string Attribute { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        #endregion
    }
}
