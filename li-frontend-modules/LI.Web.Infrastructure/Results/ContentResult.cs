using LI.Core.Document;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Infrastructure.Results
{
    /// <summary>
    /// Content result class
    /// </summary>
    public class ContentResult : FileResult
    {

        /// <summary>
        /// The stream content
        /// </summary>
        private readonly byte[] _streamContent;

        /// <summary>
        /// The char set
        /// </summary>
        private readonly string _charSet;

        /// <summary>
        /// The content length
        /// </summary>
        private readonly int _contentLength;

        /// <summary>
        /// The content type
        /// </summary>
        private readonly string _contentType;

        /// <summary>
        /// The file name
        /// </summary>
        private readonly string _fileName;

        /// <summary>
        /// The auto detect file extension
        /// </summary>
        private readonly bool? _autoDetectFileExtension;

        /// <summary>
        /// The content types
        /// </summary>
        private static readonly Dictionary<string, string> ContentTypes = new Dictionary<string, string>
        {
            {"PDF", Core.Common.Constants.ContentType.Pdf},
            {"HTML", Core.Common.Constants.ContentType.Html},
            {"XML", Core.Common.Constants.ContentType.Xml},
            {"TXT", Core.Common.Constants.ContentType.Text},
            {"CSV", Core.Common.Constants.ContentType.Csv},
            {"EXCEL", Core.Common.Constants.ContentType.Excel2003},
            {"EXCEL2007", Core.Common.Constants.ContentType.Excel},
            {"WORD", Core.Common.Constants.ContentType.Word2003},
            {"WORD2007", Core.Common.Constants.ContentType.Word},
            {"PPT", Core.Common.Constants.ContentType.PowerPoint2003},
            {"PPT2007", Core.Common.Constants.ContentType.PowerPoint},
            {"RTF", Core.Common.Constants.ContentType.Rtf},
            {"GIF", Core.Common.Constants.ContentType.Gif},
            {"PNG", Core.Common.Constants.ContentType.Png},
            {"JPEG", Core.Common.Constants.ContentType.Jpeg},
            {"BMP", Core.Common.Constants.ContentType.Bmp}
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentResult" /> class.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <param name="stream">The stream.</param>
        /// <param name="charSet">The character set.</param>
        public ContentResult(string contentType, byte[] stream, string charSet)
            : this(contentType, stream, charSet, null, null, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentResult" /> class.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <param name="stream">The stream.</param>
        /// <param name="charSet">The character set.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="autoDetectFileExtension">The automatic detect file extension.</param>
        /// <param name="contentLength">Length of the content.</param>
        /// <exception cref="ArgumentNullException">stream</exception>
        public ContentResult(string contentType, byte[] stream, string charSet, string fileName, bool? autoDetectFileExtension, int? contentLength)
            : base(ValidateContentType(contentType))
        {
            _streamContent = stream ?? throw new ArgumentNullException(nameof(stream));
            _charSet = charSet;
            _contentLength = contentLength ?? _streamContent.Length;
            _contentType = contentType;
            _fileName = fileName;
            _autoDetectFileExtension = autoDetectFileExtension;
        }

        /// <summary>
        /// Writes the file to the response.
        /// </summary>
        /// <param name="response">The response.</param>
        protected override void WriteFile(HttpResponseBase response)
        {
            if (response == null) return;
            if (string.Equals(_contentType, Core.Common.Constants.ContentType.Pdf, StringComparison.OrdinalIgnoreCase))
            {
                response.Clear();
                response.Output.Flush();
                response.ContentType = ValidateContentType(_contentType);
                response.BufferOutput = true;
                response.OutputStream.Write(_streamContent, 0, _contentLength);
                response.Flush();
                //Some pdf document corrupt if END() in not called
                response.End();
            }
            else if (string.Equals(_contentType, Core.Common.Constants.ContentType.Html, StringComparison.OrdinalIgnoreCase))
            {
                response.Clear();
                response.Charset = _charSet;
                response.ContentType = ValidateContentType(_contentType);
                response.OutputStream.Write(_streamContent, 0, _contentLength);
                response.End();
            }
            else
            {
                response.Clear();
                var contentType = ValidateContentType(_contentType);
                response.ContentType = contentType;
                if (!string.IsNullOrWhiteSpace(_fileName))
                {
                    var fileNameWithExtension = string.Empty;
                    if (_autoDetectFileExtension.HasValue && _autoDetectFileExtension.Value)
                    {
                        var extension = ContentTypeHelper.GetExtension(contentType);
                        if (!string.IsNullOrWhiteSpace(extension))
                        {
                            fileNameWithExtension = _fileName + extension;
                        }
                    }
                    else
                    {
                        fileNameWithExtension = _fileName;
                    }
                    if (!string.IsNullOrWhiteSpace(fileNameWithExtension))
                    {
                        response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileNameWithExtension + "\"");
                    }
                }
                response.OutputStream.Write(_streamContent, 0, _contentLength);
                response.End();
            }
        }

        /// <summary>
        /// Gets the type of the content.
        /// </summary>
        /// <param name="docType">Type of the document.</param>
        /// <returns>Returns type of the content</returns>
        public static string GetContentType(string docType)
        {
            return !string.IsNullOrWhiteSpace(docType) && ContentTypes.ContainsKey(docType.ToUpper(CultureInfo.InvariantCulture))
                ? ContentTypes[docType.ToUpper(CultureInfo.InvariantCulture)]
                : Core.Common.Constants.ContentType.Binary;
        }

        /// <summary>
        /// Validates the type of the content.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <returns></returns>
        private static string ValidateContentType(string contentType)
        {
            return !string.IsNullOrWhiteSpace(contentType) ? contentType : Core.Common.Constants.ContentType.Binary;
        }

    }
}
