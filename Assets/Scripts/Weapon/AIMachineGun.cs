using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIMachineGun : MonoBehaviour
{
    public GameObject tracerPrefab;
    public Transform muzzle;
   
    public float tracerSpeed = 100f;
    public float tracerLifetime = 2.5f;

    public float range = 2000;
    public float firerate;


    private float hangtime;

    public PlayerControls player;

    // Start is called before the first frame update
    void Start()
    {
        range = 1000;
    }
    System.Collections.IEnumerator MoveTracer(
    GameObject tracer, Vector3 direction)
    {
        float timer = 0f;

        while (timer < tracerLifetime && tracer != null)
        {
            tracer.transform.position += direction * tracerSpeed * Time.deltaTime;

            timer += Time.deltaTime;

            yield return null;
        }

        if (tracer != null)
        {
            Destroy(tracer);
        }

    }

    // Update is called once per frame


    void Squeeze()
    {
        

            GameObject tracer = Instantiate(tracerPrefab, muzzle.position, Quaternion.LookRotation(muzzle.forward));

            StartCoroutine(MoveTracer(tracer, muzzle.forward));

            RaycastHit hit;


            Debug.Log("Raycast range: " + range);
            Debug.DrawRay(muzzle.position, muzzle.forward * range, Color.blue, 2f);
            if (UnityEngine.Physics.Raycast(muzzle.position, muzzle.forward, out hit, range))
            {
            if (hit.collider.CompareTag("player"))
            {
                Debug.Log("hit");
                player.phealth -= 1;
                
            }
            }
            else
            {
                

            }



        

    }
    void Update()
    {

    }

    public void AIFire()
    {
        Fire();
    }

    void Fire()
    {
        if (Time.time >= hangtime)
        {
            Squeeze();
            hangtime = Time.time + firerate;

        }

    }
}
