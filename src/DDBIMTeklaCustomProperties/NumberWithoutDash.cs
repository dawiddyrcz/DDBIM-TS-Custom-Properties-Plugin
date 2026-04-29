using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_NUMBER_WITHOUT_DASH")]
    [ExportMetadata("Description", @"
This property return 'PART_POS' or 'ASSEMBLY_POS' without special char separators. 

ks-101   -> ks101

Originally created for better dwg/pdf file naming. 
")]
    public class NumberWithoutDash : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));

            if (modelObject is Part part)
            {
                string partPos = "";
                part.GetReportProperty("PART_POS", ref partPos);
                var partPosCorrected = partPos.Replace("-", "").Replace(".", "").Replace("/", "").Replace(",", "");
                return partPosCorrected;
            }
            else if (modelObject is Assembly assembly)
            {
                string assemblyPos = "";
                assembly.GetReportProperty("ASSEMBLY_POS", ref assemblyPos);
                var assemblyPosCorrected = assemblyPos.Replace("-", "").Replace(".", "").Replace("/", "").Replace(",", "");
                return assemblyPosCorrected;
            }

            return String.Empty;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
