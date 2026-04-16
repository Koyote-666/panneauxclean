using UnityEngine;

public class FinButton : MonoBehaviour
{
    [SerializeField] private BoxValidator boxValidator;
    
    public void OnFinButtonClicked()
    {
        boxValidator.ValiderSelection();
    }
}

internal class BoxValidator
{
    public void ValiderSelection()
    {
    }
}