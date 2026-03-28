using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using StructureMap;

namespace CollectionDocumentIdUpdater
{
    class Program
    {
        static void Main(string[] args)
        {
            var culture = CultureInfo.CreateSpecificCulture("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            LI.SolrClient.Ioc.ContainerBootstrapper.Initialize();

            var solrSearcher = ObjectFactory.GetInstance<ISolrSearcher>();

            var start = 0;
            var totalResult = 0;
            var fetchedRecord = 0;
            var rows = 500;

            do
            {
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = start,
                    Rows = rows,
                    FilterQueries = new List<ISolrQuery> {new SolrFieldQuery("DocumentVisibility", "SOURCE"), new SolrFieldQuery("Job", "publicationtitleIndexJob") },
                    Fields = new List<string> {"ID", "SourceID"}
                };

                var solrConfiguration = new SolrConfiguration(ConfigurationManager.AppSettings["SolrInstanceUsedForDossierNoteStorage"], 90000);
                var result = solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.Documents != null && result.Documents.Count > 0)
                {
                    if (start == 0)
                    {
                        totalResult = result.NumberFound;
                    }

                    GenerateScript(result.Documents);
                    start += rows;
                    fetchedRecord += result.Documents.Count;
                }
                else
                {
                    break;
                }
                
            } while (totalResult > fetchedRecord);



        }

        private static void GenerateScript(IList<SolrDocument> documents)
        {
            var text = new StringBuilder(); 
            foreach (var document in documents)
            {
                var id = document.GetValue<string>("ID");
                var sourceId = document.GetValue<int?>("SourceID");
                if (!string.IsNullOrWhiteSpace(id) && sourceId.HasValue && sourceId.Value > 0)
                {
                    var script = string.Format(CultureInfo.InvariantCulture, "UPDATE DossierDoc SET DocumentId='source-{0}' WHERE DocType='SOURCE' AND DocumentId='{1}'", sourceId.Value, id);
                    text.AppendLine(script);
                }
                else
                {
                    Console.WriteLine("ID: " + (id??string.Empty) + " => SourceID: " + (sourceId.HasValue ? sourceId.Value.ToString() : string.Empty));
                }
            }

            File.AppendAllText(AppDomain.CurrentDomain.BaseDirectory.TrimEnd(new[] {'\\'}) + @"\UpdateScript.sql", text.ToString());
        }
    }
}
