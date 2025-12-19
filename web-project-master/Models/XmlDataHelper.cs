using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using WEB_Project.Models;

namespace WEB_Project.Helpers
{
    public static class XmlDataHelper
    {
        private static string basePath = AppDomain.CurrentDomain.GetData("DataDirectory").ToString();

        public static void SaveData<T>(List<T> data, string fileName)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(List<T>));
                var filePath = Path.Combine(basePath, fileName);
                using (var writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, data);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving data to {fileName}: {ex.Message}", ex);
            }
        }

        public static List<T> LoadData<T>(string fileName)
        {
            try
            {
                var filePath = Path.Combine(basePath, fileName);
                if (!File.Exists(filePath))
                {
                    return new List<T>();
                }

                var serializer = new XmlSerializer(typeof(List<T>));
                using (var reader = new StreamReader(filePath))
                {
                    return (List<T>)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading data from {fileName}: {ex.Message}", ex);
            }
        }

    }
}
