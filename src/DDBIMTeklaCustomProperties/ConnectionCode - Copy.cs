using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Geometry3d;

namespace DDBimTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_CONNECTION_CODE")]

    public class ConnectionCode : ICustomPropertyPlugin
    {
        private Model model = new Model();

        public int GetIntegerProperty(int objectId) => -1;

        public string GetStringProperty(int objectId) => GetConnectionCode(objectId);

        public double GetDoubleProperty(int objectId) => -1.0;

        private const double MAX_ANGLE = 15 * Math.PI / 180;

        private string GetConnectionCode(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            
            if (modelObject is Part part)
            {
                var fatherComponent = part.GetFatherComponent();

                if (fatherComponent is Connection connection)
                {
                    return connection.Code;
                }
            }

            return string.Empty;
        }
    }
}
