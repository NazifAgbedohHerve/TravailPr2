using System;
using System.Collections.Generic;
using System.Text;

namespace TravailPr2.Models
{
    public class ResultatClassification
    {
        
            public double Accuracy { get; set; }
            public int[,] MatriceConfusion { get; set; } = new int[3, 3];
            // Ordre : Kama=0, Rosa=1, Canadian=2
        
    }
}
