using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using OfficeOpenXml;

namespace AlertToExcel
{
    class Program
    {
        static void Main(string[] args)
        {
            var query = new StringBuilder("SELECT Alert.ID AS AlertID, Alert.UserID, AppUser.Email, AppUser.FullName AS UserName, Company.Name AS CompanyName, Alert.Name AS AlertName, Company.Contract_End AS CompanyContractEndOn, AppUser.EndDate AS UserContractEndOn, AppUser.LastLogin AS UserLastLogin, AppUser.LastLogOnBySso, Alert.SearchInfo FROM Alert ");
            query.Append("INNER JOIN AppUser ON Alert.UserID=AppUser.UserId ");
            query.Append("INNER JOIN Company ON AppUser.CompID=Company.CompID ");
            query.Append("Where Alert.MarkDeleted=0 AND AppUser.MarkDeleted<>'Y' AND Company.MarkDeleted<>'Y' AND IsNull(IsSaveFromNewSearch,0)=0 AND SearchType='comprehensive search' ");
            query.Append("AND (SearchInfo LIKE '%<IsExtended>True</IsExtended>%' OR SearchInfo LIKE '%<IsBooleanWildCard>true</IsBooleanWildCard>%' OR SearchInfo LIKE '%<IsExcludeThesaurus>1</IsExcludeThesaurus>%' OR SearchInfo LIKE '%<Nottext>%') ");
            query.Append("ORDER BY Company.Name ASC, AppUser.Email ASC");
            
            var data = GetDataSet(query.ToString(), ConfigurationManager.AppSettings["SqlConnectionString"]);
            if (data?.Tables.Count > 0)
            {
                GenerateExcel(data);
            }
        }

        private static void GenerateExcel(DataSet data)
        {
            using (var package = new ExcelPackage())
            {
                string sheetName = "Extended Search";
                package.Workbook.Worksheets.Add(sheetName);
                var workSheet = package.Workbook.Worksheets[1];
                workSheet.Name = sheetName;
                workSheet.Cells.Style.Font.Size = 11;
                workSheet.Cells.Style.Font.Name = "Calibri";
                int rowIndex = 1;
                GenerateHeader(workSheet, rowIndex, "AlertID", 1);
                GenerateHeader(workSheet, rowIndex, "UserID", 2);
                GenerateHeader(workSheet, rowIndex, "Email", 3);
                GenerateHeader(workSheet, rowIndex, "UserName",4);
                GenerateHeader(workSheet, rowIndex, "CompanyName", 5);
                GenerateHeader(workSheet, rowIndex, "AlertName", 6);
                GenerateHeader(workSheet, rowIndex, "CompanyContractEndOn", 7);
                GenerateHeader(workSheet, rowIndex, "UserContractEndOn", 8);
                GenerateHeader(workSheet, rowIndex, "UserLastLogin", 9);
                GenerateHeader(workSheet, rowIndex, "LastLoginBySso", 10);
                GenerateHeader(workSheet, rowIndex, "IsExtendedSearch", 11);
                GenerateHeader(workSheet, rowIndex, "IsBooleanWildCardSearch", 12);
                GenerateHeader(workSheet, rowIndex, "IsExcludeThesaurusOn", 13);
                GenerateHeader(workSheet, rowIndex, "SearchWithNotText", 14);
                GenerateHeader(workSheet, rowIndex, "SearchText", 15);
                GenerateHeader(workSheet, rowIndex, "NotText", 16);
                GenerateHeader(workSheet, rowIndex, "SearchInfo", 17);
                rowIndex++;
                foreach (DataRow row in data.Tables[0].Rows)
                {
                    var cell1 = workSheet.Cells[rowIndex, 1];
                    var cell2 = workSheet.Cells[rowIndex, 2];
                    var cell3 = workSheet.Cells[rowIndex, 3];
                    var cell4 = workSheet.Cells[rowIndex, 4];
                    var cell5 = workSheet.Cells[rowIndex, 5];
                    var cell6 = workSheet.Cells[rowIndex, 6];
                    var cell7 = workSheet.Cells[rowIndex, 7];
                    var cell8 = workSheet.Cells[rowIndex, 8];
                    var cell9 = workSheet.Cells[rowIndex, 9];
                    var cell10 = workSheet.Cells[rowIndex, 10];
                    var cell11 = workSheet.Cells[rowIndex, 11];
                    var cell12 = workSheet.Cells[rowIndex, 12];
                    var cell13 = workSheet.Cells[rowIndex, 13];
                    var cell14 = workSheet.Cells[rowIndex, 14];
                    var cell15 = workSheet.Cells[rowIndex, 15];
                    var cell16 = workSheet.Cells[rowIndex, 16];
                    var cell17 = workSheet.Cells[rowIndex, 17];
                    cell1.Value = row.Field<int>("AlertID");
                    cell2.Value = row.Field<int>("UserID");
                    cell3.Value = row.Field<string>("Email");
                    cell4.Value = row.Field<string>("UserName");
                    cell5.Value = row.Field<string>("CompanyName");
                    cell6.Value = row.Field<string>("AlertName");
                    cell7.Value = row.Field<DateTime?>("CompanyContractEndOn")?.ToString("dd-MM-yyyy");
                    cell8.Value = row.Field<DateTime?>("UserContractEndOn")?.ToString("dd-MM-yyyy");
                    cell9.Value = row.Field<DateTime?>("UserLastLogin")?.ToString("dd-MM-yyyy");
                    cell10.Value = row.Field<DateTime?>("LastLogOnBySso")?.ToString("dd-MM-yyyy");

                    var dsSearchInfo = GetDataSetFromXml(row.Field<string>("SearchInfo"));
                    if (dsSearchInfo?.Tables.Count > 0)
                    {
                        var dsSearchInfoRow = dsSearchInfo.Tables[0].Rows[0];
                        cell11.Value = dsSearchInfo.Tables[0].Columns.Contains("IsExtended") && string.Equals(dsSearchInfoRow.Field<string>("IsExtended"), "true", StringComparison.OrdinalIgnoreCase) ? "Yes" : "No";
                        cell12.Value = dsSearchInfo.Tables[0].Columns.Contains("IsBooleanWildCard") && string.Equals(dsSearchInfoRow.Field<string>("IsBooleanWildCard"), "true", StringComparison.OrdinalIgnoreCase) ? "Yes" : "No";
                        cell13.Value = dsSearchInfo.Tables[0].Columns.Contains("IsExcludeThesaurus") && string.Equals(dsSearchInfoRow.Field<string>("IsExcludeThesaurus"), "1", StringComparison.OrdinalIgnoreCase) ? "Yes" : "No";
                        cell14.Value = dsSearchInfo.Tables[0].Columns.Contains("Nottext") && !string.IsNullOrWhiteSpace(dsSearchInfoRow.Field<string>("Nottext")) ? "Yes" : "No";
                        cell15.Value = dsSearchInfo.Tables[0].Columns.Contains("SearchText") ? dsSearchInfoRow.Field<string>("SearchText") : string.Empty;
                        cell16.Value = dsSearchInfo.Tables[0].Columns.Contains("Nottext") ? dsSearchInfoRow.Field<string>("Nottext") : string.Empty;
                    }
                    cell17.Value = row.Field<string>("SearchInfo");
                    rowIndex++;
                }
                var path = AppDomain.CurrentDomain.BaseDirectory + @"Excel\";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var excelFile = new FileInfo(path + @"Alert_" + DateTime.Now.ToString("dd-MM-yyyy-HHmmss") + ".xlsx");
                package.SaveAs(excelFile);
            }
        }

        private static void GenerateHeader(ExcelWorksheet workSheet, int rowIndex, string colName, int colIndex)
        {
            var cell = workSheet.Cells[rowIndex, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(colIndex == 1 ? 50 : 40);
            cell.Style.Font.Bold = true;
        }

        public static DataSet GetDataSetFromXml(string searchInfo)
        {
            var dsSearchInfo = new DataSet();
            if (!string.IsNullOrWhiteSpace(searchInfo))
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(searchInfo);
                var xReader = new XmlNodeReader(xmlDoc);
                dsSearchInfo.ReadXml(xReader);
                xReader.Close();
            }
            return dsSearchInfo;
        }


        private static DataSet GetDataSet(string query, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                SqlCommand command = null;
                SqlDataAdapter adapter = null;
                try
                {
                    connection.Open();
                    command = new SqlCommand(query, connection) { CommandTimeout = 0 };
                    adapter = new SqlDataAdapter(command);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    return ds;
                }
                finally
                {
                    adapter?.Dispose();
                    command?.Dispose();
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }
    }
}
