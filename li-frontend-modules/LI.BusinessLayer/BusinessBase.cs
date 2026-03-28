using System;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer
{
    /// <summary>
    /// Business base class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class BusinessBase
    {
        #region Member variables

        /// <summary>
        /// The sub site code
        /// </summary>
        private string _subSiteCode;

        /// <summary>
        /// The UI culture code
        /// </summary>
        private string _uiCultureCode;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode
        {
            get { return string.IsNullOrWhiteSpace(_subSiteCode) ? Core.Common.Constants.SubSiteCode.DefaultSubSiteCode : _subSiteCode; }
            set
            {
                var triggerEvent = !string.Equals(_subSiteCode, value, StringComparison.Ordinal);
                _subSiteCode = value;
                if (triggerEvent)
                {
                    OnSubSiteCodeChange(_subSiteCode);
                }
            }
        }

        /// <summary>
        /// Gets or sets the UI culture code.
        /// </summary>
        /// <value>
        /// The UI culture code.
        /// </value>
        public string UiCultureCode
        {
            get { return string.IsNullOrWhiteSpace(_uiCultureCode) ? Core.Common.Constants.CultureCode.DutchNetherlands : _uiCultureCode; }
            set
            {
                var triggerEvent = !string.Equals(_uiCultureCode, value, StringComparison.Ordinal);
                _uiCultureCode = value;
                if (triggerEvent)
                {
                    OnUiCultureCodeChange(_uiCultureCode);
                }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public virtual void OnSubSiteCodeChange(string subSiteCode)
        {
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public virtual void OnUiCultureCodeChange(string uiCultureCode)
        {
        }

        #endregion
    }
}
