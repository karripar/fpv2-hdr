using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CameraRayController : MonoBehaviour
{
    Text infoText;
    Slider delaySlider;
    float delayTimer = 0f;

    // New fields for cool feature
    public Image fadeImage;         // assign a full-screen UI Image (black) in Canvas
    public AudioSource teleportSound; // assign an AudioSource with a teleport sound

    bool isTeleporting = false;

    void Start()
    {
        infoText = GameObject.Find("InfoText").GetComponent<Text>();
        infoText.enabled = false;
        delaySlider = GameObject.Find("DelaySlider").GetComponent<Slider>();
        delaySlider.gameObject.SetActive(false);

        // Optional: if fadeImage wasn’t assigned manually
        if (fadeImage == null)
        {
            fadeImage = GameObject.Find("FadeImage")?.GetComponent<Image>();
        }

        if (fadeImage != null)
            fadeImage.color = new Color(0, 0, 0, 0); // fully transparent at start
    }

    void Update()
    {
        if (isTeleporting) return; // prevent raycast during teleport fade

        Vector3 rayDirection = transform.forward;
        Debug.DrawRay(transform.position, rayDirection * 200f, Color.green);
        RaycastHit hit;

        if (Physics.Raycast(transform.position, rayDirection, out hit, 50f))
        {
            if (hit.collider.CompareTag("InfoSpot"))
            {
                DisplayInfoText(hit.collider.gameObject.name);
            }

            if (hit.collider.CompareTag("TeleportSpot"))
            {
                MoveToScene(hit.collider.gameObject.name);
            }
        }
        else
        {
            ResetHit();
        }
    }

    void DisplayInfoText(string gameObjectName)
    {
        infoText.enabled = true;
        if (gameObjectName == "Snowman")
        {
            infoText.text = "Tämä on Lumiukko. Malli luotiin blenderillä ja exportattiin Unityyn .fbx tiedostona.";
        }
        else
        {
            infoText.text = "Tämä on placeholder teksti.";
        }
    }

    void MoveToScene(string sceneName)
    {
        delayTimer += Time.deltaTime;
        delaySlider.gameObject.SetActive(true);
        delaySlider.value = delayTimer;

        if (delayTimer > 2)
        {
            StartCoroutine(TeleportWithFade(sceneName));
        }
    }

    IEnumerator TeleportWithFade(string sceneName)
{
    isTeleporting = true;

    if (teleportSound != null)
        teleportSound.Play();

    // Fade to fully opaque (black or your image)
    if (fadeImage != null)
    {
        Color c = fadeImage.color;
        float duration = 1f; // fade duration in seconds
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Clamp01(elapsed / duration); // gradually go from 0 to 1
            fadeImage.color = c;
            yield return null;
        }
        c.a = 1f;
        fadeImage.color = c; // ensure fully opaque at end
    }

    // Load the new scene
    SceneManager.LoadScene(sceneName);
}


    void ResetHit()
    {
        infoText.enabled = false;
        delaySlider.gameObject.SetActive(false);
        delayTimer = 0f;
    }
}
