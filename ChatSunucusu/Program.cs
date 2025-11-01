using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading;

namespace ChatSunucusu
{
    class Program
    {
        static TcpListener sunucu;
        static List<TcpClient> istemciler = new List<TcpClient>();

        static void Main(string[] args)
        {
            try
            {
                sunucu = new TcpListener(IPAddress.Any, 8888);
                sunucu.Start();
                Console.WriteLine("Sunucu 8888 portunda başlatıldı. Bağlantılar bekleniyor...");

                while (true)
                {
                    TcpClient istemci = sunucu.AcceptTcpClient();
                    istemciler.Add(istemci);
                    Console.WriteLine("Yeni bir istemci bağlandı.");

                    Thread istemciThread = new Thread(() => IstemciyiDinle(istemci));
                    istemciThread.Start();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }
        }

        static void IstemciyiDinle(TcpClient istemci)
        {
            try
            {
                StreamReader okuyucu = new StreamReader(istemci.GetStream());
                while (true)
                {
                    string mesaj = okuyucu.ReadLine();
                    if (mesaj != null)
                    {
                        Console.WriteLine("Gelen Mesaj: " + mesaj);
                        MesajiYayinla(mesaj, istemci);
                    }
                }
            }
            catch
            {
                Console.WriteLine("Bir istemci bağlantısı kesildi.");
                istemciler.Remove(istemci);
            }
        }

        static void MesajiYayinla(string mesaj, TcpClient gonderenIstemci)
        {
            foreach (TcpClient istemci in istemciler)
            {
                if (istemci != gonderenIstemci)
                {
                    try
                    {
                        StreamWriter yazici = new StreamWriter(istemci.GetStream());
                        yazici.WriteLine(mesaj);
                        yazici.Flush();
                    }
                    catch { }
                }
            }
        }
    }
}