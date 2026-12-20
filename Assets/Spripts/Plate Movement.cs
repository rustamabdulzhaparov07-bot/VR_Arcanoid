using UnityEngine;
using UnityEngine.UIElements;

public class Plate_Movement : MonoBehaviour
{
    public static Vector3 movevector_p = new Vector3(0, 0, 0);
    public float speed;
    //[SerializeField] public GameObject ff;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        movevector_p = new Vector3(0, 0, 0);
        if ((Input.GetKey(KeyCode.RightArrow) | Input.GetKey(KeyCode.D)) && this.gameObject.transform.position.x <= 1.86f)
        {
            movevector_p = new Vector3(speed, 0, 0);
        }
        if ((Input.GetKey(KeyCode.LeftArrow) | Input.GetKey(KeyCode.A)) && this.gameObject.transform.position.x >= -1.86f) // -2.3f
        {
            movevector_p = new Vector3(-speed, 0, 0);
        }
        this.gameObject.transform.position += (movevector_p * Time.deltaTime);

    }
/*    private void OnCollisionStay(Collision collision)
    {
        gameObject.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        print("dfdfdf");
    }*/
}
