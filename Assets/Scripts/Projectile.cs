    using System.Collections;
    using Unity.InferenceEngine;
    using UnityEngine;

    public class Projectile : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private LayerMask targetLayer;

        public float Lifetime { get; set; } = 5;

        public int Damage { get; set; } = 1;

        public bool isDestroying = false;
        public Animator animator;

        IEnumerator Start() 
        {
        Debug.Log("Projectile spawned. Lifetime: " + Lifetime);
        yield return new WaitForSeconds(Lifetime);

            
                BeginDestroy();


        Debug.Log("Projectile lifetime expired.");



    }

        private void BeginDestroy()
        {
            if (isDestroying)
                return;

            isDestroying = true;
            GetComponent<Animator>().Play("ProjectileHit");
        }

        public void DestroyProjectile() 
    {
        Destroy(gameObject);
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
        if(isDestroying) 
        {
            return;
        }
                 if(((1<<collision.gameObject.layer)&groundLayer) !=0) 
            {
            Debug.Log("Hit ground");

            BeginDestroy();
            return;
            }

            

        if (((1 << collision.gameObject.layer) & targetLayer) != 0)
        {
            Debug.Log("Hit player");
            Player2 player = collision.GetComponent<Player2>();

            if (player)
            {

                player.TakeDamage(Damage, transform);
                BeginDestroy();
            }
        }
    }
        
    }
