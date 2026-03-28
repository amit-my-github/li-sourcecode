using AutoMapper;
using LI.Resources.Localization;
using LI.ServiceProxy;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Search;
using LI.WebApi.Core.Security;
using LI.WebApi.Models.Version2.Digibieb;

namespace LI.WebApi.Implementation.Digibieb
{
    /// <summary>
    /// Library source service class
    /// </summary>
    public class LibrarySourceService : ImplementationBase, ILibrarySourceService
    {
        #region Member variables

        /// <summary>
        /// The source service proxy
        /// </summary>
        private readonly ISourceServiceProxy _sourceServiceProxy;

        /// <summary>
        /// The company setting management service
        /// </summary>
        private readonly ICompanySettingManagementServiceProxy _companySettingServiceProxy;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibrarySourceService" /> class.
        /// </summary>
        /// <param name="sourceServiceProxy">The source service proxy.</param>
        /// <param name="companySettingServiceProxy">The company setting service proxy.</param>
        public LibrarySourceService(ISourceServiceProxy sourceServiceProxy, ICompanySettingManagementServiceProxy companySettingServiceProxy)
        {
            _sourceServiceProxy = sourceServiceProxy;
            _companySettingServiceProxy = companySettingServiceProxy;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the source service proxy.
        /// </summary>
        /// <value>
        /// The source service proxy.
        /// </value>
        public ISourceServiceProxy SourceServiceProxy
        {
            get
            {
                _sourceServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _sourceServiceProxy.SetParameter(new ServiceProxyParameter {UiCultureCode = Controller.CultureCode});
                return _sourceServiceProxy;
            }
        }

        /// <summary>
        /// Gets or sets the company setting management service.
        /// </summary>
        /// <value>
        /// The company setting management service.
        /// </value>
        public ICompanySettingManagementServiceProxy CompanySettingService
        {
            get
            {
                _companySettingServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _companySettingServiceProxy.SetParameter(new ServiceProxyParameter {UiCultureCode = Controller.CultureCode});
                return _companySettingServiceProxy;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the library sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library source response.
        /// </returns>
        public LibrarySourceResponse GetLibrarySources(LibrarySourceRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.Q))
            {
                request.Q = TextFormatter.RemoveUnsafeCharacters(request.Q);
            }
            var serviceRequest = request != null ? Mapper.Map<LibrarySourceRequest, Model.BusinessModel.Digibieb.LibrarySourceRequest>(request) : new Model.BusinessModel.Digibieb.LibrarySourceRequest();
            serviceRequest.UserId = Controller.UserId;
            serviceRequest.Rows = serviceRequest.Rows ?? 20;
            var response = SourceServiceProxy.GetLibrarySources(serviceRequest);
            return Mapper.Map<Model.BusinessModel.Digibieb.LibrarySourceResponse, LibrarySourceResponse>(response);
        }

        /// <summary>
        /// Determines whether this instance is authorized.
        /// </summary>
        /// <returns>
        /// Returns validation status.
        /// </returns>
        public string IsAuthorized()
        {
            var message = string.Empty;
            if (!CompanySettingService.IsAuthorizedToRetrieveLibraryBooksViaApi(Controller.UserId))
            {
                message = TextResourceManager.GetResource(TextResourceKeys.UnauthorizedAccess, Controller.CultureCode);
            }
            return message;
        }

        #endregion
    }
}