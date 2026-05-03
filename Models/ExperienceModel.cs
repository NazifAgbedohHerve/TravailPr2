using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TravailPr2.Models
{
   public class ExperienceModel
    {

        [Key]
        public int Id { get; set; }

        public int K { get; set; }

        public string Distance { get; set; }

        public double Accuracy { get; set; }

        public DateTime DateExecution { get; set; }

        public string Auteur { get; set; }

    }
}
