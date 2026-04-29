using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_BOLT_NAME_INTELIGENT")]
    [ExportMetadata("Description", @"
Bolt Count + Bolt name + Bolt grade
Bolt name corrected by removing prefix 'BOLT' or 'ŚRUBA' from the begining. 
For bolts with standard 'ZINC-HOLES' it returns empty string.
For holes it returns empty string.
Repace '--' for '-'.

Originally created for better drawing bolt marks.
")]
    public class BoltNameInteligent : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            if (modelObject is BoltGroup boltGroup)
            {
                if (boltGroup.BoltStandard.Equals("ZINC-HOLES", StringComparison.InvariantCultureIgnoreCase))
                    return string.Empty;

                string contentType = "";
                boltGroup.GetReportProperty("CONTENTTYPE", ref contentType);

                if (contentType.Equals("HOLE", StringComparison.InvariantCulture))
                    return string.Empty;

                string name = "";
                boltGroup.GetReportProperty("NAME", ref name);

                if (name.StartsWith("BOLT-"))
                    name = name.Substring(5);
                else if (name.StartsWith("SRUBA-"))
                    name = name.Substring(6);
                else if (name.StartsWith("ŚRUBA-"))
                    name = name.Substring(6);
                else if (name.StartsWith("BOLT"))
                    name = name.Substring(4);
                else if (name.StartsWith("SRUBA"))
                    name = name.Substring(5);
                else if (name.StartsWith("ŚRUBA"))
                    name = name.Substring(5);

                name = name.Replace("--", "-");

                string grade = "";
                boltGroup.GetReportProperty("GRADE", ref grade);

                string output = $"{boltGroup.BoltPositions.Count} {name}";
                if (string.IsNullOrWhiteSpace(grade) == false)
                    output += $" - {grade}";

                return output;
            }

            return String.Empty;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
