using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuKontrol : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject anaMenuPanel;
    public GameObject ayarlarPanel;
    public GameObject onayPanel;
    public GameObject slotSecimPanel;

    [Header("Ana Menü Butonlarý")]
    public Button devamEtBtn;
    public bool kayitYoksaGizle = true;

    [Header("Slot Butonlarý ve Tarih Yazýlarý (3 Slot)")]
    public Button[] slotButonlari;
    public TMP_Text[] slotTarihYazilari;

    [Header("Onay Penceresi Yazýsý")]
    public TMP_Text onayMesajYazisi;

    [Header("Sahne Geçiþ Ayarý")]
    public bool yeniOyundaSahneYukle = false;
    public int oyunSahnesiIndex = 1;

    private bool yeniOyunModu = false;
    private int seciliSlot = 1;

    private const int SLOT_SAYISI = 3;
    private const string AKTIF_SLOT_KEY = "AktifKayitSlotu";

    void Start()
    {
        if (anaMenuPanel != null) anaMenuPanel.SetActive(true);
        if (ayarlarPanel != null) ayarlarPanel.SetActive(false);
        if (onayPanel != null) onayPanel.SetActive(false);
        if (slotSecimPanel != null) slotSecimPanel.SetActive(false);

        DevamEtGuncelle();
        SlotEtiketleriniGuncelle();
    }

    private string SlotVarAnahtari(int slotNo)
    {
        return "OyunKaydiVar_Slot_" + slotNo;
    }

    private string SlotTarihAnahtari(int slotNo)
    {
        return "KayitTarih_Slot_" + slotNo;
    }

    public bool SlotKayitVarMi(int slotNo)
    {
        return PlayerPrefs.GetInt(SlotVarAnahtari(slotNo), 0) == 1;
    }

    public string SlotTarihiniGetir(int slotNo)
    {
        return PlayerPrefs.GetString(SlotTarihAnahtari(slotNo), "");
    }

    public static void SlotKaydet(int slotNo)
    {
        string simdi = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        PlayerPrefs.SetInt("OyunKaydiVar_Slot_" + slotNo, 1);
        PlayerPrefs.SetString("KayitTarih_Slot_" + slotNo, simdi);
        PlayerPrefs.Save();
    }

    public bool HerhangiBirKayitVarMi()
    {
        for (int i = 1; i <= SLOT_SAYISI; i++)
        {
            if (SlotKayitVarMi(i))
                return true;
        }
        return false;
    }

    public void DevamEtGuncelle()
    {
        bool varMi = HerhangiBirKayitVarMi();
        if (devamEtBtn == null) return;

        devamEtBtn.interactable = varMi;
        devamEtBtn.gameObject.SetActive(kayitYoksaGizle ? varMi : true);
    }

    public void SlotEtiketleriniGuncelle()
    {
        if (slotTarihYazilari == null) return;

        for (int i = 0; i < slotTarihYazilari.Length; i++)
        {
            int slotNo = i + 1;
            if (slotTarihYazilari[i] != null)
            {
                if (SlotKayitVarMi(slotNo))
                {
                    string tarih = SlotTarihiniGetir(slotNo);
                    slotTarihYazilari[i].text = string.IsNullOrEmpty(tarih) ? "KAYITLI" : tarih;
                }
                else
                {
                    slotTarihYazilari[i].text = "BOÞ";
                }
            }
        }
    }

    // --- ANA MENÜ AKIÞI ---
    public void DevamEt()
    {
        if (!HerhangiBirKayitVarMi()) return;

        yeniOyunModu = false;
        SlotEtiketleriniGuncelle();
        if (slotSecimPanel != null)
            slotSecimPanel.SetActive(true);
    }

    public void YeniOyun()
    {
        yeniOyunModu = true;
        SlotEtiketleriniGuncelle();

        // Sahne deðiþtirmeden ayný ekrandaki slot ekranýný aç
        if (slotSecimPanel != null)
            slotSecimPanel.SetActive(true);
    }

    public void SlotSecimKapat()
    {
        if (slotSecimPanel != null)
            slotSecimPanel.SetActive(false);
    }

    public void SlotSecildi(int slotNo)
    {
        seciliSlot = Mathf.Clamp(slotNo, 1, SLOT_SAYISI);

        if (yeniOyunModu)
        {
            if (SlotKayitVarMi(seciliSlot))
            {
                string tarih = SlotTarihiniGetir(seciliSlot);
                if (onayMesajYazisi != null)
                    onayMesajYazisi.text = $"Slot {seciliSlot} ({tarih}) kaydýnýn üzerine yeni oyun baþlatýlsýn mý?";

                if (onayPanel != null)
                    onayPanel.SetActive(true);
            }
            else
            {
                SlotYeniOyunBaslat(seciliSlot);
            }
        }
        else
        {
            if (!SlotKayitVarMi(seciliSlot)) return;

            PlayerPrefs.SetInt(AKTIF_SLOT_KEY, seciliSlot);
            PlayerPrefs.Save();
            SceneManager.LoadScene(oyunSahnesiIndex);
        }
    }

    public void OnayEvet()
    {
        SlotYeniOyunBaslat(seciliSlot);
    }

    public void OnayHayir()
    {
        if (onayPanel != null)
            onayPanel.SetActive(false);
    }

    private void SlotYeniOyunBaslat(int slotNo)
    {
        PlayerPrefs.DeleteKey(SlotVarAnahtari(slotNo));
        PlayerPrefs.DeleteKey(SlotTarihAnahtari(slotNo));
        PlayerPrefs.SetInt(AKTIF_SLOT_KEY, slotNo);
        PlayerPrefs.Save();

        if (onayPanel != null)
            onayPanel.SetActive(false);

        if (yeniOyundaSahneYukle)
        {
            SceneManager.LoadScene(oyunSahnesiIndex);
        }
    }

    // --- DÝÐER MENÜLER ---
    public void AyarlariAc()
    {
        if (anaMenuPanel != null) anaMenuPanel.SetActive(false);
        if (ayarlarPanel != null) ayarlarPanel.SetActive(true);

        AyarlarSekmeKontrol ayarKontrol = FindObjectOfType<AyarlarSekmeKontrol>();
        if (ayarKontrol != null)
            ayarKontrol.SekmeAc(0);
    }

    public void AyarlariKapat()
    {
        if (ayarlarPanel != null) ayarlarPanel.SetActive(false);
        if (anaMenuPanel != null) anaMenuPanel.SetActive(true);
    }

    public void Cikis()
    {
        Application.Quit();
    }
}