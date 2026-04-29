using System.Collections;
using System.ComponentModel.Composition;
using Tekla.Structures;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_WEIGHT_NET")]
    [ExportMetadata("Description", @"
Tekla Structures program does not have correct net weight for steel profiles. 
This property is less wrong than original 'WEIGHT_NET'. 
Its still not correct but have less error than original property. 

Originally created for Bill of Materials export. 
")]
    public class WeightNet : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();
        public string GetStringProperty(int objectId) => string.Empty;

        public int GetIntegerProperty(int objectId) => 0;
        public double GetDoubleProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));

            bool isHighAccuracy = false;
            TeklaStructuresSettings.GetAdvancedOption("XS_SOLID_USE_HIGHER_ACCURACY", ref isHighAccuracy);

            if (isHighAccuracy)
                return GetWeightNet(modelObject);

            return GetCorrectedWeightNet(modelObject);
        }

        private double GetWeightNet(ModelObject modelObject)
        {
            double weight = 0.0;

            if (modelObject is Part part)
                part.GetReportProperty("WEIGHT_NET", ref weight);
            else if (modelObject is Assembly assembly)
                assembly.GetReportProperty("WEIGHT_NET", ref weight);

            return weight;
        }

        private double GetCorrectedWeightNet(ModelObject modelObject)
        {
            double weight = 0.0;

            if (modelObject is Part part)
            {
                if (part is Beam beam)
                {
                    var properties = new Hashtable();
                    var names = new ArrayList()
                    {
                        "WEIGHT_NET",
                       // "WEIGHT_GROSS",
                       // "LENGTH",
                        "AREA_PROJECTION_YZ_NET",
                        //"MATERIAL.PROFILE_DENSITY",
                        "PROFILE.CROSS_SECTION_AREA",
                    };

                    string materialType = "";
                    beam.GetReportProperty("MATERIAL_TYPE", ref materialType);
                    beam.GetDoubleReportProperties(names, ref properties);

                    double weightNet = (double)properties["WEIGHT_NET"];

                    if (materialType.Equals("STEEL", System.StringComparison.InvariantCulture))
                    {
                        double crossSectionArea = (double)properties["PROFILE.CROSS_SECTION_AREA"];
                        double crossSectionAreaNet = (double)properties["AREA_PROJECTION_YZ_NET"];
                        // double length = (double)properties["LENGTH"];
                        //double weightGross = (double)properties["WEIGHT_GROSS"];
                        //double density = (double)properties["MATERIAL.PROFILE_DENSITY"];

                        // double booleansWeight = crossSectionAreaNet * length * density / 1000000000.0 - weightNet;
                        // double correctedWeight = weightGross - booleansWeight;
                        double correctedWeight = weightNet * crossSectionArea / crossSectionAreaNet;

                        weight = correctedWeight;
                    }
                    else
                        weight = weightNet;
                }
                else
                {
                    part.GetReportProperty("WEIGHT_NET", ref weight);
                }
            }
            else if (modelObject is Assembly assembly)
            {
                double assemblyWeight = 0.0;

                var mainPart = assembly.GetMainPart();
                if (mainPart != null)
                    assemblyWeight = assemblyWeight + GetCorrectedWeightNet(mainPart);

                var children = assembly.GetSecondaries();

                foreach (var item in children)
                {
                    if (item is ModelObject mObject)
                    {
                        assemblyWeight = assemblyWeight + GetCorrectedWeightNet(mObject);
                    }
                }

                weight = assemblyWeight;
            }

            return weight;
        }
    }
}
