using UnityEngine;

public class Gun : MonoBehaviour
{
    [HideInInspector]
    public GameObject Bullet;
    [SerializeField]
    private Transform _muzzle;
    private bool _canShoot = true;

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            if (Bullet != null && _muzzle != null)
            {
                var ammo = Instantiate(Bullet, _muzzle.position, transform.parent.rotation);
            }
        }
    }
}