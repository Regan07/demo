using Microsoft.SqlServer.Management.Smo;

namespace Avalia.Urdal.API.Helpers
{
    public static class SqlHelper
    {
        public static void RestoreDatabase(Server server, string newDatabaseName, string backupFilePath)
        {
            // Restore the backup to a new database
            Restore restore = new Restore
            {
                Action = RestoreActionType.Database,
                Database = newDatabaseName,
                NoRecovery = false,
                ReplaceDatabase = true
            };

            // Set the backup file location
            restore.Devices.AddDevice(backupFilePath, DeviceType.File);

            System.Data.DataTable logicalRestoreFiles = restore.ReadFileList(server);
            //get data files location
            string dbDataFile = logicalRestoreFiles.Rows[0][1].ToString();
            string dataFile = System.IO.Path.GetDirectoryName(dbDataFile);

            // Relocate the database files
            string dataFileLocation = System.IO.Path.Combine(dataFile, newDatabaseName + ".mdf"); ;  // Set a new data file location
            string logFileLocation = System.IO.Path.Combine(dataFile, newDatabaseName + "_Log.ldf");  // Set a new log file location

            restore.RelocateFiles.Add(new RelocateFile($"{newDatabaseName}_Data", dataFileLocation));
            restore.RelocateFiles.Add(new RelocateFile($"{newDatabaseName}_Log", logFileLocation));

            // Perform the restore
            restore.SqlRestore(server);
        }
    }
}
