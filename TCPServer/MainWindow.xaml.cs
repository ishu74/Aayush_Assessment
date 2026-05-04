using System.Net.Sockets;
using System.Net;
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
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows;
using System.IO;


namespace TCPServer
{
    public partial class MainWindow : Window
    {
   
            TcpListener? listener;
            bool serverRunning = false;

            readonly Dictionary<string, List<Dictionary<string, int>>> data = new()
        {
            { "SetA", new List<Dictionary<string, int>> { new() { { "One", 1 }, { "Two", 2 } } } },
            { "SetB", new List<Dictionary<string, int>> { new() { { "Three", 3 }, { "Four", 4 } } } },
            { "SetC", new List<Dictionary<string, int>> { new() { { "Five", 5 }, { "Six", 6 } } } },
            { "SetD", new List<Dictionary<string, int>> { new() { { "Seven", 7 }, { "Eight", 8 } } } },
            { "SetE", new List<Dictionary<string, int>> { new() { { "Nine", 9 }, { "Ten", 10 } } } }
        };

            public MainWindow()
            {
                InitializeComponent();
            }

            private async void StartServer_Click(object sender, RoutedEventArgs e)
            {
                if (serverRunning)
                {
                    Log("Server already running.");
                    return;
                }

                listener = new TcpListener(IPAddress.Any, 5000);
                listener.Start();
                serverRunning = true;
                Log("Server started on port 5000. Waiting for clients...");

                await Task.Run(() =>
                {
                    while (serverRunning)
                    {
                        try
                        {
                            TcpClient client = listener.AcceptTcpClient();
                            _ = HandleClientAsync(client);
                        }
                        catch (Exception ex)
                        {
                            Dispatcher.Invoke(() => Log($"Exception: {ex.Message}"));
                        }
                    }
                });
            }

            private async Task HandleClientAsync(TcpClient client)
            {
                var clientEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
                Dispatcher.Invoke(() => Log($"Client connected: {clientEndpoint}"));

                try
                {
                    using NetworkStream stream = client.GetStream();
                    using StreamReader reader = new(stream);
                    using StreamWriter writer = new(stream) { AutoFlush = true };

                    string? encrypted = await reader.ReadLineAsync();
                    if (encrypted == null) return;

                    string decrypted = Encryptor.Decrypt(encrypted);
                    Dispatcher.Invoke(() => Log($"Received from {clientEndpoint}: {decrypted}"));

                    string[] parts = decrypted.Split('-');
                    if (parts.Length == 2 && data.TryGetValue(parts[0], out var subsetList))
                    {
                        var subset = subsetList.FirstOrDefault();
                        if (subset != null && subset.TryGetValue(parts[1], out int count))
                        {
                            for (int i = 0; i < count; i++)
                            {
                                string timeStr = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                                string encryptedTime = Encryptor.Encrypt(timeStr);
                                await writer.WriteLineAsync(encryptedTime);
                                Dispatcher.Invoke(() => Log($"Sent to {clientEndpoint}: {timeStr}"));
                                await Task.Delay(1000);
                            }
                            client.Close();
                            Dispatcher.Invoke(() => Log($"Client {clientEndpoint} disconnected after sending responses."));
                            return;
                        }
                    }

                    // If not found or invalid format, send EMPTY
                    string encryptedEmpty = Encryptor.Encrypt("EMPTY");
                    await writer.WriteLineAsync(encryptedEmpty);
                    Dispatcher.Invoke(() => Log($"Sent to {clientEndpoint}: EMPTY"));
                    client.Close();
                    Dispatcher.Invoke(() => Log($"Client {clientEndpoint} disconnected."));
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() => Log($"Error with client: {ex.Message}"));
                }
            }

            private void Log(string message)
            {
                txtLog.AppendText($"{DateTime.Now:HH:mm:ss} - {message}\n");
                txtLog.ScrollToEnd();
            }
        }
    }

