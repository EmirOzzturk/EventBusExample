using System;
using UnityEngine;

public class TileSocket : MonoBehaviour
{
    // Inspector'dan ayarlanabilir ayarlar
    [Tooltip("Normal durumdaki soket rengi.")]
    public Color normalColor = Color.white;
    
    [Tooltip("Objenin tam oturduğundaki (ortaladığındaki) renk.")]
    public Color snappedColor = Color.white; // Yeni renk tanımı
    
    [Tooltip("Objenin merkezinin soket merkezine olan maksimum kabul edilebilir uzaklığı (ortalama toleransı).")]
    public float snapTolerance = 0.1f; // Ayarlanabilir tolerans (Unity birimi)

    [Tooltip("Sadece bu tag'a sahip objeler etkileşime girmesini sağlar.")]
    public string targetTag = "Tile"; 

    public SpriteRenderer spriteRenderer;
    private bool isSnapped = false; // Objenin şu anda oturduğunu takip eder


    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag(targetTag))
            return;

        Vector2 socketCenter = transform.position;
        Vector2 otherCenter = other.transform.position;
        
        
        float distance = Vector2.Distance(socketCenter, otherCenter);

        if (distance <= snapTolerance)
        {
            other.transform.position = socketCenter;
            
            if (!isSnapped) // Yeni oturduysa
            {
                // Rengi değiştir ve olayı çağır
                spriteRenderer.color = snappedColor;
                isSnapped = true;
                
                // Burası, "ortalama tamamlandığında" yapmak istediğiniz işlemleri çağıracağınız yerdir.
                OnTileSnapped(other.gameObject); 
            }
        }
        else
        {
            if (isSnapped) // Önce ortalanmış ama şimdi ayrılıyorsa
            {
                // Rengi normale döndür ve durumu sıfırla
                spriteRenderer.color = normalColor;
                isSnapped = false;
            }
        }
    }

    // Başka bir obje trigger alanından çıktığında çağrılır
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            // Alan tamamen terk edildiğinde rengi normale döndür
            spriteRenderer.color = normalColor;
            isSnapped = false;
        }
    }

    // Ortalamanın başarılı olduğu an çağrılacak metod (Olay)
    private void OnTileSnapped(GameObject snappedTile)
    {
        Debug.Log(snappedTile.name + " objesi, " + gameObject.name + " soketine tam oturdu!");
        // Buraya isterseniz objeyi tam merkeze kilitleme kodunu da ekleyebilirsiniz:
        // snappedTile.transform.position = transform.position; 
    }
}