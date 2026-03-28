using LI.Core.FileUpload;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Parser;
using LI.LibraryCatalogImporter.Parser.Adlib;
using LI.LibraryCatalogImporter.Parser.Bibis;
using LI.LibraryCatalogImporter.Parser.Bibis.Akd;
using LI.LibraryCatalogImporter.Parser.Bibis.Cxtb;
using LI.LibraryCatalogImporter.Parser.Bibis.VanTraa;
using LI.LibraryCatalogImporter.Wrapper;
using StructureMap.Configuration.DSL;

namespace LI.LibraryCatalogImporter.loc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            RegisterCommonClasses();
            RegisterParserClasses();
            RegisterWrapperClasses();
            RegisterWorksheetScannerClasses();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Registers the common classes.
        /// </summary>
        private void RegisterCommonClasses()
        {
            For<ICommandLineParser>().Use<CommandLineParser>().AlwaysUnique();
            For<ILogger>().Use<Logger>().AlwaysUnique();
            For<ICommandLineValidator>().Use<CommandLineValidator>().AlwaysUnique();
            For<ICatalogImporter>().Use<CatalogImporter>().AlwaysUnique();
            For<ILibraryCatalogImportProcessor>().Use<LibraryCatalogImportProcessor>().AlwaysUnique();
            For<IAppSettingManager>().Use<AppSettingManager>().AlwaysUnique();
            For<IFileUploader>().Use<FileUploader>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the parser classes.
        /// </summary>
        private void RegisterParserClasses()
        {
            For<ICatalogParserFactory>().Use<CatalogParserFactory>().AlwaysUnique();
            For<ICatalogParser>().Use<BibisParser>().Named("BibisParser").Ctor<IWorksheetScanner>("excelWorksheetWrapper").IsNamedInstance("BibisWorksheetScanner").AlwaysUnique();
            For<ICatalogParser>().Use<AdlibParser>().Named("AdlibParser").Ctor<IWorksheetScanner>("excelWorksheetWrapper").IsNamedInstance("AdlibWorksheetScanner").AlwaysUnique();
            For<ICatalogParser>().Use<BibisAkdParser>().Named("BibisAkdParser").Ctor<IWorksheetScanner>("excelWorksheetWrapper").IsNamedInstance("BibisAkdWorksheetScanner").AlwaysUnique();
            For<ICatalogParser>().Use<BibisCxtbParser>().Named("BibisCxtbParser").Ctor<IWorksheetScanner>("excelWorksheetWrapper").IsNamedInstance("BibisCxtbWorksheetScanner").AlwaysUnique();
            For<ICatalogParser>().Use<BibisVanTraaParser>().Named("BibisVanTraaParser").Ctor<IWorksheetScanner>("excelWorksheetWrapper").IsNamedInstance("BibisVanTraaWorksheetScanner").AlwaysUnique();
        }

        /// <summary>
        /// Registers the worksheet scanner classes.
        /// </summary>
        private void RegisterWorksheetScannerClasses()
        {
            For<IWorksheetScanner>().Use<AdlibWorksheetScanner>().Named("AdlibWorksheetScanner").AlwaysUnique();
            For<IWorksheetScanner>().Use<BibisWorksheetScanner>().Named("BibisWorksheetScanner").AlwaysUnique();
            For<IWorksheetScanner>().Use<BibisAkdWorksheetScanner>().Named("BibisAkdWorksheetScanner").AlwaysUnique();
            For<IWorksheetScanner>().Use<BibisCxtbWorksheetScanner>().Named("BibisCxtbWorksheetScanner").AlwaysUnique();
            For<IWorksheetScanner>().Use<BibisVanTraaWorksheetScanner>().Named("BibisVanTraaWorksheetScanner").AlwaysUnique();
        }

        /// <summary>
        /// Registers the wrapper classes.
        /// </summary>
        private void RegisterWrapperClasses()
        {
            For<IConsoleWrapper>().Use<ConsoleWrapper>().AlwaysUnique();
        }

        #endregion
    }
}