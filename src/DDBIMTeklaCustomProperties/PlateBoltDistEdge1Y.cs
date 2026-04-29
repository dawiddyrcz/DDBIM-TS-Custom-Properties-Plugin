using System;
using System.ComponentModel.Composition;
using System.Globalization;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_PLATE_BOLT_DIST_EDGE_1_Y")]
    [ExportMetadata("Description", @"
This property returns minimum bolt distance Y in plate local coordinate. For simple plates it can be distance to the edge. 
Only for plates. 

Originally created for model checking. 
")]
    public class PlateBoltDistEdge1Y : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public double GetDoubleProperty(int objectId)
        {
            var edge = -1.0;

            var plate = model.SelectModelObject(new Tekla.Structures.Identifier(objectId)) as Part;
            if (plate is null)
                return edge;

            var profileType = "";
            plate.GetReportProperty("PROFILE_TYPE", ref profileType);
            if (profileType.Equals("B", StringComparison.InvariantCulture) == false)
                return edge;

            var connectedBolts = plate.GetBolts();
            if (connectedBolts.GetSize() == 0)
                return edge;

            while (connectedBolts.MoveNext())
            {
                var boltArray = connectedBolts.Current as BoltArray;
                if (boltArray is null)
                    continue;

                if (boltArray.Bolt == false)
                    continue;

                var cs = boltArray.GetCoordinateSystem();
                var matrixToLocal = MatrixFactory.ToCoordinateSystem(cs);

                var minY_bolt = GetMinY(boltArray, matrixToLocal);
                var minY_plate = GetMinY(plate, matrixToLocal);

                edge = Math.Round(Math.Abs(minY_plate - minY_bolt), 2);
                break;
            }

            return edge;
        }

        public int GetIntegerProperty(int objectId)
        {
            return -1;
        }

        public string GetStringProperty(int objectId)
        {
            return GetDoubleProperty(objectId).ToString(CultureInfo.InvariantCulture);
        }

        private double GetMinY(Part plate, Matrix matrixToLocal)
        {
            var minY = 10000.0;

            var solid = plate.GetSolid();
            var edges = solid.GetEdgeEnumerator();

            while (edges.MoveNext())
            {
                var edge = edges.Current as Tekla.Structures.Solid.Edge;
                var point = edge.StartPoint;
                var pointLocal = matrixToLocal.Transform(point);
                minY = Math.Min(minY, pointLocal.Y);
            }

            return minY;
        }

        private double GetMinY(BoltArray boltArray, Matrix matrixToLocal)
        {
            var minY = 10000.0;
            foreach (Point point in boltArray.BoltPositions)
            {
                var pointLocal = matrixToLocal.Transform(point);
                minY = Math.Min(minY, pointLocal.Y);
            }

            return minY;
        }
    }
}
