using System.Security.Cryptography.X509Certificates;

internal class Program
{
    private static void Main(string[] args)
    {
        //membuat objek garasi
        Garasi garasi = new Garasi();

        //membuat beberapa objek kendaraan (Mobil, Kapal, Perahu)
        Mobil Mobil = new Mobil
        {
            nama = "Avanza",
            kecepatan = 120,
            jumlahRoda = 4
        };
        // menjalankan method bergerak() pada objek Mobil
        Mobil.Bergerak();

        Console.WriteLine("");
        // menjalankan method Klakson() pada objek Mobil
        Console.WriteLine(Mobil.Klakson());

        Console.WriteLine("");
        Kapal Kapal = new Kapal
        {
            nama = "Very",
            kecepatan = 80,
            jenisAir = "Air Laut"
        };
        // menjalankan method bergerak() pada objek Kapal
        Kapal.Bergerak();

        Console.WriteLine("");
        Perahu Perahu = new Perahu
        {
            nama = "Perahu Karet",
            kecepatan = 20,
            jenisAir = "Air Tawar"
        };
        // menjalankan method Dayung() pada objek Perahu
        Console.WriteLine(Perahu.Dayung());

        // membuat variabel kendaraan dengan tipe data Kendaraan dan menginisialisasi dengan objek Motor
        // demonstrasi Polymorphism: meskipun tipe data variabel adalah Kendaraan, namun objek yang diinisialisasi adalah Motor, sehingga method Bergerak() yang dijalankan adalah versi override dari kelas Motor
        Kendaraan kendaraan = new Motor()
        {
            nama = "Kendaraan Umum",
            kecepatan = 60,
            jumlahRoda = 2
        };
        Console.WriteLine("");
        // menjalankan method bergerak 
        kendaraan.Bergerak();

        // menambahkan kendaraan-kendaraan ke garasi
        garasi.TambahKendaraan(Mobil);
        garasi.TambahKendaraan(Kapal);
        garasi.TambahKendaraan(Perahu);

        Console.WriteLine("");
        // menampilkan semua data kendaraan yang ada di garasi
        garasi.DaftarKendaraan();

        Console.WriteLine("");
        // menjalankan method khusus pada masing-masing objek kendaraan
        Console.WriteLine(Mobil.Klakson());
        Console.WriteLine(Kapal.Berlayar());
        Console.WriteLine(Perahu.Dayung());
    }

    class Kendaraan
    {
        public string nama;
        public int kecepatan;

        public virtual void Bergerak()
        {
            Console.WriteLine($"Wmell dasarnya kita harus bergerak");
        }

        public static void InfoKendaraan()
        {
            Console.WriteLine($"Informasi kendaraan");
        }
    }

    class Darat : Kendaraan
    {
        public int jumlahRoda;

        public void HitungRoda()
        {
            Console.WriteLine($"Jumlah roda kendaraan yaitu {jumlahRoda}");
        }

        public override void Bergerak()
        {
            Console.WriteLine("Kendaaraan begerak di medan daratan");
        }
    }

    class Air : Kendaraan
    {
        public string jenisAir;
        public void CekKondisiAir()
        {
            Console.WriteLine($"Kondisi Air {jenisAir} cukup baik hari ini");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Kendaraan bergerak di medan perairan");
        }
    }

    class Mobil : Darat
    {
        public string Klakson()
        {
            return "TOTTTTTTTTTTTTTT";  
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Mobil {nama} dengan jumlah roda {jumlahRoda} menempuh kecepatan {kecepatan}, bergerak sambil membunyikan {Klakson()}");
        }
    }

    class Motor : Darat
    {
        public string Gaspol()
        {
            return "Gaspol ndangak";
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Motor {nama}  dengan jumlah roda {jumlahRoda} {Gaspol()} di medan daratan");
        }
    }

    class Kapal : Air
    {
        public string Berlayar()
        {
            return "Berlayar mode Autopilot";
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Kapal {nama} {Berlayar()} dengan {jenisAir}");
        }
    }

    class Perahu : Air
    {
        public string Dayung()
        {
            return "Dayung mode manual";
        }

        public override void Bergerak()
        {
            Console.WriteLine($"Perahu {nama} {Dayung()} dengan {jenisAir}");
        }
    }

    class Garasi
    {
        public List<Kendaraan> daftarKendaraan
        {
            get; set;
        } = new List<Kendaraan>();

        public void TambahKendaraan(Kendaraan kendaraan)
        {
            daftarKendaraan.Add(kendaraan);
        }

        public void DaftarKendaraan()
        {
            Console.WriteLine($"Daftar kendaraan di garasi:");
            foreach (Kendaraan item in daftarKendaraan)
            {
                Console.WriteLine($"Nama: {item.nama}, Kecepatan: {item.kecepatan}");
            }
        }


    }


}