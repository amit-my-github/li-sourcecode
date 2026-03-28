using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Share result request class
    /// </summary>
    public class ShareResultRequest
    {
        #region Constructor
        
        /// <summary>
        /// Initializes a new instance of the <see cref="ShareResultRequest"/> class.
        /// </summary>
        public ShareResultRequest()
        {
            EmailList = new List<string>();
        } 

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the email request.
        /// </summary>
        /// <value>
        /// The email request.
        /// </value>
        public EmailSearchResultRequest EmailRequest { get; set; }

        /// <summary>
        /// Gets or sets the email subject.
        /// </summary>
        /// <value>
        /// The email subject.
        /// </value>
        public string EmailSubject { get; set; }

        /// <summary>
        /// Gets or sets the email text.
        /// </summary>
        /// <value>
        /// The email text.
        /// </value>
        public string EmailText { get; set; }

        /// <summary>
        /// Gets or sets the is send copy to yourself.
        /// </summary>
        /// <value>
        /// The is send copy to yourself.
        /// </value>
        public bool IsSendCopyToYourself { get; set; }

        /// <summary>
        /// Gets or sets the other email address.
        /// </summary>
        /// <value>
        /// The other email address.
        /// </value>
        public string OtherEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the email list.
        /// </summary>
        /// <value>
        /// The email list.
        /// </value>
        public List<string> EmailList { get; set; }

        /// <summary>
        /// Gets or sets the is share email.
        /// </summary>
        /// <value>
        /// The is share email.
        /// </value>
        public bool IsShareEmail { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the hash.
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
        /// Gets or sets the company theme path.
        /// </summary>
        /// <value>
        /// The company theme path.
        /// </value>
        public string CompanyThemePath { get; set; }

        /// <summary>
        /// Gets or sets the email greeting.
        /// </summary>
        /// <value>
        /// The email greeting.
        /// </value>
        public string EmailGreeting { get; set; }

        /// <summary>
        /// Gets or sets the email signature.
        /// </summary>
        /// <value>
        /// The email signature.
        /// </value>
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
        ///   if this instance is export sub dossier call; otherwise,false.
        /// </value>
        public bool IsExportSubDossierCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this request has recent email list checked.
        /// </summary>
        /// <value>
        /// <c>true</c> if request has recent email list; otherwise, <c>false</c>.
        /// </value>
        public bool HasRecentEmailListChecked { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        #endregion
    }
}