using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    float speed;
    [SerializeField] float mySpeed = 40f;

    [Header("Activar rotación")]
    [Tooltip("Si se activa el enemigo rotará a una velocidad variable")]
    [SerializeField] bool rotar = false;

    //Instancia del Player Manager que tiene la velocidad del jugador
    PlayerManager playerManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        playerManager = playerGO.GetComponent<PlayerManager>();
    }

    // Update is called once per frame
    void Update()
    {
        speed = playerManager.moveSpeed + mySpeed;
        transform.Translate(Vector3.back * Time.deltaTime * speed);

        if(rotar)
            Rotar();
        
    }

    void Rotar()
    {
        float rotSpeed = Random.Range(0.1f, 0.2f);
        transform.Rotate(Vector3.forward * Time.deltaTime * 360f * rotSpeed);
    }


}
