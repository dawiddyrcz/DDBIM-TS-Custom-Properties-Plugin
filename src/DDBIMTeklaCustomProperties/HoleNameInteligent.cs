using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_HOLE_COUNTERSUNK_NAME")]
    [ExportMetadata("Description", @"
This is a hole name which contains postfix '\/ D{diameter} x 90°' if hole is countersunk

Originally created for better drawing hole marks on single part drawings. 
")]
    public class HoleNameInteligent : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            if (modelObject is BoltGroup boltGroup)
            {
                if (boltGroup.BoltStandard.Equals("ZINC-HOLES", StringComparison.InvariantCultureIgnoreCase))
                    return string.Empty;

                int countersunk = 0;
                boltGroup.GetReportProperty("BOLT_COUNTERSUNK", ref countersunk);

                if (countersunk == 0)
                    return string.Empty;

                double diameter = 2.0 * boltGroup.BoltSize + boltGroup.Tolerance;

                return $"\\\\/ D{diameter} x 90°";
            }

            return String.Empty;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
