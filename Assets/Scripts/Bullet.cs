using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 14f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitRadius = 0.6f;

    private void Start()
    {
        Destroy(gameObject, 3f);
    }

    private void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);

        // Hapus jika keluar batas atas layar
        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
            return;
        }

        // Cek tabrakan jarak dengan musuh aktif
        for (int i = 0; i < EnemyController.ActiveEnemies.Count; i++)
        {
            EnemyController enemy = EnemyController.ActiveEnemies[i];
            if (enemy != null)
            {
                float dist = Vector2.Distance(transform.position, enemy.transform.position);
                if (dist <= hitRadius)
                {
                    enemy.TakeDamage(damage);
                    Destroy(gameObject);
                    return;
                }
            }
        }

        // Cek tabrakan jarak dengan meteor aktif
        for (int i = 0; i < Meteor.ActiveMeteors.Count; i++)
        {
            Meteor meteor = Meteor.ActiveMeteors[i];
            if (meteor != null)
            {
                float dist = Vector2.Distance(transform.position, meteor.transform.position);
                if (dist <= hitRadius + 0.35f)
                {
                    meteor.TakeDamage(damage);
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        Meteor meteor = other.GetComponent<Meteor>();
        if (meteor != null)
        {
            meteor.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
    }
}
