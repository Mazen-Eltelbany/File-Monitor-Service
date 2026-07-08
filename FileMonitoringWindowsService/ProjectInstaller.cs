using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace FileMonitoringWindowsService
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : System.Configuration.Install.Installer
    {
        private ServiceProcessInstaller ProcessInstaller;
        private ServiceInstaller service;
        public ProjectInstaller()
        {
            InitializeComponent();
            ProcessInstaller = new ServiceProcessInstaller()
            {
                Account = ServiceAccount.LocalService
            };
            service = new ServiceInstaller()
            {
                ServiceName = "FileMonitoringWindowsService",
                DisplayName="File Monitoring Windows Service",
                Description="Monitor a file ",
                StartType=ServiceStartMode.Automatic,
                ServicesDependedOn=new string[] {"RpcSs","EventLog","LanmanWorkStation"}
            };
            Installers.Add(ProcessInstaller);
            Installers.Add(service);
        }
    }
}
