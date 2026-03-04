using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    private Collider _collider;
    private Rigidbody _rb;
    private Camera _camera;

    [SerializeField]
    private float _speed = 10f;
    private Vector3 _direction = Vector3.zero;

    [SerializeField]
    private float _jumpSpeed = 10f;
    private bool _canJump = true;
    private bool _performJump = false;

    [SerializeField]
    private Transform _grounCheckObject;
    [SerializeField]
    private Transform _weaponMount;

    [SerializeField]
    private Weapon _weapon;

    public static Player instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        _collider = GetComponent<Collider>();
        _rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        _camera = Camera.main;
        Cursor.lockState = CursorLockMode.Locked;
        var gun = Instantiate(_weapon.Gun, _weaponMount.position, new Quaternion(0, 0, 0, 0), gameObject.transform);
        gun.GetComponent<Gun>().Bullet = _weapon.Ammo;
    }
    void Update()
    {
        GetMoveInput();
        RotatePlayer();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }


    private void RotatePlayer()
    {
        float h = Input.GetAxis("Mouse X") * _speed;
        float v = Input.GetAxis("Mouse Y") * _speed;
        transform.Rotate(0, h, 0);
        _camera.transform.Rotate(-v, 0, 0);
    }

    private void GetMoveInput()
    {
        var x = Input.GetAxis("Horizontal") * _camera.transform.right;
        var y = Input.GetAxis("Vertical") * _camera.transform.forward;

        _direction = (x + y).normalized * _speed;
    }

    private void MovePlayer()
    {
        _rb.AddForce(_direction, ForceMode.Force);
    }
}