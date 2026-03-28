using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Captcha controller class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
    [AllowAnonymous]
    public class CaptchaController : Controller
    {

        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Gets the captcha.
        /// </summary>
        /// <returns>
        /// Returns Captcha image as an action  result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "This action is called from image tag so, if exception occur during processing then return null and log error."), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public ActionResult GetCaptcha(string pageName)
        {
            if (!string.IsNullOrWhiteSpace(pageName))
            {
                Bitmap bitmapObj = null;
                Graphics graphicsObj = null;
                HatchBrush hatchBrush = null;
                GraphicsPath graphicsPath = null;

                try
                {
                    const int width = 210;
                    const int height = 35;
                    const int randomsize = 5;
                    char[] valichars = "123456789abcdefghijklmnpqrstuvwxyz".ToCharArray();
                    char[] captchaCharacters = new char[randomsize];
                    for (int i = 0; i <= randomsize - 1; i++)
                    {
                        char newChar;
                        do
                        {
                            newChar = Char.ToUpper(valichars[new Random(DateTime.Now.Millisecond).Next(valichars.Count() - 1)], CultureInfo.InvariantCulture);
                        } while (captchaCharacters.Contains(newChar));

                        captchaCharacters[i] = newChar;
                    }

                    var captchaString = new string(captchaCharacters);
                    var key = string.Empty;
                    if (string.Equals(pageName,CaptchaCodeSupportPageNames.Registration,StringComparison.Ordinal))
                    {
                        key = GeneralTempDataKeyName.RegistrationCaptchaCode;
                    }
                    else if (string.Equals(pageName, CaptchaCodeSupportPageNames.ForgotPassword,StringComparison.Ordinal)) 
                    {
                        key = GeneralTempDataKeyName.ForgotPasswordCaptchaCode;
                    }

                    SetCaptchaKey(key, captchaString);
                    var random = new Random();
                    bitmapObj = new Bitmap(width, height, PixelFormat.Format32bppArgb);
                    graphicsObj = Graphics.FromImage(bitmapObj);
                    graphicsObj.SmoothingMode = SmoothingMode.AntiAlias;
                    var rect = new Rectangle(0, 0, width, height);
                    hatchBrush = new HatchBrush(HatchStyle.Weave, Color.LightGray, Color.White);

                    graphicsObj.FillRectangle(hatchBrush, rect);
                    graphicsPath = GetGraphicsPath(captchaString, rect);

                    // Draw the text.
                    hatchBrush = new HatchBrush(HatchStyle.DashedUpwardDiagonal, Color.DarkGray, Color.Black);
                    graphicsObj.FillPath(hatchBrush, graphicsPath);

                    // Add some random noise.
                    int m = Math.Max(rect.Width, rect.Height);
                    for (int i = 0; i <= Convert.ToInt32(Math.Truncate(rect.Width * rect.Height / 30.0F)) - 1; i++)
                    {
                        int x = random.Next(rect.Width);
                        int y = random.Next(rect.Height);
                        int w = random.Next(m / 50);
                        int h = random.Next(m / 50);
                        graphicsObj.FillEllipse(hatchBrush, x, y, w, h);
                    }

                    using (var mystream = new System.IO.MemoryStream())
                    {
                        bitmapObj.Save(mystream, ImageFormat.Jpeg);
                        return File(mystream.GetBuffer(), "image/jpeg");
                    }
                }
                catch (Exception ex)
                {
                    LogManager.LogException(ex, ControllerContext.HttpContext);
                }
                finally
                {
                    if (bitmapObj != null) bitmapObj.Dispose();
                    if (graphicsObj != null) graphicsObj.Dispose();
                    if (hatchBrush != null) hatchBrush.Dispose();
                    if (graphicsPath != null) graphicsPath.Dispose();
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the graphics path.
        /// </summary>
        /// <param name="captchaString">The captcha string.</param>
        /// <param name="rect">The rect.</param>
        /// <returns>
        /// Returns Graphics path
        /// </returns>
        private static GraphicsPath GetGraphicsPath(string captchaString, Rectangle rect)
        {
            const string fontFamily = "Tahoma";
            var random = new Random();
            var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            // Adjust the font size until the text fits within the image.
            var font = new Font(fontFamily, 40, FontStyle.Bold);
            // Create a path using the text and warp it randomly.
            var graphicsPath = new GraphicsPath();
            graphicsPath.AddString(captchaString, font.FontFamily, Convert.ToInt32(font.Style, CultureInfo.InvariantCulture), font.Size, rect, format);

            const float v = 4f;
            PointF[] points =
                    {
                        new PointF(random.Next(rect.Width)/v, random.Next(rect.Height)/v),
                        new PointF(rect.Width - random.Next(rect.Width)/v, random.Next(rect.Height)/v),
                        new PointF(random.Next(rect.Width)/v, rect.Height - random.Next(rect.Height)/v),
                        new PointF(rect.Width - random.Next(rect.Width)/v, rect.Height - random.Next(rect.Height)/v)
                    };

            var matrixObj = new Matrix();
            matrixObj.Translate(0.0F, 0.0F);
            graphicsPath.Warp(points, rect, matrixObj, WarpMode.Perspective, 0.0F);
            return graphicsPath;
        }

        /// <summary>
        /// Refreshes the captcha code
        /// </summary>
        /// <returns>
        /// Returns Json result for captcha code
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha"), HttpGet]
        public ActionResult RefreshCaptcha(string pageName)
        {
            var rnd = new Random();
            var captchaImageSourceUrl = string.Format(CultureInfo.InvariantCulture, Url.Content("~/Captcha/GetCaptcha?pageName={0}&id={1}"), pageName, rnd.Next(100).ToString(CultureInfo.InvariantCulture));
            return Json(new { imageurl = captchaImageSourceUrl }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Sets the captcha key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        private void SetCaptchaKey(string key, string value)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                if (TempData[key] != null)
                {
                    TempData.Remove(key);
                }
                TempData.Add(key, value);
            }
        }

        #endregion
    }
}