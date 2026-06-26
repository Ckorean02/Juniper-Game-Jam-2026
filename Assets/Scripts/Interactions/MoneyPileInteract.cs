using UnityEngine;

public class MoneyPileInteract : BaseInteractable
{
    [SerializeField] private GameObject moneyPileObject;
    public override void Interact()
    {
        Destroy(moneyPileObject);
    }
}
