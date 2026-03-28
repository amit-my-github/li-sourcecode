using LI.NewsletterSender.BusinessLogicWrapper;
using LI.NewsletterSender.Log;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.NewsletterSender.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            RegisterCommonClasses();
            RegisterNewsletterSender();
            RegisterBusinessLogicWrappers();
        }

        /// <summary>
        /// Registers the common classes.
        /// </summary>
        private void RegisterCommonClasses()
        {
            For<ICommandLineManager>().Use<CommandLineManager>().AlwaysUnique();
            For<ILogger>().Use<Logger>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the newsletter sender.
        /// </summary>
        private void RegisterNewsletterSender()
        {
            For<IDossierProvider>().Use<DossierProvider>().AlwaysUnique();
            For<INewsletterSenderProcessor>().Use<NewsletterSenderProcessor>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the business logic wrappers.
        /// </summary>
        private void RegisterBusinessLogicWrappers()
        {
            For<IDossier>().Use<Dossier>();
        }

        #endregion
    }
}