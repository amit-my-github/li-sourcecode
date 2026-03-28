using System;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Infrastructure.Results
{
    /// <summary>
    /// Represents a base class that is used to send binary file content to the range response.
    /// </summary>
    public abstract class RangeFileResult : ActionResult
    {
        #region Properties

        /// <summary>
        /// The comma split array
        /// </summary>
        private static readonly char[] CommaSplitArray = new char[] { ',' };

        /// <summary>
        /// The dash split array
        /// </summary>
        private static readonly char[] DashSplitArray = new char[] { '-' };

        /// <summary>
        /// The HTTP date formats
        /// </summary>
        private static readonly string[] HttpDateFormats = new string[] { "r", "dddd, dd-MMM-yy HH':'mm':'ss 'GMT'", "ddd MMM d HH':'mm':'ss yyyy" };

        /// <summary>
        /// Gets the content type to use for the response.
        /// </summary>
        public string ContentType { get; }

        /// <summary>
        /// Gets the file name to use for the response.
        /// </summary>
        public string FileName { get; }

        /// <summary>
        /// Gets the file modification date to use for the response.
        /// </summary>
        public DateTime FileModificationDate { get; }

        /// <summary>
        /// Gets the HTTP modification date.
        /// </summary>
        /// <value>
        /// The HTTP modification date.
        /// </value>
        private DateTime HttpModificationDate { get; }

        /// <summary>
        /// Gets the file length to use for the response.
        /// </summary>
        public long FileLength { get; }

        /// <summary>
        /// Gets or sets the entity tag.
        /// </summary>
        /// <value>
        /// The entity tag.
        /// </value>
        private string EntityTag { get; set; }

        /// <summary>
        /// Gets or sets the ranges start indexes.
        /// </summary>
        /// <value>
        /// The ranges start indexes.
        /// </value>
        private long[] RangesStartIndexes { get; set; }

        /// <summary>
        /// Gets or sets the ranges end indexes.
        /// </summary>
        /// <value>
        /// The ranges end indexes.
        /// </value>
        private long[] RangesEndIndexes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether range request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if range request; otherwise, <c>false</c>.
        /// </value>
        private bool RangeRequest { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether multipart request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if multipart request; otherwise, <c>false</c>.
        /// </value>
        private bool MultipartRequest { get; set; }

        /// <summary>
        /// Gets the full length of the file.
        /// </summary>
        /// <value>
        /// The full length of the file.
        /// </value>
        public long FullFileLength { get; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the RangeFileResult class.
        /// </summary>
        /// <param name="contentType">The content type to use for the response.</param>
        /// <param name="fileName">The file name to use for the response.</param>
        /// <param name="modificationDate">The file modification date to use for the response.</param>
        /// <param name="fileLength">The file length to use for the response.</param>
        /// <param name="fullFileLength">The full file length to use for the response.</param>
        /**
         * <remarks>
         * The <paramref name="modificationDate"/> parameter is used internally while creating ETag and Last-Modified headers. Those headers might by used by client in order to verify that the same entity is being requested in separated partial requests and for caching purposes. Because of that it is important that the value passed to this parameter is consitant and reflects the actual state of entity during its entire lifetime.
         * </remarks>
         */
        protected RangeFileResult(string contentType, string fileName, DateTime modificationDate, long fileLength, long fullFileLength)
        {
            if (string.IsNullOrWhiteSpace(contentType))
                throw new ArgumentNullException(nameof(contentType));

            ContentType = contentType;
            FileName = fileName;
            FileModificationDate = modificationDate;
            HttpModificationDate = modificationDate.ToUniversalTime();
            HttpModificationDate = new DateTime(HttpModificationDate.Year, HttpModificationDate.Month, HttpModificationDate.Day, HttpModificationDate.Hour, HttpModificationDate.Minute, HttpModificationDate.Second, DateTimeKind.Utc);
            FileLength = fileLength;
            FullFileLength = fullFileLength;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Generates the entity tag for file
        /// </summary>
        /// <param name="context">The context within which the result is executed.</param>
        /// <returns></returns>
        protected virtual string GenerateEntityTag(ControllerContext context)
        {
            byte[] entityTagBytes = Encoding.ASCII.GetBytes(string.Format(CultureInfo.InvariantCulture, "{0}|{1}", FileName, FileModificationDate));
            using (var cryptoServiceProvider = new MD5CryptoServiceProvider())
            {
                return Convert.ToBase64String(cryptoServiceProvider.ComputeHash(entityTagBytes));
            }
        }

        /// <summary>
        /// Writes the entire file to the response.
        /// </summary>
        /// <param name="response">The response from context within which the result is executed.</param>
        protected abstract void WriteEntireEntity(HttpResponseBase response);

        /// <summary>
        /// Writes the file range to the response.
        /// </summary>
        /// <param name="response">The response from context within which the result is executed.</param>
        /// <param name="rangeStartIndex">Range start index</param>
        /// <param name="rangeEndIndex">Range end index</param>
        protected abstract void WriteEntityRange(HttpResponseBase response, long rangeStartIndex, long rangeEndIndex);

        /// <summary>
        /// Enables processing of the result of an action method by a custom type that inherits from the ActionResult class. (Overrides ActionResult.ExecuteResult(ControllerContext).)
        /// </summary>
        /// <param name="context">The context within which the result is executed.</param>
        public override void ExecuteResult(ControllerContext context)
        {
            if (context != null)
            {
                EntityTag = GenerateEntityTag(context);
                GetRanges(context.HttpContext.Request);
                if (ValidateRanges(context.HttpContext.Response) && ValidateModificationDate(context.HttpContext.Request, context.HttpContext.Response) && ValidateEntityTag(context.HttpContext.Request, context.HttpContext.Response))
                {
                    context.HttpContext.Response.AddHeader("Last-Modified", HttpModificationDate.ToString("r", CultureInfo.InvariantCulture));
                    context.HttpContext.Response.AddHeader("ETag", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", EntityTag));
                    context.HttpContext.Response.AddHeader("Accept-Ranges", "bytes");

                    if (!RangeRequest)
                    {
                        context.HttpContext.Response.AddHeader("Content-Length", FileLength.ToString(CultureInfo.InvariantCulture));
                        context.HttpContext.Response.ContentType = ContentType;
                        context.HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
                        WriteEntireEntity(context);
                    }
                    else
                    {
                        string boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x", CultureInfo.InvariantCulture);

                        context.HttpContext.Response.AddHeader("Content-Length", GetContentLength(boundary).ToString(CultureInfo.InvariantCulture));
                        if (!MultipartRequest)
                        {
                            context.HttpContext.Response.AddHeader("Content-Range", string.Format(CultureInfo.InvariantCulture, "bytes {0}-{1}/{2}", RangesStartIndexes[0], RangesEndIndexes[0], FileLength));
                            context.HttpContext.Response.ContentType = ContentType;
                        }
                        else
                        {
                            context.HttpContext.Response.ContentType = string.Format(CultureInfo.InvariantCulture, "multipart/byteranges; boundary={0}", boundary);
                        }

                        context.HttpContext.Response.StatusCode = (int)HttpStatusCode.PartialContent;
                        if (!context.HttpContext.Request.HttpMethod.Equals("HEAD"))
                        {
                            for (int i = 0; i < RangesStartIndexes.Length; i++)
                            {
                                if (MultipartRequest)
                                {
                                    context.HttpContext.Response.Write(string.Format(CultureInfo.InvariantCulture, "--{0}\r\n", boundary));
                                    context.HttpContext.Response.Write(string.Format(CultureInfo.InvariantCulture, "Content-Type: {0}\r\n", ContentType));
                                    context.HttpContext.Response.Write(string.Format(CultureInfo.InvariantCulture, "Content-Range: bytes {0}-{1}/{2}\r\n\r\n", RangesStartIndexes[i], RangesEndIndexes[i], FileLength));
                                }

                                if (context.HttpContext.Response.IsClientConnected)
                                {
                                    WriteEntityRange(context.HttpContext.Response, RangesStartIndexes[i], RangesEndIndexes[i]);
                                    if (MultipartRequest)
                                    {
                                        context.HttpContext.Response.Write("\r\n");
                                    }
                                }
                                else
                                {
                                    return;
                                }
                            }

                            if (MultipartRequest)
                            {
                                context.HttpContext.Response.Write(string.Format(CultureInfo.InvariantCulture, "--{0}--", boundary));
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Writes the entire entity.
        /// </summary>
        /// <param name="context">The context.</param>
        private void WriteEntireEntity(ControllerContext context)
        {
            if (!context.HttpContext.Request.HttpMethod.Equals("HEAD"))
            {
                WriteEntireEntity(context.HttpContext.Response);
            }
        }

        /// <summary>
        /// Gets the header.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="header">The header.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>
        /// Returns header.
        /// </returns>
        private static string GetHeader(HttpRequestBase request, string header, string defaultValue = "")
        {
            return string.IsNullOrWhiteSpace(request.Headers[header]) ? defaultValue : request.Headers[header].Replace("\"", string.Empty);
        }

        /// <summary>
        /// Gets the ranges.
        /// </summary>
        /// <param name="request">The request.</param>
        private void GetRanges(HttpRequestBase request)
        {
            string rangesHeader = GetHeader(request, "Range");
            string ifRangeHeader = GetHeader(request, "If-Range", EntityTag);
            DateTime ifRangeHeaderDate;
            bool isIfRangeHeaderDate = DateTime.TryParseExact(ifRangeHeader, HttpDateFormats, null, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out ifRangeHeaderDate);

            if (string.IsNullOrWhiteSpace(rangesHeader) || (!isIfRangeHeaderDate && ifRangeHeader != EntityTag) || (isIfRangeHeaderDate && HttpModificationDate > ifRangeHeaderDate))
            {
                RangesStartIndexes = new long[] { 0 };
                RangesEndIndexes = new[] { FileLength - 1 };
                RangeRequest = false;
                MultipartRequest = false;
            }
            else
            {
                string[] ranges = rangesHeader.Replace("bytes=", string.Empty).Split(CommaSplitArray);

                RangesStartIndexes = new long[ranges.Length];
                RangesEndIndexes = new long[ranges.Length];
                RangeRequest = true;
                MultipartRequest = (ranges.Length > 1);

                for (int i = 0; i < ranges.Length; i++)
                {
                    string[] currentRange = ranges[i].Split(DashSplitArray);

                    if (string.IsNullOrEmpty(currentRange[1]))
                        RangesEndIndexes[i] = FileLength - 1;
                    else
                        RangesEndIndexes[i] = long.Parse(currentRange[1], CultureInfo.InvariantCulture);

                    if (string.IsNullOrWhiteSpace(currentRange[0]))
                    {
                        RangesStartIndexes[i] = FileLength - RangesEndIndexes[i];
                        RangesEndIndexes[i] = FileLength - 1;
                    }
                    else
                        RangesStartIndexes[i] = long.Parse(currentRange[0], CultureInfo.InvariantCulture);
                }
            }
        }

        /// <summary>
        /// Gets the length of the content.
        /// </summary>
        /// <param name="boundary">The boundary.</param>
        /// <returns>
        /// Returns content length.
        /// </returns>
        private int GetContentLength(string boundary)
        {
            int contentLength = 0;

            for (int i = 0; i < RangesStartIndexes.Length; i++)
            {
                contentLength += Convert.ToInt32(RangesEndIndexes[i] - RangesStartIndexes[i]) + 1;

                if (MultipartRequest)
                    contentLength += boundary.Length + ContentType.Length + RangesStartIndexes[i].ToString(CultureInfo.InvariantCulture).Length + RangesEndIndexes[i].ToString(CultureInfo.InvariantCulture).Length + FileLength.ToString(CultureInfo.InvariantCulture).Length + 49;
            }

            if (MultipartRequest)
                contentLength += boundary.Length + 4;

            return contentLength;
        }

        /// <summary>
        /// Validates the ranges.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns true if validated else false.
        /// </returns>
        private bool ValidateRanges(HttpResponseBase response)
        {
            if (FileLength > int.MaxValue)
            {
                response.StatusCode = (int)HttpStatusCode.RequestEntityTooLarge;
                return false;
            }
            for (var i = 0; i < RangesStartIndexes.Length; i++)
            {
                if (RangesStartIndexes[i] < 0 || RangesEndIndexes[i] < 0 || RangesEndIndexes[i] < RangesStartIndexes[i])
                {
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Validates the modification date.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns true if validated else false.
        /// </returns>
        private bool ValidateModificationDate(HttpRequestBase request, HttpResponseBase response)
        {
            string modifiedSinceHeader = GetHeader(request, "If-Modified-Since");
            if (!string.IsNullOrWhiteSpace(modifiedSinceHeader))
            {
                DateTime modifiedSinceDate;
                var modifiedSinceDateParsed = DateTime.TryParseExact(modifiedSinceHeader, HttpDateFormats, null, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out modifiedSinceDate);

                if (!modifiedSinceDateParsed && HttpModificationDate <= modifiedSinceDate)
                {
                    response.StatusCode = (int)HttpStatusCode.NotModified;
                    return false;
                }
            }

            string unmodifiedSinceHeader = GetHeader(request, "If-Unmodified-Since", GetHeader(request, "Unless-Modified-Since"));
            if (!string.IsNullOrWhiteSpace(unmodifiedSinceHeader))
            {
                DateTime unmodifiedSinceDate;
                var unmodifiedSinceDateParsed = DateTime.TryParseExact(unmodifiedSinceHeader, HttpDateFormats, null, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out unmodifiedSinceDate);

                if (!unmodifiedSinceDateParsed && HttpModificationDate > unmodifiedSinceDate)
                {
                    response.StatusCode = (int)HttpStatusCode.PreconditionFailed;
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Validates the entity tag.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns true if validated else false.
        /// </returns>
        private bool ValidateEntityTag(HttpRequestBase request, HttpResponseBase response)
        {
            string matchHeader = GetHeader(request, "If-Match");
            if (!string.IsNullOrWhiteSpace(matchHeader) && matchHeader != "*")
            {
                string[] entitiesTags = matchHeader.Split(CommaSplitArray);
                int entitieTagIndex;
                for (entitieTagIndex = 0; entitieTagIndex < entitiesTags.Length; entitieTagIndex++)
                {
                    if (EntityTag == entitiesTags[entitieTagIndex])
                        break;
                }

                if (entitieTagIndex >= entitiesTags.Length)
                {
                    response.StatusCode = (int)HttpStatusCode.PreconditionFailed;
                    return false;
                }
            }

            string noneMatchHeader = GetHeader(request, "If-None-Match");
            if (!string.IsNullOrWhiteSpace(noneMatchHeader))
            {
                if (noneMatchHeader == "*")
                {
                    response.StatusCode = (int)HttpStatusCode.PreconditionFailed;
                    return false;
                }

                string[] entitiesTags = noneMatchHeader.Split(CommaSplitArray);
                foreach (string entityTag in entitiesTags)
                {
                    if (EntityTag == entityTag)
                    {
                        response.AddHeader("ETag", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", entityTag));
                        response.StatusCode = (int)HttpStatusCode.NotModified;
                        return false;
                    }
                }
            }

            return true;
        }

        #endregion
    }
}
