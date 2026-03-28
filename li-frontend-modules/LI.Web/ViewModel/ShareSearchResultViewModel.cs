using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Share Email Or Social Media ViewModel Class 
    /// </summary>
    public class ShareSearchResultViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ShareSearchResultViewModel"/> class.
        /// </summary>
        public ShareSearchResultViewModel()
        {
            RecentEmailAddresses = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the email subject.
        /// </summary>
        /// <value>
        /// The email subject.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SearchResultsShareResultEmailSubject))]
        public string EmailSubject { get; set; }

        /// <summary>
        /// Gets or sets the email text.
        /// </summary>
        /// <value>
        /// The email text.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SearchResultsShareResultEmailText))]
        public string EmailText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send copy to yourself].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send copy to yourself]; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SearchResultsShareResultSendCopyToYourself))]
        public bool IsSendCopyToYourself { get; set; }

        /// <summary>
        /// Gets or sets the other email address.
        /// </summary>
        /// <value>
        /// The other email address.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SearchResultsShareResultEmailSendTo))]
        public string OtherEmailAddress { get; set; }

        /// <summary>
        /// Gets the recent email addresses.
        /// </summary>
        /// <value>
        /// The recent email addresses.
        /// </value>
        public ICollection<string> RecentEmailAddresses { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is check email address.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is check email address; otherwise, <c>false</c>.
        /// </value>
        public bool IsCheckEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the selectd document identifier.
        /// </summary>
        /// <value>
        /// The selectd document identifier.
        /// </value>
        public string SelectedDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the no of document identifier.
        /// </summary>
        /// <value>
        /// The no of document identifier.
        /// </value>
        public bool IsViewSocialMedia { get; set; }

        /// <summary>
        /// Gets or sets the share social media request view model.
        /// </summary>
        /// <value>
        /// The share social media request view model.
        /// </value>
        public ShareSocialMediaViewModel ShareSocialMediaRequestViewModel { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public string SelectedDocId { get; set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets the email greeting.
        /// </summary>
        /// <value>
        /// The email greeting.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SearchResultsShareResultEmailText))]
        public string EmailGreeting { get; set; }

        /// <summary>
        /// Gets or sets the email signature.
        /// </summary>
        /// <value>
        /// The email signature.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SearchResultsShareResultEmailText))]
        public string EmailSignature { get; set; }

        /// <summary>
        /// Gets or sets the type of the share or export.
        /// </summary>
        /// <value>
        /// The type of the share or export.
        /// </value>
        public string ShareOrExportType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is export sub dossier call.
        /// </summary>
        /// <value>
        ///  if this instance is export sub dossier call; otherwise,false.
        /// </value>
        public bool IsExportSubDossierCall { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        #endregion
    }
}