using System.ComponentModel.Composition;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DDBIM_CUSTOM_PROPERTIES_ARE_INSTALLED")]
    [ExportMetadata("Description", @"
Returns 1 if this custom properties are installed
")]
    public class IsInstalled : ICustomPropertyPlugin
    {
        public string GetStringProperty(int objectId)
        {
            return "1";
        }

        public int GetIntegerProperty(int objectId) => 1;
        public double GetDoubleProperty(int objectId) => 1.0;
    }
}
