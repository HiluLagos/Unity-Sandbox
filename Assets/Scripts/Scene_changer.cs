using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_changer : MonoBehaviour
{
    [SerializeField] string sceneToLoad;

    [SerializeField] Animator TeleprtAnim;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            TeleprtAnim.Play("TelepAnim");
        }
    }

    public void OnTeleportFinished() {
    SceneManager.LoadScene(sceneToLoad);
    }

}
