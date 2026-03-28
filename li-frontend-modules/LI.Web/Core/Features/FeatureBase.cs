using LI.Core.Common.Constants;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Settings;
using LI.Web.Core.General;
using StructureMap;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Feature base class
    /// </summary>
    public abstract class FeatureBase
    {
        #region Member variables

        /// <summary>
        /// The feature access settings service proxy
        /// </summary>
        private IFeatureAccessSettingsServiceProxy _featureAccessSettingsServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the feature access settings service.
        /// </summary>
        /// <value>
        /// The feature access settings service.
        /// </value>
        public IFeatureAccessSettingsServiceProxy FeatureAccessSettingsService
        {
            get
            {
                return _featureAccessSettingsServiceProxy ?? (_featureAccessSettingsServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode.DefaultSubSiteCode).GetInstance<IFeatureAccessSettingsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureCode.DutchNetherlands }));
            }
            set { _featureAccessSettingsServiceProxy = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified feature is enable for user or not.
        /// </summary>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// <c>true</c> if the specified feature code is enable; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable(string featureCode)
        {
            return FeatureAccessSettingsService.IsEnable(SessionManager.UserId ?? 0, featureCode);
        }
        
        #endregion

    }
}