using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class mainMenuButtonScript : MonoBehaviour
{
    [SerializeField] Button playButton;


    public void gotoPlay()
    {
        SceneManager.LoadScene("game");
    }
}
