using System;
using System.Collections.Generic;
using System.IO;
using System.Configuration;
using System.Xml;
using System.Diagnostics;
using System.Reflection;
using Microsoft.WindowsAzure.Storage.Table;
using Microsoft.WindowsAzure.Storage;
using Microsoft.Azure;
using Microsoft.WindowsAzure.Storage.Queue;
using Microsoft.WindowsAzure.Storage.Blob;
using System.Linq;

namespace iMocha.Common
{
    public class General
    {
        static string _talentKeyWord = string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["TalentKeyWord"]) ? "Talent" : ConfigurationManager.AppSettings["TalentKeyWord"];
        public static string TalentKeyWord
        {
            get
            {
                return _talentKeyWord ;
            }
        }


        static string _proofReadingKeyWord = string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["ProofReadingKeyWord"]) ? "Quality Check" : ConfigurationManager.AppSettings["ProofReadingKeyWord"];
        public static string ProofReadingKeyWord
        {
            get
            {
                return _proofReadingKeyWord;
            }
        }
        public static string AssemblyDirectory
        {
            get
            {
                string codeBase = Assembly.GetExecutingAssembly().CodeBase;
                UriBuilder uri = new UriBuilder(codeBase);
                string path = Uri.UnescapeDataString(uri.Path);
                return Path.GetDirectoryName(path);
            }
        }

        #region Write Text File

        public static void ErrorLog(string LogText)
        {
            try
            {
                if (LogText == "")
                {
                    return;
                }

                Trace.TraceError(LogText);
            }
            catch (Exception) { }
        }

        public static void Log(string LogText)
        {
            try
            {
                if (LogText == "")
                {
                    return;
                }

                Trace.TraceInformation(LogText);
            }
            catch (Exception) { }
        }

        #endregion

        #region XML reader method
        public static XmlReader GetXmlReader(string xml, [System.Runtime.CompilerServices.CallerFilePath] string MethodCallFrom = "")
        {
            XmlReader xmlRdr = null;
            try
            {
                XmlDocument xQDoc = new XmlDocument();
                xQDoc.LoadXml(xml);
                XmlNodeReader xnr = new XmlNodeReader(xQDoc.DocumentElement);
                xmlRdr = xnr;
            }
            catch (Exception ex)
            {
                ErrorLog("iMocha.Common/Common.cs/GetXmlReader.Exception: [Call From: " + MethodCallFrom + " | " + ex.ToString());
            }
            return xmlRdr;
        }
        #endregion

        #region Export to Azure Table
        public static void ExportEntityToTable(string TableName, TableEntity EntityToExport)
        {
            try
            {
                CloudStorageAccount StorageAccount;
                StorageAccount = CloudStorageAccount.Parse(ConfigurationManager.AppSettings["IMAzureStorage"]);



                //Create table clinet using storage account
                CloudTableClient TableClient = StorageAccount.CreateCloudTableClient();

                //Get reference of the table
                CloudTable Table = TableClient.GetTableReference(TableName);
                Table.CreateIfNotExists();

                //Create the TableOperation that inserts the customer entity.
                TableOperation InsertEntityOp = TableOperation.InsertOrReplace(EntityToExport);

                TableRequestOptions TableReqOptions = new TableRequestOptions();
                TableReqOptions.MaximumExecutionTime = TimeSpan.FromSeconds(10);
                TableReqOptions.ServerTimeout = TimeSpan.FromSeconds(15);

                //Track opration
                OperationContext OpContext = new OperationContext();

                //Execute the insert operation
                Table.Execute(InsertEntityOp, TableReqOptions, OpContext);
            }
            catch (Exception e)
            {
                ErrorLog("iMocha.Common/General.cs.ExportEntityToTable.Exeption : (TableName " + TableName + ") : " + e.ToString());
            }
        }

        #endregion

        #region Column Chart Color

        public static String GetColor(int Index)
        {
            Dictionary<int, string> ColorBank = new Dictionary<int, string>();

            ColorBank.Add(0, "#9b85c6");
            ColorBank.Add(1, "#aac57e");
            ColorBank.Add(2, "#ffd457");
            ColorBank.Add(3, "#98d7bc");
            ColorBank.Add(4, "#f7856d");
            ColorBank.Add(5, "#f6b2e1");
            ColorBank.Add(6, "#9fccf3");
            ColorBank.Add(7, "#8f969e");
            ColorBank.Add(8, "#7cd1ca");
            ColorBank.Add(9, "#dcdb8b");
            ColorBank.Add(10, "#f3b9b9");
            ColorBank.Add(11, "#fbbd55");
            ColorBank.Add(12, "#cce9f7");
            ColorBank.Add(13, "#4d5360");
            ColorBank.Add(14, "#d1a396");
            ColorBank.Add(15, "#90b1c6");
            ColorBank.Add(16, "#f7d7a0");
            ColorBank.Add(17, "#bde4ad");
            ColorBank.Add(18, "#dd8577");
            ColorBank.Add(19, "#aa9975");
            ColorBank.Add(20, "#9cc075");
            ColorBank.Add(21, "#c5b4e4");
            ColorBank.Add(22, "#7199ad");
            ColorBank.Add(23, "#bc7ba6");
            ColorBank.Add(24, "#9a7970");

            string col = ColorBank.Count > Index ? ColorBank[Index] : "";

            return col;
        }

        #endregion

        public static string SecondToMinute(int? Second)
        {
            if (!Second.HasValue) // Check if the input is null
            {
                return ""; // Return a string to indicate that the value is not available
            }
            int Sec = ((int)Second % 60);
            int Min = ((int)Second / 60);

            string Value = Min != 0 ? Min + " min " : "";
            Value += Sec != 0 ? Sec + " sec" : "";

            Value = (Min == 0 && Sec == 0) ? "0 min" : Value;

            return Value;
        }

        public static string MinuteToHourAndDays(long Minute)
        {
            long days = (Minute / 1440);
            string value = "";

            if (days == 0)
            {
                long hours = (Minute - Minute % 60) / 60;
                var min = (Minute - hours * 60) != 0 ? +(Minute - hours * 60) + " Min" : "";
                if (Minute == 60)
                {
                    value = Minute == 0 ? "" : Minute < 60 ? Minute + " Min" : hours + " Hour" + min;
                }
                else
                {
                    value = Minute == 0 ? "" : Minute < 60 ? Minute + " Min" : hours + " Hours " + min;
                }
            }
            if (days == 1)
            {
                value = days + " Day";
            }
            if (days > 1)
                value = days + " Days";

            return value;
        }


    }

    public class LoginInfoEntity : TableEntity
    {
        public long CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string EmailId { get; set; }
        public string Password { get; set; }
        public bool RememberPassword { get; set; }
        public string LoginStatusText { get; set; }
        public int LoginStatus { get; set; }
        public string LoginFrom { get; set; }
        public LoginInfoEntity()
        {
            /*
             *  Partition Key = UserId
             *  RowKey = UTC time ticks
             */

            PartitionKey = "0";
            RowKey = DateTime.Now.Ticks.ToString().Trim();
            CustomerName = "";
            EmailId = "";
            Password = "";
            RememberPassword = false;
            LoginStatusText = "";
            LoginFrom = "";
        }
    }

    public class IMAzureBlob
    {
        CloudStorageAccount IMAccount;
        CloudBlobClient BlobClient;

        public IMAzureBlob()
        {
            try
            {
                IMAccount = CloudStorageAccount.Parse(ConfigurationManager.AppSettings["IMAzureStorage"]);

                BlobClient = IMAccount.CreateCloudBlobClient();
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Common/General.cs/IMAzureBlob.Exception : " + ex.ToString());
            }

        }

        public bool DownloadBlob(string ContainerName, string BlobName, out MemoryStream IODownloadStream)
        {
            IODownloadStream = new MemoryStream();

            OperationContext DOperation = new OperationContext();

            try
            {
                CloudBlobContainer Container = BlobClient.GetContainerReference(ContainerName);
                CloudBlockBlob Blob = Container.GetBlockBlobReference(BlobName);
                Blob.DownloadToStream(IODownloadStream, new AccessCondition(), new BlobRequestOptions(), DOperation);
                return true;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Common/General.cs/DownloadBlob.Exception : " + Ex.ToString());
                return false;
            }
        }

        public bool UploadBlob(string ContainerName, string BlobName, Stream IOStream)
        {
            try
            {
                CloudBlobContainer Container = BlobClient.GetContainerReference(ContainerName);
                Container.CreateIfNotExists();

                // Create a permission policy to set the public access setting for the container. 
                BlobContainerPermissions containerPermissions = new BlobContainerPermissions();

                // The public access setting explicitly specifies that the container is private, 
                // so that it can't be accessed anonymously.
                containerPermissions.PublicAccess = BlobContainerPublicAccessType.Container;

                //Set the permission policy on the container.
                Container.SetPermissions(containerPermissions);


                CloudBlockBlob Blob = Container.GetBlockBlobReference(BlobName);

                string fileExtension = Path.GetExtension(BlobName);
                List<string> allowedExtensions = new List<string>() { ".jpeg", ".jpg", ".tiff", };
                if (allowedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase))
                {
                    ExifRemover _jpegPatcher = new ExifRemover();
                    Stream OutputStream = _jpegPatcher.PatchAwayExif(IOStream);

                    OutputStream.Position = 0;
                    Blob.UploadFromStream(OutputStream);
                }
                else
                {
                    Blob.UploadFromStream(IOStream);
                }

                return true;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Common/General.cs/UploadBlob.Exception : " + ex.ToString());
                return false;
            }
        }

        //Created by Ajinkya on 7th Dec 2017 for Uploading Logs 
        /* 
         *  Actual Use of this Function
         *  This Function uses UploadFromFile
         *  To Upload "Temp Excel Sheet" Created in having "Reports Logs"
         * 
         */
        public CloudBlockBlob UploadBlobAsFile(string ContainerName, string BlobName, string BlobLocation)
        {
            CloudBlockBlob Blob = null;
            try
            {
                CloudBlobContainer Container = BlobClient.GetContainerReference(ContainerName);
                Container.CreateIfNotExists();

                // Create a permission policy to set the public access setting for the container. 
                BlobContainerPermissions containerPermissions = new BlobContainerPermissions();

                // The public access setting explicitly specifies that the container is private, 
                // so that it can't be accessed anonymously.
                containerPermissions.PublicAccess = BlobContainerPublicAccessType.Container;

                //Set the permission policy on the container.
                Container.SetPermissions(containerPermissions);


                Blob = Container.GetBlockBlobReference(BlobName);

                Blob.UploadFromFile(BlobLocation);
                return Blob;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Common/General.cs/UploadBlobAsFile.Exception : " + ex.ToString());
                return Blob;
            }
        }

        public CloudBlockBlob UploadBlobAsStream(string ContainerName, string BlobName, Stream IOStream)
        {
            CloudBlockBlob Blob = null;
            try
            {
                CloudBlobContainer Container = BlobClient.GetContainerReference(ContainerName);
                Container.CreateIfNotExists();

                // Create a permission policy to set the public access setting for the container. 
                BlobContainerPermissions containerPermissions = new BlobContainerPermissions();

                // The public access setting explicitly specifies that the container is private, 
                // so that it can't be accessed anonymously.
                containerPermissions.PublicAccess = BlobContainerPublicAccessType.Container;

                //Set the permission policy on the container.
                Container.SetPermissions(containerPermissions);


                Blob = Container.GetBlockBlobReference(BlobName);

                Blob.UploadFromStream(IOStream);
                return Blob;
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Common/General.cs/UploadBlobAsStream.Exception : " + ex.ToString());
                return Blob;
            }
        }


    }

    public class IMAzureTable
    {
        CloudStorageAccount IMAccount;
        CloudBlobClient BlobClient;

        public IMAzureTable()
        {
            try
            {
                IMAccount = CloudStorageAccount.Parse(ConfigurationManager.AppSettings["IMAzureStorage"]);

                //IMAccount = CloudStorageAccount.Parse(CloudConfigurationManager.GetSetting("IMAzureStorage"));
                BlobClient = IMAccount.CreateCloudBlobClient();
            }
            catch (Exception ex)
            {
                General.ErrorLog("iMocha.Common/General.cs/IMAzureTable.Exception : " + ex.ToString());
            }

        }

        public bool DownloadBlob(string ContainerName, string BlobName, out MemoryStream IODownloadStream)
        {
            IODownloadStream = new MemoryStream();

            OperationContext DOperation = new OperationContext();

            try
            {
                CloudBlobContainer Container = BlobClient.GetContainerReference(ContainerName);
                CloudBlockBlob Blob = Container.GetBlockBlobReference(BlobName);
                Blob.DownloadToStream(IODownloadStream, new AccessCondition(), new BlobRequestOptions(), DOperation);
                return true;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Common/General.cs/DownloadBlob.Exception : " + Ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Retrieves a list of pcimagetable entities based on the specified partition key and an optional base image filter flag.
        /// </summary>
        /// <param name="PartitionKey">The partition key used to filter the entities in the table.</param>
        /// <param name="filterByBaseImageFlag">A optional flag indicating whether to filter the entities by the base image.</param>
        /// <returns>A list of pcimagetable entities that match the specified criteria.</returns>
        public List<TableEntity> GetEntities(string PartitionKey, bool filterByBaseImageFlag)
        {
            try
            {
                // Create the table client.
                CloudTableClient tableClient = IMAccount.CreateCloudTableClient();

                // Create the CloudTable object that represents the "people" table.
                CloudTable table = tableClient.GetTableReference("pcimagetable");

                // Construct the query operation for all customer entities where PartitionKey="Smith".
                TableQuery<PCImageTableEntity> query = new TableQuery<PCImageTableEntity>().Where(TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, PartitionKey));

                if (filterByBaseImageFlag)
                {
                    query = new TableQuery<PCImageTableEntity>().Where(TableQuery.CombineFilters(TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, PartitionKey),
                         TableOperators.And, TableQuery.GenerateFilterConditionForBool("BaseImage", QueryComparisons.Equal, true)));
                }

                List<TableEntity> AllEntities = new List<TableEntity>();

                // Print the fields for each customer.
                foreach (PCImageTableEntity entity in table.ExecuteQuery(query))
                {
                    AllEntities.Add(entity);
                }

                return AllEntities;
            }
            catch (Exception Ex)
            {
                General.ErrorLog("iMocha.Common/General.cs/GetEntities.Exception : " + Ex.ToString());
                return new List<TableEntity>();
            }
        }


    }

    public class IMAzureQueue
    {
        // Retrieve storage account from connection string.
        static CloudStorageAccount storageAccount;

        // Create the queue client.
        static CloudQueueClient queueClient;

        static IMAzureQueue()
        {
            storageAccount = CloudStorageAccount.Parse(CloudConfigurationManager.GetSetting("IMAzureStorage"));

            // Create the queue client.
            queueClient = storageAccount.CreateCloudQueueClient();
        }

        public static bool AddMessageToQueue(string queueName, string message)
        {
            try
            {
                // Retrieve a reference to a queue.
                CloudQueue queue = queueClient.GetQueueReference(queueName);

                // Create the queue if it doesn't already exist.
                queue.CreateIfNotExists();

                // Create a message and add it to the queue.
                CloudQueueMessage m = new CloudQueueMessage(message);
                queue.AddMessage(m);

                return true;
            }
            catch (Exception ex)
            {
                Trace.TraceError("iMocha.Common.IMAzureQueue.AddMessageToQueue.Excption: " + ex.ToString());
            }

            return false;
        }
    }
    public class PCImageTableEntity : TableEntity
    {
        #region Properties

        public string BlobName { get; set; }
        public string BlobURL { get; set; }
        public string CaptureTime { get; set; }
        public int FacesDetected { get; set; }
        public bool ImageViolated { get; set; }
        public bool BaseImage { get; set; }
        public bool Violation { get; set; }
        public bool Recognize { get; set; }
        public string FaceId { get; set; }
        public long VideoId { get; set; }
        public double Offset { get; set; }
        public int? FaceVerified { get; set; }  // 1=Verified(alternate), 0=Detection-only, NULL=Legacy
        #endregion
    }



    public class TestLibrarySearchEntity : TableEntity
    {
        public long CustomerId { get; set; }
        public string EmailId { get; set; }

        public string SearchValue { get; set; }

        public TestLibrarySearchEntity()
        {
            PartitionKey = "0";
            RowKey = DateTime.UtcNow.Ticks.ToString();
            CustomerId = 0;
            EmailId = "";
            SearchValue = "";

        }
    }



    public class PaymentDataTableEntity : TableEntity
    {
        public string EmailId { get; set; }
        public string FullName { get; set; }
        public string ClickInfo { get; set; }


        public PaymentDataTableEntity()
        {
            PartitionKey = "0";
            RowKey = DateTime.UtcNow.Ticks.ToString();
            EmailId = "";
            FullName = "";
            ClickInfo = "";
        }
    }


}