using UnityEngine;

public class BannerPetunjukLevel3 : MonoBehaviour
{
    [Header("Masukkan 4 Banner dari Hierarchy (Banner_Petunjuk_Group)")]
    public GameObject bannerLangkah1;
    public GameObject bannerLangkah2;
    public GameObject bannerLangkah3;
    public GameObject bannerLangkah4;

    private MenanamLevel3Controller controller;
    private int langkahTerakhir = -1;

    private void Start()
    {
        // Cari objek banner secara otomatis jika lupa di-drag di Inspector
        if (bannerLangkah1 == null) bannerLangkah1 = CariBanner("Banner_Langkah1");
        if (bannerLangkah2 == null) bannerLangkah2 = CariBanner("Banner_Langkah2");
        if (bannerLangkah3 == null) bannerLangkah3 = CariBanner("Banner_Langkah3");
        if (bannerLangkah4 == null) bannerLangkah4 = CariBanner("Banner_Langkah4");

        // Mulai dengan menampilkan Langkah 1
        TampilkanBanner(1);
    }

    private void Update()
    {
        if (controller == null)
        {
            controller = MenanamLevel3Controller.instance;
            if (controller == null) return;
        }

        if (controller.daftarPetakAktif == null || controller.daftarPetakAktif.Count == 0)
            return;

        // Cek tahap paling rendah di antara ke-3 petak tanaman
        TahapSiklusTanaman tahapTerendah = TahapSiklusTanaman.DewasaSiapPanen;
        for (int i = 0; i < controller.daftarPetakAktif.Count; i++)
        {
            PetakTanamanLevel3 petak = controller.daftarPetakAktif[i];
            if (petak == null || !petak.gameObject.activeInHierarchy) continue;

            if (petak.tahapSaatIni < tahapTerendah)
            {
                tahapTerendah = petak.tahapSaatIni;
            }
        }

        // Cocokkan dengan nomor banner
        int langkahSekarang = 1;
        switch (tahapTerendah)
        {
            case TahapSiklusTanaman.Kosong:
                langkahSekarang = 1; // Tanam bibit
                break;
            case TahapSiklusTanaman.Tunas:
                langkahSekarang = 2; // Beri pupuk
                break;
            case TahapSiklusTanaman.TanamanMuda:
                langkahSekarang = 3; // Siram tanaman
                break;
            case TahapSiklusTanaman.GulmaKering:
            default:
                langkahSekarang = 4; // Gunting daun kering
                break;
        }

        if (langkahSekarang != langkahTerakhir)
        {
            TampilkanBanner(langkahSekarang);
        }
    }

    private void TampilkanBanner(int nomorLangkah)
    {
        langkahTerakhir = nomorLangkah;

        if (bannerLangkah1 != null) bannerLangkah1.SetActive(nomorLangkah == 1);
        if (bannerLangkah2 != null) bannerLangkah2.SetActive(nomorLangkah == 2);
        if (bannerLangkah3 != null) bannerLangkah3.SetActive(nomorLangkah == 3);
        if (bannerLangkah4 != null) bannerLangkah4.SetActive(nomorLangkah == 4);
    }

    private GameObject CariBanner(string namaObjek)
    {
        Transform t = transform.Find(namaObjek);
        return t != null ? t.gameObject : null;
    }
}