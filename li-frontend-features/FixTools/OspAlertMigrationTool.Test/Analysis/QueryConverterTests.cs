using Microsoft.VisualStudio.TestTools.UnitTesting;
using OspAlertMigrationTool.Analysis;
using System.Collections.Generic;
using System.Linq;

namespace OspAlertMigrationTool.Test.Analysis
{
    [TestClass()]
    public class QueryConverterTests
    {
        [TestMethod]
        public void ConvertTest1()
        {
            //Arrange
            var rawQuery = "Source:(\"Overheid.nl\" OR \"Europese Unie\" OR \"Cremers\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("Source:Overheid.nl$$Europese Unie$$Cremers", actual.Queries.ElementAt(0));
        }

        [TestMethod]
        public void ConvertTest2()
        {
            //Arrange
            var rawQuery = "TopLevelNavigation:(\"Nederland|Rechtspraak\" OR \"Europa|Rechtspraak\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak$$1|015_Europa|010_Rechtspraak", actual.Queries.ElementAt(0));
        }

        [TestMethod]
        public void ConvertTest3()
        {
            //Arrange
            var rawQuery = "IssuingInstitution:(\"Hoge Raad\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("IssuingInstitution:Hoge Raad", actual.Queries.ElementAt(0));
        }

        [TestMethod]
        public void ConvertTest4()
        {
            //Arrange
            var rawQuery = "PublicationDate:[20100101 TO *]";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("PublicationYearGroup:2010-heden", actual.Queries.ElementAt(0));
        }
        
        [TestMethod]
        public void ConvertTest5()
        {
            //Arrange
            var rawQuery = "NOT PublicationDate:[20100101 TO *]";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("-PublicationYearGroup:2010-heden", actual.Queries.ElementAt(0));
        }


        [TestMethod]
        public void ConvertTest6()
        {
            //Arrange
            var rawQuery = "NOT EnactmentDate:[20100101 TO *]";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Skiped, actual.Status);
            Assert.AreEqual(0, actual.Queries.Count);
        }

        [TestMethod]
        public void ConvertTest7()
        {
            //Arrange
            var rawQuery = "Source:(\"Overheid.nl\") AND Source:(\"Europese Unie\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(2, actual.Queries.Count);
            Assert.AreEqual("Source:Overheid.nl", actual.Queries.ElementAt(0));
            Assert.AreEqual("Source:Europese Unie", actual.Queries.ElementAt(1));
        }

        [TestMethod]
        public void ConvertTest8()
        {
            //Arrange
            var rawQuery = "(((TopLevelNavigation:(\"Nederland|Rechtspraak\")) AND (Annotated:(\"true\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(2, actual.Queries.Count);
            Assert.AreEqual("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", actual.Queries.ElementAt(0));
            Assert.AreEqual("Annotated:/*Geannoteerd*/True", actual.Queries.ElementAt(1));
        }

        [TestMethod]
        public void ConvertTest9()
        {
            //Arrange
            var rawQuery = "(((TopLevelNavigation:(\"Nederland|Rechtspraak\")) AND (Annotated:(\"true\")) AND Source:(\"Overheid.nl\" OR \"Europese Unie\" OR \"Cremers\")))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(3, actual.Queries.Count);
            Assert.AreEqual("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", actual.Queries.ElementAt(0));
            Assert.AreEqual("Annotated:/*Geannoteerd*/True", actual.Queries.ElementAt(1));
            Assert.AreEqual("Source:Overheid.nl$$Europese Unie$$Cremers", actual.Queries.ElementAt(2));
        }

        [TestMethod]
        public void ConvertTest10()
        {
            //Arrange
            var rawQuery = "(((TopLevelNavigation:(\"Nederland|Rechtspraak\")) AND (Annotated:(\"true\")))) AND Source:(\"Overheid.nl\" OR \"Europese Unie\" OR \"Cremers\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(3, actual.Queries.Count);
            Assert.AreEqual("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", actual.Queries.ElementAt(0));
            Assert.AreEqual("Annotated:/*Geannoteerd*/True", actual.Queries.ElementAt(1));
            Assert.AreEqual("Source:Overheid.nl$$Europese Unie$$Cremers", actual.Queries.ElementAt(2));
        }

        [TestMethod]
        public void ConvertTest11()
        {
            //Arrange
            var rawQuery = "(((Source:(\"BB\" OR \"JOR\" OR \"MvV\" OR \"O&F\" OR \"OR\" OR \"TVI\" OR \"V&O\" OR \"WPNR\")) AND (TopLevelNavigation:(\"Literatuur|Tijdschriften\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(2, actual.Queries.Count);
            Assert.AreEqual("Source:BB$$JOR$$MvV$$O&F$$OR$$TVI$$V&O$$WPNR", actual.Queries.ElementAt(0));
            Assert.AreEqual("Source_HF:0|200_Tijdschriften", actual.Queries.ElementAt(1));
        }

        [TestMethod]
        public void ConvertTest12()
        {
            //Arrange
            var rawQuery = "(((TopLevelNavigation:(\"Nederland|Rechtspraak\")) AND (IssuingInstitution_Group:(\"Centrale Nederlandse rechtscolleges\")) AND (IssuingInstitution:(\"Hoge Raad\")) AND (Classifications:(\"Civiel recht\")) AND (Source:(\"Rechtspraak.nl\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(5, actual.Queries.Count);
            Assert.AreEqual("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", actual.Queries.ElementAt(0));
            Assert.AreEqual("IssuingInstitution_HF:0|001_Centrale Nederlandse rechtscolleges", actual.Queries.ElementAt(1));
            Assert.AreEqual("IssuingInstitution:Hoge Raad", actual.Queries.ElementAt(2));
            Assert.AreEqual("Topic:Civiel recht", actual.Queries.ElementAt(3));
            Assert.AreEqual("Source:Rechtspraak.nl", actual.Queries.ElementAt(4));
        }

        [TestMethod]
        public void ConvertTest13()
        {
            //Arrange
            var rawQuery = "(PublicationDate:[20151001 TO 20151015] OR NOT PublicationDate:\"20150000\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Skiped, actual.Status);
            Assert.AreEqual(0, actual.Queries.Count);
        }

        [TestMethod]
        public void ConvertTest14()
        {
            //Arrange
            var rawQuery = "(((Source:(\"AB\"))) OR ((Source:(\"AB\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("Source:AB", actual.Queries.ElementAt(0));
        }

        [TestMethod]
        public void ConvertTest15()
        {
            //Arrange
            var rawQuery = "(((Source:(\"AB\"))) OR ((Source:(\"NJ\"))) OR ((Source:(\"NJB\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("Source:AB$$NJ$$NJB", actual.Queries.ElementAt(0));
        }

        [TestMethod]
        public void ConvertTest16()
        {
            //Arrange
            var rawQuery = "(((TopLevelNavigation:(\"Regionaal|Regelingen\")) AND (PublicationDate:([19900000 TO 19991231]))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(2, actual.Queries.Count);
            Assert.AreEqual("Jurisdiction_HF:1|012_Regionaal|000_Regelingen", actual.Queries.ElementAt(0));
            Assert.AreEqual("PublicationYearGroup:1990-1999", actual.Queries.ElementAt(1));
        }

        [TestMethod]
        public void ConvertTest17()
        {
            //Arrange
            var rawQuery = "(((TopLevelNavigation:(\"Nederland|Rechtspraak\")) AND (Source:(\"BNB\"))) OR ((Source:(\"AV&S\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Failed, actual.Status);
            Assert.AreEqual(0, actual.Queries.Count);
        }

        [TestMethod]
        public void ConvertTest18()
        {
            //Arrange
            var rawQuery = "NOT IssuingInstitution:(\"Hof van Justitie EU\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("-IssuingInstitution:Hof van Justitie EU", actual.Queries.ElementAt(0));
            
        }

        [TestMethod]
        public void ConvertTest19()
        {
            //Arrange
            var rawQuery = "NOT PublicationDateYear:(\"2005\" OR \"2004\" OR \"2003\" OR \"2001\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("-PublicationDateYear:2005$$2004$$2003$$2001", actual.Queries.ElementAt(0));
        }

        [TestMethod]
        public void ConvertTest20()
        {
            //Arrange
            var rawQuery = "NOT IssueYear:(\"2001\\-2001\" OR \"2001\\-2002\")";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("-IssueYear:2001-2001$$2001-2002", actual.Queries.ElementAt(0));
        }

        [TestMethod]
        public void ConvertTest21()
        {
            //Arrange
            var rawQuery = "(((TopLevelNavigation:(\"Nederland|Rechtspraak\")) AND (IssuingInstitution_Group:(\"Gerechtshoven\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Failed, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
        }

        [TestMethod]
        public void ConvertTest22()
        {
            //Arrange
            var rawQuery = "(((Source:(\"Notulen AV\" OR \"NTFRA\" OR \"NTFRB\")) AND (PublicationDateYear:(\"2011\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(2, actual.Queries.Count);
            Assert.AreEqual("Source:Notulen AV$$NTFRA$$NTFRB", actual.Queries.ElementAt(0));
            Assert.AreEqual("PublicationDateYear:2011", actual.Queries.ElementAt(1));
        }

        [TestMethod]
        public void ConvertTest23()
        {
            //Arrange
            var rawQuery = "(Authors_Search:cohen jehoram*)";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Skiped, actual.Status);
            Assert.AreEqual(0, actual.Queries.Count);
        }

        [TestMethod]
        public void ConvertTest24()
        {
            //Arrange
            var rawQuery = "Authors_Search:cohen jehoram*";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Skiped, actual.Status);
            Assert.AreEqual(0, actual.Queries.Count);
        }

        [TestMethod]
        public void ConvertTest25()
        {
            //Arrange
            var rawQuery = "(Authors_Search:cohen jehoram*) AND Source:\"NJ\"";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
        }

        [TestMethod]
        public void ConvertTest26()
        {
            //Arrange
            var rawQuery = "Jurisdiction:\"Nederland\" AND DocumentType:\"Officiële publicaties\" AND ParlDossierNumber:31959*";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("/*31959*/ParlDossierNumber:31959", actual.Queries.ElementAt(0));
            
        }

        [TestMethod]
        public void ConvertTest27()
        {
            //Arrange
            var rawQuery = "Jurisdiction:\"Nederland\" AND DocumentType:\"Officiële publicaties\" AND DocumentSubType:\"Kamerstukken\" AND ParlDossierNumber:29838*";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("/*29838*/ParlDossierNumber:29838", actual.Queries.ElementAt(0));

        }

        [TestMethod]
        public void ConvertTest28()
        {
            //Arrange
            var rawQuery = "(Jurisdiction:\"Nederland\" AND DocumentType:\"Officiële publicaties\" AND ParlDossierNumber:22112*)";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("/*22112*/ParlDossierNumber:22112", actual.Queries.ElementAt(0));

        }

        [TestMethod]
        public void ConvertTest29()
        {
            //Arrange
            var rawQuery = "(((Source:(\"AFM\" OR \"BJB\" OR \"DSI\" OR \"JOR\" OR \"Ministerie van Financiën\" OR \"MvV\" OR \"NJ\" OR \"NJF\" OR \"NTER\" OR \"O&F\" OR \"OR\" OR \"FR\" OR \"TOP\" OR \"TvC\" OR \"TvCo\" OR \"TvE\" OR \"TvT\" OR \"WPNR\"))) OR ((Source:(\"MvV\" OR \"NtEr\" OR \"O&F\" OR \"RF\" OR \"FIP\" OR \"TvCo\" OR \"TvE\" OR \"FR\" OR \"TvJ\" OR \"V&O\" OR \"WPNR\"))))";
            var analyzedQuery = QueryParser.Parse(rawQuery);
            var migrationDatas = GetMigrationData();

            //Act
            var actual = QueryConverter.Convert(analyzedQuery, migrationDatas);

            //Assert
            Assert.AreEqual(ConvertStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.Queries.Count);
            Assert.AreEqual("Source:AFM$$BJB$$DSI$$JOR$$Ministerie van Financiën$$MvV$$NJ$$NJF$$NTER$$O&F$$OR$$FR$$TOP$$TvC$$TvCo$$TvE$$TvT$$WPNR$$NtEr$$RF$$FIP$$TvJ$$V&O", actual.Queries.ElementAt(0));
        }

        private static ICollection<MigrationData> GetMigrationData()
        {
            return new List<MigrationData>
            {
                new MigrationData
                {
                    Field = "TopLevelNavigation",
                    Value = "Nederland|Rechtspraak",
                    NspField = "Jurisdiction_HF",
                    NspValue = "1|010_Nederland|010_Rechtspraak",
                    Status = "DONE"
                },
                new MigrationData
                {
                    Field = "TopLevelNavigation",
                    Value = "Europa|Rechtspraak",
                    NspField = "Jurisdiction_HF",
                    NspValue = "1|015_Europa|010_Rechtspraak",
                    Status = "DONE"
                },
                new MigrationData
                {
                    Field = "Source",
                    Value = "Overheid.nl",
                    NspField = "Source",
                    NspValue = "Overheid.nl",
                    Status = "AS-IS"
                },
                new MigrationData
                {
                    Field = "Source",
                    Value = "Europese Unie",
                    NspField = "Source",
                    NspValue = "Europese Unie",
                    Status = "AS-IS"
                },
                new MigrationData
                {
                    Field = "TopLevelNavigation",
                    Value = "Literatuur|Tijdschriften",
                    NspField = "Source_HF",
                    NspValue = "0|200_Tijdschriften",
                    Status = "DONE"
                },
                new MigrationData
                {
                    Field = "IssuingInstitution_Group",
                    Value = "Centrale Nederlandse rechtscolleges",
                    NspField = "IssuingInstitution_HF",
                    NspValue = "0|001_Centrale Nederlandse rechtscolleges",
                    Status = "DONE"
                }
                ,
                new MigrationData
                {
                    Field = "Classifications",
                    Value = "Civiel recht",
                    NspField = "Topic",
                    NspValue = "Civiel recht",
                    Status = "DONE"
                },
                new MigrationData
                {
                    Field = "TopLevelNavigation",
                    Value = "Regionaal|Regelingen",
                    NspField = "Jurisdiction_HF",
                    NspValue = "1|012_Regionaal|000_Regelingen",
                    Status = "DONE"
                }
            };
        }
    }
}