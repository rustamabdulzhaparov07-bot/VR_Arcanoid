using UnityEngine;

public class Ballmovevectorment : MonoBehaviour
{
    public Transform Plate;
    public float Timer = 3;
    float Timer2 = 10;
    public float speed = 1f;
    public Vector3 movevector = new Vector3();
    public float plate_spd_koef = 0.09f;
    public float plate_pos_koef = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movevector = new Vector3(speed / 2, speed, 0);
    }

    // Update is called once per frame
    void Update()
    {

        //Xmovevector = Input.GetAxis("Horizontal");
        // Zmovevector = Input.GetAxis("Vertical");
        //Vector3 movevector = new Vector3(10, 10, 0);
        //if (movevector.magnitude > 0)
        //{
        //    movevector = movevector.normalized;
        //}
        // if (movevector.x > 4.5f) { movevector.x = 4.5f; }
        // if (movevector.y > 4.5f) { movevector.y = 4.5f; }
        if (this.gameObject.transform.parent == null && movevector != Vector3.zero) { this.gameObject.transform.position += movevector * Time.deltaTime; }
        //if (Timer > 0)
        if (Timer <= 0)
        {
            this.gameObject.transform.parent = null;
            //Timer2 -= Time.deltaTime;

        }
        else
            Timer -= Time.deltaTime;
        if (this.gameObject.transform.position.y <= 0 || this.gameObject.transform.position.x <= -2.42 || this.gameObject.transform.position.y >= 3 || this.gameObject.transform.position.x >= 2.42)
        {
            Plate.transform.position = new Vector3(0, 0.25f, 3);
            this.gameObject.transform.position = new Vector3(0, 0.38f, 3);// 0, 0.35f, 3
            this.gameObject.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            this.gameObject.transform.SetParent(Plate.transform);
            Timer = 3;
            Timer2 = 10;
            movevector = new Vector3(speed / 2, speed, 0);
            
        }

    }
    float xc = 10, yc = 10, rx = 0, ry = 0;
    private void OnCollisionEnter(Collision collision)
    {
        //gameObject.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        print("dfdfdf");
        if (collision.gameObject.tag != "Finish")
        {
            float coll_x = collision.gameObject.transform.position.x;
            float coll_y = collision.gameObject.transform.position.y;
            Vector3 pla = gameObject.transform.position;
            Vector3 sten = collision.gameObject.transform.position;
            Vector3 razn = sten - pla;
            Vector3 coll_point = collision.collider.ClosestPoint(this.gameObject.transform.position);
            Vector3 ball_cord = this.gameObject.transform.position;

            float plate_margin = coll_point.x - coll_x;

            print(this.gameObject.transform.position);
            print(collision.collider.ClosestPoint(this.gameObject.transform.position));

            print($"{movevector.x} {movevector.y}");
            if (coll_point == ball_cord)
            {

                if (ball_cord.x < -2.33f | ball_cord.x > 2.33f) { movevector.x = movevector.x * -1; print("popa"); }
                if (ball_cord.y > 2.83f | ball_cord.y < 0.33f) { movevector.y = movevector.y * -1; }
            }
            else
            {
                if (coll_point.y < ball_cord.y && collision.collider.tag == "plate") { movevector.y = (movevector.y * -1); if (movevector.x > 1f) { movevector.x *= 0.94f; } if (movevector.y > 1f) { movevector.y *= 0.94f; }; ; if (movevector.y < 4f | movevector.x < 4f) { movevector.x += (Plate_Movement.movevector_p.x * plate_spd_koef) + (plate_margin * plate_pos_koef); print("ff"); } }
                else if (coll_point.y > ball_cord.y) { movevector.y = movevector.y * -1 * 1.01f; }
                else if (coll_point.x > ball_cord.x) { movevector.x = movevector.x * -1 * 1.01f; }
                else if (coll_point.x < ball_cord.x) { movevector.x = movevector.x * -1 * 1.01f; }
                else if (coll_point.y < ball_cord.y) { movevector.y = movevector.y * -1 * 1.01f; }
            }

                print($"{movevector.x} {movevector.y}");
                //if (razn.y < 0) ry = razn.y * -1; else ry = razn.y;
                //if (razn.x < 0) rx = razn.x * -1; else rx = razn.x;
                //print($"{razn.y} {razn.x}");
                ////if (rx < ry)
                ////{
                //if (razn.x < 0.8f && razn.x > -0.8f)
                //{
                //    if (razn.x < 0 && movevector.x < 0)
                //    {
                //        //movevector = new Vector3(10, 10, 0);
                //        xc = 10;
                //    }
                //    else if (razn.x > 0 && movevector.x > 0)
                //    {
                //        //movevector = new Vector3(-10, 10, 0);
                //        xc = -10;
                //    }
                //    /*                else
                //                    {
                //                        xc = xc * -1;
                //                    }*/
                //}

                ////}
                ///*            else if (rx == ry)
                //            {
                //                if (razn.x < 0 && movevector.x < 0)
                //                {
                //                    //movevector = new Vector3(10, 10, 0);
                //                    xc = 10;
                //                }
                //                else if (razn.x > 0 && movevector.x > 0)
                //                {
                //                    //movevector = new Vector3(-10, 10, 0);
                //                    xc = -10;
                //                }
                //                if (razn.y > 0 && movevector.y > 0)
                //                {
                //                    //movevector = new Vector3(10, -10, 0);
                //                    yc = -10;
                //                }
                //                else if (razn.y < 0 && movevector.y < 0)
                //                {
                //                    //movevector = new Vector3(10, 10, 0);
                //                    yc = 10;
                //                }
                //            }*/
                ////else
                ////{
                //if (razn.y < 0.8f && razn.y > -0.8f)
                //{
                //    if (razn.y > 0 && movevector.y > 0)
                //    {
                //        //movevector = new Vector3(10, -10, 0);
                //        yc = -10;
                //    }
                //    else if (razn.y < 0 && movevector.y < 0)
                //    {
                //        //movevector = new Vector3(10, 10, 0);
                //        yc = 10;
                //    }
                //    /*                else
                //                    {
                //                        yc = yc * -1;
                //                    }*/
                //}
                ////}
                //movevector = new Vector3(xc, yc, 0);
            

        }
    }
}
