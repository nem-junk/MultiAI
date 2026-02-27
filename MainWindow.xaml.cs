using System;
using System.Collections.Generic;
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
using Microsoft.Web.WebView2.Wpf;

namespace MultiAI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private WebView2 webViewDeepSeek;
    private WebView2 webViewClaude;
    private WebView2 webViewGemini;
    private WebView2 webViewNotebookLM;

    public MainWindow()
    {
        InitializeComponent();

        webViewDeepSeek = new WebView2();
        webViewClaude = new WebView2();
        webViewGemini = new WebView2();
        webViewNotebookLM = new WebView2();

        InitializeWebViewsAsync();
        UpdateBrowserLayout();
    }

    private async void InitializeWebViewsAsync()
    {
        // Define a persistent user data folder to remember logins
        string userDataFolder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MultiAI");
        var environment = await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null, userDataFolder);

        await webViewDeepSeek.EnsureCoreWebView2Async(environment);
        webViewDeepSeek.Source = new Uri("https://chat.deepseek.com/");

        await webViewClaude.EnsureCoreWebView2Async(environment);
        webViewClaude.Source = new Uri("https://claude.ai/");

        await webViewGemini.EnsureCoreWebView2Async(environment);
        webViewGemini.Source = new Uri("https://gemini.google.com/");

        await webViewNotebookLM.EnsureCoreWebView2Async(environment);
        webViewNotebookLM.Source = new Uri("https://notebooklm.google.com/");
    }

    private void OnModelSelectionChanged(object sender, RoutedEventArgs e)
    {
        if (BrowserGrid == null || webViewDeepSeek == null) return;
        UpdateBrowserLayout();
    }

    private void UpdateBrowserLayout()
    {
        BrowserGrid.Children.Clear();
        BrowserGrid.ColumnDefinitions.Clear();

        List<UIElement> visibleViews = new List<UIElement>();
        if (chkDeepSeek.IsChecked == true) visibleViews.Add(webViewDeepSeek);
        if (chkClaude.IsChecked == true) visibleViews.Add(webViewClaude);
        if (chkGemini.IsChecked == true) visibleViews.Add(webViewGemini);
        if (chkNotebookLM.IsChecked == true) visibleViews.Add(webViewNotebookLM);

        if (visibleViews.Count == 0) return;

        for (int i = 0; i < visibleViews.Count; i++)
        {
            // Add Star column
            BrowserGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(visibleViews[i], BrowserGrid.ColumnDefinitions.Count - 1);
            BrowserGrid.Children.Add(visibleViews[i]);

            // Add splitter if not last
            if (i < visibleViews.Count - 1)
            {
                BrowserGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
                var splitter = new GridSplitter 
                { 
                    Width = 5, 
                    HorizontalAlignment = HorizontalAlignment.Stretch, 
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333")) 
                };
                Grid.SetColumn(splitter, BrowserGrid.ColumnDefinitions.Count - 1);
                BrowserGrid.Children.Add(splitter);
            }
        }
    }
}