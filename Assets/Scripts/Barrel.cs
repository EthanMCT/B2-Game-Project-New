using UnityEngine;

public class Barrel : MonoBehaviour
{
    private bool done;
    public GameObject explosion;

    private void Explode()
    {
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (done) return;

        if (other.gameObject.layer == LayerMask.NameToLayer("Player Attack"))
        {
            done = true;

            GameObject explosionInstance = Instantiate(explosion, transform.position, Quaternion.identity);
            Explosion explosionScript = explosionInstance.GetComponentInChildren<Explosion>();
            Bullet bulletScript = other.gameObject.GetComponent<Bullet>();

            //if (explosionScript != null && bulletScript != null && bulletScript.player != null)
            //{
                //explosionScript.player = bulletScript.player;
            //}

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (done || other.gameObject.layer != LayerMask.NameToLayer("Player Attack")) return;

        done = true;
        Invoke(nameof(Explode), 0.2f);
    }
}


