ImageProcessor imageProcessor = new ImageProcessor();

imageProcessor.Resize(-20);
imageProcessor.Resize(90); 
imageProcessor.Resize(150);
imageProcessor.Resize(100);

imageProcessor.Resize(720, 1080);
imageProcessor.Resize("f4");
class ImageProcessor
{
    public void Resize(int presentase)
    {
        if (presentase <= 0)
        {
            Console.WriteLine("Eror! presentase tidak boleh nol(0) atau negatif");
        }
        else if (presentase < 100)
        {
            Console.WriteLine($"mengecilkan gambar menjadi  {presentase}");
        }
        else if (presentase > 100)
        {
            Console.WriteLine($"Memperbesar gambar mejadi {presentase}");
        }
        else
        {
            Console.WriteLine("Ukuran tetap (100%) tidak ada perubahan");
        }
    }
    public void Resize(int lebar, int tinggi)
    {
        Console.WriteLine($"Mengubah ukuran gambar menjadi {lebar}ps x {tinggi}");
    }
    public void Resize(string ukuran_kertas)
    {
        Console.WriteLine($"menyesuaikan ke format kertas{ukuran_kertas}");
    }
}







