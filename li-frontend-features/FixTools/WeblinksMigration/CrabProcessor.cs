using LI.BusinessLayer.Dossier;
using LI.Common.General;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace WeblinksMigration
{
    /// <summary>
    /// Crab manager class
    /// </summary>
    public class CrabProcessor : ICrabProcessor
    {
        #region Member variables

        /// <summary>
        /// The dossier note indexer
        /// </summary>
        private readonly IDossierNoteIndexer _dossierNoteIndexer;

        /// <summary>
        /// The dossier note XML generator
        /// </summary>
        private readonly IDossierNoteXmlGenerator _dossierNoteXmlGenerator;

        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the name of the customer.
        /// </summary>
        /// <value>
        /// The name of the customer.
        /// </value>
        public string CustomerName { get; set; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseLookupFixer" /> class.
        /// </summary>
        /// <param name="dossierNoteIndexer">The weblink indexer.</param>
        /// <param name="dossierNoteXmlGenerator">The dossier note XML generator.</param>
        public CrabProcessor(IDossierNoteIndexer dossierNoteIndexer, IDossierNoteXmlGenerator dossierNoteXmlGenerator)
        {
            _dossierNoteIndexer = dossierNoteIndexer;
            _dossierNoteXmlGenerator = dossierNoteXmlGenerator;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified records.
        /// </summary>
        /// <param name="records">The records.</param>
        public void Process(List<DossierNoteDocument> records)
        {
            string weblinkXml = string.Equals(Action, Enums.ActionType.upload.ToString(),StringComparison.OrdinalIgnoreCase) ? _dossierNoteXmlGenerator.GenerateXmlForAddDossierNote(records) : _dossierNoteXmlGenerator.GenerateXmlForUpdateDossierNote(records);
            _dossierNoteIndexer.PostDossierNoteXml(weblinkXml, Action, CustomerName,records[0].UserId.ToString(CultureInfo.InvariantCulture));
        }
        
        #endregion


    }
}