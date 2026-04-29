using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_PLATE_CHAMFERS_SIZE")]
    [ExportMetadata("Description", @"
Returns the plate chamfers sizes as text. 

Originally created for model checking. 
")]
    public class PlateChampferSize : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            if (modelObject is ContourPlate plate)
            {
                string output = "";
                var outputList = new List<double>();

                foreach (ContourPoint contourPoint in plate.Contour.ContourPoints)
                {
                    var sizeX = Math.Round(contourPoint.Chamfer.X, 1);
                    var sizeY = Math.Round(contourPoint.Chamfer.Y, 1);

                    if (outputList.Contains(sizeX) == false)
                        outputList.Add(sizeX);

                    if (outputList.Contains(sizeY) == false)
                        outputList.Add(sizeY);
                }

                if (outputList.Count > 0)
                {
                    outputList.Sort();
                    output = outputList.First().ToString(CultureInfo.InvariantCulture);

                    for (int i = 1; i < outputList.Count; i++)
                    {
                        output = output + "," + outputList[i].ToString(CultureInfo.InvariantCulture);
                    }
                }

                return output;
            }

            return String.Empty;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
