using UnityEngine;

public class SpreadBullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private int damage = 2; // Spread bullet lebih bertenaga
    [SerializeField] private float hitRadius = 1.3f; // Radius lebar karena berbentuk sebaran peluru

    private void Start()
    {
        Destroy(gameObject, 3f);
    }

    private void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);

        if (transform.position.y > 6.5f)
        {
            Destroy(gameObject);
            return;
        }

        // Cek tabrakan dengan musuh aktif (area lebar)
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

        // Cek tabrakan dengan meteor aktif (area lebar)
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
