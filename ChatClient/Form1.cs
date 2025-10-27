using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;

        public Form1()
        {
            InitializeComponent();
        }

        // "Baðlan" butonuna týklandýðýnda
        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            if (client != null && client.Connected)
            {
                MessageBox.Show("Zaten baðlýsýnýz.");
                return;
            }

            try
            {
                string ip = txtIp.Text;
                int port = int.Parse(txtPort.Text);
                string username = txtKullaniciAdi.Text;

                if (string.IsNullOrEmpty(username))
                {
                    MessageBox.Show("Kullanýcý adý girmelisiniz.");
                    return;
                }

                // 1. Sunucuya baðlanma
                client = new TcpClient();
                await client.ConnectAsync(ip, port); // Asenkron olarak baðlan

                NetworkStream stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                // 2. Ýlk olarak sunucuya kullanýcý adýný gönder
                await writer.WriteLineAsync(username);

                // 3. Arayüzü güncelle (baðlantý baþarýlý)
                GuncelleUI(true);
                LogEkle("Sunucuya baðlandý.");

                // 4. Sunucudan gelecek mesajlarý dinlemek için ayrý bir Task baþlat
                Task.Run(() => ListenForMessages());
            }
            catch (Exception ex)
            {
                LogEkle($"Baðlantý hatasý: {ex.Message}");
                GuncelleUI(false);
            }
        }

        // "Gönder" butonuna týklandýðýnda
        private async void btnGonder_Click(object sender, EventArgs e)
        {
            if (writer == null || !client.Connected)
            {
                LogEkle("Baðlý deðilsiniz.");
                return;
            }

            try
            {
                string message = txtMesaj.Text;
                if (!string.IsNullOrEmpty(message))
                {
                    // 5. Sunucuya mesajý gönder
                    await writer.WriteLineAsync(message);
                    txtMesaj.Clear(); // Mesaj kutusunu temizle
                }
            }
            catch (Exception ex)
            {
                LogEkle($"Mesaj gönderme hatasý: {ex.Message}");
            }
        }

        // Sunucudan gelen mesajlarý sürekli dinleyen metod (Arka planda çalýþýr)
        private async Task ListenForMessages()
        {
            try
            {
                while (client.Connected)
                {
                    // 6. Sunucudan bir satýr mesaj oku
                    string message = await reader.ReadLineAsync();
                    if (message == null)
                    {
                        // Baðlantý koptu
                        break;
                    }
                    // 7. Gelen mesajý sohbet kutusuna ekle
                    LogEkle(message);
                }
            }
            catch (Exception ex)
            {
                // Okuma sýrasýnda hata (örn: sunucu kapandý)
                LogEkle($"Sunucuyla baðlantý kesildi: {ex.Message}");
            }
            finally
            {
                // Baðlantý koptuðunda arayüzü güncelle
                GuncelleUI(false);
            }
        }

        // Sohbet kutusuna (txtSohbetKutusu) güvenli þekilde log ekleyen metod
        private void LogEkle(string message)
        {
            // Bu metod, arka plan Task'inden (ListenForMessages) çaðrýlabilir.
            // Farklý bir thread'den UI (arayüz) elemanýna eriþmek için 'Invoke' kullanmalýyýz.
            if (txtSohbetKutusu.InvokeRequired)
            {
                txtSohbetKutusu.Invoke(new Action(() => LogEkle(message)));
            }
            else
            {
                txtSohbetKutusu.AppendText(message + Environment.NewLine);
            }
        }

        // Baðlantý durumuna göre arayüzü (UI) güncelleyen metod
        private void GuncelleUI(bool baglandi)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => GuncelleUI(baglandi)));
            }
            else
            {
                txtIp.Enabled = !baglandi;
                txtPort.Enabled = !baglandi;
                txtKullaniciAdi.Enabled = !baglandi;
                btnBaglan.Text = baglandi ? "Baðlý" : "Baðlan";
                btnBaglan.Enabled = !baglandi;

                txtMesaj.Enabled = baglandi;
                btnGonder.Enabled = baglandi;
            }
        }

        // Form kapanýrken baðlantýyý düzgünce kapat
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            reader?.Close();
            writer?.Close();
            client?.Close();
        }
    }
}