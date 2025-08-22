using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace IncomeInsightEngine.src.dataStructure.management
{
    public class JsonPartnerRename
    {
        private readonly string filePath;
        private readonly FileEncryptor encryptor;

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

        private bool OpenFile()
        {
            encryptor.DecryptFile(filePath);
            return true;
        }

        private bool CloseFile()
        {
            encryptor.EncryptFile(filePath);
            return true;
        }

        public Dictionary<string, string> ReadData()
        {
            OpenFile();
            var jsonData = File.ReadAllText(filePath);
            var jsonObj = JsonConvert.DeserializeObject<dynamic>(jsonData);
            var map = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonObj.mappings.ToString()) ?? new Dictionary<string, string>();
            CloseFile();
            return new Dictionary<string, string>(map, StringComparer.OrdinalIgnoreCase);
        }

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
