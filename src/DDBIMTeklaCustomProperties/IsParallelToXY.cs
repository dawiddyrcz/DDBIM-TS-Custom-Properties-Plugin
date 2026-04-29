using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Geometry3d;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_IS_PARALLEL_TO_XY")]
    [ExportMetadata("Description", @"
This property returns 1 if beam is parallel to XY plane (with max 15 degrees toleration)

1 -> true
0 -> false
")]
    public class IsParallelToXY : ICustomPropertyPlugin
    {
        private Model model = new Model();

        public int GetIntegerProperty(int objectId) => GetIsParallel(objectId);

        public string GetStringProperty(int objectId) => GetIsParallel(objectId).ToString();

        public double GetDoubleProperty(int objectId) => GetIsParallel(objectId);

        private const double MAX_ANGLE = 15 * Math.PI / 180;

        private int GetIsParallel(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));

            if (modelObject is Part part)
            {
                return IsAssemblyParallelToXYPlane(part as Part);
            }
            else if(modelObject is BoltGroup bolt)
            {
                var isParallel1 = IsAssemblyParallelToXYPlane(bolt.PartToBeBolted);
                var isParallel2 = IsAssemblyParallelToXYPlane(bolt.PartToBoltTo);

                if(isParallel1 == 0 || isParallel2 == 0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            }

            return 0;
        }

        private bool IsPlate(Part part)
        {
            string profileType = string.Empty;
            part.GetReportProperty("PROFILE_TYPE", ref profileType);

            return profileType.Equals("B", StringComparison.InvariantCulture);
        }

        private int IsAssemblyParallelToXYPlane(Part part)
        {
            if (IsPlate(part))
            {
                var asssembly = part.GetAssembly();

                if (asssembly != null)
                {
                    var mainPart = asssembly.GetMainPart() as Part;
                    if (mainPart != null)
                    {
                        return IsPartParallelToXYPlane(mainPart);
                    }
                }
            }

            return IsPartParallelToXYPlane(part);
        }

        private int IsPartParallelToXYPlane(Part part)
        {
            Vector vectorXLocal = part.GetCoordinateSystem().AxisX;

            if (Parallel.VectorToPlane(vectorXLocal, globalXYPlane, MAX_ANGLE))
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        GeometricPlane globalXYPlane = new GeometricPlane(new Point(0, 0, 0), new Vector(0, 0, 1));
    }
}
