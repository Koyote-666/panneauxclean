using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class ResultPanel : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject panelObject;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI titreText;
    [SerializeField] private TextMeshProUGUI correctListText;
    [SerializeField] private TextMeshProUGUI incorrectListText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject perfectMessage;
    [SerializeField] private RectTransform panelTransform;
    
    [Header("Animation Settings")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float scaleAnimDuration = 0.3f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip defeatSound;
    [SerializeField] private AudioClip perfectSound; // Son spécial pour 100%
    
    [Header("Particle Effects (Optional)")]
    [SerializeField] private ParticleSystem confettiEffect;
    
    [Header("Colors")]
    [SerializeField] private Color correctColor = Color.green;
    [SerializeField] private Color incorrectColor = Color.red;
    
    void Start()
    {
        panelObject.SetActive(false);
        if (canvasGroup == null)
            canvasGroup = panelObject.GetComponent<CanvasGroup>();
    }
    
    public void AfficherResultats(List<string> correctPanels, List<string> incorrectPanels, bool isPerfect)
    {
        StartCoroutine(AnimateResultPanel(correctPanels, incorrectPanels, isPerfect));
    }
    
    private IEnumerator AnimateResultPanel(List<string> correctPanels, List<string> incorrectPanels, bool isPerfect)
    {
        // Activer le panneau
        panelObject.SetActive(true);
        canvasGroup.alpha = 0f;
        panelTransform.localScale = Vector3.zero;
        
        // Animation de scale (pop-up)
        float elapsed = 0f;
        while (elapsed < scaleAnimDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / scaleAnimDuration;
            float curveValue = scaleCurve.Evaluate(t);
            panelTransform.localScale = Vector3.one * curveValue;
            canvasGroup.alpha = t;
            yield return null;
        }
        
        panelTransform.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
        
        // Jouer le son approprié
        if (isPerfect)
        {
            if (perfectSound != null && audioSource != null)
                audioSource.PlayOneShot(perfectSound);
            
            // Effet de confettis
            if (confettiEffect != null)
                confettiEffect.Play();
            
            // Animation du titre (shake/bounce)
            StartCoroutine(AnimatePerfectTitle());
        }
        else if (correctPanels.Count >= 3)
        {
            // Victoire partielle
            if (victorySound != null && audioSource != null)
                audioSource.PlayOneShot(victorySound);
        }
        else
        {
            // Défaite
            if (defeatSound != null && audioSource != null)
                audioSource.PlayOneShot(defeatSound);
        }
        
        // Remplir les textes avec animation
        yield return StartCoroutine(FillResultsText(correctPanels, incorrectPanels, isPerfect));
    }
    
    private IEnumerator FillResultsText(List<string> correctPanels, List<string> incorrectPanels, bool isPerfect)
    {
        // Afficher le titre
        if (isPerfect)
        {
            titreText.text = "🎉 PARFAIT ! 🎉";
            titreText.color = Color.yellow;
            if (perfectMessage != null)
                perfectMessage.SetActive(true);
        }
        else if (correctPanels.Count >= 3)
        {
            titreText.text = "Bien joué !";
            titreText.color = Color.green;
            if (perfectMessage != null)
                perfectMessage.SetActive(false);
        }
        else
        {
            titreText.text = "Réessayez !";
            titreText.color = Color.red;
            if (perfectMessage != null)
                perfectMessage.SetActive(false);
        }
        
        yield return new WaitForSeconds(0.2f);
        
        // Afficher les panneaux corrects
        string correctText = "<color=#00FF00><b>✓ Panneaux Corrects:</b></color>\n";
        if (correctPanels.Count > 0)
        {
            foreach (string panel in correctPanels)
            {
                correctText += "  • " + panel + "\n";
                correctListText.text = correctText;
                yield return new WaitForSeconds(0.1f);
            }
        }
        else
        {
            correctText += "  Aucun\n";
            correctListText.text = correctText;
        }
        
        yield return new WaitForSeconds(0.2f);
        
        // Afficher les panneaux incorrects
        string incorrectText = "<color=#FF0000><b>✗ Panneaux Incorrects:</b></color>\n";
        if (incorrectPanels.Count > 0)
        {
            foreach (string panel in incorrectPanels)
            {
                incorrectText += "  • " + panel + "\n";
                incorrectListText.text = incorrectText;
                yield return new WaitForSeconds(0.1f);
            }
        }
        else
        {
            incorrectText += "  Aucun\n";
            incorrectListText.text = incorrectText;
        }
        
        yield return new WaitForSeconds(0.2f);
        
        // Afficher le score avec animation
        int total = correctPanels.Count + incorrectPanels.Count;
        float percentage = total > 0 ? (correctPanels.Count / 4f) * 100f : 0f;
        
        // Animation du compteur de score
        float currentScore = 0f;
        float targetScore = percentage;
        float scoreDuration = 1f;
        float scoreElapsed = 0f;
        
        while (scoreElapsed < scoreDuration)
        {
            scoreElapsed += Time.deltaTime;
            currentScore = Mathf.Lerp(0, targetScore, scoreElapsed / scoreDuration);
            scoreText.text = $"Score: {correctPanels.Count}/4 ({currentScore:F0}%)";
            yield return null;
        }
        
        scoreText.text = $"Score: {correctPanels.Count}/4 ({percentage:F0}%)";
    }
    
    private IEnumerator AnimatePerfectTitle()
    {
        // Animation de rebond pour le titre
        Vector3 originalScale = titreText.transform.localScale;
        
        for (int i = 0; i < 3; i++)
        {
            // Scale up
            float elapsed = 0f;
            while (elapsed < 0.15f)
            {
                elapsed += Time.deltaTime;
                float scale = Mathf.Lerp(1f, 1.2f, elapsed / 0.15f);
                titreText.transform.localScale = originalScale * scale;
                yield return null;
            }
            
            // Scale down
            elapsed = 0f;
            while (elapsed < 0.15f)
            {
                elapsed += Time.deltaTime;
                float scale = Mathf.Lerp(1.2f, 1f, elapsed / 0.15f);
                titreText.transform.localScale = originalScale * scale;
                yield return null;
            }
            
            yield return new WaitForSeconds(0.1f);
        }
        
        titreText.transform.localScale = originalScale;
    }
    
    public void Recommencer()
    {
        StartCoroutine(ClosePanel());
    }
    
    private IEnumerator ClosePanel()
    {
        // Animation de fermeture
        float elapsed = 0f;
        while (elapsed < scaleAnimDuration)
        {
            elapsed += Time.deltaTime;
            float t = 1f - (elapsed / scaleAnimDuration);
            panelTransform.localScale = Vector3.one * t;
            canvasGroup.alpha = t;
            yield return null;
        }
        
        panelObject.SetActive(false);
        
        // Réinitialiser
        panelTransform.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
    }
}