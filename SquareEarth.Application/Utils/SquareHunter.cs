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
        public static DTOSquareList HuntOnList(DTOListOfPoints dto, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var lookup = new Dictionary<(long X, long Y), DTOPoint>(dto.Points.Count);
            foreach (var point in dto.Points)
                lookup.TryAdd(((long)point.X, (long)point.Y), point);
             
            var points = lookup.OrderBy(p => p.Key.X).ThenBy(p => p.Key.Y).ToArray();
            var squares = new List<DTOSquare>();

            for (int i = 0; i < points.Length; i++)
            {
                ct.ThrowIfCancellationRequested();
                var (a, pointA) = points[i];

                for (int j = i + 1; j < points.Length; j++)
                {
                    var (b, pointB) = points[j];
                    long dx = b.X - a.X;
                    long dy = b.Y - a.Y;
                     
                    if (dy > 0) continue;
                     
                    if (!lookup.TryGetValue((a.X - dy, a.Y + dx), out var pointD)) continue;
                    if (!lookup.TryGetValue((b.X - dy, b.Y + dx), out var pointC)) continue;

                    squares.Add(new DTOSquare { Point1 = pointA, Point2 = pointB, Point3 = pointC, Point4 = pointD });
                }
            }

            return new DTOSquareList { ListId = dto.Id, TotalSquares = squares.Count, Square = squares };
        }
    }
}
