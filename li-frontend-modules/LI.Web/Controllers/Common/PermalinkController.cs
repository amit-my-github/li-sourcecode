using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.ServiceProxy;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.PersonalHomepage;
using LI.ServiceProxy.Search;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Logging;
using LI.Web.Model;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Controllers.Common
{
	/// <summary>
	/// Permalink controller class
	/// </summary>
	public class PermalinkController : BaseController
	{
		#region Member variables

		/// <summary>
		/// The note service proxy
		/// </summary>
		private INoteServiceProxy _noteServiceProxy;

		/// <summary>
		/// The source service proxy
		/// </summary>
		private ISourceServiceProxy _sourceServiceProxy;

		/// <summary>
		/// The homepage source service proxy
		/// </summary>
		private IHomepageSourceServiceProxy _homepageSourceService;

		/// <summary>
		/// The visited source
		/// </summary>
		private IVisitedSource _visitedSource;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the note service.
		/// </summary>
		/// <value>
		/// The note service.
		/// </value>
		public INoteServiceProxy NoteService
		{
			get { return _noteServiceProxy ?? (_noteServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INoteServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
			set { _noteServiceProxy = value; }
		}

		/// <summary>
		/// Gets or sets the source service.
		/// </summary>
		/// <value>
		/// The source service.
		/// </value>
		public ISourceServiceProxy SourceService
		{
			get { return _sourceServiceProxy ?? (_sourceServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
			set { _sourceServiceProxy = value; }
		}

		/// <summary>
		/// Gets or sets the homepage source service.
		/// </summary>
		/// <value>
		/// The homepage source service.
		/// </value>
		public IHomepageSourceServiceProxy HomepageSourceService
		{
			get
			{
				return _homepageSourceService ??
					   (_homepageSourceService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageSourceServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _homepageSourceService = value; }
		}

		/// <summary>
		/// Gets or sets the visited source.
		/// </summary>
		/// <value>
		/// The visited source.
		/// </value>
		public IVisitedSource VisitedSource
		{
			get { return _visitedSource ?? (_visitedSource = new VisitedSource()); }
			set { _visitedSource = value; }
		}

		#endregion

		#region Actions

		/// <summary>
		/// Default action for permalink controller
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Redirect to other page depend on querystring parameter
		/// </returns> 
		public ActionResult Index(PermalinkRequest request)
		{
			var sourcePermalinkResult = ProcessSourcePermalink(request);
			if (sourcePermalinkResult != null)
			{
				return sourcePermalinkResult;
			}
			RedirectResult redirectUrl;
			if (!string.IsNullOrWhiteSpace(request?.DossierNoteUuid))
			{
				var response = NoteService.GetDossierNoteDetailsForPermalink(CommonFunction.RemoveUnsafeCharacters(request.DossierNoteUuid));
				redirectUrl = response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) && response.DossierId.HasValue && response.DossierNoteId.HasValue
					? Redirect(string.Format(CultureInfo.InvariantCulture, "~/Dossiers/{0}?noteid={1}", response.DossierId.Value.ToString(CultureInfo.InvariantCulture).ToUrlEncode(), response.DossierNoteId.Value.ToString(CultureInfo.InvariantCulture).ToUrlEncode()))
					: Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?type={0}", GeneralQueryStringValue.NotFoundOrNoAccess));
			}
			else
			{
				redirectUrl = Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?type={0}", GeneralQueryStringValue.InvalidPermalinkUrl));
			}
			return redirectUrl;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Processes the source permalink.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Action result
		/// </returns>
		private ActionResult ProcessSourcePermalink(PermalinkRequest request)
		{
			ActionResult result = null;
			if (!string.IsNullOrWhiteSpace(request.SourceId) || (request.PublicationTitleId.HasValue && request.PublicationTitleId.Value > 0) || !string.IsNullOrWhiteSpace(request.Source))
			{
				var serviceRequest = new SourceUrlRequest
				{
					IsOpenFromHomepage = request.IsOpenFromPersonalHomepage,
					CompanyId = SessionManager.CompanyId ?? 0,
					UserId = SessionManager.UserId ?? 0,
					WithoutFallback = request.WithoutFallback ?? false,
					IsBrowseMode = request.IsBrowseMode,
					PageNumber = request.PageNumber,
					AnnotationId = request.AnnotationId
				};
				if (!string.IsNullOrWhiteSpace(request.Source))
				{
					serviceRequest.DisplayCode = CommonFunction.RemoveUnsafeCharacters(request.Source);
				}
				else if (!string.IsNullOrWhiteSpace(request.SourceId))
				{
					serviceRequest.SourceId = request.SourceId;
				}
				else if (request.PublicationTitleId.HasValue && request.PublicationTitleId.Value > 0)
				{
					serviceRequest.TitleId = request.PublicationTitleId.Value;
				}
				var response = SourceService.GetUrl(serviceRequest);
				if (response != null)
				{
					if (!response.AllowSearch && CommonFunction.IsLogVisitedDocumentAndSource() && !string.IsNullOrWhiteSpace(response.DisplayCode))
					{
						VisitedSource.LogUsageForVisitedSource(new List<string> { response.DisplayCode });
					}
					if (!string.IsNullOrWhiteSpace(response.Url))
					{
						var addUnpinnedSourceRequest = new AddUnpinnedSourceRequest
						{
							UserId = SessionManager.UserId ?? 0,
							SiteId = SubSiteManager.GetSubSiteId(SubSiteCode),
							Source = response.DisplayCode
						};
						HomepageSourceService.AddUnpinnedSource(addUnpinnedSourceRequest);
						result = Redirect(response.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? response.Url : string.Concat("~/documents", response.Url));
					}
					else if (response.AllowSearch && !string.IsNullOrWhiteSpace(response.DisplayCode))
					{
						result = Redirect(string.Format(CultureInfo.InvariantCulture, "~/search?st=ss&source={0}", response.DisplayCode.ToUrlEncode()));
					}
				}
				if (result == null)
				{
					result = Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?type={0}", GeneralQueryStringValue.NotFoundOrNoAccess));
				}
			}
			return result;
		}

		#endregion
	}
}