using System;
using System.Collections.Generic;
using System.Text;
using TravailPr2.Models;

namespace TravailPr2.KNN
{
    public class Voisin
    {
        public double Distance { get; set; }
        public GrainDeBle Point { get; set; }

        public Voisin(double distance, GrainDeBle point)
        {
            Distance = distance;
            Point = point;
        }
    }

}



