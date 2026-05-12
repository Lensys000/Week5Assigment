using UnityEngine;

public class EnemySpawner: MonoBehaviour
{
    [SerializeField] GameObject Enemyprefab1;
    [SerializeField] GameObject Enemyprefab2;
    private float timer = 0;
    private float totalTime = 0;
    float timesincelastspawned = 0;
    private float spawnInterval = 8;
    float timebetweenspawns = 2;


    void Update()
    {
        timer += Time.deltaTime;
        totalTime += Time.deltaTime;
        timesincelastspawned += Time.deltaTime;

        if (timesincelastspawned > timebetweenspawns)
        {
            spawnEnemy1();
        }

        if (timer >= spawnInterval)
        {
            spawnEnemy2();
            timer = 0f;
        }
    }
        

    public void spawnEnemy1()
    {
        if (totalTime < 5)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-8, 8), 
                                                 Random.Range(5, 6),
                                                 0);
            Instantiate(Enemyprefab1, randomPosition, Quaternion.identity);

            timesincelastspawned = 0;
        }
        else if (totalTime > 5)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-8, 8), 
                                                 Random.Range(5, 6), 
                                                 0);
            Instantiate(Enemyprefab1, randomPosition, Quaternion.identity);
            timebetweenspawns = 1;
            timesincelastspawned = 0;
        }
    }

    public void spawnEnemy2()
    {
        if (totalTime < 5)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-8, 8), 
                                             Random.Range(5, 6), 
                                             0);
            Instantiate(Enemyprefab2, randomPosition, Quaternion.identity);
        }
        else if (totalTime > 5 && totalTime < 10)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-8, 8), 
                                            Random.Range(5, 6), 
                                            0);
            Instantiate(Enemyprefab2, randomPosition, Quaternion.identity);

            spawnInterval = 6;

        }
        else if (totalTime > 10)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-8, 8), 
                                            Random.Range(5, 6), 
                                            0);
            Instantiate(Enemyprefab2, randomPosition, Quaternion.identity);

            spawnInterval = 3;

        }
    }
}
