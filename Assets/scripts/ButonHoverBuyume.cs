using UnityEngine;
using UnityEngine.EventSystems;

public class ButonHoverBuyume : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Büyüme Ayarlarý")]
    public float buyumeOrani = 1.08f; // %8 hafif büyüme
    public float hiz = 12f;

    private Vector3 orijinalBoyut;
    private Vector3 hedefBoyut;

    void Awake()
    {
        orijinalBoyut = transform.localScale;
        hedefBoyut = orijinalBoyut;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, hedefBoyut, Time.unscaledDeltaTime * hiz);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hedefBoyut = orijinalBoyut * buyumeOrani;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hedefBoyut = orijinalBoyut;
    }
}