using AutoMapper;
using System.Data;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert data row to object convertor class
    /// </summary>
    public static class AlertDataRowToObjectConvertor
    {
        #region Methods

        /// <summary>
        /// Converts the data row to object.
        /// </summary>
        /// <param name="alert">The data row of alert.</param>
        /// <returns>
        /// Returns alert model
        /// </returns>
        public static Model.BusinessModel.Awareness.Alert Convert(DataRow alert)
        {
            return Mapper.Map<DataRow, Model.BusinessModel.Awareness.Alert>(alert);
        }

        #endregion
    }
}
