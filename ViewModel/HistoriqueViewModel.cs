using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using TravailPr2.Models;
using TravailPr2.Services;

namespace TravailPr2.ViewModel
{
    public class HistoriqueViewModel : INotifyPropertyChanged
    {
        private readonly ExperienceService _service = new ExperienceService();

        private ObservableCollection<ExperienceModel> _experiences = new();
        public ObservableCollection<ExperienceModel> Experiences
        {
            get => _experiences;
            set { _experiences = value; OnPropertyChanged(); }
        }

        public ICommand ChargerHistoriqueCommand { get; }

        public HistoriqueViewModel()
        {
            ChargerHistoriqueCommand = new RelayCommand(_ => ChargerHistorique());
            ChargerHistorique(); // chargement automatique à l'ouverture
        }

        private void ChargerHistorique()
        {
            var liste = _service.ObtenirTous();
            Experiences = new ObservableCollection<ExperienceModel>(liste);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
