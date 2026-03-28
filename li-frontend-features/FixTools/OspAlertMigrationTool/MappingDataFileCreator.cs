using OspAlertMigrationTool.Configuration;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using OspAlertMigrationTool.Analysis;

namespace OspAlertMigrationTool
{
    /// <summary>
    /// Mapping data file creator class
    /// </summary>
    public static class MappingDataFileCreator
    {
        /// <summary>
        /// Creates this instance.
        /// </summary>
        public static void Create()
        {
            var sql = new StringBuilder();
            sql.Append("SELECT DISTINCT [Field], [Value], [NSPField], [NSPValue], [Status] FROM [AlertMigrationFilterData] Where [NSPField] IS NOT NULL AND [NSPValue] IS NOT NULL");
            var data = DatabaseHelper.GetDataSet(sql.ToString(), ApplicationSetting.DatabaseConnectionString);
            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
            {
                var mapping = data.Tables[0].AsEnumerable().Select(dr => new MigrationData {Field = dr.Field<string>("Field"), Value = dr.Field<string>("Value"), NspField = dr.Field<string>("NspField"), NspValue = dr.Field<string>("NspValue") , Status = dr.Field<string>("Status") }).ToList();
                var filePath = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('/') + "/mapping_data.json";
                var json = JsonConvert.SerializeObject(mapping);
                File.WriteAllText(filePath, json);
            }
        }
    }
}
