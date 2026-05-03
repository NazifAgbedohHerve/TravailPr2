using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using TravailPr2.Models;

namespace TravailPr2.Services
{
    public static class LecteurCSV
    {
        public static List<GrainDeBle> Charger(string cheminFichier)
        {
            var grains = new List<GrainDeBle>();

            if (!File.Exists(cheminFichier))
                throw new FileNotFoundException("Fichier introuvable.", cheminFichier);

            var lignes = File.ReadAllLines(cheminFichier);

            foreach (var ligne in lignes.Skip(1))
            {
                try
                {
                    var parties = ligne.Split(';');
                    if (parties.Length != 8) continue;

                    string nomVariete = parties[0].Trim();
                    if (!Enum.TryParse<TypeBle>(nomVariete, true, out TypeBle classe)) continue;

                    grains.Add(new GrainDeBle(
                        double.Parse(parties[1], CultureInfo.InvariantCulture),
                        double.Parse(parties[2], CultureInfo.InvariantCulture),
                        double.Parse(parties[3], CultureInfo.InvariantCulture),
                        double.Parse(parties[4], CultureInfo.InvariantCulture),
                        double.Parse(parties[5], CultureInfo.InvariantCulture),
                        double.Parse(parties[6], CultureInfo.InvariantCulture),
                        double.Parse(parties[7], CultureInfo.InvariantCulture),
                        classe));
                }
                catch { /* ligne ignorée */ }
            }
            return grains;
        }
    }
}
