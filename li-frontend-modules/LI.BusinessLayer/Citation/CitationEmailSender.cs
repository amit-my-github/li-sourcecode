using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Citation;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Citation email sender class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="ICitationEmailSender" />
	public class CitationEmailSender : BusinessBase, ICitationEmailSender
	{
		#region Member variables

		/// <summary>
		/// The dossier permalink
		/// </summary>
		private readonly IDossierPermalink _dossierPermalink;

		/// <summary>
		/// The mail manager
		/// </summary>
		private readonly IMailManager _mailManager;

		/// <summary>
		/// The citation acknowledgment repository
		/// </summary>
		private readonly ICitationAcknowledgmentRepository _citationAcknowledgmentRepository;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="CitationAcknowledgmentManager" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="citationAcknowledgmentRepository">The citation acknowledgment repository.</param>
		/// <param name="dossierPermalink">The dossier permalink.</param>
		/// <param name="mailManager">The mail manager.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
		public CitationEmailSender(string subSiteCode, ICitationAcknowledgmentRepository citationAcknowledgmentRepository, IDossierPermalink dossierPermalink, IMailManager mailManager)
		{
			_citationAcknowledgmentRepository = citationAcknowledgmentRepository;
			_dossierPermalink = dossierPermalink;
			_mailManager = mailManager;
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Called when sub site code changed.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		public override void OnSubSiteCodeChange(string subSiteCode)
		{
			base.OnSubSiteCodeChange(subSiteCode);
			_mailManager.SubSiteCode = subSiteCode;
			_dossierPermalink.SubSiteCode = subSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_mailManager.UiCultureCode = uiCultureCode;
			_dossierPermalink.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Sends the mail.
		/// </summary>
		/// <param name="citationAcknowledgment">The citation acknowledgment.</param>
		/// <param name="email">The email.</param>
		/// <param name="documentsCount">The documents count.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="templateKey">The template key.</param>
		public void SendMail(CitationAcknowledgment citationAcknowledgment, string email, int documentsCount, long? dossierId, string templateKey)
		{
			var uiCultureCode = citationAcknowledgment.UiCultureCode;
			var mailData = new MailData
			{
				FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
				IsHtmlBody = true,
				ToEmail = email,
				Bcc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InquiryEmailSendTo, SubSiteCode),
				FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
			};
			_mailManager.TemplateKey = templateKey;
			_mailManager.TemplatePlaceholders = new Dictionary<string, string>
			{
				{Core.Common.Constants.Placeholder.DocumentsCount, documentsCount.ToString(CultureInfo.InvariantCulture)},
				{Core.Common.Constants.Placeholder.PdfPermalink, _dossierPermalink.GetCitationPermalink(citationAcknowledgment.UniqueId)},
				{Core.Common.Constants.Placeholder.SubjectText, TextResourceManager.GetResource(TextResourceKeys.CitationExtractionEmailSubject, uiCultureCode)},
				{Core.Common.Constants.Placeholder.Hours, ApplicationConfigurationManager.GetKey<int>(ConfigKeys.CleanupCitationDocumentsBeforeHours, SubSiteCode).ToString(CultureInfo.InvariantCulture)}
			};
			if (dossierId > 0 && citationAcknowledgment.WantToCreateDossier)
			{
				_mailManager.TemplatePlaceholders.AddRange(new Dictionary<string, string>
				{
					{Core.Common.Constants.Placeholder.DossierName, citationAcknowledgment.DossierName},
					{Core.Common.Constants.Placeholder.Permalink, _dossierPermalink.GetDossierPermalink(dossierId.Value)}
				});
			}
			_mailManager.UiCultureCode = uiCultureCode;
			_mailManager.SetTemplate();
			if (_mailManager.SendMail(mailData))
			{
				_citationAcknowledgmentRepository.UpdateEmailSentOn(citationAcknowledgment.Id);
			}
		}

		/// <summary>
		/// Sends the no citations found mail.
		/// </summary>
		/// <param name="toEmail">To email.</param>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public void SendNoCitationsFoundMail(string toEmail, string uiCultureCode)
		{
			var mailData = new MailData
			{
				FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
				IsHtmlBody = true,
				ToEmail = toEmail,
				Bcc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InquiryEmailSendTo, SubSiteCode),
				FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
			};
			_mailManager.TemplateKey = Core.Common.Constants.Template.CitationExtractionNoCitationsFoundEmail;
			_mailManager.TemplatePlaceholders = new Dictionary<string, string>
			{
				{Core.Common.Constants.Placeholder.SubjectText, TextResourceManager.GetResource(TextResourceKeys.CitationExtractionEmailSubject, uiCultureCode)}
			};
			_mailManager.UiCultureCode = uiCultureCode;
			_mailManager.SetTemplate();
			_mailManager.SendMail(mailData);
		}

		#endregion
	}
}
