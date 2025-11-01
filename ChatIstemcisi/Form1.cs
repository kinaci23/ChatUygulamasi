using System;
using System.Windows.Forms;
using System.Net.Sockets;
using System.IO;
using System.Threading;

namespace ChatIstemcisi
{
    public partial class Form1 : Form
    {
        private TcpClient istemci;
        private StreamReader okuyucu;
        private StreamWriter yazici;
        private Thread dinlemeThread;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBaglan_Click(object sender, EventArgs e)
        {
            try
            {
                istemci = new TcpClient(txtIpAdresi.Text, int.Parse(txtPort.Text));
                NetworkStream stream = istemci.GetStream();
                okuyucu = new StreamReader(stream);
                yazici = new StreamWriter(stream);
                yazici.AutoFlush = true;

                dinlemeThread = new Thread(MesajlariDinle);
                dinlemeThread.Start();

                rtbSohbetKutusu.AppendText("Sunucuya bağlandı.\n");
                btnBaglan.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }

        private void MesajlariDinle()
        {
            try
            {
                while (istemci.Connected)
                {
                    string mesaj = okuyucu.ReadLine();
                    if (mesaj != null)
                    {
                        MesajGoster(mesaj);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Sunucu ile bağlantı kesildi.");
            }
        }

        private void MesajGoster(string mesaj)
        {
            if (rtbSohbetKutusu.InvokeRequired)
            {
                rtbSohbetKutusu.Invoke(new MethodInvoker(() => MesajGoster(mesaj)));
            }
            else
            {
                rtbSohbetKutusu.AppendText(mesaj + "\n");
            }
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (istemci != null && istemci.Connected)
            {
                string mesaj = $"{txtKullaniciAdi.Text}: {txtMesaj.Text}";
                yazici.WriteLine(mesaj);
                rtbSohbetKutusu.AppendText($"Ben: {txtMesaj.Text}\n");
                txtMesaj.Clear();
            }
            else
            {
                MessageBox.Show("Önce sunucuya bağlanmalısınız.");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (istemci != null)
            {
                istemci.Close();
            }
            if (dinlemeThread != null && dinlemeThread.IsAlive)
            {
                dinlemeThread.Abort();
            }
        }
    }
}