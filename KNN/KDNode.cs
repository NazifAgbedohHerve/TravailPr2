using System;
using System.Collections.Generic;
using System.Text;
using TravailPr2.KNN;
using TravailPr2.Models;

namespace TravailPr2.KNN
{
    public class KDNode
    {
        public GrainDeBle Point { get; set; }

        public int Axe { get; set; }

        public KDNode Gauche { get; set; }

        public KDNode Droite { get; set; }

        public KDNode(GrainDeBle point, int axe)
        {
            Point = point;
            Axe = axe;
        }
    }
}

