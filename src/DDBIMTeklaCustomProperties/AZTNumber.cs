using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_AZT_NUMBER")]
    [ExportMetadata("Description", @"
Returns complex number by combining numeric prefix and serial number. 
Replaces original assembly prefix which was letter A,B,C,D for number 1,2,3,4

A -> 1
B -> 2
C -> 3
D -> 4
E -> 5
F -> 6
G -> 7
H -> 8
I -> 9

Originally created for one dificult project requirement for file names. 
")]

    public class AZTNumber : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            if (modelObject is Part part)
            {
                var assembly = part.GetAssembly();
                if (assembly != null)
                {
                    var prefix = assembly.AssemblyNumber.Prefix;

                    string newPrefix = "0";
                    if (prefix.Equals("A", StringComparison.InvariantCulture))
                        newPrefix = "1";
                    else if (prefix.Equals("B", StringComparison.InvariantCulture))
                        newPrefix = "2";
                    else if (prefix.Equals("C", StringComparison.InvariantCulture))
                        newPrefix = "3";
                    else if (prefix.Equals("D", StringComparison.InvariantCulture))
                        newPrefix = "4";
                    else if (prefix.Equals("E", StringComparison.InvariantCulture))
                        newPrefix = "5";
                    else if (prefix.Equals("F", StringComparison.InvariantCulture))
                        newPrefix = "6";
                    else if (prefix.Equals("G", StringComparison.InvariantCulture))
                        newPrefix = "7";
                    else if (prefix.Equals("H", StringComparison.InvariantCulture))
                        newPrefix = "8";
                    else if (prefix.Equals("I", StringComparison.InvariantCulture))
                        newPrefix = "9";
                    else newPrefix = prefix;

                    int serialNumber = 0;
                    assembly.GetReportProperty("SERIAL_NUMBER", ref serialNumber);

                    return newPrefix + serialNumber;
                }
            }
            
            return String.Empty;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
