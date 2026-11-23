using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Hitbox : MonoBehaviour
{

    public Vector3 PoolSpot = new Vector3(-250, -250, -250);

    public float Damage = 5f;

    public float LifeTime = 0.25f;

    public bool DoDestroy=true;
    public bool DoObjectPool=false;
    


    public bool DestroyOnHit = false;
    public GameObject ObjToDestroy=null;

    public bool InflictDOT=false;
    public float DOTDamage = 0f;
    public float DOTTime = 0f;


    public bool LifeSteal=false;

    public bool Stay = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        if (ObjToDestroy == null) {

            ObjToDestroy = gameObject;
        
        }


        StartCoroutine(DestoryAfterTime());

    }


    public void OnEnable()
    {
        if (ObjToDestroy == null)
        {

            ObjToDestroy = gameObject;

        }


        StartCoroutine(DestoryAfterTime());

    }

    // Update is called once per frame
    void Update()
    {
        


    }


    public IEnumerator DestoryAfterTime()
    {
        yield return new WaitForSeconds(LifeTime);

        if (DoDestroy)
        {
            Destroy(ObjToDestroy);
        }

        else if (DoObjectPool) { 
        
            ObjToDestroy.transform.position = PoolSpot;
            ObjToDestroy.SetActive(false);
        
        }

    }

    public virtual void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Enemy") && !Stay) {


            EnemyParent EP = other.GetComponent<EnemyParent>();

            EP.TakeDamage(Damage);

            if (InflictDOT) {

               EP.ApplyDOT(DOTDamage,DOTTime);
            
            }


            if (LifeSteal) {

                PlayerHealthHandler PHH = FindAnyObjectByType<PlayerHealthHandler>();

                PHH.HealHP(Damage / 7.5f);

            }






            if (DestroyOnHit && DoDestroy) { 
            
                Destroy(ObjToDestroy);
            
            }

            else if (DestroyOnHit && DoObjectPool)
            {

                ObjToDestroy.transform.position = PoolSpot;
                ObjToDestroy.SetActive(false);

            }

        }




    }




    public virtual void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Enemy") && Stay)
        {


            EnemyParent EP = other.GetComponent<EnemyParent>();

            EP.TakeDamage(Damage);

            if (InflictDOT)
            {

                EP.ApplyDOT(DOTDamage, DOTTime);

            }


            if (LifeSteal)
            {

                PlayerHealthHandler PHH = FindAnyObjectByType<PlayerHealthHandler>();

                PHH.HealHP(Damage / 7.5f);

            }






            if (DestroyOnHit && DoDestroy)
            {

                Destroy(ObjToDestroy);

            }

            else if (DestroyOnHit && DoObjectPool)
            {

                ObjToDestroy.transform.position = PoolSpot;
                ObjToDestroy.SetActive(false);

            }

        }




    }

}
