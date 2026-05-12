using System.Xml.Serialization;
using UnityEngine;

public class playerScript : MonoBehaviour
{
    [SerializeField] int moveSpeed = 1;
    HealthSystem myHealth;
    void Start()
    {
        myHealth = GetComponent<HealthSystem>();

    }


    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        // transform.position += Vector3.right * moveSpeed * Time.deltaTime;
        transform.Translate(Vector3.right * horizontalInput * moveSpeed * Time.deltaTime);
        transform.Translate(Vector3.up * verticalInput * moveSpeed * Time.deltaTime);
    }

}
