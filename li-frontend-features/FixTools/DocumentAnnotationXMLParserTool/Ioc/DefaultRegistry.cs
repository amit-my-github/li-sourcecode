using DocumentAnnotationXMLParserTool.Logging;
using StructureMap.Configuration.DSL;

namespace DocumentAnnotationXMLParserTool.Ioc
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
            For<ILogger>().Use<Logger>().AlwaysUnique();
            For<IProcessor>().Use<Processor>().AlwaysUnique();
        }

        #endregion
    }
}
