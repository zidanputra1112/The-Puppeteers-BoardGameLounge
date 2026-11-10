namespace BoardGameLoungeHub.Models
{
    public interface IRentalRule
    {
        // Method abstrak untuk menghitung tarif sewa harian
        decimal HitungTarifSewa(int jumlahHari);
    }
}