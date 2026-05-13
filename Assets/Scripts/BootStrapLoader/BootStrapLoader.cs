using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootStrapLoader : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "Menu";

    private void Start()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}
