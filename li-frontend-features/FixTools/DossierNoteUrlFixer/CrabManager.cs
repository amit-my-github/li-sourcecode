using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using DossierNoteUrlFixer.Logging;

namespace DossierNoteUrlFixer
{
    /// <summary>
    /// Crab manager class
    /// </summary>
    public class CrabManager : ICrabManager
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CrabManager"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public CrabManager(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the specified records.
        /// </summary>
        /// <param name="records">The records.</param>
        public void Update(List<DossierNoteBatchRecord> records)
        {
            if (records == null || records.Count <= 0) return;
            var users = records.Select(r => r.UserId).Distinct().ToList();
            foreach (var user in users)
            {
                //Crab process note of same user in single batch
                _logger.Info(new LogData { Message = string.Format("Crab processing is started for userId={0}", user) });
                var userWiseRecord = records.Where(r => r.UserId == user).ToList();
                var xml = GetBatchXml(userWiseRecord);
                if (!CommandLineData.IsDisplayOnlyMode)
                {
                    PostDossierNote(userWiseRecord.First().ActionType.ToLower(), userWiseRecord.First().CompanyName, userWiseRecord.First().UserId.ToString(CultureInfo.InvariantCulture), xml);
                    _logger.Info(new LogData { Message = string.Format("{0} notes processed for userId={1}", userWiseRecord.Count, user) });
                }
            }
        }

        /// <summary>
        /// Gets the batch XML.
        /// </summary>
        /// <param name="records">The records.</param>
        /// <returns>
        /// Returns batch XML
        /// </returns>
        private string GetBatchXml(IEnumerable<DossierNoteBatchRecord> records)
        {
            var batchElement = new XElement("Batch");
            var recordsElement = new XElement("Records");
            foreach (var dossierNoteBatchRecord in records)
            {
                var recordElement = new XElement("Record");
                recordElement.Add(new XElement("Action", new XCData(dossierNoteBatchRecord.ActionType)));
                recordElement.Add(new XElement("CompanyID", new XCData(dossierNoteBatchRecord.CompanyId.ToString(CultureInfo.InvariantCulture))));
                recordElement.Add(new XElement("CompanyName", new XCData(dossierNoteBatchRecord.CompanyName)));
                recordElement.Add(new XElement("UserID", new XCData(dossierNoteBatchRecord.UserId.ToString(CultureInfo.InvariantCulture))));
                recordElement.Add(new XElement("UserEmail", new XCData(dossierNoteBatchRecord.UserEmail)));
                recordElement.Add(new XElement("DossierID", new XCData(dossierNoteBatchRecord.DossierId.ToString(CultureInfo.InvariantCulture))));
                recordElement.Add(new XElement("AccessCode", new XCData(dossierNoteBatchRecord.AccessCode)));
                recordElement.Add(new XElement("SpecialDocumentType", new XCData("DOSSIER_NOTE")));
                recordElement.Add(new XElement("URL", new XCData(dossierNoteBatchRecord.Url)));
                if (!string.IsNullOrWhiteSpace(dossierNoteBatchRecord.DocumentId))
                {
                    recordElement.Add(new XElement("DocumentID", new XCData(dossierNoteBatchRecord.DocumentId)));
                }
                recordElement.Add(new XElement("Title", new XCData(dossierNoteBatchRecord.Title)));
                recordElement.Add(new XElement("Text", new XCData(string.IsNullOrWhiteSpace(dossierNoteBatchRecord.Text) ? string.Empty : dossierNoteBatchRecord.Text)));
                recordsElement.Add(recordElement);
                _logger.Info(new LogData { Message = string.Format("Sending {0} for crab processing.", !string.IsNullOrWhiteSpace(dossierNoteBatchRecord.DocumentId) ? "DocumentId=" + dossierNoteBatchRecord.DocumentId : dossierNoteBatchRecord.Url) });
            }
            batchElement.Add(recordsElement);
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + batchElement.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Posts the dossier note.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <param name="customerName">Name of the customer.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="xml">The XML.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        private void PostDossierNote(string action, string customerName, string userId, string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) return;
            HttpWebResponse resp = null;
            var crabUrl = Configuration.ApplicationSetting.CrabUrl;
            if (!string.IsNullOrWhiteSpace(crabUrl))
            {
                const string actionRegex = "\\{action\\}";
                const string custNameRegex = "\\{customer_name\\}";
                const string userIdRegex = "\\{userid\\}";
                crabUrl = Regex.Replace(crabUrl, actionRegex, action, RegexOptions.IgnoreCase);
                customerName = ReplaceCrabUrlUnsafeCharacters(customerName);
                crabUrl = Regex.Replace(crabUrl, custNameRegex, customerName, RegexOptions.IgnoreCase);
                crabUrl = Regex.Replace(crabUrl, userIdRegex, userId, RegexOptions.IgnoreCase);
                try
                {
                    var req = (HttpWebRequest)WebRequest.Create(new Uri(crabUrl));
                    ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidation;
                    req.Method = "POST";
                    string boundary = "---------------------------" + DateTime.Now.ToString("hh_mm_ss_ff");
                    string newLine = Environment.NewLine;
                    byte[] boundaryBytes = Encoding.UTF8.GetBytes(newLine + "--" + boundary + newLine);
                    req.ContentType = "multipart/form-data; boundary=" + boundary;
                    req.KeepAlive = true;
                    req.Timeout = 300000;

                    var reqStream = req.GetRequestStream();
                    reqStream.Write(boundaryBytes, 0, boundaryBytes.Length);
                    const string headerTemplate = "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"{2}Content-Type: {3}{2}{2}";
                    string header = string.Format(headerTemplate, "file", "dossiernote.xml", newLine, "multipart/form-data");
                    byte[] headerBytes = Encoding.UTF8.GetBytes(header);
                    reqStream.WriteTimeout = 300000;
                    reqStream.Write(headerBytes, 0, headerBytes.Length);

                    byte[] data = Encoding.UTF8.GetBytes(xml);
                    reqStream.Write(data, 0, data.Length);

                    byte[] trailer = Encoding.UTF8.GetBytes(newLine + "--" + boundary + "--" + newLine);
                    reqStream.Write(trailer, 0, trailer.Length);
                    reqStream.Close();

                    resp = (HttpWebResponse)req.GetResponse();
                    var resStream = resp.GetResponseStream();
                    if (resStream != null)
                    {
                        using (var reader = new StreamReader(resStream))
                        {
                            reader.ReadToEnd();
                        }
                    }
                }
                catch (WebException exception)
                {
                    var response = exception.Response;
                    var responseText = string.Empty;
                    if (response != null)
                    {
                        var errorStream = response.GetResponseStream();
                        if (errorStream != null)
                        {
                            using (var reader = new StreamReader(errorStream))
                            {
                                responseText = reader.ReadToEnd();
                            }
                        }
                        response.Close();
                    }
                    if (!string.IsNullOrWhiteSpace(responseText))
                    {
                        throw new Exception(responseText);
                    }
                    else
                    {
                        throw;
                    }
                }
                finally
                {
                    if ((resp != null))
                        resp.Close();
                }
            }
        }

        /// <summary>
        /// Replaces the crab URL unsafe characters.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns safe string
        /// </returns>
        private string ReplaceCrabUrlUnsafeCharacters(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var unsafeChars = new[] { "/", "&", "?", "\\" };
                value = unsafeChars.Aggregate(value, (current, ch) => current.Replace(ch, "_"));
            }
            return value;
        }

        /// <summary>
        /// Remotes the certificate validation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="certificate">The certificate.</param>
        /// <param name="chain">The chain.</param>
        /// <param name="sslPolicyErrors">The SSL policy errors.</param>
        /// <returns>
        /// Returns success
        /// </returns>
        private bool RemoteCertificateValidation(object sender, X509Certificate certificate, X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        #endregion
    }
}
