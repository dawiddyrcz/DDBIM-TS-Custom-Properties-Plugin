using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_CONNECTION_CODE")]
    [ExportMetadata("Description", @"
If this part is in connection (or detail) then this property return connection code. 

Originally created for ifc export. 
")]
    public class ConnectionCode : ICustomPropertyPlugin
    {
        private static Model model = new Model();

        public int GetIntegerProperty(int objectId) => -1;

        public string GetStringProperty(int objectId) => GetConnectionCode(objectId);

        public double GetDoubleProperty(int objectId) => -1.0;
        
        internal static string GetConnectionCode(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            
            if (modelObject is Part part)
            {
                var fatherComponent = part.GetFatherComponent();

                if (fatherComponent is Connection connection)
                {
                    return connection.Code;
                }

                if (fatherComponent is Detail detail)
                {
                    return detail.Code;
                }

            }
            else if (modelObject is Assembly assembly)
            {
                return "Assembly";
            }

            return string.Empty;
        }
    }
}
