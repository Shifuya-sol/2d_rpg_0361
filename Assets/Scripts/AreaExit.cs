using UnityEngine;
using UnityEngine.SceneManagement;
public class AreaExit : MonoBehaviour
{
    [SerializeField]
    private GameObject spawnPoint;
    public GameObject SpawnPoint { get { return spawnPoint; } }

    [SerializeField]
    private string newScene;

    [SerializeField]
    private int enterPointId;//Id of new map's aree

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(newScene);
            Settings.enterPointId = enterPointId;
            Settings.isWarping = true;//Move to new scene
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
