using System;
using System.Collections.Generic;
using System.Text;
using TravailPr2.KNN;
using TravailPr2.Models;

namespace TravailPr2.KNN
{
    public class DistanceManhattan : IDistance
    {
        public double Calculer(GrainDeBle a, GrainDeBle b)
        {
            double somme = 0;

            for (int i = 0; i < 7; i++)
            {
                somme += Math.Abs(a.GetValeur(i) - b.GetValeur(i));
            }

            return somme;
        }
    }

}
