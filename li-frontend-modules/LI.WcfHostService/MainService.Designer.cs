namespace LI.WcfHostService
{
    /// <summary>
    /// Main service class
    /// </summary>
    /// <seealso cref="System.ServiceProcess.ServiceBase" />
    partial class MainService
    {
        #region Properties

        /// <summary> 
        /// Required designer variable.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("LI.Naming", "LI006:ClassLevelPrivateVariableNamesShouldBeInCamelCase")]
        private System.ComponentModel.IContainer components = null;

        #endregion

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed", MessageId = "components")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed", MessageId = "_healthServiceHost")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed", MessageId = "_documentOpenServiceHost")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed", MessageId = "_batchOperationServiceHost")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed", MessageId = "_adminOperationServiceHost")]
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.ServiceName = "LIWcfHostService";
            this.CanStop = true;
            this.AutoLog = true;
        }

        #endregion
    }
}
