using L006_DataGrid_and_TreeView.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace L006_DataGrid_and_TreeView;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        LoadArtists();
        //LoadTracks();
    }

    private void LoadArtists()
    {
        using var db = new MusicContext();

        var artists = db.Artists
            .Include(artist => artist.Albums)
//            .ThenInclude(album => album.Tracks)
            .ToList();

        myTreeView.ItemsSource = new ObservableCollection<Artist>(artists);

        //myTreeView.DisplayMemberPath = "Name";
    }

    private void LoadTracks(Album album)
    {
        using var db = new MusicContext();

        var tracks = db.Tracks
            .Where(t => t.Album == album)
            //.Take(10)
            .Include(t => t.Album)
            .ToList();

        myDataGrid.ItemsSource = new ObservableCollection<Track>(tracks);
    }

    private void myTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is Album album)
        {
            LoadTracks(album);
        }
    }
}