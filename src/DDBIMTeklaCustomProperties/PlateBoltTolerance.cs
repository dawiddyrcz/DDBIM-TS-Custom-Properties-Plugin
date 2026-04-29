using System;
using System.ComponentModel.Composition;
using System.Globalization;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_PLATE_BOLT_TOLERANCE")]
    [ExportMetadata("Description", @"
Returns the plate bolt tolerance. Only for plates.  

Originally created for model checking. 
")]
    public class PlateBoltTolerance : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public double GetDoubleProperty(int objectId)
        {
            var tolerance = -1.0;

            var plate = model.SelectModelObject(new Tekla.Structures.Identifier(objectId)) as Part;
            if (plate is null)
                return tolerance;

            var profileType = "";
            plate.GetReportProperty("PROFILE_TYPE", ref profileType);
            if (profileType.Equals("B", StringComparison.InvariantCulture) == false)
                return tolerance;

            var connectedBolts = plate.GetBolts();
            if (connectedBolts.GetSize() == 0)
                return tolerance;

            while (connectedBolts.MoveNext())
            {
                var boltArray = connectedBolts.Current as BoltArray;
                if (boltArray is null)
                    continue;

                if (boltArray.Bolt == false)
                    continue;

                tolerance = boltArray.Tolerance;
                break;
            }

            return tolerance;
        }

        public int GetIntegerProperty(int objectId)
        {
            return -1;
        }

        public string GetStringProperty(int objectId)
        {
            return GetDoubleProperty(objectId).ToString(CultureInfo.InvariantCulture);
        }

    }
}
