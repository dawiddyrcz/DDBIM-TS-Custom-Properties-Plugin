using System;
using System.ComponentModel.Composition;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_CONNECTION_CODE_SHORT_2")]
    [ExportMetadata("Description", @"
If this part is in connection (or detail) then this property return connection code. 
This is a shorter version splited by last '-';

Originally created for ifc export. 
")]
    public class ConnectionCodeShort2 : ICustomPropertyPlugin
    {
        public int GetIntegerProperty(int objectId) => -1;

        public string GetStringProperty(int objectId) => GetConnectionCode(objectId);

        public double GetDoubleProperty(int objectId) => -1.0;
        
        private string GetConnectionCode(int objectId)
        {
            var codeString = ConnectionCode.GetConnectionCode(objectId);
            return Split(Split(codeString));
        }

        internal static string Split(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return text;
            }

            if (text.Contains("-"))
            {
                var lastIndex = text.LastIndexOf("-", StringComparison.InvariantCulture);
                return text.Substring(0, lastIndex);
            }
            else return text;
        }
    }
}
