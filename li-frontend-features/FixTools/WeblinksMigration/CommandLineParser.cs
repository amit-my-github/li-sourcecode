using LI.Core.Extensions;
using StructureMap;
using System;
using System.Collections.Generic;
using WeblinksMigration.Logging;

namespace WeblinksMigration
{
    /// <summary>
    /// Command line parser class
    /// </summary>
    public class CommandLineParser : ICommandLineParser
    {
        #region Member variables

        /// <summary>
        /// The _logger
        /// </summary>
        private  ILogger _logger;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public List<long> DossierIds { get; set; }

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
        /// Initializes a new instance of the <see cref="CommandLineParser"/> class.
        /// </summary>
        public CommandLineParser()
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
                        GetDossierIds(arg);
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
        /// Gets the dossier ids.
        /// </summary>
        /// <param name="arg">The argument.</param>
        private void GetDossierIds(string arg)
        {
            var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (cmdPart.Length > 1)
            {
                DossierIds = cmdPart[1].ToList<long>(",");
            }
        }
        
        /// <summary>
        /// Shows the message.
        /// </summary>
        private void ShowMessage()
        {
            Console.WriteLine(Common.MessageConstants.InvalidArgument);
            Console.WriteLine(Common.MessageConstants.ArgumentUsage);
            Console.WriteLine(Common.MessageConstants.ArgumentExample1);
            Console.WriteLine(Common.MessageConstants.ArgumentExample2);
            Logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion

    }
}