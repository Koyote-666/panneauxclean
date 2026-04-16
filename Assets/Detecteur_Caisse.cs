using UnityEngine;
using System.Collections.Generic;

public class Detecteur_Caisse : MonoBehaviour
{
    [SerializeField] private ResultPanel resultPanel;
    private List<GameObject> panneauxDansBoite = new List<GameObject>();
    
    // Tags à définir dans Unity
    private const string CORRECT_TAG = "PanneauCorrect";
    private const string INCORRECT_TAG = "PanneauFaux";
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(CORRECT_TAG) || other.CompareTag(INCORRECT_TAG))
        {
            if (!panneauxDansBoite.Contains(other.gameObject))
            {
                panneauxDansBoite.Add(other.gameObject);
            }
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (panneauxDansBoite.Contains(other.gameObject))
        {
            panneauxDansBoite.Remove(other.gameObject);
        }
    }
    
    public void ValiderSelection()
    {
        int correctCount = 0;
        int incorrectCount = 0;
        List<string> correctPanels = new List<string>();
        List<string> incorrectPanels = new List<string>();
        
        foreach (GameObject panneau in panneauxDansBoite)
        {
            if (panneau.CompareTag(CORRECT_TAG))
            {
                correctCount++;
                correctPanels.Add(panneau.name);
            }
            else if (panneau.CompareTag(INCORRECT_TAG))
            {
                incorrectCount++;
                incorrectPanels.Add(panneau.name);
            }
        }
        
        // Vérifier si c'est 100% (4 corrects et 0 incorrect)
        bool isPerfect = (correctCount == 4 && incorrectCount == 0);
        
        // Afficher le panneau de résultats
        resultPanel.AfficherResultats(correctPanels, incorrectPanels, isPerfect);
    }
}