using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Dossier
{
    /// <summary>
    /// Note service proxy class
    /// </summary>
    public class NoteServiceProxy : ServiceProxyBase, INoteServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public NoteServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Dossier/Note/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Detaches the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Document</returns>
        public Model.BusinessModel.SearchV2.Document DetachDossierNote(DossierNoteRequest requestData)
        {
            return MakeRequest<Model.BusinessModel.SearchV2.Document, DossierNoteRequest>("DetachDossierNote", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Attaches the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>List of attached note</returns>
        public ICollection<Model.BusinessModel.Search.DossierNote> AttachDossierNote(DossierNoteRequest requestData)
        {
            return MakeRequest<List<Model.BusinessModel.Search.DossierNote>, DossierNoteRequest>("AttachDossierNote", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="request">The company request data.</param>
        /// <returns>
        /// Returns Dossier note response
        /// </returns>
        public DossierNoteResponse GetDossierNoteDetails(DossierNoteDetailRequest request)
        {
            return MakeRequest<DossierNoteResponse, DossierNoteDetailRequest>("GetDossierNoteDetails", ServiceRequestType.Post, request);
        }


        /// <summary>
        /// Saves the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Save dossier note response
        /// </returns>
        public SaveDossierNoteResponse SaveDossierNote(DossierNoteRequest requestData)
        {
            return MakeRequest<SaveDossierNoteResponse, DossierNoteRequest>("SaveDossierNote", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the dossier note preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return dossier not preview response model
        /// </returns>
        public DossierNotePreviewResponse GetDossierNotePreview(DossierNotePreviewRequest requestData)
        {
            return MakeRequest<DossierNotePreviewResponse, DossierNotePreviewRequest>("GetDossierNotePreview", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Moves attached dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns true if attached note is moved otherwise false.
        /// </returns>
        public bool MoveAttachedDossierNote(MoveDossierNoteRequest requestData)
        {
            return MakeRequest<bool, MoveDossierNoteRequest>("MoveAttachedDossierNote", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the dossier note details for permalink.
        /// </summary>
        /// <param name="uuid">The UUID.</param>
        /// <returns>
        /// Return dossier note details for permalink response class
        /// </returns>
        public DossierNoteDetailsForPermalinkResponse GetDossierNoteDetailsForPermalink(string uuid)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"uuid", uuid}
                };
            return GetRequest<DossierNoteDetailsForPermalinkResponse>("GetDossierNoteDetailsForPermalink", queryParam);
        }

        /// <summary>
        /// Gets the UUID for pending note.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns uuid of pending dossier note
        /// </returns>
        public string GetUuidForPendingNote(long id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("GetUuidForPendingNote", queryParam);
        }

        /// <summary>
        /// Gets the dossier note permalink by note identifier.
        /// </summary>
        /// <param name="dossierNoteId">The dossier note identifier.</param>
        /// <returns>
        /// Returns dossier note permalink by note identifier
        /// </returns>
        public string GetDossierNotePermalinkByNoteId(long dossierNoteId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"dossierNoteId", dossierNoteId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("GetDossierNotePermalinkByNoteId", queryParam);
        }

        #endregion
    }
}