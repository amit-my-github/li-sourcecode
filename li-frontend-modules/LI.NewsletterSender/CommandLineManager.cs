using LI.Core.Extensions;
using LI.NewsletterSender.Log;
using StructureMap;
using System;
using System.Collections.Generic;

namespace LI.NewsletterSender
{
    /// <summary>
    /// Command line manager class.
    /// </summary>
    public class CommandLineManager : ICommandLineManager
    {
        #region Member variables

        /// <summary>
        /// The read only log manager
        /// </summary>
        private ILogger _logger;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public ICollection<long> DossierIds { get; }

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineManager"/> class.
        /// </summary>
        public CommandLineManager()
        {
            DossierIds = new List<long>();
        }

        #endregion

        #region Method

        /// <summary>
        /// Parses the command line arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Return boolean flag value, indicate that whether user supply arguments are valid or not
        /// </returns>
        public bool Parser(string[] args)
        {
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith("dossierId", StringComparison.OrdinalIgnoreCase))
                    {
                        SetDossierIds(arg);
                    }
                    else
                    {
                        ShowMessage();
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Sets the dossier ids.
        /// </summary>
        /// <param name="arg">The argument.</param>
        private void SetDossierIds(string arg)
        {
            var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (cmdPart.Length > 1)
            {
                var dossierIds = cmdPart[1].ToUniqueList<long>(",") as List<long>;
                DossierIds.AddRange(dossierIds);
            }
        }

        /// <summary>
        /// Shows the message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "dossierId")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "NewsletterSender")]
        private void ShowMessage()
        {
            Console.WriteLine(Constants.MessageConstants.InvalidArgument);
            Console.WriteLine(Constants.MessageConstants.ArgumentUsage);
            Console.WriteLine(Constants.MessageConstants.ArgumentExample1);
            Console.WriteLine(Constants.MessageConstants.ArgumentExample2);
            Logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}