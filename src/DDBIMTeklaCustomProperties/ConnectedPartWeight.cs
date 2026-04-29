using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_CONNECTED_PART_WEIGHT")]
    [ExportMetadata("Description", @"
This is a bolt property which gets minimum part weight from connected parts. 

Originally created for ifc export and model checking. 
")]
    public class ConnectedPartWeight : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public double GetDoubleProperty(int objectId) => GetBoltedPartWeight(objectId);

        public string GetStringProperty(int objectId) => GetBoltedPartWeight(objectId).ToString(System.Globalization.CultureInfo.InvariantCulture);
        
        public int GetIntegerProperty(int objectId) => (int)GetBoltedPartWeight(objectId);

        private double GetBoltedPartWeight(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));

            if (modelObject is BoltGroup boltGroup)
            {
                var minWeight = double.MaxValue;

                var part = boltGroup.PartToBoltTo;
                double weight = double.MaxValue;
                part.GetReportProperty("WEIGHT", ref weight);
                minWeight = Math.Min(weight, minWeight);

                part = boltGroup.PartToBeBolted;
                part.GetReportProperty("WEIGHT", ref weight);
                minWeight = Math.Min(weight, minWeight);

                foreach (Part partt in boltGroup.OtherPartsToBolt)
                {
                    partt.GetReportProperty("WEIGHT", ref weight);
                    minWeight = Math.Min(weight, minWeight);
                }

                return minWeight;
            }
            else return int.MaxValue;
        }
    }
}
