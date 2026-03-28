using Ganss.Xss;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Model.BusinessModel.Dossier;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Controllers.Share
{
    /// <summary>
    /// ShareViaLink Controller - for sharing Non-LI content
    /// </summary>
    public class ShareViaLinkController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The dossier management service proxy
        /// </summary>
        private IDossierManagementServiceProxy _dossierManagementService;

        #endregion

        #region Property

        /// <summary>
        /// Gets or sets the dossier management service.
        /// </summary>
        /// <value>
        /// The dossier management service.
        /// </value>
        public IDossierManagementServiceProxy DossierManagementService
        {
            get
            {
                return _dossierManagementService ?? (_dossierManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _dossierManagementService = value; }
        }

        #endregion

        #region Method

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>Returns View</returns>
        [HttpGet]
        public ActionResult Index(ShareViaLinkRequestData shareViaLinkRequestData)
        {
            ActionResult result;
            if (shareViaLinkRequestData != null && !string.IsNullOrWhiteSpace(shareViaLinkRequestData.Title) && !string.IsNullOrWhiteSpace(shareViaLinkRequestData.Url))
            {
                var sanitizer = new HtmlSanitizer();
                var description = !string.IsNullOrWhiteSpace(shareViaLinkRequestData.Description) ? sanitizer.Sanitize(shareViaLinkRequestData.Description) : string.Empty;
                var title = shareViaLinkRequestData.Title.RemoveHtml().RemoveNewLine();
                var ipAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable], Request.ServerVariables[ServerVariables.RemoteAddressServerVariable]), HttpContext.Request.UserHostAddress);
                var requestData = new ShareViaLinkRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    DossierId = shareViaLinkRequestData.DossierId,
                    Dossier = shareViaLinkRequestData.Dossier,
                    IpAddress = ipAddresses != null && ipAddresses.Count > 0 ? ipAddresses.First() : string.Empty,
                    Campaign = shareViaLinkRequestData.Campaign,
                    Channel = shareViaLinkRequestData.Channel,
                    SelectDossier = shareViaLinkRequestData.SelectDossier
                };
                var response = DossierManagementService.SaveContentInDossier(requestData);
                if (!shareViaLinkRequestData.SelectDossier)
                {
                    if (!string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        var message = string.Empty;
                        switch (response.Status)
                        {
                            case ResponseStatus.Invalid:
                                message = TextResources.ShareViaLinkDossierIdInvalid;
                                break;
                            case ResponseStatus.MaxDossiersReached:
                                message = DossierResourceManager.GetMaxDossierMainDisplayText(DossierType.Dossier);
                                break;
                        }
                        var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel {Message = message, MessageType = MessageType.Error};
                        var sharViaLinkModel = new ShareViaLinkViewModel() {FrontEndActionMessageViewModel = frontEndActionMessageViewModel};
                        result = View(sharViaLinkModel);
                    }
                    else
                    {
                        result = Redirect("~/Dossiers/" + response.DossierId.ToString(CultureInfo.InvariantCulture) + "?ShareTitle=" + title.ToUrlEncode() + "&URL=" + shareViaLinkRequestData.Url + "&Description=" + description.ToUrlEncode());
                    }
                }
                else
                {
                    var sharViaLinkModel = new ShareViaLinkViewModel()
                    {
                        Url = shareViaLinkRequestData.Url,
                        Description = description,
                        IsShareViaLink = true,
                        Title = title
                    };
                    result = View(sharViaLinkModel);
                }
            }
            else
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel {Message = TextResources.ShareViaLinkMandatoryParametersMissing, MessageType = MessageType.Error};
                var sharViaLinkModel = new ShareViaLinkViewModel() {FrontEndActionMessageViewModel = frontEndActionMessageViewModel};
                result = View(sharViaLinkModel);
            }
            return result;
        }

        #endregion
    }
}