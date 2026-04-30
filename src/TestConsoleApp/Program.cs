using DDBIMTeklaCustomProperties;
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
            var model = new Tekla.Structures.Model.Model();
            var info = model.GetInfo();
            Log(info.ModelPath);

            //FinderTest();
            TestPlateBoltProperties();
        }

        private static void FinderTest()
        {
            var finder = new DDBIMTeklaCustomPropertiesPlugin
                .CustomPropertiesFinder("DDBIMTeklaCustomProperties.dll");
            var properties = finder.GetCustomPropertyList();

            foreach (var property in properties)
            {
                Log(property.ToString());
            }
        }

        private static void TestPlateBoltProperties()
        {
            var selectedList = new tsm.UI.ModelObjectSelector().GetSelectedObjects().ToList<tsm.Part>(true);

            if (selectedList.Count == 0)
            {
                LogError($"{nameof(TestPlateBoltProperties)}: Nothing selected. Select one part.");
                return;
            }

            var selected = selectedList.FirstOrDefault();

            var plateBoltDistX = new PlateBoltDistX();
            var plateBoltDistXValue = plateBoltDistX.GetStringProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltDistXValue)}: {plateBoltDistXValue}");

            var plateBoltDistY = new PlateBoltDistY();
            var plateBoltDistYValue = plateBoltDistY.GetStringProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltDistYValue)}: {plateBoltDistYValue}");

            var plateBoltDistEdge1X = new PlateBoltDistEdge1X();
            var plateBoltDistEdge1XValue = plateBoltDistEdge1X.GetDoubleProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltDistEdge1XValue)}: {plateBoltDistEdge1XValue}");

            var plateBoltDistEdge1Y = new PlateBoltDistEdge1Y();
            var plateBoltDistEdge1YValue = plateBoltDistEdge1Y.GetDoubleProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltDistEdge1YValue)}: {plateBoltDistEdge1YValue}");

            var plateBoltDistEdge2X = new PlateBoltDistEdge2X();
            var plateBoltDistEdge2XValue = plateBoltDistEdge2X.GetDoubleProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltDistEdge2XValue)}: {plateBoltDistEdge2XValue}");

            var plateBoltDistEdge2Y = new PlateBoltDistEdge2Y();
            var plateBoltDistEdge2YValue = plateBoltDistEdge2Y.GetDoubleProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltDistEdge2YValue)}: {plateBoltDistEdge2YValue}");

            var plateBoltDiameter = new PlateBoltDiameter();
            var plateBoltDiameterValue = plateBoltDiameter.GetDoubleProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltDiameterValue)}: {plateBoltDiameterValue}");

            var plateBoltTolerance = new PlateBoltTolerance();
            var plateBoltToleranceValue = plateBoltTolerance.GetDoubleProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltToleranceValue)}: {plateBoltToleranceValue}");

            var plateBoltHole = new PlateBoltHole();
            var plateBoltHoleValue = plateBoltHole.GetDoubleProperty(selected.Identifier.ID);
            Log($"{nameof(plateBoltHoleValue)}: {plateBoltHoleValue}");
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

                var isStiffenerAlg = new DDBIMCustomProperties.Common.IsStiffenerAlgorythm();

                if (isStiffenerAlg.IsStiffener(selectedPart))
                {
                    output.Add(selectedPart);
                }
            }

            selector.Select(new System.Collections.ArrayList(output.ToArray()));
        }

        private static void Log(object value)
        {
            Log(value.ToString());
        }

        private static void Log(string value)
        {
            Console.WriteLine(value);
            Debug.WriteLine(value);
        }

        private static void LogError(string value)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(value);
            Debug.WriteLine(value);
            Console.ForegroundColor = oldColor;
        }
    }
}
