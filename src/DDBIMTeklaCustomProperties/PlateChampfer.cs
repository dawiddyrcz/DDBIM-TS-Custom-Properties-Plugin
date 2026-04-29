using System;
using System.ComponentModel.Composition;
using System.Text;
using System.Threading.Tasks;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_PLATE_CHAMFERS")]
    [ExportMetadata("Description", @"
Returns the plate chamfers as text. 

Originally created for model checking. 
")]
    public class PlateChampfer : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            if (modelObject is ContourPlate plate)
            {
                string output = "";

                foreach (ContourPoint contourPoint in plate.Contour.ContourPoints)
                {
                    var type = contourPoint.Chamfer.Type;

                    if (type != Chamfer.ChamferTypeEnum.CHAMFER_NONE)
                    {
                        var typeText = type.ToString().Replace("CHAMFER_", "");

                        if (output.Contains(typeText) == false)
                        {
                            output += "," + typeText;
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(output))
                    output = "NONE";
                else if (output.Length > 1)
                    output = output.Substring(1, output.Length - 1);

                return output;
            }

            return String.Empty;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
