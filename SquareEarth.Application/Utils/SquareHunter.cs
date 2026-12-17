using SquareEarth.Application.Constants;
using SquareEarth.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Application.Utils
{
    public class SquareHunter
    {
        /// <summary>
        /// Identify squares on a list of points, based on - https://stackoverflow.com/questions/41199862/detect-square-in-a-list-of-points?utm_source=chatgpt.com
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static DTOSquareList HuntOnList(
                        DTOListOfPoints dto,
                        double tolerance = 0.000001)
        {
            if (dto == null)
                throw new ArgumentNullException("No list of points was provided");

            if (tolerance <= 0 || double.IsNaN(tolerance) || double.IsInfinity(tolerance))
                throw new ArgumentOutOfRangeException(nameof(tolerance));

            var points = dto.Points;

            var pointLookup = new Dictionary<(long X, long Y), DTOPoint>();

            foreach (var point in points)
            {
                var key = (
                    (long)Math.Round(point.X / tolerance),
                    (long)Math.Round(point.Y / tolerance)
                );

                pointLookup.TryAdd(key, point);
            }

            var uniquePoints = pointLookup.ToList();

            var foundSquares = new HashSet<string>();
            var squares = new List<DTOSquare>();

            for (int i = 0; i < uniquePoints.Count; i++)
            {
                for (int j = i + 1; j < uniquePoints.Count; j++)
                {
                    var a = uniquePoints[i];
                    var b = uniquePoints[j];

                    double dx = b.Value.X - a.Value.X;
                    double dy = b.Value.Y - a.Value.Y;

                    for (int direction = -1; direction <= 1; direction += 2)
                    {
                        double rx = -dy * direction;
                        double ry = dx * direction;

                        var c = (
                            (long)Math.Round((b.Value.X + rx) / tolerance),
                            (long)Math.Round((b.Value.Y + ry) / tolerance)
                        );

                        var d = (
                            (long)Math.Round((a.Value.X + rx) / tolerance),
                            (long)Math.Round((a.Value.Y + ry) / tolerance)
                        );

                        if (!pointLookup.TryGetValue(c, out var pointC))
                            continue;

                        if (!pointLookup.TryGetValue(d, out var pointD))
                            continue;

                        var keys = new[]
                        {
                    a.Key,
                    b.Key,
                    c,
                    d
                }
                        .OrderBy(p => p.Item1)
                        .ThenBy(p => p.Item2);

                        string squareId = string.Join("|", keys);

                        if (!foundSquares.Add(squareId))
                            continue;

                        squares.Add(new DTOSquare
                        {
                            Point1 = a.Value,
                            Point2 = b.Value,
                            Point3 = pointC,
                            Point4 = pointD
                        });
                    }
                }
            }

            return new DTOSquareList
            {
                ListId = dto.Id,
                TotalSquares = squares.Count,
                Square = squares
            };
        }
    }
}
