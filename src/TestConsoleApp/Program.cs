using DDBIMCustomProperties.Common;
using DDBIMTeklaCustomProperties;
using DDBIMTeklaCustomPropertiesPlugin;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeklaOpenAPIExtension;
using tsm = Tekla.Structures.Model;

namespace TestConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {

            //            Console.ReadKey();

            //TestPlateBoltProperties();
            FinderTest();
        }

        private static void FinderTest()
        {
            var finder = new CustomPropertiesFinder("DDBIMTeklaCustomProperties.dll");
            var properties = finder.GetCustomPropertyList();

            foreach (var property in properties)
            {
                Log(property.ToString());
            }
        }

        private static void TestPlateBoltProperties()
        {
            var selected = new tsm.UI.ModelObjectSelector().GetSelectedObjects().ToList<tsm.Part>(true).FirstOrDefault();
            var ppdX = new PlateBoltDistX();
            var resultX = ppdX.GetStringProperty(selected.Identifier.ID);
            Debug.WriteLine(resultX);

            var ppdY = new PlateBoltDistY();
            var resultY = ppdY.GetStringProperty(selected.Identifier.ID);
            Debug.WriteLine(resultY);

            var ppdeX = new PlateBoltDistEdge1X();
            var resultEX = ppdeX.GetDoubleProperty(selected.Identifier.ID);
            Debug.WriteLine(resultEX);

            var ppdeY = new PlateBoltDistEdge1Y();
            var resultEY = ppdeY.GetDoubleProperty(selected.Identifier.ID);
            Debug.WriteLine(resultEY);

            var ppdeX2 = new PlateBoltDistEdge2X();
            var resultEX2 = ppdeX2.GetDoubleProperty(selected.Identifier.ID);
            Debug.WriteLine(resultEX2);

            var ppdeY2 = new PlateBoltDistEdge2Y();
            var resultEY2= ppdeY2.GetDoubleProperty(selected.Identifier.ID);
            Debug.WriteLine(resultEY2);

            var ppdd = new PlateBoltDiameter();
            var resultppdd = ppdd.GetDoubleProperty(selected.Identifier.ID);
            Debug.WriteLine(resultppdd);

            var ppddt = new PlateBoltTolerance();
            var resultppddt = ppddt.GetDoubleProperty(selected.Identifier.ID);
            Debug.WriteLine(resultppddt);

            var ppddh = new PlateBoltHole();
            var resultppddh = ppddh.GetDoubleProperty(selected.Identifier.ID);
            Debug.WriteLine(resultppddh);
        }

        private static void TestStiffeners()
        {
            var selector = new tsm.UI.ModelObjectSelector();
            var selected = selector.GetSelectedObjects();

            var output = new List<tsm.Part>();

            while (selected.MoveNext())
            {
                var selectedPart = selected.Current as tsm.Part;
                if (selectedPart is null) continue;

                var isStiffenerAlg = new IsStiffenerAlgorythm();

                if (isStiffenerAlg.IsStiffener(selectedPart))
                {
                    output.Add(selectedPart);
                }
            }

            selector.Select(new System.Collections.ArrayList(output.ToArray()));
        }

        private static void TestGetDD_BAR_TYPE()
        {
            var selector = new Tekla.Structures.Model.UI.ModelObjectSelector();
            var selectedObjects = selector.GetSelectedObjects();

            while (selectedObjects.MoveNext())
            {
                if (selectedObjects.Current is Tekla.Structures.Model.Part part)
                {
                    string type = string.Empty;

                    part.GetReportProperty("CUSTOM.DD_BAR_ASSEMBLY_TYPE", ref type);

                    Console.WriteLine("type");
                    Console.WriteLine(type);
                }

                if (selectedObjects.Current is Tekla.Structures.Model.BoltGroup boltGroup)
                {
                    if (!boltGroup.ConnectAssemblies) Console.WriteLine("nn");

                    var part2 = boltGroup.PartToBoltTo;
                    string type = string.Empty;

                    part2.GetReportProperty("CUSTOM.DD_BAR_ASSEMBLY_TYPE", ref type);
                    Console.WriteLine("type");
                    Console.WriteLine(type);
                }
            }
        }

        private static void Log(string value)
        {
            Console.WriteLine(value);
            Debug.WriteLine(value);
        }
    }
}
