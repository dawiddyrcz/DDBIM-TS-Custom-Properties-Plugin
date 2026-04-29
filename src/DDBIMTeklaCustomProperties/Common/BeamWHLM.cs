using System;
using System.Collections;
using System.Linq;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;
using tsm = Tekla.Structures.Model;


namespace DDBIMCustomProperties.Common
{
    public class BeamWHLM
    {
        public string ProfileType { get; set; } = "";
        public double BeamHeight { get; set; }
        public double BeamWidth { get; set; }
        public double BeamLength { get; set; }
        public double FlangeThickness { get; set; }
        public double WebThickness { get; set; }
        public double Radius { get; set; }
        public double FlangeSlope { get; set; }
        public Matrix MatrixToLocal { get; set; }
        public Matrix MatrixToGlobal { get; set; }
        public CoordinateSystem CoordinateSystem { get; set; }
        public GeometricPlane VerticalPlane { get; set; }
        public GeometricPlane WebPlane { get; set; }

        private readonly Solid solid;

        public BeamWHLM(tsm.Beam beam)
        {
            this.CoordinateSystem = beam.GetCoordinateSystem();
            this.MatrixToLocal = new tsm.TransformationPlane(CoordinateSystem).TransformationMatrixToLocal;
            var profileType = "";
            var beamHeight = 0.0;
            var beamWidth = 0.0;
            var beamLength = 0.0;
            var flangeThickness = 0.0;
            var webThickness = 0.0;
            var radius = 0.0;
            var flangeSlope = 0.0;
            beam.GetReportProperty("PROFILE_TYPE", ref profileType);
            beam.GetReportProperty("WIDTH", ref beamWidth);
            beam.GetReportProperty("HEIGHT", ref beamHeight);
            beam.GetReportProperty("LENGTH", ref beamLength);
            beam.GetReportProperty("PROFILE.FLANGE_THICKNESS", ref flangeThickness);
            beam.GetReportProperty("PROFILE.ROUNDING_RADIUS_1", ref radius);
            beam.GetReportProperty("PROFILE.WEB_THICKNESS", ref webThickness);
            beam.GetReportProperty("PROFILE.FLANGE_SLOPE_RATIO", ref flangeSlope);

            this.ProfileType = profileType;
            this.BeamWidth = beamWidth;
            this.BeamHeight = beamHeight;
            this.BeamLength = beamLength;
            this.FlangeThickness = flangeThickness;
            this.Radius = radius;
            this.WebThickness = webThickness;
            this.FlangeSlope = flangeSlope;

            var model = new tsm.Model();
            this.MatrixToGlobal = model.GetWorkPlaneHandler().GetCurrentTransformationPlane().TransformationMatrixToGlobal;

            var vz = CoordinateSystem.AxisX.GetNormal().Cross(CoordinateSystem.AxisY.GetNormal());
            this.VerticalPlane = new GeometricPlane(CoordinateSystem.Origin, vz);
            var webPoint = new Point(CoordinateSystem.Origin);

            if (ProfileType.Equals("U", StringComparison.InvariantCulture))
            {
                var dz = 0.5 * BeamWidth - 0.5 * WebThickness;
                webPoint = webPoint - dz * vz;
            }

            this.WebPlane = new GeometricPlane(webPoint, vz);
            this.solid = beam.GetSolid(Solid.SolidCreationTypeEnum.RAW);
        }

        public bool IsInside(Point point, double tolerance)
        {
            var pointInLocal = MatrixToLocal.Transform(MatrixToGlobal.Transform(point));

            var h = BeamHeight - tolerance;

            if (pointInLocal.Y < 0.50 * h && pointInLocal.Y > -0.50 * h &&
                pointInLocal.Z < 0.51 * BeamWidth && pointInLocal.Z > -0.51 * BeamWidth// &&
               /* pointInLocal.X < beamLength && pointInLocal.X > 0.0*/)
            {
                return true;
            }
            else
                return false;
        }

        public double DistanceToFlange(Point point)
        {
            var dist = DistanceToCenter(point);
            return dist - 0.5 * FlangeThickness;
        }

        public double DistanceToUpperFlange(Point point)
        {
            var vy = CoordinateSystem.AxisY.GetNormal();
            var plane = new GeometricPlane(CoordinateSystem.Origin + vy * (0.5 * BeamHeight - 1.0 * FlangeThickness), vy);
            var projectedPoint = Projection.PointToPlane(point, plane);
            var vectorToPoint = new Vector(projectedPoint - point).GetNormal();
            var direction = Math.Round(vectorToPoint.Dot(vy));

            var distanceToFlange = direction * Distance.PointToPlane(point, plane);

            if (this.FlangeSlope > 0.01)
            {
                var line = new LineSegment(point - 10000.0 * vy, point + 10000.0 * vy);
                var intersections = solid.Intersect(line);

                if (intersections != null)
                {
                    var intersectionPoints = intersections.Cast<Point>().ToList();
                    var centerPlane = new GeometricPlane(CoordinateSystem.Origin, vy);

                    var pointOnFlage = intersectionPoints.FirstOrDefault(p =>
                    {
                        var dist = Distance.PointToPlane(p, centerPlane);
                        if (dist < (0.5 * BeamHeight - 2.0))
                        {
                            var prjPoint = Projection.PointToPlane(p, centerPlane);
                            var v = new Vector(p - prjPoint).GetNormal();

                            return v.Dot(vy) > 0;
                        }
                        return false;
                    });

                    if (pointOnFlage != null)
                    {
                        distanceToFlange = Distance.PointToPoint(pointOnFlage, point);
                        var v2 = new Vector(pointOnFlage - point).GetNormal();
                        var direction2 = Math.Round(v2.Dot(vy));
                        distanceToFlange = direction2 * distanceToFlange;
                    }
                }

            }

            return distanceToFlange;
        }

        private Point GetClosestPoint(ArrayList intersections, Point point)
        {
            var closestDistance = 100000000.0;
            Point output = null;

            foreach (var item in intersections)
            {
                if (item is Point intersectionPoint)
                {
                    var distance = Distance.PointToPoint(intersectionPoint, point);

                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        output = new Point(intersectionPoint);
                    }
                }
            }

            return output;
        }

        public double DistanceToLowerFlange(Point point)
        {
            var vy = CoordinateSystem.AxisY.GetNormal();
            vy = -1.0 * vy;

            var plane = new GeometricPlane(CoordinateSystem.Origin + vy * (0.5 * BeamHeight - 1.0 * FlangeThickness), vy);
            var projectedPoint = Projection.PointToPlane(point, plane);
            var vectorToPoint = new Vector(projectedPoint - point).GetNormal();
            var direction = Math.Round(vectorToPoint.Dot(vy));

            var distanceToFlange = direction * Distance.PointToPlane(point, plane);

            if (this.FlangeSlope > 0.01)
            {
                var line = new LineSegment(point - 10000.0 * vy, point + 10000.0 * vy);
                var intersections = solid.Intersect(line);

                if (intersections != null)
                {
                    var intersectionPoints = intersections.Cast<Point>().ToList();
                    var centerPlane = new GeometricPlane(CoordinateSystem.Origin, vy);

                    var pointOnFlage = intersectionPoints.FirstOrDefault(p =>
                    {
                        var dist = Distance.PointToPlane(p, centerPlane);
                        if (dist < (0.5 * BeamHeight - 2.0))
                        {
                            var prjPoint = Projection.PointToPlane(p, centerPlane);
                            var v = new Vector(p - prjPoint).GetNormal();

                            return v.Dot(vy) > 0;
                        }
                        return false;
                    });

                    if (pointOnFlage != null)
                    {
                        distanceToFlange = Distance.PointToPoint(pointOnFlage, point);
                        var v2 = new Vector(pointOnFlage - point).GetNormal();
                        var direction2 = Math.Round(v2.Dot(vy));
                        distanceToFlange = direction2 * distanceToFlange;
                    }
                }

            }

            return distanceToFlange;
        }

        public double DistanceToCenter(Point point)
        {
            var dist = Distance.PointToPlane(point, VerticalPlane);
            return dist;
        }

        public double DistanceToWeb(Point point)
        {
            var dist = Distance.PointToPlane(point, WebPlane);
            return dist;
        }

        public bool TryToGetVectorToWeb(Point point, out Vector vector)
        {
            var dist = Distance.PointToPlane(point, WebPlane);

            vector = null;
            if (dist < 0.1)
                return false;

            var projectedPoint = Projection.PointToPlane(point, WebPlane);
            vector = new Vector(projectedPoint - point).GetNormal();
            return true;
        }
    }
}
