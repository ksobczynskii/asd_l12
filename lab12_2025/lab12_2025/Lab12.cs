using System;
using System.Collections.Generic;
using System.Linq;

namespace ASD
{
    [Serializable]
    public struct Point
    {
        public double x;
        public double y;

        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public static bool operator ==(Point p1, Point p2) { return p1.x == p2.x && p1.y == p2.y; }

        public static bool operator !=(Point p1, Point p2) { return !(p1 == p2); }

        public override string ToString()
        {
            return string.Format("({0},{1})", x, y);
        }
        public static double Distance(Point p1, Point p2)
        {
            double dx, dy;
            dx = p1.x - p2.x;
            dy = p1.y - p2.y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

    }

    public class Lab12 : MarshalByRefObject
    {

        private class ByY : IComparer<Point>
        {
            public int Compare(Point p1, Point p2)
            {
                int res = p1.y.CompareTo(p2.y);
                return res == 0 ? p1.x.CompareTo(p2.x) : res;
            }
        }
        


        /// <summary>
        /// Metoda zwraca dwa najbliższe punkty w dwuwymiarowej przestrzeni Euklidesowej
        /// </summary>
        /// <param name="points">Chmura punktów</param>
        /// <param name="minDistance">Odległość pomiędzy najbliższymi punktami</param>
        /// <returns>Para najbliższych punktów. Kolejność nie ma znaczenia</returns>
        /// <remarks>
        /// 1) Algorytm powinien mieć złożoność O(n^2), gdzie n to liczba punktów w chmurze
        /// </remarks>
        public Tuple<Point, Point> FindClosestPointsBrute(List<Point> points, out double minDistance)
        {
            // return FindClosestPoints(points, out minDistance);
            if (points.Count == 0 || points.Count == 1)
            {
                minDistance = double.MaxValue;
                return new Tuple<Point, Point>(points[0], points[0]);
            }
            
            var p1 = points[0];
            var p2 = points[1];
            var dist = Point.Distance(p1, p2);

            for (int i = 0; i < points.Count; i++)
            {
                for (int j = i+1; j < points.Count; j++)
                {
                    if (Point.Distance(points[i], points[j]) < dist)
                    {
                        dist = Point.Distance(points[i], points[j]);
                        p1 = points[i];
                        p2 = points[j];
                    }
                }
            }

            minDistance = dist;
            return new Tuple<Point, Point>(p1, p2);
        }


        private int XSorter(Point p1, Point p2)
        {
            if (p1.x < p2.x)
                return -1;
            if (p1.x > p2.x)
                return 1;
            return 0;
        }
        

        /// <summary>
        /// Metoda zwraca dwa najbliższe punkty w dwuwymiarowej przestrzeni Euklidesowej
        /// </summary>
        /// <param name="points">Chmura punktów</param>
        /// <param name="minDistance">Odległość pomiędzy najbliższymi punktami</param>
        /// <returns>Para najbliższych punktów. Kolejność nie ma znaczenia</returns>
        /// <remarks>
        /// 1) Algorytm powinien mieć złożoność n*logn, gdzie n to liczba punktów w chmurze
        /// </remarks>
        public Tuple<Point, Point> FindClosestPoints(List<Point> points, out double minDistance)
        {
            
            // Chyba sa juz posortowane
            var newPoints = points;
            newPoints.Sort(XSorter);

            // if (newPoints.Count == 0)
            // {
            //     minDistance = double.MaxValue;
            //     return new Tuple<Point, Point>(points[0], points[0]);
            // }
            
            var p1 = newPoints[0];
            var p2 = newPoints[1];
            var dist = Point.Distance(p1, p2);

            SortedSet<Point> sSet = new SortedSet<Point>(new ByY());
            // sSet.Add(p1);
            var earliestIdx = 0;
            foreach (Point p in newPoints)
            {
                if (dist == 0)
                {
                    break;
                }
                
                // sSet.RemoveWhere(point => point.x + dist <= p.x);
                while(points[earliestIdx].x <p.x - dist)
                    sSet.Remove(points[earliestIdx++]);
                var newSet = sSet.GetViewBetween(new Point(0, p.y-dist ),new Point(0, p.y+dist));
                // bool changed = false;
                foreach (var point in newSet)
                {
                    var pd = Point.Distance(p, point);
                    if (pd < dist)
                    {
                        p1 = point;
                        p2 = p;
                        dist = pd;
                        
                        // changed = true;
                        // ale newSet jest rzedu stalego wiec niewiele powinno to dac
                        // newSet.RemoveWhere(p0 => p0.x + dist <= p.x);
                    }
                }

                // if (changed)
                // {
                //     sSet.RemoveWhere(point => point.x + dist <= p.x);
                // }
                sSet.Add(p);
                
            }
            minDistance = dist;
            
            return new Tuple<Point, Point>(p1,p2);
            
        }

    }

}
