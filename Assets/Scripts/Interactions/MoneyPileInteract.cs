using UnityEngine;

public class MoneyPileInteract : BaseInteractable
{
    [SerializeField] private GameObject moneyPileObject;

    private void Start()
    {
        moneyPileObject.SetActive(!GameFlags.moneyTaken);
    }

    public override void Interact()
    {
        moneyPileObject.SetActive(false);
        GameFlags.moneyTaken = true;

        SFXManager.Instance.PlaySound(SFXType.TakeMoney);
    }
}
