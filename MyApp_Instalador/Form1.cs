using Microsoft.Web.WebView2.Core;
using System;
using System.Windows.Forms;

namespace MyApp_Instalador
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                await webView21.EnsureCoreWebView2Async(null);

                webView21.CoreWebView2.ServerCertificateErrorDetected +=
                    (sender, args) =>
                    {
                        args.Action = CoreWebView2ServerCertificateErrorAction.AlwaysAllow;
                    };

                webView21.Source = new Uri("https://localhost:44331/");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}