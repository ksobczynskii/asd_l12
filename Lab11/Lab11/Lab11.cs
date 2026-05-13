using System;
using System.Collections.Generic;
using System.Linq;

namespace ASD
{
    public class Lab11 : System.MarshalByRefObject
    {
        public struct Point
        {
            public double x;
            public double y;
            public Point(double px,double py){x=px;y=py;}
            
            

            public static Point operator +(Point p1, Point p2)
            {
                return new Point(p1.x + p2.x, p1.y + p2.y);
            }
            public static Point operator -(Point p1, Point p2)
            {
                return new Point(p1.x - p2.x, p1.y - p2.y);
            }
            
            public static bool operator ==(Point p1, Point p2)
            {
                return p1.x == p2.x && p1.y == p2.y;
            }
            public static bool operator !=(Point p1, Point p2)
            {
                return !(p1 == p2);
            }

            public double Length(Point o)
            {
                return (x - o.x) * (x - o.x) + (y - o.y) * (y - o.y);
            }

            public (double, double) Unpack()
            {
                return (x, y);
            }
            
        }
        
        public double VectorProduct(Point p1, Point p2)
        {
            return p1.x * p2.y - p2.x * p1.y;
        }

        public bool IsLeftTurn(Point p1, Point p2, Point p3)
        {
            return VectorProduct(p2-p1, p3-p1) > 0;
        }

        public bool IsRightTurn(Point p1, Point p2, Point p3)
        {
            return VectorProduct(p2-p1, p3-p1) < 0;
        }

        // iloczyn wektorowy
        // private int Cross((double, double) o, (double, double) a, (double, double) b)
        // {
        //     double value = (a.Item1 - o.Item1) * (b.Item2 - o.Item2) - (a.Item2 - o.Item2) * (b.Item1 - o.Item1);
        //     return Math.Abs(value) < 1e-10 ? 0 : value < 0 ? -1 : 1;
        // }
        //
        // private bool IsShorter((double, double) o, (double, double) a, (double, double) b)
        // {
        //     double dist_a = (o.Item1 - a.Item1)* (o.Item1 - a.Item1) + (o.Item2 - a.Item2)*(o.Item2 - a.Item2);
        //     double dist_b = (o.Item1 - b.Item1)* (o.Item1 - b.Item1) + (o.Item2 - b.Item2)*(o.Item2 - b.Item2);
        //     return dist_a < dist_b;
        // }

        // Etap 1
        // po prostu otoczka wypukła
        public (double, double)[] ConvexHull((double, double)[] points)
        {
            Point[] points_conv =  new Point[points.Length];
            int n = points.Length;
            if (n == 1)
            {
                var toRet = new (double, double)[1];
                toRet[0] = points[0];
                return toRet;
            } 
            var temp1 = points.OrderBy(p => p.Item2).ThenBy(p => p.Item1).ToList();
            List<Point> newPoints = new List<Point>();
            foreach (var tup in temp1)
            {
                newPoints.Add(new Point(tup.Item1, tup.Item2));
            }
            List<Point> temp = new List<Point>();
            Point p0 = newPoints[0];
            for (int i = 1; i < newPoints.Count; i++)
            {
                temp.Add(newPoints[i]);
            }

            var xd = PointComparator(new Point(1, 1), new Point(0, 1));
            var xd2 = PointComparator(new Point(1, 1), new Point(2, 2));
            temp.Sort(PointComparator);
            int x = 0;
            while (x < temp.Count-1)
            {
                if (VectorProduct(temp[x] - p0, temp[x + 1] - p0) == 0)
                {
                    temp.RemoveAt(x+1);
                }
                else
                {
                    x++;
                }
            }
            
            
            List<Point> permutations = temp.Prepend(p0).ToList();


            int PointComparator(Point p1, Point p2)
            {
                var x = IsLeftTurn(p0, p1, p2);
                if (x)
                    return -1;
                else if (VectorProduct(p1-p0, p2-p0) == 0)
                {
                    if (p1.Length(p0) > p2.Length(p0))
                    {
                        return -1;
                    }
                }
                return 1;
            }
            
            
            // for (int i = 1; i < n; i++) // TODO better sort
            // {
            //     for (int j = i+1; j < n; j++)
            //     {
            //         var res = Cross(permutations[0], permutations[i], permutations[j]);
            //         if (res < 0 )
            //         {
            //             (permutations[i], permutations[j]) = (permutations[j], permutations[i]);
            //         }
            //         else if (res == 0 && IsShorter(permutations[0], permutations[j], permutations[i]))
            //         {
            //             (permutations[i], permutations[j]) = (permutations[j], permutations[i]);
            //         }
            //     }
            // }
            
            Stack<Point> s = new Stack<Point>();
            s.Push(permutations[0]);
            s.Push(permutations[1]);

            for (int k = 2; k < permutations.Count; k++)
            {
                while (s.Count >= 2)
                {
                    var p_top = s.Pop();
                    var p_belowTop = s.Peek();
                    var lt = IsLeftTurn(p_belowTop, p_top, permutations[k]);
                    if (lt)
                    {
                        s.Push(p_top);
                        break;
                    }
                    // else if (cp == 0 || Math.Abs(p_top.Item1) < Math.Abs(permutations[k].Item1))
                    // {
                    //     s.Push(p_top);
                    //     break;
                    // }
                }
                s.Push(permutations[k]);
            }

            List<(double, double)> hull = new List<(double, double)>();

            while (s.Count > 0)
            {
                hull.Add(s.Pop().Unpack());
            }
            
            return hull.ToArray().Reverse().ToArray();
        }


        private List<Point> GetUpHull(List<Point> points)
        {
            int x = 0;
            while (x < points.Count-1)
            {
                if (points[x] == points[x+1])
                {
                    points.RemoveAt(x);
                }
                else
                {
                    x++;
                }
            }
            
            Stack<Point> s = new Stack<Point>();
            s.Push(points[0]);
            s.Push(points[1]);

            for (int k = 2; k < points.Count; k++)
            {
                while (s.Count >= 2)
                {
                    var p_top = s.Pop();
                    var p_belowTop = s.Peek();
                    var rt = IsRightTurn(p_belowTop, p_top, points[k]);
                    if (rt)
                    {
                        s.Push(p_top);
                        break;
                    }
                }
                s.Push(points[k]);
            }

            var tmp = new List<Point>();
            foreach (var point in s.Reverse())
            {
                tmp.Add(point);
            }

            return tmp;
        }
        
        private List<Point> GetDownHull(List<Point> points)
        {
            int x = 0;
            while (x < points.Count-1)
            {
                if (points[x] == points[x+1])
                {
                    points.RemoveAt(x);
                }
                else
                {
                    x++;
                }
            }
            
            Stack<Point> s = new Stack<Point>();
            s.Push(points[0]);
            s.Push(points[1]);

            for (int k = 2; k < points.Count; k++)
            {
                while (s.Count >= 2)
                {
                    var p_top = s.Pop();
                    var p_belowTop = s.Peek();
                    var lt = IsLeftTurn(p_belowTop, p_top, points[k]);
                    if (lt)
                    {
                        s.Push(p_top);
                        break;
                    }
                }
                s.Push(points[k]);
            }

            var tmp = new List<Point>();
            foreach (var point in s.Reverse())
            {
                tmp.Add(point);
            }

            return tmp;
        }

        // Etap 2
        // oblicza otoczkę dwóch wielokątów wypukłych
        public (double, double)[] ConvexHullOfTwo((double, double)[] poly1, (double, double)[] poly2)
        {
            (var up1,var down1) = ConvertHullIntoTwo(poly1);
            (var up2,var down2) = ConvertHullIntoTwo(poly2);

            var upBoth = Combine(up1, up2);
            var downBoth = Combine(down1, down2);
            
            var hullUp = GetUpHull(upBoth);
            var hullDown = GetDownHull(downBoth);

            List<(double, double)> combined = new List<(double, double)>();

            foreach (var point in hullDown)
            {
                combined.Add(point.Unpack());
            }

            for (int i = hullUp.Count-2; i > 0; i--)
            {
                combined.Add(hullUp[i].Unpack());
            }

            
            return combined.ToArray();


            (List<Point>, List<Point>) ConvertHullIntoTwo((double, double)[] poly)
            {
                List<Point> up = new List<Point>();
                List<Point> down = new List<Point>();
                
                int n = poly.Length;

                Point pRight = new Point(poly[0].Item1, poly[0].Item2);
                Point pLeft = new Point(poly[0].Item1, poly[0].Item2);

                int idxLeft= 0;
                int idxRight = 0;

                for (int i = 1; i < poly.Length; i++)
                {
                    if (poly[i].Item1 < pLeft.x ||
                        (poly[i].Item1 == pLeft.x && poly[i].Item2 < pLeft.y))
                    {
                        pLeft = new Point(poly[i].Item1, poly[i].Item2);
                        idxLeft = i;
                    }
                    if (poly[i].Item1 > pRight.x ||
                        (poly[i].Item1 == pRight.x && poly[i].Item2 > pRight.y))
                    {
                        pRight = new Point(poly[i].Item1, poly[i].Item2);
                        idxRight = i;
                    }
                }

                int x = idxLeft;

                while (x != idxRight)
                {
                    down.Add(new Point(poly[x].Item1, poly[x].Item2));
                    x = (x + 1) % n;
                }
                
                down.Add(new Point(poly[idxRight].Item1, poly[idxRight].Item2));

                
                x = idxRight;

                while (x != idxLeft)
                {
                    up.Add(new Point(poly[x].Item1, poly[x].Item2));
                    x = (x + 1) % n;
                }
                
                up.Add(new  Point(poly[idxLeft].Item1, poly[idxLeft].Item2));
                up.Reverse();
                
                return (up, down);
            }

            List<Point> Combine(List<Point> p1, List<Point> p2)
            {
                List<Point> toRet = new List<Point>();
                int i = 0, j = 0;
                while (i < p1.Count && j < p2.Count)
                {
                    if (p1[i].x < p2[j].x|| 
                        (p1[i].x == p2[j].x && p1[i].y <= p2[j].y))
                    {
                        toRet.Add(p1[i]);
                        i++;
                    }
                    else
                    {
                        toRet.Add(p2[j]);
                        j++;
                    }
                }
                while (i < p1.Count)
                    toRet.Add(p1[i++]);
                while (j < p2.Count)
                    toRet.Add(p2[j++]);
                return toRet;
            }
            
            
            return null;
        }
        
    }
    
    
    
    
    
}
