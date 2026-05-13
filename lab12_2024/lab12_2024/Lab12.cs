using System;
using System.Collections.Generic;

namespace ASD
{
    public class WaterCalculator : MarshalByRefObject
    {

        /*
         * Metoda sprawdza, czy przechodząc p1->p2->p3 skręcamy w lewo 
         * (jeżeli idziemy prosto, zwracany jest fałsz).
         */
        private bool leftTurn(Point p1, Point p2, Point p3)
        {
            Point w1 = new Point(p2.x - p1.x, p2.y - p1.y);
            Point w2 = new Point(p3.x - p2.x, p3.y - p2.y);
            double vectProduct = w1.x * w2.y - w2.x * w1.y;
            return vectProduct > 0;
        }

        private double CrossProduct(Point p1, Point p2)
        {
            return p1.x * p2.y - p2.x * p1.y;
        }

        /*
         * Metoda wyznacza punkt na odcinku p1-p2 o zadanej współrzędnej y.
         * Jeżeli taki punkt nie istnieje (bo cały odcinek jest wyżej lub niżej), zgłaszany jest wyjątek ArgumentException.
         */
        private Point getPointAtY(Point p1, Point p2, double y)
        {
            if (p1.y != p2.y)
            {
                double newX = p1.x + (p2.x - p1.x) * (y - p1.y) / (p2.y - p1.y);
                if ((newX - p1.x) * (newX - p2.x) > 0)
                    throw new ArgumentException("Odcinek p1-p2 nie zawiera punktu o zadanej współrzędnej y!");
                return new Point(p1.x + (p2.x - p1.x) * (y - p1.y) / (p2.y - p1.y), y);
            }
            else
            {
                if (p1.y != y)
                    throw new ArgumentException("Odcinek p1-p2 nie zawiera punktu o zadanej współrzędnej y!");
                return new Point((p1.x + p2.x) / 2, y);
            }
        }


        private List<Point> GetUpHull(Point[] points, int from, int to)
        {
            Stack<Point> stack = new Stack<Point>();
            
            
            stack.Push(points[from]);
            stack.Push(points[from+1]);
            for (int k = from+2; k <= to; k++)
            {
                while (stack.Count >= 2)
                {
                    var top = stack.Pop();
                    var below_top = stack.Peek();
                    var lt = leftTurn(below_top, top, points[k]);
                    if (!lt)
                    {
                        stack.Push(top);
                        break;
                    }
                }
                stack.Push(points[k]);
            }
            
            var upHull = new List<Point>();
            
            foreach (Point p in stack.Reverse())
            {
                upHull.Add(p);
            }
            return upHull;
        }

        private List<Point> GetDepthsZero(List<Point> upHull, Point[] points, int from, int to, double[] depths)
        {
            int idx = 0;
            List<Point> updatedUpHull = new List<Point>(); // trzeba zmienic bo istnieje przypadek ze wierzcholek nie jest w upHull ale wyznacza linie brzegowa
            for (int i = from; i <= to; i++)
            {
                if (points[i].x == upHull[idx].x && points[i].y == upHull[idx].y)
                {
                    depths[i] = 0;
                    idx++;
                    updatedUpHull.Add(points[i]);
                }
                else
                {
                    double posDep = double.Min(upHull[idx].y, upHull[idx-1].y);

                    if (posDep <= points[i].y)
                    {
                        depths[i] = 0;
                        updatedUpHull.Add(points[i]);
                    }
                }
            }
            return updatedUpHull;
        }

        private void ProcessTypeA(int from, int to, Point[] points, double[] depths)
        {
            // int idx = 0;

            if (to-from == 1)
            {
                depths[from] = 0;
                return;
            }
            
            var upHull = GetUpHull(points, from, to);


            List<Point> updatedUpHull = GetDepthsZero(upHull, points, from, to, depths);// trzeba zmienic bo istnieje przypadek ze wierzcholek nie jest w upHull ale wyznacza linie brzegowa
            // for (int i = from; i <= to; i++)
            // {
            //     if (points[i].x == upHull[idx].x && points[i].y == upHull[idx].y)
            //     {
            //         depths[i] = 0;
            //         idx++;
            //         updatedUpHull.Add(points[i]);
            //     }
            //     else
            //     {
            //         double posDep = double.Min(upHull[idx].y, upHull[idx-1].y);
            //
            //         if (posDep <= points[i].y)
            //         {
            //             depths[i] = 0;
            //             updatedUpHull.Add(points[i]);
            //         }
            //     }
            // }

            int idx = 0;
            
            for (int i = from; i <= to; i++)
            {
                if (points[i].x == updatedUpHull[idx].x && points[i].y == updatedUpHull[idx].y)
                {
                    depths[i] = 0;
                    idx++;
                }
                else
                {
                    double posDep = double.Min(updatedUpHull[idx].y, updatedUpHull[idx-1].y);

                    if (posDep > points[i].y)
                        depths[i] = posDep - points[i].y;
                    else
                        depths[i] = 0;
                }
                
                
            }
        }
        
        /// <summary>
        /// Funkcja zwraca tablice t taką, że t[i] jest głębokością, na jakiej znajduje się punkt points[i].
        /// 
        /// Przyjmujemy, że pierwszy punkt z tablicy points jest lewym krańcem, a ostatni - prawym krańcem łańcucha górskiego.
        /// </summary>
        public double[] PointDepths(Point[] points)
        {
            double[] depths = new double[points.Length];
            depths[0] = 0;
            
            // Plan:
            // 1. znajduje gorna otoczke w O(n)
            // 2. dla kazdego punktu spoza otoczki patrze na lewy i prawy z otoczki. Jeżeli jestem ponizej tych dwoch - to moja glebokosc; else - 0
            
            
            // ProcessTypeA(0, points.Length, points, depths);
            //
            // int idx = 0;
            //
            // var upHull = GetUpHull(points);
            //
            //
            //
            // for (int i = 0; i < points.Length; i++)
            // {
            //     if (points[i].x == upHull[idx].x && points[i].y == upHull[idx].y)
            //     {
            //         depths[i] = 0;
            //         idx++;
            //     }
            //     else
            //     {
            //         double posDep = double.Min(upHull[idx].y, upHull[idx-1].y);
            //
            //         if (posDep > points[i].y)
            //             depths[i] = posDep - points[i].y;
            //         else
            //             depths[i] = 0;
            //     }
            //     
            //     
            // }

            double lastX = points[0].x;
            int last_idx = 0;

            bool lastFront = true;
            for (int i = 1; i < points.Length; i++)
            {
                if (points[i].x >= lastX)
                {
                    lastX = points[i].x;
                    lastFront = true;
                    continue;
                }
                else
                {
                    if (lastFront)
                    {
                        ProcessTypeA(last_idx, i-1, points, depths);
                        lastFront = false;
                    }
                    last_idx = i-1;
                    lastX = points[i - 1].x;
                }
            }
            if(last_idx != points.Length-1)
                ProcessTypeA(last_idx, points.Length-1, points, depths);
            
            return depths;
        }

        private double CalculateArea(List<Point> points)
        {
            double area = 0.0;
            Point p0 = points[0];

            for (int i = 1; i < points.Count-1; i++)
            {
                area += CrossProduct(points[i] - p0, points[i + 1] - p0);
            }

            return Math.Abs(area) * 0.5;
        }

        /// <summary>
        /// Funkcja zwraca objętość wody, jaka zatrzyma się w górach.
        /// 
        /// Przyjmujemy, że pierwszy punkt z tablicy points jest lewym krańcem, a ostatni - prawym krańcem łańcucha górskiego.
        /// </summary>
        public double WaterVolume(Point[] points)
        {
            double[] depths = PointDepths(points);

            double area = 0.0;

            bool adding = false;
            List<Point> under = new List<Point>();

            for (int i = 1; i < points.Length; i++)
            {
                if (depths[i] != 0)
                {
                    if (!adding)
                    {
                        under.Add(getPointAtY(points[i - 1], points[i], points[i].y + depths[i]));
                        under.Add(points[i]);
                        adding = true;
                    }
                    else
                    {
                        under.Add(points[i]);
                    }
                }
                else
                {
                    if (adding)
                    {
                        under.Add(getPointAtY(points[i-1], points[i], points[i-1].y + depths[i-1]));
                        area += CalculateArea(under);
                        under.Clear();
                        adding = false;
                    }
                }
            }
            return area;
        }
    }

    [Serializable]
    public struct Point
    {
        public double x, y;
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public static Point operator -(Point p1, Point p2)
        {
            return new Point(p1.x - p2.x, p1.y - p2.y);
        }
        public static Point operator +(Point p1, Point p2)
        {
            return new Point(p1.x + p2.x, p1.y + p2.y);
        }
        
    }
}
