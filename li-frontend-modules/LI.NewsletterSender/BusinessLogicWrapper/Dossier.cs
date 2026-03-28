using LI.BusinessLayer;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Dossier;
using StructureMap;
using System.Diagnostics.CodeAnalysis;

namespace LI.NewsletterSender.BusinessLogicWrapper
{
    /// <summary>
    /// Dossier class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class Dossier : IDossier
    {
        #region Method

        /// <summary>
        /// Sends the newsletter.
        /// </summary>
        /// <param name="sendNewsletterRequest">The send newsletter request.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns status after sending the newsletter
        /// </returns>
        public string SendNewsletter(SendNewsletterRequest sendNewsletterRequest, string siteCode, string uiCultureCode)
        {
            if (!string.IsNullOrWhiteSpace(siteCode) && sendNewsletterRequest != null)
            {
                var newsletter = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(siteCode).GetInstance<INewsletterSender>().SetParameter(new BusinessParameter { UiCultureCode = uiCultureCode });
                return newsletter.SendNewsletter(sendNewsletterRequest);
            }
            return null;
        }

        #endregion
    }
}
