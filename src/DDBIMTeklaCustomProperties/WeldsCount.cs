using System.ComponentModel.Composition;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_WELDS_COUNT")]
    [ExportMetadata("Description", @"
Returns the number of welds connected to the part. 

Originally created for model checking. 
")]
    public class WeldsCount : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();
        public string GetStringProperty(int objectId) => GetIntegerProperty(objectId).ToString();
        public int GetIntegerProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));

            if (modelObject is Part part)
            {
                return part.GetWelds().GetSize();
            }

            return 0;
        }
        public double GetDoubleProperty(int objectId) => GetIntegerProperty(objectId);
    }
}
