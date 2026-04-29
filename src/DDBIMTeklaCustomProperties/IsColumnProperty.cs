using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Geometry3d;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_IS_COLUMN")]
    [ExportMetadata("Description", @"
This property checks if part is column (vertical beam)

1 -> true
0 -> false
")]
    public class IsColumnProperty : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();
        private const double MAX_ANGLE = 5.0 * Math.PI / 180.0;

        public int GetIntegerProperty(int objectId)
        {
            if (CheckIfIsColumn(objectId))
                return 1;

            return 0;
        }

        public string GetStringProperty(int objectId)
        {
            if (CheckIfIsColumn(objectId))
                return "1";

            return "0";
        }

        public double GetDoubleProperty(int objectId)
        {
            if (CheckIfIsColumn(objectId))
                return 1.0;

            return 0.0;
        }


        private bool CheckIfIsColumn(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            return CheckIfIsColumn(modelObject);
        }

        private bool CheckIfIsColumn(ModelObject modelObject)
        {
            if (modelObject is Part part)
            {
                var assembly = part.GetAssembly();
                if (assembly != null)
                {
                    var mainPart = assembly.GetMainPart();
                    if (mainPart != null)
                        return IsColumn(mainPart as Part);
                }
            }
            else if (modelObject is Assembly assembly)
            {
                var mainPart = assembly.GetMainPart();
                if (mainPart != null)
                    return IsColumn(mainPart as Part);
            }

            return false;
        }

        private bool IsColumn(Part part)
        {
            Vector vectorXGlobal = GetGlobalVectorX(part);

            if (IsVertical(vectorXGlobal))
                return true;

            return false;
        }

        private Vector GetGlobalVectorX(Part part)
        {
            //There is no easy way to transform vector between coordinate systems so we transform two points

            var matrix = model.GetWorkPlaneHandler().GetCurrentTransformationPlane().TransformationMatrixToGlobal;

            var originLocal = part.GetCoordinateSystem().Origin;
            var originGlobal = matrix.Transform(originLocal);

            var vectorXPointLocal = originLocal + part.GetCoordinateSystem().AxisX;
            var vectorXPointGlobal = matrix.Transform(vectorXPointLocal);

            var vectorXGlobal = new Vector(vectorXPointGlobal - originGlobal);
            return vectorXGlobal.GetNormal();
        }

        private bool IsVertical(Vector vector)
        {
            return vector.GetAngleBetween(globalVectorZ) < MAX_ANGLE;
        }

        Vector globalVectorZ = new Vector(0, 0, 1);
    }
}
