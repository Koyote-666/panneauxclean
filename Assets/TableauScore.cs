using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Pour TextMeshPro

public class TableauScore : MonoBehaviour
{
    [Header("Textes UI")]
    public TextMeshPro texteCorrects;
    public TextMeshPro texteFaux;
    public TextMeshPro texteScore;
    public TextMeshPro texteResultat;
    
    [Header("Paramètres")]
    public int objectifTotal = 4; // Nombre de panneaux corrects attendus
    
    [Header("Couleurs")]
    public Color couleurReussite = Color.green;
    public Color couleurEchec = Color.red;
    public Color couleurEnCours = Color.yellow;
    
    public void AfficherScore(int corrects, int faux, int total)
    {
        // Afficher les compteurs
        if (texteCorrects != null)
            texteCorrects.text = "Panneaux corrects : " + corrects + " / " + objectifTotal;
        
        if (texteFaux != null)
            texteFaux.text = "Panneaux faux : " + faux;
        
        // Calculer le pourcentage
        float pourcentage = 0f;
        if (objectifTotal > 0)
        {
            pourcentage = (corrects / (float)objectifTotal) * 100f;
        }
        
        if (texteScore != null)
        {
            texteScore.text = "Score : " + pourcentage.ToString("F0") + " %";
            
            // Changer la couleur du score
            if (pourcentage >= 100f)
                texteScore.color = couleurReussite;
            else if (pourcentage >= 50f)
                texteScore.color = couleurEnCours;
            else
                texteScore.color = couleurEchec;
        }
        
        // Afficher le résultat
        if (texteResultat != null)
        {
            if (corrects == objectifTotal && faux == 0)
            {
                texteResultat.text = "✅ PARFAIT ! 100%";
                texteResultat.color = couleurReussite;
            }
            else if (total == objectifTotal)
            {
                if (faux > 0)
                {
                    texteResultat.text = "❌ ÉCHEC - Panneaux faux détectés";
                    texteResultat.color = couleurEchec;
                }
                else if (corrects < objectifTotal)
                {
                    texteResultat.text = "❌ INCOMPLET - Manque " + (objectifTotal - corrects) + " panneau(x)";
                    texteResultat.color = couleurEchec;
                }
            }
            else
            {
                texteResultat.text = "En cours...";
                texteResultat.color = couleurEnCours;
            }
        }
    }
    
    void Start()
    {
        // Affichage initial
        AfficherScore(0, 0, 0);
    }
}