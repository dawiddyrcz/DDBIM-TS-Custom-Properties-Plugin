using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_TYPE1")]
    [ExportMetadata("Description", @"
Bolt TYPE1 corrected by removing 'DUMMY' text and by removing BOLT_TYPE1. 
Only NUT and WASHER types are present. 
For bolts with standard 'ZINC-HOLES' it returns empty string.
For holes it returns empty string.

Originally created for better drawing bolt marks.
")]
    public class BoltType1 : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            if (modelObject is BoltGroup boltGroup)
            {
                if (boltGroup.BoltStandard.Equals("ZINC-HOLES", StringComparison.InvariantCultureIgnoreCase))
                    return string.Empty;

                string typeText = "";
                boltGroup.GetReportProperty("TYPE1", ref typeText);

                var splited = typeText.Split('/');

                var output = "";

                for (int i = 1; i < splited.Length; i++)
                {
                    if (splited[i].StartsWith("DUMMY", StringComparison.InvariantCulture) == false)
                        output += splited[i] + "/";
                }

                return output.Substring(0, output.Length - 1);
            }

            return String.Empty;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
