using System;
using UnityEngine;

public class KayitTest : MonoBehaviour
{
    [ContextMenu("Slot 1'e Sahte Kayýt Ekle")]
    public void Slot1KayitEkle()
    {
        string simdi = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        PlayerPrefs.SetInt("OyunKaydiVar_Slot_1", 1);
        PlayerPrefs.SetString("KayitTarih_Slot_1", simdi);
        PlayerPrefs.Save();
        Debug.Log("Slot 1 kaydý eklendi: " + simdi);

        MenuKontrol menu = FindObjectOfType<MenuKontrol>();
        if (menu != null)
        {
            menu.DevamEtGuncelle();
            menu.SlotEtiketleriniGuncelle();
        }
    }

    [ContextMenu("Tüm Kayýtlarý Sil")]
    public void TumKayitlariSil()
    {
        for (int i = 1; i <= 3; i++)
        {
            PlayerPrefs.DeleteKey("OyunKaydiVar_Slot_" + i);
            PlayerPrefs.DeleteKey("KayitTarih_Slot_" + i);
        }
        PlayerPrefs.Save();
        Debug.Log("Tüm slot kayýtlarý silindi.");

        MenuKontrol menu = FindObjectOfType<MenuKontrol>();
        if (menu != null)
        {
            menu.DevamEtGuncelle();
            menu.SlotEtiketleriniGuncelle();
        }
    }
}