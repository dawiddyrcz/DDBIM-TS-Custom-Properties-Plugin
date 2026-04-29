using System;
using System.Collections.Generic;
using System.Linq;
using Tekla.Structures.Geometry3d;
using tsm = Tekla.Structures.Model;


namespace DDBIMCustomProperties.Common
{

    public class IsStiffenerAlgorythm
    {
        public IsStiffenerAlgorythm()
        {

        }

        public bool IsStiffener(tsm.Part part, double isInsideTolerance = 1.0)
        {
            if (part is tsm.ContourPlate contourPlate)
            {
                var welds = GetWelds(part);
                if (!TryToGetConnectedBeam(part, welds, out tsm.Beam beam))
                    return false;

                var beamData = new BeamWHLM(beam);

                var cs = contourPlate.GetCoordinateSystem();
                var vz = cs.AxisX.GetNormal().Cross(cs.AxisY.GetNormal()).GetNormal();
                if (Parallel.VectorToVector(vz, beamData.CoordinateSystem.AxisX, 45.0 * Math.PI / 180.0) == false)
                    return false;

                foreach (Point point in contourPlate.Contour.ContourPoints)
                {
                    if (!beamData.IsInside(point, isInsideTolerance))
                        return false;
                }

                return true;
            }
            else if (IsPlate(part) && part is tsm.Beam beamPlate)
            {
                var welds = GetWelds(part);
                if (!TryToGetConnectedBeam(part, welds, out tsm.Beam beam))
                    return false;

                var beamData = new BeamWHLM(beam);

                var cs = beamPlate.GetCoordinateSystem();
                var vz = cs.AxisX.GetNormal().Cross(cs.AxisY.GetNormal()).GetNormal();
                if (Parallel.VectorToVector(vz, beamData.CoordinateSystem.AxisX, 45.0 * Math.PI / 180.0) == false)
                    return false;

                var solid = beamPlate.GetSolid();
                var edgeEnumerator = solid.GetEdgeEnumerator();

                while (edgeEnumerator.MoveNext())
                {
                    var edge = edgeEnumerator.Current as Tekla.Structures.Solid.Edge;
                    if (!beamData.IsInside(edge.StartPoint, isInsideTolerance))
                        return false;
                    if (!beamData.IsInside(edge.EndPoint, isInsideTolerance))
                        return false;
                }

                return true;
            }

            return false;
        }

        public List<tsm.BaseWeld> GetWelds(tsm.Part part)
        {
            var output = new List<tsm.BaseWeld>();

            var weldsEnumerator = part.GetWelds();
            while (weldsEnumerator.MoveNext())
            {
                var weld = weldsEnumerator.Current as tsm.BaseWeld;
                if (weld is null)
                    continue;

                output.Add(weld);
            }

            return output;
        }

        public bool TryToGetConnectedBeam(tsm.Part part, List<tsm.BaseWeld> welds, out tsm.Beam outputBeam)
        {
            var dictionary = new Dictionary<Guid, tsm.Beam>();
            outputBeam = null;

            foreach (var weld in welds)
            {
                var profileType = "";

                if (weld.MainObject is tsm.Beam mainBeam)
                {
                    var id = mainBeam.Identifier.GUID;
                    if (dictionary.ContainsKey(id) == false)
                    {
                        mainBeam.GetReportProperty("PROFILE_TYPE", ref profileType);

                        if (profileType.Equals("B", StringComparison.InvariantCulture) == false)
                            dictionary.Add(id, mainBeam);
                    }
                }

                if (weld.SecondaryObject is tsm.Beam secBeam)
                {
                    var id = secBeam.Identifier.GUID;

                    if (dictionary.ContainsKey(id) == false)
                    {
                        secBeam.GetReportProperty("PROFILE_TYPE", ref profileType);

                        if (profileType.Equals("B", StringComparison.InvariantCulture) == false)
                            dictionary.Add(id, secBeam);
                    }
                }
            }

            var beams = dictionary.Values.ToList();

            if (beams.Count == 0)
                return false;

            if (beams.Count == 1)
            {
                outputBeam = beams.First();
                return true;
            }

            var weights = new Dictionary<Guid, double>();

            foreach (var beam in beams)
            {
                double weight = 0.0;
                beam.GetReportProperty("WEIGHT", ref weight);
                weights.Add(beam.Identifier.GUID, weight);
            }

            beams.Sort((x, y) =>
            {
                var w1 = weights[x.Identifier.GUID];
                var w2 = weights[y.Identifier.GUID];
                return w2.CompareTo(w1);
            });

            outputBeam = beams.FirstOrDefault();
            return outputBeam != null;
        }

        public bool IsPlate(tsm.Part part)
        {
            string profileType = "";
            part.GetReportProperty("PROFILE_TYPE", ref profileType);

            return profileType.Equals("B", StringComparison.InvariantCulture);
        }
    }
}
