using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace IncomeInsightEngine.src.dataStructure.management
{
    /// <summary>
    /// Handles persistence of partner rename mappings by storing them in an encrypted JSON file.
    /// </summary>
    /// <remarks>
    /// The mappings are stored in the user's application data folder and protected using
    /// the <see cref="FileEncryptor"/> to ensure that rename rules can be reused across sessions
    /// while remaining secure at rest.
    /// </remarks>
    public class JsonPartnerRename
    {
        private readonly string filePath;
        private readonly FileEncryptor encryptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonPartnerRename"/> class and prepares the storage file.
        /// </summary>
        /// <remarks>
        /// The constructor creates the directory structure within the user's Application Data folder,
        /// instantiates a <see cref="FileEncryptor"/>, and ensures the JSON file exists.
        /// </remarks>
        public JsonPartnerRename()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            filePath = Path.Combine(appDataPath, "IncomeInsightEngine", "partnerRenames.json");
            string directoryPath = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            encryptor = new FileEncryptor();
            CreateFile();
        }

        /// <summary>
        /// Creates the JSON file for storing rename mappings if it does not already exist.
        /// </summary>
        /// <returns><c>true</c> if the file was created; otherwise, <c>false</c>.</returns>
        /// <remarks>
        /// An empty mapping object is written to the file and the file is immediately encrypted.
        /// </remarks>
        private bool CreateFile()
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, JsonConvert.SerializeObject(new { mappings = new Dictionary<string, string>() }));
                CloseFile();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Decrypts the mapping file to allow read or write operations.
        /// </summary>
        /// <returns><c>true</c> when the file has been successfully decrypted.</returns>
        private bool OpenFile()
        {
            encryptor.DecryptFile(filePath);
            return true;
        }

        /// <summary>
        /// Encrypts the mapping file to protect its contents on disk.
        /// </summary>
        /// <returns><c>true</c> when the file has been successfully encrypted.</returns>
        private bool CloseFile()
        {
            encryptor.EncryptFile(filePath);
            return true;
        }

        /// <summary>
        /// Reads all stored partner rename mappings from the JSON file.
        /// </summary>
        /// <returns>A dictionary containing the original partner names as keys and their replacements as values.</returns>
        /// <remarks>
        /// The file is decrypted for the duration of the read operation and re-encrypted afterwards.
        /// </remarks>
        public Dictionary<string, string> ReadData()
        {
            OpenFile();
            var jsonData = File.ReadAllText(filePath);
            var jsonObj = JsonConvert.DeserializeObject<dynamic>(jsonData);
            var map = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonObj.mappings.ToString()) ?? new Dictionary<string, string>();
            CloseFile();
            return new Dictionary<string, string>(map, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Persists the provided partner rename mappings to the JSON file.
        /// </summary>
        /// <param name="mappings">A dictionary with original partner names as keys and replacement names as values.</param>
        /// <returns><c>true</c> when the mappings are successfully written.</returns>
        /// <remarks>
        /// The file is decrypted, updated with the new mappings in a readable indented format, and encrypted again.
        /// </remarks>
        public bool SaveData(Dictionary<string, string> mappings)
        {
            OpenFile();
            var jsonData = JsonConvert.SerializeObject(new { mappings = mappings }, Formatting.Indented);
            File.WriteAllText(filePath, jsonData);
            CloseFile();
            return true;
        }
    }
}
