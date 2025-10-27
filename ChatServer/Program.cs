using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ChatServer
{
    class Program
    {
        // Bağlı olan tüm istemcileri (kullanıcıları) tutacağımız liste.
        // TcpClient: Bir TCP bağlantısını temsil eder.
        static List<TcpClient> clients = new List<TcpClient>();

        static async Task Main(string[] args)
        {
            // 1. Sunucuyu başlatma
            // IPAddress.Any: Sunucu, makinedeki herhangi bir ağ arayüzünden (WiFi, Ethernet vb.) gelen bağlantıları kabul eder.
            // Port 8888: İletişim için kullanılacak kapı numarası.
            TcpListener server = new TcpListener(IPAddress.Any, 8888);
            server.Start();
            Console.WriteLine("Sunucu başlatıldı. Bağlantılar bekleniyor...");

            while (true)
            {
                // 2. Yeni bir istemci bağlantısını kabul etme
                // AcceptTcpClientAsync: Asenkron olarak yeni bir bağlantı bekler.
                // Kod burada durur, ta ki yeni bir kullanıcı bağlanana kadar.
                TcpClient client = await server.AcceptTcpClientAsync();

                // 3. Yeni bağlanan istemciyi listeye ekle
                clients.Add(client);
                Console.WriteLine("Yeni bir istemci bağlandı.");

                // 4. Bu istemci için ayrı bir "Task" (iş parçacığı) başlat
                // Her istemciyi ayrı bir Task üzerinde dinleriz ki
                // bir istemci mesaj gönderirken diğerlerini engellemesin.
                Task.Run(() => HandleClient(client));
            }
        }

        static async Task HandleClient(TcpClient client)
        {
            NetworkStream stream = null;
            StreamReader reader = null;
            string username = "Bilinmeyen"; // Varsayılan kullanıcı adı

            try
            {
                // 5. İstemciden veri okumak için NetworkStream ve StreamReader kullanma
                stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);

                // 6. İlk mesajı kullanıcı adı olarak al
                // İlk bağlandığında, istemci ilk olarak kullanıcı adını göndermeli.
                username = await reader.ReadLineAsync();
                string connectMessage = $"[{username}] sohbete katıldı.";
                Console.WriteLine(connectMessage);
                await BroadcastMessage(connectMessage, client); // Herkese katılma mesajı gönder

                // 7. Sürekli olarak istemciden mesaj bekleme döngüsü
                while (true)
                {
                    string message = await reader.ReadLineAsync();

                    // ReadLineAsync, bağlantı kapandığında null döner
                    if (message == null)
                    {
                        break; // Döngüden çık, istemci bağlantısı kesilmiş
                    }

                    string formattedMessage = $"[{username}]: {message}";
                    Console.WriteLine(formattedMessage); // Sunucu konsoluna yaz

                    // 8. Mesajı diğer tüm istemcilere yayınla (Broadcast)
                    await BroadcastMessage(formattedMessage, client);
                }
            }
            catch (Exception ex)
            {
                // Bir hata oluşursa (örn: istemci aniden kapanırsa)
                Console.WriteLine($"Hata: {ex.Message}");
            }
            finally
            {
                // 9. İstemci ayrıldığında veya hata oluştuğunda
                clients.Remove(client); // İstemciyi listeden çıkar
                string disconnectMessage = $"[{username}] sohbetten ayrıldı.";
                Console.WriteLine(disconnectMessage);
                await BroadcastMessage(disconnectMessage, client); // Herkese ayrılma mesajı gönder

                // Kaynakları serbest bırak
                reader?.Close();
                stream?.Close();
                client.Close();
            }
        }

        static async Task BroadcastMessage(string message, TcpClient sender)
        {
            // 10. Mesajı tüm istemcilere (gönderen dahil) gönderme
            // Not: Genelde gönderene geri göndermezsiniz ama bu tasarımda
            // istemci kendi mesajını da sunucudan alarak ekrana basar.
            // Bu, "mesajım iletildi" teyidi gibi çalışır.

            byte[] buffer = Encoding.UTF8.GetBytes(message + Environment.NewLine);

            foreach (var client in clients)
            {
                try
                {
                    NetworkStream stream = client.GetStream();
                    await stream.WriteAsync(buffer, 0, buffer.Length);
                    await stream.FlushAsync(); // Verinin hemen gönderilmesini sağla
                }
                catch (Exception ex)
                {
                    // Eğer bir istemciye gönderirken hata olursa, muhtemelen bağlantısı kopmuştur.
                    // (Bu basit örnekte bu istemcileri temizlemiyoruz, ama HandleClient'da bu zaten yakalanacak)
                    Console.WriteLine($"Bir istemciye yayın yapılırken hata: {ex.Message}");
                }
            }
        }
    }
}