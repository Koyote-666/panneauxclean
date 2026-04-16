using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaisseDetection : MonoBehaviour
{
    [Header("Références")]
    public TableauScore tableauScore; // Référence au tableau d'affichage
    
    [Header("Compteurs")]
    private int panneauxCorrects = 0;
    private int panneauxFaux = 0;
    private int totalPanneaux = 0;
    
    [Header("Panneaux détectés")]
    private List<GameObject> panneauxDansLaCaisse = new List<GameObject>();
    
    private void OnTriggerEnter(Collider other)
    {
        // Vérifier si c'est un panneau et s'il n'est pas déjà compté
        if ((other.CompareTag("PanneauCorrect") || other.CompareTag("PanneauxFaux")) 
            && !panneauxDansLaCaisse.Contains(other.gameObject))
        {
            // Ajouter à la liste
            panneauxDansLaCaisse.Add(other.gameObject);
            totalPanneaux++;
            
            // Compter selon le type
            if (other.CompareTag("PanneauCorrect"))
            {
                panneauxCorrects++;
                Debug.Log("✅ Panneau CORRECT ajouté ! Total corrects: " + panneauxCorrects);
            }
            else if (other.CompareTag("PanneauxFaux"))
            {
                panneauxFaux++;
                Debug.Log("❌ Panneau FAUX ajouté ! Total faux: " + panneauxFaux);
            }
            
            // Mettre à jour le tableau de score
            MettreAJourScore();
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        // Si un panneau sort de la caisse, le retirer du compte
        if (panneauxDansLaCaisse.Contains(other.gameObject))
        {
            panneauxDansLaCaisse.Remove(other.gameObject);
            totalPanneaux--;
            
            if (other.CompareTag("PanneauCorrect"))
            {
                panneauxCorrects--;
                Debug.Log("Panneau correct retiré");
            }
            else if (other.CompareTag("PanneauxFaux"))
            {
                panneauxFaux--;
                Debug.Log("Panneau faux retiré");
            }
            
            MettreAJourScore();
        }
    }
    
    private void MettreAJourScore()
    {
        if (tableauScore != null)
        {
            tableauScore.AfficherScore(panneauxCorrects, panneauxFaux, totalPanneaux);
        }
    }
    
    // Méthode pour réinitialiser
    public void Reinitialiser()
    {
        panneauxCorrects = 0;
        panneauxFaux = 0;
        totalPanneaux = 0;
        panneauxDansLaCaisse.Clear();
        MettreAJourScore();
    }
}