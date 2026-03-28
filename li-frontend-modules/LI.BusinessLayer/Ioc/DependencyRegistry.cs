using LI.Core.IO;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Ioc
{
    /// <summary>
    /// Dependency registry class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DependencyRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DependencyRegistry"/> class.
        /// </summary>
        public DependencyRegistry()
        {
            RegisterCoreLibrary();
        }

        #endregion

        #region Methods

        private void RegisterCoreLibrary()
        {
            For<IFileWrapper>().Use<FileWrapper>();
            For<IFileInfoWrapper>().Use<FileInfoWrapper>();
            For<IDirectoryWrapper>().Use<DirectoryWrapper>();
            For<IDirectoryInfoWrapper>().Use<DirectoryInfoWrapper>(); 
            For<IWebDavRequestHandler>().Use<WebDavRequestHandler>();
        }

        #endregion
    }
}
