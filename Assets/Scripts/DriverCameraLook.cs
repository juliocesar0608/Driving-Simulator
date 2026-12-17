using UnityEngine;

public class DriverCameraLook : MonoBehaviour
{

    [Header("Referencias")]
    //representa a "cabeça" do motorista
    //utilizar para girar a visao horizontalmente: esquerda e direita
    [SerializeField] private Transform driverView;

    //SerializeField] é um atributo que permite que uma variavel
    //apareça no inspetor do unity mesmo sendo privada
    //representa a camera propriamente dita
    //utliziaremos para girar a visão verticalmente 
    [SerializeField] private Transform driverCamera;

    [Header("Sensibilidade")]
    [SerializeField] private float mouseSensibilityX = 120f;
    [SerializeField] private float mouseSensibilityY = 100f;

    [Header("Limites horizontais da camera")]
    [SerializeField] private float maxLookLeft = 80f;
    [SerializeField] private float maxLookRight = 80f;

    [Header("Limites verticais da camera")]
    [SerializeField] private float minLookVertical = -45f;
    [SerializeField] private float maxLookVertical = 45f;

    //representa a rotação horizontal (olhar para a esquerda ou direita)
    private float yaw;

    //representa a rotação vertical (olhar para cima e baixo)
    private float pitch;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Trava o cursor no centro da tela 
        //para imepdir que ele saia da tela enquanto o player movimenta a camera
        Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        ReadMouse();
        RotateCamera();
    }

    private void ReadMouse()
    {
        //Input.GetAxis("Mouse x") retorna o movimento horizonal ou vertical do mouse
        //ex: mouse para direita = valor positivo
        //ex:mouse para baixo = valor negativo
        //time.deltaTime ajuda a deixar o movimento menos dependendte da quantidade de FPS
        float mouseX = Input.GetAxis("Mouse X") * mouseSensibilityX * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensibilityY * Time.deltaTime;

        // Acrescea variavel yaw o valor de mouseX
        //isso faz a rotação se acumular ao longo do tempo
        //ex:yaw = 10
        //MouseX = 5
        //novo valor de yaw = 15 porque(10 + 5 = 15)
        yaw += mouseX;

        //subtraimos mouseY de pitch 
        //mouse sobe = camera olha para cima
        //mouse desce - camera olha para baixo
        //Subtraimos mouse Y porque mover o mouse para cima gera um valor
        //positiivo, mas , olar para cima exige uma rotação negativa no eixo X
        pitch -= mouseY;

        //Cria intervalo para limitar a rotação vertical da camera
        //faz com que a camera não olhe mais doque o maxLookLeft ou maxLookRight permite
        yaw = Mathf.Clamp(yaw, -maxLookLeft, maxLookRight);


        //faz a mesma cosia soq para o pitch 
        pitch = Mathf.Clamp(pitch, minLookVertical, maxLookVertical);
    }
    private void RotateCamera()
    {
        //utilizamos .LocalRotation pq queremos que esses movimentos sejam relativos ao carro
        //quaternion.Euler para criar uma rotação a partir de angulos em graus nos eixos Y e Z
        driverView.localRotation = Quaternion.Euler(0f, yaw, 0f);

        driverCamera.localRotation = Quaternion.Euler(0f, pitch, 0f);
    }
}