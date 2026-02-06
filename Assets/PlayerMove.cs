using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5;
    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, -1, z);

        controller.Move(move * speed * Time.deltaTime);
    }
}
