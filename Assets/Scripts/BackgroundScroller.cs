using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 0.6f;
    [SerializeField] private float height = 11.76f;

    private void Update()
    {
        // Bergerak perlahan ke bawah untuk menciptakan efek pesawat menjelajah luar angkasa
        transform.Translate(Vector3.down * (scrollSpeed * Time.deltaTime), Space.World);

        // Jika sudah melewati batas bawah, pindah ke atas secara seamless
        if (transform.position.y <= -height)
        {
            transform.position += new Vector3(0f, height * 2f, 0f);
        }
    }
}
