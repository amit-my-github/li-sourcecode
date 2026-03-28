using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// Save internal content request
    /// </summary>
    public class SaveInternalContentRequest
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveInternalContentRequest"/> class.
        /// </summary>
        public SaveInternalContentRequest()
        {
            Authors = new List<string>();
            LawAreas = new List<string>();
            Keywords = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long? Id { get; set; }

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the file operation.
        /// </summary>
        /// <value>
        /// The file operation.
        /// </value>
        public string FileOperation { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the uploaded by user identifier.
        /// </summary>
        /// <value>
        /// The uploaded by user identifier.
        /// </value>
        public int UploadedByUserId { get; set; }
        
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        /// <value>
        /// The unique identifier.
        /// </value>
        public string UniqueId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public string Topic { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public DateTime? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the enactment date.
        /// </summary>
        /// <value>
        /// The enactment date.
        /// </value>
        public DateTime? EnactmentDate { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the type of the relation.
        /// </summary>
        /// <value>
        /// The type of the relation.
        /// </value>
        public string RelationType { get; set; }

        /// <summary>
        /// Gets or sets the name of the law.
        /// </summary>
        /// <value>
        /// The name of the law.
        /// </value>
        public string LawName { get; set; }

        /// <summary>
        /// Gets or sets the search number.
        /// </summary>
        /// <value>
        /// The search number.
        /// </value>
        public string SearchNumber { get; set; }

        /// <summary>
        /// Gets or sets the institution.
        /// </summary>
        /// <value>
        /// The institution.
        /// </value>
        public string Institution { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this document is open in viewer.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this document is open in viewer; otherwise, <c>false</c>.
        /// </value>
        public bool IsOpenInViewer { get; set; }

        /// <summary>
        /// Gets or sets the name of the uploaded file.
        /// </summary>
        /// <value>
        /// The name of the uploaded file.
        /// </value>
        public string UploadedFileName { get; set; }

        /// <summary>
        /// Gets or sets the file location.
        /// </summary>
        /// <value>
        /// The file location.
        /// </value>
        public string FileLocation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is file uploaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is file uploaded; otherwise, <c>false</c>.
        /// </value>
        public bool IsFileUploaded { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is uploaded to back end.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is uploaded to back end; otherwise, <c>false</c>.
        /// </value>
        public bool IsUploadedToBackEnd { get; set; }
        
        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public ICollection<string> Authors { get; private set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; private set; }

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <value>
        /// The keywords.
        /// </value>
        public ICollection<string> Keywords { get; private set; }

        #endregion
    }
}
