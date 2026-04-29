using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Tekla.Structures.CustomPropertyPlugin;
using System.ComponentModel.Composition;

namespace DDBIMTeklaCustomPropertiesPlugin
{
    public class CustomPropertiesFinder
    {
        private const string DLL_FILE_NAME = "DDBIMTeklaCustomProperties.dll";
        private static readonly List<CustomPropertyInfo> customPropertyInfos = new List<CustomPropertyInfo>();
        private static readonly object lockObj = new object();

        private string dllPath = "";

        public CustomPropertiesFinder(string dllPath = "")
        {
            this.dllPath = dllPath;
        }

        public List<CustomPropertyInfo> GetCustomPropertyList()
        {
            lock (lockObj)
            {
                if (customPropertyInfos.Count == 0)
                {
                    FindCustomProperties();
                }

                return customPropertyInfos;
            }
        }

        private string GetDLLPath()
        {
            string xsDataDir = System.Environment.GetEnvironmentVariable("XSDATADIR");
            string extensionDirectory = Path.Combine(xsDataDir, "Environments", "common", "extensions");
            string customPropertiesDirectory = Path.Combine(extensionDirectory, "custom", "properties");
            string filePath = Path.Combine(customPropertiesDirectory, DLL_FILE_NAME);

            return filePath;
        }

        private void FindCustomProperties()
        {
            if (string.IsNullOrWhiteSpace(this.dllPath))
                this.dllPath = GetDLLPath();

            if (!File.Exists(dllPath))
            {
                System.Diagnostics.Debug.WriteLine("Cannot find file: " + dllPath);
                return;
            }

            var icppType = typeof(ICustomPropertyPlugin);

            var assembly = System.Reflection.Assembly.LoadFrom(dllPath);
            var allTypes = assembly.GetTypes();
            var propertyTypes = allTypes
                .Where(t => icppType.IsAssignableFrom(t));
                
            foreach (var propertyType in propertyTypes)
            {
                if (!TryToGetName(propertyType, out string name))
                    continue;

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                string description = GetDescription(propertyType);
                var info = new CustomPropertyInfo(name, description);
                customPropertyInfos.Add(info);
            }

            customPropertyInfos.Sort();
        }

        private bool TryToGetName(Type propertyType, out string name)
        {
            name = "";

            var attributes = propertyType.GetCustomAttributes<ExportMetadataAttribute>();
            if (attributes is null || attributes.Count() == 0)
                return false;

            var attribute = attributes.FirstOrDefault(f => f.Name.Equals("CustomProperty", StringComparison.InvariantCulture));

            if (attribute is null)
                return false;

            name = attribute.Value as string;
            return name != null;
        }

        private string GetDescription(Type propertyType)
        {
            string description = "";

            var attributes = propertyType.GetCustomAttributes<ExportMetadataAttribute>();
            if (attributes is null || attributes.Count() == 0)
                return description;

            var attribute = attributes.FirstOrDefault(f => f.Name.Equals("Description", StringComparison.InvariantCulture));

            if (attribute is null)
                return description;

            if (attribute.Value is string text)
            {
                description = text.Trim();
            }
            
            return description;
        }
    }
}
