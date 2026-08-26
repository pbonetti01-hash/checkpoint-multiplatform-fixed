using System;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Vector3 dir;
    public Transform bulletSpawnPoint;
    public PoolManager poolManager;
    public int countDeath;
    public bool isPlaying = false;

    public void Update()
    {
        if (isPlaying == true)
        {
            Move();
            Shoot();
        }
    }

    private void Move()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(-dir *  Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(dir * Time.deltaTime);
        }
    }
    private void Shoot()
    {
        if (!Input.GetKeyDown(KeyCode.Mouse0)) return;

        var obj = poolManager.PooledGameObject();
        if (obj == null) return;

        obj.SetActive(true);
        obj.transform.SetParent(null);
        obj.transform.position = bulletSpawnPoint.position;
        

        var bullet = obj.GetComponent<BulletMove>();
        if (bullet != null)
        {
            bullet.OnHitTarget = CountDeaths;
            bullet.StartProjectile();
        }
    }

    void CountDeaths()
    {
        countDeath++;
        print("Death Number: " + countDeath);
    }
}
