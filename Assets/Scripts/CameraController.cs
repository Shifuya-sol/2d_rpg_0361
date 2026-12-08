using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Camera cam;

    [SerializeField]
    private Transform target;

    public static CameraController instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        target = MapManager.instance.Player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

     void LateUpdate()
    {
        cam.transform.position = new Vector3(target.position.x,
                                             target.position.y,
                                             cam.transform.position.z);   
    }
}
