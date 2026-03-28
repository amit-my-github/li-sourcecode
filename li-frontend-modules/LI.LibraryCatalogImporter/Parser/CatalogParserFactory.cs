using LI.LibraryCatalogImporter.Common;
using StructureMap;
using System.Globalization;

namespace LI.LibraryCatalogImporter.Parser
{
    /// <summary>
    /// Catalog Parser Factory Class.
    /// </summary>
    public class CatalogParserFactory : ICatalogParserFactory
    {
        #region Methods

        /// <summary>
        /// Gets the catalog parser.
        /// </summary>
        /// <param name="importType">Type of the import.</param>
        /// <returns>
        /// Returns catalog parser instance.
        /// </returns>
        public ICatalogParser GetCatalogParser(string importType)
        {
            if (!string.IsNullOrWhiteSpace(importType))
            {
                switch (importType.ToUpper(CultureInfo.InvariantCulture))
                {
                    case ParseType.Adlib:
                    {
                        return ObjectFactory.GetNamedInstance<ICatalogParser>("AdlibParser");
                    }
                    case ParseType.Bibis:
                    {
                        return ObjectFactory.GetNamedInstance<ICatalogParser>("BibisParser");
                    }
                    case ParseType.BibisAkd:
                    {
                        return ObjectFactory.GetNamedInstance<ICatalogParser>("BibisAkdParser");
                    }
                    case ParseType.BibisCxtb:
                    {
                        return ObjectFactory.GetNamedInstance<ICatalogParser>("BibisCxtbParser");
                    }
                    case ParseType.BibisVanTraa:
                    {
                        return ObjectFactory.GetNamedInstance<ICatalogParser>("BibisVanTraaParser");
                    }
                    default:
                        return null;
                }
            }
            return null;
        }

        #endregion

    }
}