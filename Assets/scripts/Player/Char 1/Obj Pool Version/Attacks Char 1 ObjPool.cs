using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttacksChar1ObjPool : AttackParent
{

    private UpgradeHandler Upgrades;
    private AttackHandler AH;


    public Vector3 SpotToHoldPools = new Vector3 (-250, -250, -250);

    public bool DidFinalUpgrade1 = false;
    public bool DidFinalUpgrade2 = false;
    public bool DidUltimateUpgrade = false;


    [Header("Main Attack stuff")]

    public Transform BiteSpot;
    public Transform BiteProjectionSpot;
    public GameObject BitePrefab;


    public List<GameObject> BitePool = new List<GameObject>();
    public int BitePoolIndex = 0;
    public int BitesToPool = 2;

    public float MainAttackDownTime = 0.5f;


    public bool DidMainUpgrade1 = false;
    public bool DidMainUpgrade2 = false;
    public bool DidMainUpgrade3 = false;
    public bool DidMainUpgrade4 = false;


    [Header("Main Attack Upgrade Changes")]

    public float MainUpgrade1DamageIncrease = 3f;
    public float MainUpgrade1SizeIncrease = 1f;
    public float MainUpgrade2DamageIncrease = 2f;
    public float MainUpgrade3ProjectionDamageMult = 0.75f;
    public float MainUpgrade3ProjectionSizeIncrease = 1f;
    public float MainUpgrade4DamageIncrease = 3f;
    public float MainUltimateUpgradeFireDamageIncrease = 2f;

    
    [Header("Secondary Attack stuff")]
    public Transform FireSpot;
    public GameObject FirePrefab;
    public GameObject FireballBigPrefab;
    public GameObject FireballSmallPrefab;
    public float SecondaryAttackDownTime = 0.5f;

    public List<GameObject> FireBreathPool = new List<GameObject>();
    public int FireBreathPoolIndex = 0;
    public int FireBreathsToPool = 1;


    public List<GameObject> BigFirePool = new List<GameObject>();
    public int BigFirePoolIndex = 0;
    public int BigFiresToPool = 1;


    public List<GameObject> SmallFirePool = new List<GameObject>();
    public int SmallFirePoolIndex = 0;
    public int SmallFiresToPool = 8;


    public bool DidSecondaryUpgrade1 = false;
    public bool DidSecondaryUpgrade2 = false;
    public bool DidSecondaryUpgrade3 = false;
    public bool DidSecondaryUpgrade4 = false;

    [Header("Secondary Attack Upgrade Changes")]

    public float SecondaryUpgrade1DamageIncrease = 3f;
    public float SecondaryUpgrade2SizeIncrease = 1f;
    public float SecondaryUpgrade2DamageIncrease = 2f;
    public float SecondaryUpgrade3FireballCount = 4f;
    public float SecondaryUpgrade3FireballSpeed = 4f;
    public float SecondaryUpgrade3FireballLifeTime = 1f;
    public float SecondaryUpgrade3SizeChange = 0.5f;
    public float SecondaryUpgrade3ArcSize = 180f;
    public float SecondaryUpgrade4DamageIncrease = 3f;
    public float SecondaryUpgrade4SizeIncrease = 3f;
    public float SecondaryUpgrade4FireballSizeIncrease = 3f;
    public float SecondaryUltimateUpgradeDotIncrease = 2f;


    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Upgrades = GetComponent<UpgradeHandler>();
        AH = GetComponent<AttackHandler>();

        StartCoroutine(SpawnObjsToPool());



    }


    public IEnumerator SpawnObjsToPool() { 
        

        for (int i = 0; i < BitesToPool; i++) {

            GameObject obj = Instantiate(BitePrefab, SpotToHoldPools, Quaternion.identity);

            BitePool.Add(obj);
        }

        for (int i = 0; i < FireBreathsToPool; i++)
        {

            GameObject obj = Instantiate(FirePrefab, SpotToHoldPools, Quaternion.identity);

            FireBreathPool.Add(obj);

        }


        for (int i = 0; i < FireBreathsToPool; i++)
        {

            GameObject obj = Instantiate(FirePrefab, SpotToHoldPools, Quaternion.identity);

            FireBreathPool.Add(obj);

        }

        for (int i = 0; i < BigFiresToPool; i++)
        {

            GameObject obj = Instantiate(FireballBigPrefab, SpotToHoldPools, Quaternion.identity);

            BigFirePool.Add(obj);

        }

        for (int i = 0; i < SmallFiresToPool; i++)
        {

            GameObject obj = Instantiate(FireballSmallPrefab, SpotToHoldPools, Quaternion.identity);

            SmallFirePool.Add(obj);

        }

        yield return null;


    }



    // Update is called once per frame
    void Update()
    {
        




    }




    public void UpdateUpgrades() {


        if (Upgrades.MainUpgrade1 && !DidMainUpgrade1) {
            DidMainUpgrade1 = true;
            foreach (var obj in BitePool) {


                Hitbox BiteScript = obj.GetComponent<Hitbox>();

                BiteScript.Damage += MainUpgrade1DamageIncrease;

                Vector3 BaseSize = obj.transform.localScale;

                Vector3 NewSize = new Vector3(BaseSize.x + MainUpgrade1SizeIncrease, BaseSize.y + MainUpgrade1SizeIncrease, BaseSize.z + MainUpgrade1SizeIncrease);

                obj.transform.localScale = NewSize;


            }
        
        
        }

        if (Upgrades.MainUpgrade2 && !DidMainUpgrade2) {

            DidMainUpgrade2 = true;

            foreach (var obj in BitePool)
            {

                Hitbox BiteScript = obj.GetComponent<Hitbox>();

                BiteScript.Damage += MainUpgrade2DamageIncrease;
                BiteScript.InflictDOT = true;


            }

        }


        if (Upgrades.MainUpgrade3 && !DidMainUpgrade3)
        {
            DidMainUpgrade3 = true;

            int index = BitePoolIndex;
            index++;


            if (index >= BitePool.Count)
            {

                index = 0;

            }

            GameObject obj = BitePool[index];



            Hitbox BiteProjectionScript = obj.GetComponent<Hitbox>();

            BiteProjectionScript.Damage *= MainUpgrade3ProjectionDamageMult;



            Vector3 BaseSize = obj.transform.localScale;

            Vector3 NewSize = new Vector3(BaseSize.x + MainUpgrade3ProjectionSizeIncrease, BaseSize.y + MainUpgrade3ProjectionSizeIncrease, BaseSize.z + MainUpgrade3ProjectionSizeIncrease);

            obj.transform.localScale = NewSize;




        }


        if (Upgrades.MainUpgrade4 && !DidMainUpgrade4)
        {
            DidMainUpgrade4 = true;


            foreach (var obj in BitePool)
            {
                Hitbox BiteScript = obj.GetComponent<Hitbox>();

                BiteScript.Damage += MainUpgrade4DamageIncrease;

                BiteScript.LifeSteal = true;


            }

        }




        if (Upgrades.SecondaryUpgrade1 && !DidSecondaryUpgrade1) {
            DidSecondaryUpgrade1 = true;

            foreach (var obj in FireBreathPool) {

                Hitbox FireScript = obj.GetComponent<Hitbox>();

                FireScript.Damage += SecondaryUpgrade1DamageIncrease;

               // BigFireBall = Instantiate(FireballBigPrefab, FireSpot.position, FireSpot.rotation);

               


            }
        
        
        }



        if (Upgrades.SecondaryUpgrade2 && !DidSecondaryUpgrade2)
        {
            DidSecondaryUpgrade2 = true;


            foreach (var obj in FireBreathPool)
            {

                Hitbox FireScript = obj.GetComponent<Hitbox>();

                

                FireScript.Damage += SecondaryUpgrade2DamageIncrease;

                Vector3 BaseSize = obj.transform.localScale;

                Vector3 NewSize = new Vector3(BaseSize.x + SecondaryUpgrade2SizeIncrease, BaseSize.y + SecondaryUpgrade2SizeIncrease, BaseSize.z + SecondaryUpgrade2SizeIncrease);

                obj.transform.localScale = NewSize;


                



            }


        }

        if (Upgrades.SecondaryUpgrade3 && !DidSecondaryUpgrade3)
        {
            DidSecondaryUpgrade3 = true;


            foreach (var obj in SmallFirePool)
            {

                obj.transform.localScale *= SecondaryUpgrade3SizeChange;




            }


        }




        if (Upgrades.SecondaryUpgrade4 && !DidSecondaryUpgrade4)
        {
            DidSecondaryUpgrade4 = true;


            foreach (var obj in FireBreathPool)
            {

                Hitbox FireScript = obj.GetComponent<Hitbox>();

                FireScript.Damage += SecondaryUpgrade4DamageIncrease;

                Vector3 BaseSize = obj.transform.localScale;

                Vector3 NewSize = new Vector3(BaseSize.x + SecondaryUpgrade4SizeIncrease, BaseSize.y + SecondaryUpgrade4SizeIncrease, BaseSize.z + SecondaryUpgrade4SizeIncrease);

                obj.transform.localScale = NewSize;


            }


           

            if (Upgrades.SecondaryUpgrade2)
            {

                foreach (var obj in BigFirePool)
                {
                    Vector3 BigFireballBaseSize = obj.transform.localScale;

                    Vector3 BaseSize = obj.transform.localScale;


                    Vector3 NewBigFireballSize = new Vector3(BaseSize.x + SecondaryUpgrade4FireballSizeIncrease, BaseSize.y + SecondaryUpgrade4FireballSizeIncrease, BaseSize.z + SecondaryUpgrade4FireballSizeIncrease);

                    obj.transform.localScale = NewBigFireballSize;
                }
            }


            if (Upgrades.SecondaryUpgrade3)
            {


                foreach (var obj in SmallFirePool)
                {
                    Vector3 SmallFireballBaseSize = obj.transform.localScale;

                    Vector3 BaseSize = obj.transform.localScale;


                    Vector3 NewSmallFireballSize = new Vector3((BaseSize.x + SecondaryUpgrade4FireballSizeIncrease) / 2, (BaseSize.y + SecondaryUpgrade4FireballSizeIncrease) / 2, (BaseSize.z + SecondaryUpgrade4FireballSizeIncrease) / 2);

                    obj.transform.localScale = NewSmallFireballSize;
                }


            }

            




        }






        if (Upgrades.FinalUpgrade1&&!DidFinalUpgrade1)
        {
            DidFinalUpgrade1 = true;


            

        }


        if (Upgrades.FinalUpgrade2&&!DidFinalUpgrade2)
        {
            DidFinalUpgrade2 = true;




        }



        if (Upgrades.UltimateUpgrade&&!DidUltimateUpgrade) {

            DidUltimateUpgrade = true;
          
            foreach (var obj in BitePool)
            {
                Hitbox BiteScript = obj.GetComponent<Hitbox>();

                BiteScript.DOTDamage += MainUltimateUpgradeFireDamageIncrease;



            }


            foreach (var obj in BigFirePool) {

                obj.GetComponent<Hitbox>().DOTDamage += SecondaryUltimateUpgradeDotIncrease;


            }


            foreach (var obj in SmallFirePool)
            {

                obj.GetComponent<Hitbox>().DOTDamage += SecondaryUltimateUpgradeDotIncrease;


            }




        }


    }




    public override void MainAttack() {




        GameObject BiteObj = BitePool[BitePoolIndex];

        BiteObj.SetActive(true);
        
        

        BitePoolIndex++;
        if (BitePoolIndex >= BitePool.Count) { 
        
            BitePoolIndex = 0;
        
        }



        BiteObj.transform.parent = BiteSpot;

        BiteObj.transform.position = BiteSpot.position;
        BiteObj.transform.rotation = BiteSpot.rotation;

        Hitbox BiteScript = BiteObj.GetComponent<Hitbox>();

       


        if (Upgrades.MainUpgrade3)
        {



            GameObject BiteProjectionObj = BitePool[BitePoolIndex];

            BiteProjectionObj.SetActive(true);

            BitePoolIndex++;
            if (BitePoolIndex >= BitePool.Count)
            {

                BitePoolIndex = 0;

            }

            BiteProjectionObj.transform.parent = BiteProjectionSpot;
            BiteProjectionObj.transform.position = BiteProjectionSpot.position;
            BiteProjectionObj.transform.rotation = BiteProjectionSpot.rotation;


        }


            StartCoroutine(DownTimeWaiter(MainAttackDownTime));


    }



    public override void SecondaryAttack()
    {

        //GameObject FireObj = Instantiate(FirePrefab, FireSpot.position, FireSpot.rotation);




        GameObject FireObj = FireBreathPool[FireBreathPoolIndex];

        FireObj.SetActive(true);



        FireBreathPoolIndex++;
        if (FireBreathPoolIndex >= FireBreathPool.Count)
        {

            FireBreathPoolIndex = 0;

        }


        FireObj.transform.parent = FireSpot;
        FireObj.transform.position = FireSpot.position;
        FireObj.transform.rotation = FireSpot.rotation;

        Hitbox FireScript = FireObj.GetComponent<Hitbox>();



        GameObject BigFireBall = null;




        List<GameObject> SmallFireBalls = new List<GameObject>();

        
        if (Upgrades.SecondaryUpgrade1)
        {


            //BigFireBall = Instantiate(FireballBigPrefab, FireSpot.position, FireSpot.rotation);
            BigFireBall = BigFirePool[BigFirePoolIndex];

            BigFireBall.SetActive(true);
            BigFireBall.transform.position = FireSpot.position;
            BigFireBall.transform.rotation = FireSpot.rotation;

            BigFirePoolIndex++;
            if (BigFirePoolIndex >= BigFirePool.Count)
            {

                BigFirePoolIndex = 0;

            }


        }

        

        if (Upgrades.SecondaryUpgrade3)
        {




            for (int i = 0; i < SecondaryUpgrade3FireballCount; i++) {


               // GameObject SmallFireBall = Instantiate(FireballSmallPrefab, FireSpot.position, FireSpot.rotation);


                GameObject SmallFireBall = SmallFirePool[SmallFirePoolIndex];

                SmallFireBall.SetActive(true);
                SmallFireBall.transform.position = FireSpot.position;
                SmallFireBall.transform.rotation = FireSpot.rotation;


                SmallFirePoolIndex++;
                if (SmallFirePoolIndex >= SmallFirePool.Count)
                {

                    SmallFirePoolIndex = 0;

                }

                SmallFireBalls.Add(SmallFireBall);
                

                FireballScript FBS = SmallFireBall.GetComponent<FireballScript>();
                FBS.ForwardSpeed = SecondaryUpgrade3FireballSpeed;


                Hitbox HB = SmallFireBall.GetComponent <Hitbox>();
                HB.LifeTime = SecondaryUpgrade3FireballLifeTime;

              

            }


            int Amount = SmallFireBalls.Count;

            for (int i = 0; i < Amount; i++)
            {
                float Angle;


                if (Amount == 1)
                {
                    Angle = 0;


                }


                else
                {
                    Angle = Mathf.Lerp(-SecondaryUpgrade3ArcSize / 2f,SecondaryUpgrade3ArcSize / 2f,(float)i / (Amount - 1));


                }


                SmallFireBalls[i].transform.localRotation = transform.rotation * Quaternion.Euler(0, Angle, 0);


            }



        }



        StartCoroutine(DownTimeWaiter(SecondaryAttackDownTime));

    }



    public IEnumerator DownTimeWaiter(float Time) {

        AH.CanAttack = false;

        yield return new WaitForSeconds(Time);

        AH.CanAttack= true;


    
    }






}
