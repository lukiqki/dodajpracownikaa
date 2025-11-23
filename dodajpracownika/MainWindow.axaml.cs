using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace dodajpracownika;

public partial class MainWindow : Window
{
    private string wygenerowaneHaslo = "";

    public MainWindow()
    {
        InitializeComponent();
    }

    private void GenerujHaslo(object sender, RoutedEventArgs e)
    {
        int dlugoschasla = int.Parse(IleZnakow.Text);
        
        string maleLitery = "abcdefghijklmnopqrstuvwxyz";
        string wielkieLitery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string cyfry = "0123456789";
        string specjalne = "!@#$%^&*()_-+=<>?";

        string zestawZnakow = "";

        if (!Checkbox1.IsChecked!.Value &&
            !Checkbox2.IsChecked!.Value &&
            !checkbox3.IsChecked!.Value)
        {
            zestawZnakow = maleLitery;
        }
        else
        {
            if (Checkbox1.IsChecked!.Value)
                zestawZnakow += wielkieLitery;
            
            if (Checkbox2.IsChecked!.Value)
                zestawZnakow += cyfry;

            if (checkbox3.IsChecked!.Value)
                zestawZnakow += specjalne;
            
        }

        Random rnd = new Random();
        char[] haslo = new char[dlugoschasla];
        
        for (int i = 0; i < dlugoschasla; i++)
            haslo[i] = zestawZnakow[rnd.Next(zestawZnakow.Length)];
        
        wygenerowaneHaslo = new string(haslo);
        
    }
    
    private void Zatwierz(object sender, RoutedEventArgs e)
    {
        var ZatwierdzWindow = new ZatwierdzWindow();

        var imiestr = Imie.Text;
        var nazwiskostr = Nazwisko.Text;
        var stanowiskostr = (Stanowisko.SelectedItem as ComboBoxItem).Content.ToString();

        ZatwierdzWindow.Komunikat.Text = $"{imiestr}, {nazwiskostr}, {stanowiskostr}, Hasło: {wygenerowaneHaslo}";
        ZatwierdzWindow.Show();
    }
}