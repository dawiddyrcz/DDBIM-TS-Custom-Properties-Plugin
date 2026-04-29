using System;
using System.ComponentModel.Composition;
using System.Globalization;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_PLATE_BOLT_DIST_X")]
    [ExportMetadata("Description", @"
This property returns bolt distance X (the spacing parameter of bolt group). Only for plates. 

Originally created for model checking. 
")]
    public class PlateBoltDistX : ICustomPropertyPlugin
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

            string distXTxt = "";
            while (connectedBolts.MoveNext())
            {
                var boltArray = connectedBolts.Current as BoltArray;
                if (boltArray is null)
                    continue;
                
                if (boltArray.Bolt == false)
                    continue;

                int count = boltArray.GetBoltDistXCount();

                for (int i = 0; i < count; i++)
                {
                    var distX = boltArray.GetBoltDistX(i);
                    distXTxt = distXTxt + " " + Math.Round(distX,2).ToString(CultureInfo.InvariantCulture);
                }

                distXTxt = distXTxt.Trim();

                break;
            }

            return distXTxt;
        }
    }
}
