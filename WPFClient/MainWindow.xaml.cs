using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Shapes;
using System.IO;

namespace WPFClient
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            txtResponse.Clear();

            try
            {
                using TcpClient client = new TcpClient();
                await client.ConnectAsync("127.0.0.1", 5000);

                using NetworkStream stream = client.GetStream();
                using StreamWriter writer = new(stream) { AutoFlush = true };
                using StreamReader reader = new(stream);

                string message = txtInput.Text.Trim();
                string encrypted = Encryptor.Encrypt(message);

                await writer.WriteLineAsync(encrypted);

                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    string decrypted = Encryptor.Decrypt(line);
                    txtResponse.AppendText($"{decrypted}\n");
                }
            }
            catch (Exception ex)
            {
                txtResponse.Text = $"Error: {ex.Message}";
            }
        }
    }
}