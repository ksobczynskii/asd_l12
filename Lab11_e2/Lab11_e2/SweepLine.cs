using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;

namespace ASD
{

    class SweepLine
    {

        /// <summary>
        /// Struktura pomocnicza opisująca zdarzenie
        /// </summary>
        /// <remarks>
        /// Można jej użyć, przerobić, albo w ogóle nie używać i zrobić po swojemu
        /// </remarks>
        struct SweepEvent
        {
            /// <summary>
            /// Współrzędna zdarzenia
            /// </summary>
            public double Coord;

            /// <summary>
            /// Czy zdarzenie oznacza początek odcinka/prostokąta
            /// </summary>
            public bool IsStartingPoint;

            /// <summary>
            /// Indeks odcinka/prodtokąta w odpowiedniej tablicy
            /// </summary>
            public int Idx;

            public SweepEvent(double c, bool sp, int i=-1 ) { Coord=c; IsStartingPoint=sp; Idx=i; }
        }

        /// <summary>
        /// Funkcja obliczająca długość teoriomnogościowej sumy pionowych odcinków
        /// </summary>
        /// <returns>Długość teoriomnogościowej sumy pionowych odcinków</returns>
        /// <param name="segments">Tablica z odcinkami, których teoriomnogościowej sumy długość należy policzyć</param>
        /// Każdy odcinek opisany jest przez dwa punkty: początkowy i końcowy
        /// </param>
        public double VerticalSegmentsUnionLength(Geometry.Segment[] segments)
        {
            List<SweepEvent> events = new List<SweepEvent>();
            
            int idx = 0;

            foreach (var segment in segments)
            {
                if (segment.pe.y > segment.ps.y)
                {
                    events.Add(new SweepEvent(segment.ps.y, true,idx++ ));
                    events.Add(new SweepEvent(segment.pe.y, false,idx++ ));
                }
                else
                {
                    events.Add(new SweepEvent(segment.ps.y, false,idx++ ));
                    events.Add(new SweepEvent(segment.pe.y, true,idx++ ));
                }
                
            }
            
            events.Sort(Sorter);

            int started = 0;
            int ended = 0;
            double sumLen = 0;
            double seriesStart = double.MaxValue;
            foreach (var ev in events)
            {
                if (ev.IsStartingPoint)
                {
                    if (seriesStart == double.MaxValue)
                        seriesStart = ev.Coord;
                    started++;
                }
                else
                {
                    ended++;
                    if (ended == started)
                    {
                        sumLen += ev.Coord - seriesStart;
                        seriesStart = double.MaxValue;
                    }
                }
                
            }


            int Sorter(SweepEvent a, SweepEvent b)
            {
                if (a.Coord <= b.Coord)
                {
                    return -1;
                }

                return 1;

            }

            return sumLen;
        }


        public struct RectEvent
        {
            public double y1;
            public double y2;
            public double x;

            public bool IsLeft;

            public int idx;
            
            public RectEvent(double y1, double y2, double x,bool isLeft, int idx ) { this.y1 = y1; this.y2 = y2; this.x = x;  this.IsLeft = isLeft;
                this.idx = idx;
            }
        }

        /// <summary>
        /// Funkcja obliczająca pole teoriomnogościowej sumy prostokątów
        /// </summary>
        /// <returns>Pole teoriomnogościowej sumy prostokątów</returns>
        /// <param name="rectangles">Tablica z prostokątami, których teoriomnogościowej sumy pole należy policzyć</param>
        /// Każdy prostokąt opisany jest przez cztery wartości: minimalna współrzędna X, minimalna współrzędna Y, 
        /// maksymalna współrzędna X, maksymalna współrzędna Y.
        /// </param>
        public double RectanglesUnionArea(Geometry.Rectangle[] rectangles)
        {
            List<RectEvent> events = new List<RectEvent>();
            
            
            int idx = 0;
            
            foreach (Geometry.Rectangle rec in rectangles)
            {
                events.Add(new RectEvent(rec.MinY, rec.MaxY,rec.MinX, true, idx));
                events.Add(new RectEvent(rec.MinY, rec.MaxY, rec.MaxX, false, idx++));
            }

            events.Sort(Sorter);

            int[] pom_idx = new int[rectangles.Length];

            for (int i = 0; i < rectangles.Length; i++)
            {
                pom_idx[i] = -1;
            }
            
            RectEvent[] pomocnicza = new RectEvent[rectangles.Length];

            double curD = 0;
            double curX = events[0].x;

            double area = 0;

            List<RectEvent> curEvents = new List<RectEvent>();
            
            

            foreach (var e in events)
            {
                if (e.IsLeft)
                {
                    curEvents.Add(e);
                    area += curD * (e.x - curX);
                    curX = e.x;
                    curD = GetNewD();
                }
                else
                {
                    area += curD * (e.x - curX);
                    curEvents.RemoveAll(p => p.idx == e.idx);
                    curD = GetNewD();
                    curX = e.x;
                }
            }

            return area;
            
            int Sorter(RectEvent a, RectEvent b)
            {
                if (a.x <= b.x)
                {
                    return -1;
                }
                return 1;
            }

            double GetNewD()
            {
                List<Geometry.Segment> segments = new List<Geometry.Segment>();
                foreach (var e in curEvents)
                {
                    segments.Add(new Geometry.Segment(new Geometry.Point(e.x, e.y1), new Geometry.Point(e.x, e.y2)));
                }

                return VerticalSegmentsUnionLength(segments.ToArray());
            }
            
            
            // return -1;
        }

    }

}