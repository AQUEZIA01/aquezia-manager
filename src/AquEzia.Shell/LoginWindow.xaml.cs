using System.Reflection;
using System.Windows;

namespace AquEzia.Shell;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        VersionText.Text = "Version " + (version?.ToString(3) ?? "?") + " — données stockées uniquement sur cet ordinateur";
    }

    private void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Version de démarrage (étape 1.0) : la connexion sécurisée par mot de passe arrive à l'étape 1.1.";
    }
}
