using LI.AlertsSender.Common;
using LI.AlertsSender.Eligibility;
using LI.AlertsSender.Email;
using LI.AlertsSender.Log;
using LI.AlertsSender.Search;
using StructureMap.Configuration.DSL;

namespace LI.AlertsSender.Ioc
{
    /// <summary>
    /// Common registry class
    /// </summary>
    public class CommonRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonRegistry"/> class.
        /// </summary>
        public CommonRegistry()
        {
            RegisterCommonClasses();
            RegisterSearchManagers();
            RegisterEmailClasses();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Registers the common classes.
        /// </summary>
        private void RegisterCommonClasses()
        {
            For<ICommandLineParser>().Use<CommandLineParser>();
            For<ILogger>().Use<Logger>();
            For<ICompanySiteAccess>().Use<CompanySiteAccess>();
            For<IAlertEligibility>().Use<AlertEligibility>();
            For<IAlertProcessor>().Use<AlertProcessor>();
            For<IUserProcessor>().Use<UserProcessor>();
            For<ISenderProcessor>().Use<SenderProcessor>();
            For<ISearchFactory>().Use<SearchFactory>();
            For<IPublicationTitleCaching>().Use<PublicationTitleCaching>();
            For<INonCombinedViewIdentifierStorage>().Use<NonCombinedViewIdentifierStorage>();
        }

        /// <summary>
        /// Registers the search managers.
        /// </summary>
        private void RegisterSearchManagers()
        {
            For<ISearchManager>().Use<SourceSearchManager>().Named("SourceSearchManager");
            For<ISearchManager>().Use<DefaultSearchManager>().Named("DefaultSearchManager");
            For<ISearchManager>().Use<LibraryBookSearchExecutor>().Named("LibraryBookSearchExecutor");
            For<ISearchManager>().Use<SourceCatalogSearchExecutor>().Named("SourceCatalogSearchExecutor");
        }

        /// <summary>
        /// Registers the email classes.
        /// </summary>
        private void RegisterEmailClasses()
        {

            For<ICombinedEmailProcessor>().Use<CombinedEmailProcessor>();
            For<INonCombinedEmailProcessor>().Use<NonCombinedEmailProcessor>();
            For<ICombinedEmailGenerator>().Use<CombinedEmailGenerator>();
            For<IEmailDispatcher>().Use<EmailDispatcher>();
            For<IEmailHeader>().Use<EmailHeader>();
            For<INonCombinedEmailGenerator>().Use<NonCombinedEmailGenerator>();
        }

        #endregion
    }
}