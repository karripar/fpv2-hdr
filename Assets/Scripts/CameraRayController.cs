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

    void Start()
    {
        infoText = GameObject.Find("InfoText").GetComponent<Text>();
        infoText.enabled = false;
        delaySlider = GameObject.Find("DelaySlider").GetComponent<Slider>();
        delaySlider.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 rayDirection = transform.forward; // no multiplication here
        Debug.DrawRay(transform.position, rayDirection * 200f, Color.green);
        RaycastHit hit;

        if (Physics.Raycast(transform.position, rayDirection, out hit, 50f))
        {
            //Debug.Log("Hitting something: " + hit.collider.gameObject.name);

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
        delayTimer = delayTimer + Time.deltaTime;
        delaySlider.gameObject.SetActive(true);
        delaySlider.value = delayTimer;
        if (delayTimer > 2)
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    void ResetHit()
    {
        infoText.enabled = false;
        delaySlider.gameObject.SetActive(false);
        delayTimer = 0f;
    }

}