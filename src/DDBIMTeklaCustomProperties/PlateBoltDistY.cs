using System;
using System.ComponentModel.Composition;
using System.Globalization;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_PLATE_BOLT_DIST_Y")]
    [ExportMetadata("Description", @"
This property returns bolt distance Y (the spacing parameter of bolt group). Only for plates. 

Originally created for model checking. 
")]
    public class PlateBoltDistY : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public double GetDoubleProperty(int objectId)
        {
            return -1.0;
        }

        public int GetIntegerProperty(int objectId)
        {
            return -1;
        }

        public string GetStringProperty(int objectId)
        {
            var plate = model.SelectModelObject(new Tekla.Structures.Identifier(objectId)) as Part;
            if (plate is null)
                return "";

            var profileType = "";
            plate.GetReportProperty("PROFILE_TYPE", ref profileType);
            if (profileType.Equals("B", StringComparison.InvariantCulture) == false)
                return "";

            var connectedBolts = plate.GetBolts();
            if (connectedBolts.GetSize() == 0)
                return "";

            string distYTxt = "";
            while (connectedBolts.MoveNext())
            {
                var boltArray = connectedBolts.Current as BoltArray;
                if (boltArray is null)
                    continue;

                if (boltArray.Bolt == false)
                    continue;

                int count = boltArray.GetBoltDistYCount();

                for (int i = 0; i < count; i++)
                {
                    var distY = boltArray.GetBoltDistY(i);
                    distYTxt = distYTxt + " " + Math.Round(distY, 2).ToString(CultureInfo.InvariantCulture);
                }

                distYTxt = distYTxt.Trim();

                break;
            }

            return distYTxt;
        }
    }
}
