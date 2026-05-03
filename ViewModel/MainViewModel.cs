using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using TravailPr2.KNN;
using TravailPr2.Models;
using TravailPr2.Services;
using TravailPr2.ViewModel;

namespace TravailPr2.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // Ajoute ces propriétés dans MainViewModel
        public string[] LabelsClasses { get; } = { "Kama", "Rosa", "Canadian" };

        private int[,] _matriceConfusion = new int[3, 3];
        public int[,] MatriceConfusion
        {
            get => _matriceConfusion;
            set { _matriceConfusion = value; OnPropertyChanged(); OnPropertyChanged(nameof(CellulesMatrice)); }
        }

        // Pour le binding XAML (DataGrid ne supporte pas int[,] directement)
        public List<MatriceLigne> CellulesMatrice
        {
            get
            {
                var lignes = new List<MatriceLigne>();
                string[] labels = { "Kama", "Rosa", "Canadian" };
                int max = 0;
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        if (_matriceConfusion[i, j] > max) max = _matriceConfusion[i, j];

                for (int i = 0; i < 3; i++)
                {
                    lignes.Add(new MatriceLigne
                    {
                        Reel = labels[i],
                        Kama = _matriceConfusion[i, 0],
                        Rosa = _matriceConfusion[i, 1],
                        Canadian = _matriceConfusion[i, 2],
                        Max = max
                    });
                }
                return lignes;
            }
        }



        // Les différents services
        private readonly KnnService _knnService = new KnnService();
        private readonly ExperienceService _experienceService = new ExperienceService();
        private readonly ApiService _apiService = new ApiService();

        // Les données 
        private List<GrainDeBle> _trainData = new();
        private List<GrainDeBle> _testData = new();

        // Propriétés bindées 

        // DataGrid Train
        private ObservableCollection<GrainDeBle> _grainsTrain = new();
        public ObservableCollection<GrainDeBle> GrainsTrain
        {
            get => _grainsTrain;
            set { _grainsTrain = value; OnPropertyChanged(); }
        }

        // DataGrid Test
        private ObservableCollection<GrainDeBle> _grainsTest = new();
        public ObservableCollection<GrainDeBle> GrainsTest
        {
            get => _grainsTest;
            set { _grainsTest = value; OnPropertyChanged(); }
        }

        // Paramètre K
        private int _k = 3;
        public int K
        {
            get => _k;
            set { _k = value; OnPropertyChanged(); }
        }

        // Type de distance sélectionné
        private string _distanceSelectionnee = "Euclidienne";
        public string DistanceSelectionnee
        {
            get => _distanceSelectionnee;
            set { _distanceSelectionnee = value; OnPropertyChanged(); }
        }

        // Liste des distances pour le ComboBox
        public List<string> TypesDeDistance { get; } = new() { "Euclidienne", "Manhattan" };

        // Résultat accuracy
        private string _resultat = "";
        public string Resultat
        {
            get => _resultat;
            set { _resultat = value; OnPropertyChanged(); }
        }

        // Statut affiché en bas
        private string _statut = "Prêt.";
        public string Statut
        {
            get => _statut;
            set { _statut = value; OnPropertyChanged(); }
        }

        // Utilisateurs API
        private ObservableCollection<UtilisateurAPI> _utilisateurs = new();
        public ObservableCollection<UtilisateurAPI> Utilisateurs
        {
            get => _utilisateurs;
            set { _utilisateurs = value; OnPropertyChanged(); }
        }

        private UtilisateurAPI? _utilisateurSelectionne;
        public UtilisateurAPI? UtilisateurSelectionne
        {
            get => _utilisateurSelectionne;
            set { _utilisateurSelectionne = value; OnPropertyChanged(); }
        }

        //les commandes 
        public ICommand ChargerTrainCommand { get; }
        public ICommand ChargerTestCommand { get; }
        public ICommand LancerClassificationCommand { get; }
        public ICommand ChargerUtilisateursCommand { get; }

        //Le constructeur
        public MainViewModel()
        {
            ChargerTrainCommand = new RelayCommand(_ => ChargerTrain());
            ChargerTestCommand = new RelayCommand(_ => ChargerTest());
            LancerClassificationCommand = new RelayCommand(
                _ => LancerClassification(),
                _ => _trainData.Count > 0 && _testData.Count > 0);
            ChargerUtilisateursCommand = new RelayCommand(async _ => await ChargerUtilisateurs());
        }

        // Les méthodes 

        private void ChargerTrain()
        {
            var chemin = OuvrirDialogueFichier();
            if (chemin == null) return;

            try
            {
                _trainData = LecteurCSV.Charger(chemin);
                GrainsTrain = new ObservableCollection<GrainDeBle>(_trainData);
                Statut = $"Train chargé : {_trainData.Count} grains.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChargerTest()
        {
            var chemin = OuvrirDialogueFichier();
            if (chemin == null) return;

            try
            {
                _testData = LecteurCSV.Charger(chemin);
                GrainsTest = new ObservableCollection<GrainDeBle>(_testData);
                Statut = $"Test chargé : {_testData.Count} grains.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LancerClassification()
        {
            if (UtilisateurSelectionne == null)
            {
                MessageBox.Show("Veuillez sélectionner un auteur avant de lancer la classification.",
                    "Auteur manquant", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Statut = "Classification en cours...";
                var resultat = _knnService.Classifier(_trainData, _testData, K, DistanceSelectionnee);

                Resultat = $"Exactitude : {resultat.Accuracy:F2}%";
                MatriceConfusion = resultat.MatriceConfusion;
                Statut = "Classification terminée.";

                var exp = new ExperienceModel
                {
                    K = K,
                    Distance = DistanceSelectionnee,
                    Accuracy = resultat.Accuracy,
                    DateExecution = DateTime.Now,
                    Auteur = UtilisateurSelectionne.NomComplet
                };
                _experienceService.Ajouter(exp);

                MessageBox.Show($"Classification terminée !\n{Resultat}\nExpérience sauvegardée.",
                    "Résultat", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ChargerUtilisateurs()
        {
            try
            {
                Statut = "Chargement des utilisateurs...";
                var liste = await _apiService.ObtenirUtilisateursAsync();
                Utilisateurs = new ObservableCollection<UtilisateurAPI>(liste);
                Statut = $"{liste.Count} utilisateurs chargés.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur API : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string? OuvrirDialogueFichier()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Fichiers CSV (*.csv)|*.csv",
                Title = "Sélectionner un fichier CSV"
            };
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        // INotifyPropertyChanged 
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
