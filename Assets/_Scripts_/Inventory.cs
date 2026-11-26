public class Inventory
{

    public int PowerCell { get; private set; }
    public int CommPart { get; private set; }
    
    private readonly AmmoContainer _singleAmmoContainer;
    private readonly AmmoContainer _burstAmmoContainer;
    private readonly AmmoContainer _fullAutoAmmoContainer;
    
    // Constructor Of This Class 
    public Inventory(AmmoContainer singleAmmoContainer, AmmoContainer burstAmmoContainer, AmmoContainer fullAutoAmmoContainer)
    {
        _singleAmmoContainer = singleAmmoContainer;
        _burstAmmoContainer = burstAmmoContainer;
        _fullAutoAmmoContainer = fullAutoAmmoContainer;
        
        FillMagazine(_singleAmmoContainer);
        FillMagazine(_burstAmmoContainer);
        FillMagazine(_fullAutoAmmoContainer);
    }

    public int GetPowerCell() => PowerCell;
    public int GetCommPart() => CommPart;

    public void AddShipPart(ShipPartType partType)
    {
        switch (partType)
        {
            case ShipPartType.PowerCell:
                PowerCell++;
                break;
            case ShipPartType.CommPart:
                CommPart++;
                break;

        }
    }

    #region AmmoAndMagazine

    private void FillMagazine(AmmoContainer container)
    {
        container.currentMagazineAmmo = container.maxMagazineAmmoCount;
    }

    public AmmoContainer GetContainer(FireMode fireMode)
    {
        switch (fireMode)
        {
            case FireMode.Burst: return _burstAmmoContainer;
            
            case FireMode.FullAuto: return _fullAutoAmmoContainer;
            
            default: return _singleAmmoContainer;
        }
    }

    public bool HasAmmo(FireMode fireMode)
    {
        return GetContainer(fireMode).currentMagazineAmmo > 0;
    }

    public bool CanReload(FireMode fireMode , bool isShooting)
    {
        AmmoContainer container = GetContainer(fireMode);
        if (container.magazineCount > 0 && container.currentMagazineAmmo < container.maxMagazineAmmoCount && !isShooting)
        {
            return true;
        }
        return false;
    }

    public void UseBullet(FireMode fireMode)
    {
        GetContainer(fireMode).currentMagazineAmmo--;
    }
    
    
    public void AddReserveAmmo(int magazineCount, FireMode fireMode)    // Ammo pickup logic
    {
        GetContainer(fireMode).magazineCount += magazineCount;
    }
    
    public void Reload(FireMode fireMode)
    {
        GetContainer(fireMode).magazineCount--;
        GetContainer(fireMode).currentMagazineAmmo = GetContainer(fireMode).maxMagazineAmmoCount;
    }

    #endregion
}


[System.Serializable]
public class AmmoContainer
{
    public int magazineCount = 3;            // Number of magazines
    public int maxMagazineAmmoCount = 12;   // Maximum ammo per magazine
    public int currentMagazineAmmo = 12;   // Current ammo in the magazine
    public float damage = 1;              // Damage per shot
}