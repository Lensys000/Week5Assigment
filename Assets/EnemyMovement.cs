using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float speed = 1f;
    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }
}
