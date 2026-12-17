using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AyarlarSekmeKontrol : MonoBehaviour
{
    [Header("Ana Paneller")]
    public GameObject anaMenuPanel;
    public GameObject ayarlarPanel;

    [Header("Sekme Panelleri")]
    public GameObject sesPanel;
    public GameObject goruntuPanel;
    public GameObject kontrollerPanel;
    public GameObject dilPanel;

    [Header("Sekme Butonlarý ve Yazýlarý")]
    public Button sesSekmeBtn;
    public Button goruntuSekmeBtn;
    public Button kontrollerSekmeBtn;
    public Button dilSekmeBtn;

    public TMP_Text sesSekmeYazi;
    public TMP_Text goruntuSekmeYazi;
    public TMP_Text kontrollerSekmeYazi;
    public TMP_Text dilSekmeYazi;

    public Color aktifRenk = new Color(0.92f, 0.45f, 0.10f, 1f);
    public Color pasifRenk = new Color(0.60f, 0.60f, 0.60f, 1f);

    [Header("SES AYARLARI")]
    public Slider anaSesSlider;
    public TMP_Text anaSesYuzde;
    public Slider muzikSlider;
    public TMP_Text muzikYuzde;
    public Slider sfxSlider;
    public TMP_Text sfxYuzde;
    public Slider diyalogSlider;
    public TMP_Text diyalogYuzde;
    public Toggle radyoSesiToggle;

    [Header("GÖRÜNTÜ AYARLARI")]
    public TMP_Text cozunurlukDegerYazi;
    public TMP_Text ekranModuDegerYazi;
    public Toggle vsyncToggle;
    public TMP_Text kaliteDegerYazi;

    [Header("KONTROLLER AYARLARI")]
    public Slider hassasiyetSlider;
    public TMP_Text hassasiyetDegerYazi;
    public Toggle tersYEkseniToggle;

    [Header("DÝL AYARLARI")]
    public TMP_Text dilDegerYazi;
    public string[] diller = { "Türkçe", "English" };

    private Resolution[] cozunurlukler;
    private int cozunurlukIndex = 0;
    private int ekranModuIndex = 0;
    private int kaliteIndex = 0;
    private int dilIndex = 0;
    private int aktifSekme = 0;

    void Start()
    {
        cozunurlukler = Screen.resolutions;
        cozunurlukIndex = Mathf.Max(0, cozunurlukler.Length - 1);
        kaliteIndex = QualitySettings.GetQualityLevel();

        SekmeButonRenkleriniAyarla();
        TumAyarlariYukle();
        SekmeAc(0);
    }

    private void SekmeButonRenkleriniAyarla()
    {
        Button[] butonlar = { sesSekmeBtn, goruntuSekmeBtn, kontrollerSekmeBtn, dilSekmeBtn };
        foreach (Button btn in butonlar)
        {
            if (btn == null) continue;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = aktifRenk;
            cb.pressedColor = aktifRenk;
            cb.selectedColor = aktifRenk;
            btn.colors = cb;
        }
    }

    public void AyarlariAc()
    {
        if (anaMenuPanel != null) anaMenuPanel.SetActive(false);
        if (ayarlarPanel != null) ayarlarPanel.SetActive(true);
        SekmeAc(0);
    }

    public void AyarlariKapat()
    {
        PlayerPrefs.Save();
        if (ayarlarPanel != null) ayarlarPanel.SetActive(false);
        if (anaMenuPanel != null) anaMenuPanel.SetActive(true);
    }

    public void SekmeAc(int index)
    {
        aktifSekme = index;

        if (sesPanel != null) sesPanel.SetActive(index == 0);
        if (goruntuPanel != null) goruntuPanel.SetActive(index == 1);
        if (kontrollerPanel != null) kontrollerPanel.SetActive(index == 2);
        if (dilPanel != null) dilPanel.SetActive(index == 3);

        if (sesSekmeYazi != null) sesSekmeYazi.color = index == 0 ? aktifRenk : pasifRenk;
        if (goruntuSekmeYazi != null) goruntuSekmeYazi.color = index == 1 ? aktifRenk : pasifRenk;
        if (kontrollerSekmeYazi != null) kontrollerSekmeYazi.color = index == 2 ? aktifRenk : pasifRenk;
        if (dilSekmeYazi != null) dilSekmeYazi.color = index == 3 ? aktifRenk : pasifRenk;
    }

    // --- SES ---
    public void AnaSesDegisti(float val)
    {
        AudioListener.volume = val;
        if (anaSesYuzde != null) anaSesYuzde.text = Mathf.RoundToInt(val * 100f) + "%";
        PlayerPrefs.SetFloat("Ayar_AnaSes", val);
    }

    public void MuzikDegisti(float val)
    {
        if (muzikYuzde != null) muzikYuzde.text = Mathf.RoundToInt(val * 100f) + "%";
        PlayerPrefs.SetFloat("Ayar_Muzik", val);
    }

    public void SfxDegisti(float val)
    {
        if (sfxYuzde != null) sfxYuzde.text = Mathf.RoundToInt(val * 100f) + "%";
        PlayerPrefs.SetFloat("Ayar_Sfx", val);
    }

    public void DiyalogDegisti(float val)
    {
        if (diyalogYuzde != null) diyalogYuzde.text = Mathf.RoundToInt(val * 100f) + "%";
        PlayerPrefs.SetFloat("Ayar_Diyalog", val);
    }

    public void RadyoSesiDegisti(bool state)
    {
        PlayerPrefs.SetInt("Ayar_RadyoSesi", state ? 1 : 0);
    }

    // --- GÖRÜNTÜ ---
    public void CozunurlukDegistir(int yon)
    {
        if (cozunurlukler == null || cozunurlukler.Length == 0) return;
        cozunurlukIndex = (cozunurlukIndex + yon + cozunurlukler.Length) % cozunurlukler.Length;
        Resolution r = cozunurlukler[cozunurlukIndex];
        Screen.SetResolution(r.width, r.height, ekranModuIndex == 0);
        if (cozunurlukDegerYazi != null) cozunurlukDegerYazi.text = r.width + " x " + r.height;
        PlayerPrefs.SetInt("Ayar_Cozunurluk", cozunurlukIndex);
    }

    public void EkranModuDegistir(int yon)
    {
        ekranModuIndex = (ekranModuIndex + yon + 2) % 2;
        bool tamEkran = ekranModuIndex == 0;
        Screen.fullScreen = tamEkran;
        if (ekranModuDegerYazi != null) ekranModuDegerYazi.text = tamEkran ? "Tam Ekran" : "Pencere";
        PlayerPrefs.SetInt("Ayar_EkranModu", ekranModuIndex);
    }

    public void VsyncDegistir(bool state)
    {
        QualitySettings.vSyncCount = state ? 1 : 0;
        PlayerPrefs.SetInt("Ayar_Vsync", state ? 1 : 0);
    }

    public void KaliteDegistir(int yon)
    {
        string[] isimler = QualitySettings.names;
        if (isimler.Length == 0) return;
        kaliteIndex = (kaliteIndex + yon + isimler.Length) % isimler.Length;
        QualitySettings.SetQualityLevel(kaliteIndex);
        if (kaliteDegerYazi != null) kaliteDegerYazi.text = isimler[kaliteIndex];
        PlayerPrefs.SetInt("Ayar_Kalite", kaliteIndex);
    }

    // --- KONTROLLER ---
    public void HassasiyetDegisti(float val)
    {
        if (hassasiyetDegerYazi != null) hassasiyetDegerYazi.text = val.ToString("0.00");
        PlayerPrefs.SetFloat("Ayar_Hassasiyet", val);
    }

    public void TersYEkseniDegisti(bool state)
    {
        PlayerPrefs.SetInt("Ayar_TersY", state ? 1 : 0);
    }

    // --- DÝL ---
    public void DilDegistir(int yon)
    {
        if (diller == null || diller.Length == 0) return;
        dilIndex = (dilIndex + yon + diller.Length) % diller.Length;
        if (dilDegerYazi != null) dilDegerYazi.text = diller[dilIndex];
        PlayerPrefs.SetInt("Ayar_Dil", dilIndex);
    }

    // --- SIFIRLA ---
    public void VarsayilanlaraSifirla()
    {
        if (aktifSekme == 0)
        {
            if (anaSesSlider != null) anaSesSlider.value = 0.82f;
            if (muzikSlider != null) muzikSlider.value = 0.68f;
            if (sfxSlider != null) sfxSlider.value = 0.74f;
            if (diyalogSlider != null) diyalogSlider.value = 0.90f;
            if (radyoSesiToggle != null) radyoSesiToggle.isOn = true;
        }
        else if (aktifSekme == 1)
        {
            ekranModuIndex = 0;
            Screen.fullScreen = true;
            if (ekranModuDegerYazi != null) ekranModuDegerYazi.text = "Tam Ekran";
            if (vsyncToggle != null) vsyncToggle.isOn = true;
            kaliteIndex = Mathf.Clamp(QualitySettings.names.Length - 1, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(kaliteIndex);
            if (kaliteDegerYazi != null && QualitySettings.names.Length > 0) kaliteDegerYazi.text = QualitySettings.names[kaliteIndex];
        }
        else if (aktifSekme == 2)
        {
            if (hassasiyetSlider != null) hassasiyetSlider.value = 0.18f;
            if (tersYEkseniToggle != null) tersYEkseniToggle.isOn = false;
        }
        else if (aktifSekme == 3)
        {
            dilIndex = 0;
            if (dilDegerYazi != null && diller.Length > 0) dilDegerYazi.text = diller[0];
            PlayerPrefs.SetInt("Ayar_Dil", 0);
        }
        PlayerPrefs.Save();
    }

    private void TumAyarlariYukle()
    {
        float anaSes = PlayerPrefs.GetFloat("Ayar_AnaSes", 0.82f);
        float muzik = PlayerPrefs.GetFloat("Ayar_Muzik", 0.68f);
        float sfx = PlayerPrefs.GetFloat("Ayar_Sfx", 0.74f);
        float diyalog = PlayerPrefs.GetFloat("Ayar_Diyalog", 0.90f);
        bool radyo = PlayerPrefs.GetInt("Ayar_RadyoSesi", 1) == 1;

        if (anaSesSlider != null) anaSesSlider.value = anaSes;
        AnaSesDegisti(anaSes);
        if (muzikSlider != null) muzikSlider.value = muzik;
        MuzikDegisti(muzik);
        if (sfxSlider != null) sfxSlider.value = sfx;
        SfxDegisti(sfx);
        if (diyalogSlider != null) diyalogSlider.value = diyalog;
        DiyalogDegisti(diyalog);
        if (radyoSesiToggle != null) radyoSesiToggle.isOn = radyo;

        ekranModuIndex = PlayerPrefs.GetInt("Ayar_EkranModu", 0);
        Screen.fullScreen = ekranModuIndex == 0;
        if (ekranModuDegerYazi != null) ekranModuDegerYazi.text = ekranModuIndex == 0 ? "Tam Ekran" : "Pencere";

        bool vsync = PlayerPrefs.GetInt("Ayar_Vsync", 1) == 1;
        QualitySettings.vSyncCount = vsync ? 1 : 0;
        if (vsyncToggle != null) vsyncToggle.isOn = vsync;

        kaliteIndex = PlayerPrefs.GetInt("Ayar_Kalite", QualitySettings.GetQualityLevel());
        if (QualitySettings.names.Length > 0)
        {
            kaliteIndex = Mathf.Clamp(kaliteIndex, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(kaliteIndex);
            if (kaliteDegerYazi != null) kaliteDegerYazi.text = QualitySettings.names[kaliteIndex];
        }

        if (cozunurlukler != null && cozunurlukler.Length > 0)
        {
            cozunurlukIndex = Mathf.Clamp(PlayerPrefs.GetInt("Ayar_Cozunurluk", cozunurlukler.Length - 1), 0, cozunurlukler.Length - 1);
            if (cozunurlukDegerYazi != null)
                cozunurlukDegerYazi.text = cozunurlukler[cozunurlukIndex].width + " x " + cozunurlukler[cozunurlukIndex].height;
        }

        float hassasiyet = PlayerPrefs.GetFloat("Ayar_Hassasiyet", 0.18f);
        bool tersY = PlayerPrefs.GetInt("Ayar_TersY", 0) == 1;
        if (hassasiyetSlider != null) hassasiyetSlider.value = hassasiyet;
        HassasiyetDegisti(hassasiyet);
        if (tersYEkseniToggle != null) tersYEkseniToggle.isOn = tersY;

        dilIndex = Mathf.Clamp(PlayerPrefs.GetInt("Ayar_Dil", 0), 0, diller.Length - 1);
        if (dilDegerYazi != null && diller.Length > 0) dilDegerYazi.text = diller[dilIndex];
    }
}