using System;
using Unity.VisualScripting;
using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public Vector3 dir;
    public float timeToReset;
    public string enemyTag;
    public Action OnHitTarget;

    public void StartProjectile()
    {
        CancelInvoke();
        Invoke(nameof(BulletReset), timeToReset);
    }

    void BulletReset()
    {
        gameObject.SetActive(false);
        OnHitTarget = null;
    }

    public void Update()
    {
        transform.Translate(dir * Time.deltaTime);
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(enemyTag))
        {
            Destroy(collision.gameObject);
            OnHitTarget?.Invoke();
            BulletReset();

        }
    }
}
