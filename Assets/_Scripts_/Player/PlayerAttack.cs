using System;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Bullet bullet;
    private InputManager _inputs;

    [Header("Ammo & Magazine Settings")]
    [SerializeField] private float damage;
    [SerializeField] private AmmoContainer singleAmmoContainer;
    [SerializeField] private AmmoContainer burstAmmoContainer;
    [SerializeField] private AmmoContainer fullAutoAmmoContainer;
    [SerializeField] private FireMode currentFireMode; 
    private bool _isShooting;
    private bool _isReloading;
    public Inventory Inventory {get; private set;}
    
    #region State Queries

    public bool HasAmmo() => Inventory.HasAmmo(currentFireMode);
    
    private bool CanReload() => Inventory.CanReload(currentFireMode, _isShooting);
    
    public bool IsReloading() => _isReloading;  // This is just for returning correct data for PlayerAnimation class
    
    public float CurrentFireMode() => (float)currentFireMode;   // This is just for returning correct data for PlayerAnimation class

    #endregion
    
    private void Awake()
    {
        Inventory = new Inventory(singleAmmoContainer, burstAmmoContainer, fullAutoAmmoContainer); // Creating Inventory
    }

    private void Start()
    {
        _inputs = InputManager.Instance;
    }

    private void Update()
    {
        // Check if the player is trying to shoot and has ammo.
        // _isShooting is used to prevent reloading while the player is shooting.
        if (_inputs.AttackInputIsPressed() && HasAmmo())
        {
            _isShooting = true;
        }
        else if (CanReload() && !HasAmmo()) // Automatically start reloading when the magazine is empty.
        {
            _isReloading = true;
        }

        // Start reloading when the player manually presses the reload button.
        // CanReload() makes sure there is a magazine available and the current
        // magazine is not already full.
        if (CanReload() && _inputs.ReloadInput())
        {
            _isReloading = true;
        }
    }

    #region Animation Events Function
    
    // Reload() function just run on attack animation events
    private void Reload() => Inventory.Reload(currentFireMode);   
  
    
    private void Fire()  // Fire() function just run on attack animation event
    {
        if (HasAmmo()) // Was true 
        {
            firePoint.eulerAngles = new Vector3(0, firePoint.eulerAngles.y, firePoint.eulerAngles.z);
            
            Bullet spawnedBullet = Instantiate(bullet, firePoint.position, firePoint.rotation);
            
            spawnedBullet.SetDamageInfo(Inventory.GetContainer(currentFireMode).damage, transform);

            Inventory.UseBullet(currentFireMode);
        }
    } 
    
    public void IsShootingFalse() => _isShooting = false;    // IsShootingFalse() function just run on attack animation events
    public void IsReloadFalse() => _isReloading = false;    // IsReloadFalse() function just run on reload animation events
    
    #endregion
} 