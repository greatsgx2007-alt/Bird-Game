using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2f;
    private float timer = 0f;
    public float verticalMargin = 2f;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        spawnPipe();
    }

    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0f;
        }
    }

    void spawnPipe()
    {
        if (mainCamera == null) return;
        float lowestpoint = mainCamera.transform.position.y - mainCamera.orthographicSize + verticalMargin;
        float highestpoint = mainCamera.transform.position.y + mainCamera.orthographicSize - verticalMargin;
        float randomY = Random.Range(lowestpoint, highestpoint);
        Instantiate(pipe, new Vector3(transform.position.x, randomY, 0), Quaternion.identity);
    }
}


//using System.Threading;
//using UnityEngine;

//public class PipeSpawnScript : MonoBehaviour
//{
//    public GameObject pipe;
//    public float spawnRate = 2;
//    private float timer = 0;
//    public float heightoffSet = 10;

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        spawnPipe();
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (timer < spawnRate)
//        {
//            timer += Time.deltaTime;
//        }
//        else
//        {
//            spawnPipe();
//            timer = 0;
//        }
//    }
//    void spawnPipe()
//    {
//        float lowestpoint = transform.position.y - heightoffSet;
//        float highestpoint = transform.position.y + heightoffSet;

//        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestpoint, highestpoint), 0), transform.rotation);
//    }
//}