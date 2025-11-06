// Created: M.MohammadBagheri  95/07/25
// Update:  M.MohammadBagheri  96/01/21

using System;
using System.Threading;

namespace ApplicantManagement.Repository.Utility
{
    public sealed class Connection
    {
        public string CRMApp;

        private static readonly Lazy<Connection> _instance =
            new Lazy<Connection>(() => new Connection(), LazyThreadSafetyMode.ExecutionAndPublication);

        private Connection()
        {

            ////// ---Main DataBase -------------------------------------------------------------------- -

            CRMApp = " Data Source =(DESCRIPTION = " +
                        " (ADDRESS = (PROTOCOL = TCP)(HOST = salexdbscan.saipacorp.com)(PORT = 1521)) " +
                        "  (CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = salea.saipacorp.com) " +
                        "  )); " +
                        " User ID=crm;Password=crm_7412";

        }


        public static Connection Instance
        {
            get { return _instance.Value; }
        }

    }
}
