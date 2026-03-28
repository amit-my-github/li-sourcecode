using System.Collections.Generic;
using System.Globalization;
using LI.Model.BusinessModel.Dossier;

namespace LI.ServiceProxy.Dossier
{
    /// <summary>
    /// Sub dossier service proxy class
    /// </summary>
    public class SubDossierServiceProxy : ServiceProxyBase, ISubDossierServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SubDossierServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Dossier/SubDossier/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Creates the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        public CreateSubDossierResponse CreateSubDossier(CreateSubDossierRequest requestData)
        {
            return MakeRequest<CreateSubDossierResponse, CreateSubDossierRequest>("CreateSubDossier", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Renames the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        public RenameSubDossierResponse RenameSubDossier(RenameSubDossierRequest requestData)
        {
            return MakeRequest<RenameSubDossierResponse, RenameSubDossierRequest>("RenameSubDossier", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Deletes the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteSubDossier(DeleteSubDossierRequest requestData)
        {
            return MakeRequest<string, DeleteSubDossierRequest>("DeleteSubDossier", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Moves the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string MoveSubDossier(MoveSubDossierRequest requestData)
        {
            return MakeRequest<string, MoveSubDossierRequest>("MoveSubDossier", ServiceRequestType.Post, requestData);
        }
        
        /// <summary>
        /// Gets the name of the sub dossier.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Subdossier name
        /// </returns>
        public string GetSubDossierName(long subDossierId, long dossierId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"subDossierId", subDossierId.ToString(CultureInfo.InvariantCulture)},
                    {"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                   
                };
            return GetRequest<string>("GetSubDossierName", queryParam);
        }

        /// <summary>
        /// Gets the sub dossier preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return sub dossier preview response model
        /// </returns>
        public SubDossierPreviewResponse GetSubDossierPreview(SubDossierPreviewRequest requestData)
        {
            return MakeRequest<SubDossierPreviewResponse, SubDossierPreviewRequest>("GetSubDossierPreview", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the sub dossiers for save alert.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return sub dossier details response model
        /// </returns>
        public SubDossierDetailsResponse GetSubDossiersForSaveAlert(long dossierId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<SubDossierDetailsResponse>("GetSubDossiersForSaveAlert", queryParam);
        }

        /// <summary>
        /// Gets the subdossier details for move.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns response of sub dossier details for move
        /// </returns>
        public SubDossierDetailsForMoveResponse GetSubDossierDetailsForMove(long dossierId, long subDossierId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)},
                    {"subDossierId", subDossierId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<SubDossierDetailsForMoveResponse>("GetSubDossierDetailsForMove", queryParam);
        }

        #endregion
    }
}