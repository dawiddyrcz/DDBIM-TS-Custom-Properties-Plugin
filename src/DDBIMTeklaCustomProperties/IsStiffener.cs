using DDBIMCustomProperties.Common;
using System.ComponentModel.Composition;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_IS_PLATE_STIFFENER")]
    [ExportMetadata("Description", @"
This property returns 1 if plate is a stiffener (welded to web, between beam flanges)

1 -> true
0 -> false
")]
    public class IsStiffener : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();
        public string GetStringProperty(int objectId) => GetIntegerProperty(objectId).ToString();
        public int GetIntegerProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));

            if (modelObject is Part part)
            {
                var alg = new IsStiffenerAlgorythm();
                if (alg.IsStiffener(part))
                    return 1;
                else
                    return 0;
            }

            return 0;
        }
        public double GetDoubleProperty(int objectId) => GetIntegerProperty(objectId);
    }
}
