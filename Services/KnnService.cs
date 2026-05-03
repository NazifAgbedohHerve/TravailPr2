using System;
using System.Collections.Generic;
using System.Text;
using TravailPr2.KNN;
using TravailPr2.Models;

namespace TravailPr2.Services
{
    public class KnnService
    {
        private readonly Dictionary<TypeBle, int> _index = new()
        {
            { TypeBle.Kama, 0 },
            { TypeBle.Rosa, 1 },
            { TypeBle.Canadian, 2 }
        };

        public ResultatClassification Classifier(
            List<GrainDeBle> trainData,
            List<GrainDeBle> testData,
            int k,
            string distanceType)
        {
            IDistance distance = distanceType == "Manhattan"
                ? new DistanceManhattan()
                : new DistanceEuclidienne();

            var classifieur = new KNNClassifieur(trainData, k, distance);
            var resultat = new ResultatClassification();
            int corrects = 0;

            foreach (var grain in testData)
            {
                TypeBle prediction = classifieur.Predire(grain);
                TypeBle reel = grain.Classe!.Value;

                resultat.MatriceConfusion[_index[reel], _index[prediction]]++;

                if (prediction == reel) corrects++;
            }

            resultat.Accuracy = (double)corrects / testData.Count * 100.0;
            return resultat;
        }
    }
    
}
