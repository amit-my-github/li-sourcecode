using LI.BusinessLayer.Crab;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Crab;
using LI.Model.BusinessModel.Documents;
using Newtonsoft.Json;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Annotation Indexer class.
    /// </summary>
    public class AnnotationIndexer : BusinessBase, IAnnotationIndexer
    {
        #region Member variables

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        /// <summary>
        /// The annotation XML generator
        /// </summary>
        private readonly IAnnotationXmlGenerator _annotationXmlGenerator;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationIndexer" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="indexer">The indexer.</param>
        /// <param name="annotationXmlGenerator">The annotation XML generator.</param>
        /// <param name="companyRepository">The company repository.</param>
        public AnnotationIndexer(string subSiteCode, IIndexer indexer, IAnnotationXmlGenerator annotationXmlGenerator, ICompanyRepository companyRepository)
        {
            _indexer = indexer;
            _annotationXmlGenerator = annotationXmlGenerator;
            _companyRepository = companyRepository;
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
            _indexer.SubSiteCode = subSiteCode;
            _annotationXmlGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _indexer.UiCultureCode = uiCultureCode;
            _annotationXmlGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Adds the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns response</returns>
        public SaveAnnotationResponse Add(SaveAnnotationRequest request)
        {
            var saveAnnotationResponse = new SaveAnnotationResponse { Status = ResponseStatus.Failure };
            if (request == null)
            {
                return saveAnnotationResponse;
            }
            var result = _indexer.PostData(_annotationXmlGenerator.GenerateAddAnnotationXml(request), CrabActionType.Upload, _companyRepository.GetCompanyNameById(request.CompanyId), request.UserId);
            if (result != null)
            {
                var response = JsonConvert.DeserializeObject<PostResponse>(result);
                if (response != null && response.Result != null && response.Result.DocumentIds != null && response.Result.DocumentIds.Count > 0 && (response.Result.Errors == null || (response.Result.Errors != null && response.Result.Errors.Count == 0)))
                {
                    saveAnnotationResponse = new SaveAnnotationResponse { Status = ResponseStatus.Success, DocumentId = response.Result.DocumentIds.First().Value };
                }
            }
            return saveAnnotationResponse;
        }

        /// <summary>
        /// Updates the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns update response</returns>
        public SaveAnnotationResponse Update(SaveAnnotationRequest request)
        {
            if (request == null)
            {
                return new SaveAnnotationResponse { Status = ResponseStatus.NoAccess };
            }
            var postData = _annotationXmlGenerator.GenerateUpdateAnnotationXml(request);
            SaveAnnotationResponse response;
            if (postData != null && postData.Status == ResponseStatus.Success)
            {
                _indexer.PostData(postData.UpdateXml, CrabActionType.Update, _companyRepository.GetCompanyNameById(request.CompanyId), request.UserId);
                response = new SaveAnnotationResponse { Status = ResponseStatus.Success };
            }
            else
            {
                response = new SaveAnnotationResponse { Status = ResponseStatus.NoAccess };
            }
            return response;

        }

        /// <summary>
        /// Deletes the specified annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns delete action status</returns>
        public DeleteAnnotationResponse Delete(DeleteAnnotationRequest request)
        {
            if (request == null)
            {
                return new DeleteAnnotationResponse { Status = ResponseStatus.NoAccess };
            }
            var postData = _annotationXmlGenerator.GenerateDeleteRequestQueryString(request);
            DeleteAnnotationResponse response;
            if (postData != null && postData.Status == ResponseStatus.Success)
            {
                _indexer.PostData(postData.QueryString, CrabActionType.Delete, _companyRepository.GetCompanyNameById(request.CompanyId), request.UserId);
                response = new DeleteAnnotationResponse { Status = ResponseStatus.Success };
            }
            else
            {
                response = new DeleteAnnotationResponse { Status = ResponseStatus.NoAccess };
            }
            return response;
        }

        #endregion
    }
}
