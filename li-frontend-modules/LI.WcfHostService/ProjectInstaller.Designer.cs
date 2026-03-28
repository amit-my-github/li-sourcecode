using System.ServiceProcess;

namespace LI.WcfHostService
{
    /// <summary>
    /// Project installer class
    /// </summary>
    /// <seealso cref="System.Configuration.Install.Installer" />
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("LI.Naming", "LI006:ClassLevelPrivateVariableNamesShouldBeInCamelCase")]
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// The services process installer
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("LI.Naming", "LI006:ClassLevelPrivateVariableNamesShouldBeInCamelCase")]
        private ServiceProcessInstaller servicesProcessInstaller;

        /// <summary>
        /// The services installer
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("LI.Naming", "LI006:ClassLevelPrivateVariableNamesShouldBeInCamelCase")]
        private ServiceInstaller servicesInstaller;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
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
            this.servicesInstaller = new System.ServiceProcess.ServiceInstaller();
            this.servicesProcessInstaller = new System.ServiceProcess.ServiceProcessInstaller();
            // 
            // servicesInstaller
            // 
            this.servicesInstaller.DisplayName = ProjectInstallerConfig.GetConfigValue("ServiceDisplayName");
            this.servicesInstaller.ServiceName = ProjectInstallerConfig.GetConfigValue("ServiceName");
            this.servicesInstaller.StartType = System.ServiceProcess.ServiceStartMode.Automatic;
            // 
            // servicesProcessInstaller
            // 
            this.servicesProcessInstaller.Account = System.ServiceProcess.ServiceAccount.LocalSystem;
            this.servicesProcessInstaller.Password = null;
            this.servicesProcessInstaller.Username = null;
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[]
            {
                this.servicesInstaller,
                this.servicesProcessInstaller
            });

        }

        #endregion
    }
}