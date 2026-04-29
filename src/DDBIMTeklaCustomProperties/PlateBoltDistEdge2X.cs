using System;
using System.ComponentModel.Composition;
using System.Globalization;
using Tekla.Structures.CustomPropertyPlugin;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_PLATE_BOLT_DIST_EDGE_2_X")]
    [ExportMetadata("Description", @"
This property returns maximum bolt distance X in plate local coordinate. For simple plates it can be distance to the edge. 
Only for plates. 

Originally created for model checking. 
")]
    public class PlateBoltDistEdge2X : ICustomPropertyPlugin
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

                var maxX_bolt = GetMaxX(boltArray, matrixToLocal);
                var maxX_plate = GetMaxX(plate, matrixToLocal);

                edge = Math.Round(Math.Abs(maxX_plate - maxX_bolt), 2);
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

        private double GetMaxX(Part plate, Matrix matrixToLocal)
        {
            var maxX = -10000.0;

            var solid = plate.GetSolid();
            var edges = solid.GetEdgeEnumerator();

            while (edges.MoveNext())
            {
                var edge = edges.Current as Tekla.Structures.Solid.Edge;
                var point = edge.StartPoint;
                var pointLocal = matrixToLocal.Transform(point);
                maxX = Math.Max(maxX, pointLocal.X);
            }

            return maxX;
        }

        private double GetMaxX(BoltArray boltArray, Matrix matrixToLocal)
        {
            var maxX = -10000.0;
            foreach (Point point in boltArray.BoltPositions)
            {
                var pointLocal = matrixToLocal.Transform(point);
                maxX = Math.Max(maxX, pointLocal.X);
            }

            return maxX;
        }
    }
}
