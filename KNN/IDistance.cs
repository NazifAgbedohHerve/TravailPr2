using System;
using System.Collections.Generic;
using System.Text;
using TravailPr2.KNN;
using TravailPr2.Models;


namespace TravailPr2.KNN
{
    public interface IDistance
    {
        double Calculer(GrainDeBle a, GrainDeBle b);
    }

}
