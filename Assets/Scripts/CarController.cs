using UnityEditor;
using UnityEngine;

public class CarController : MonoBehaviour
{

    [Header("referências")]

    // rb rl vai acessar as informações da física do objeto,
    // no nosso caso, atrelaremos o rb ao Centro de Massa do carro. 


    public Rigidbody rb;

    public Transform centerOfMass;

    [Header("Wheel Collider/Colisores das Rodas")]

    //Estes não aparecem visualmente mas
    //serão responsáveis pela aceleração, freio, direção, etc. 
    public WheelCollider wheelFL;
    public WheelCollider wheelFR;
    public WheelCollider wheelRL;
    public WheelCollider wheelRR;

    [Header("Rodas Visuais")]

    //Elas acompanharão os Wheel Colliders.
    public Transform meshFL;
    public Transform meshFR;
    public Transform meshRL;
    public Transform meshRR;

    [Header("Motor")]
    public float MotorTorque = 1500f;
    public float reverseTorque = 800f;

    [Header("Direção")]

    //Ângulos máximo que as rodas da frente devem girar.
    public float maxSteerAngle = 30f;

    [Header("Freios")]
    public float brakeTorque = 3500f;
    public float HandbrakeTorque = 5000f;

    [Header("velocidade")]
    public float maxSpeed = 120f;

    // get; permite que outros scripts consultem o valor da variável.
    // private set; significa que somente este script pode alterar essa velocidade.
    public float CurrentSpeedKmh { get; private set; }

    public bool HandbrakeEngaged { get; private set; }

    //Inputs do jogador/carro.
    private float verticalInput;
    private float horizontalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // InverseTransformPoint converte a posição do Centro de Massa
        // de "em relação à cena" para " em relação apo carro".
        //
        //Isso porque o Centro de Massa é uma característica interna 
        //do próprio objeto/carro, não da posição dele no mundo.
        rb.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
    }

    // Update is called once per frame
    void Update()
    {
        // Captura os valores dos inputs para as respectivas variáveis.
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
        HandbrakeEngaged = Input.GetKey(KeyCode.Space);

        UpdateWheelVisuals();

    }

    void HandleEngine()
    {
        // InverseTransformDirection converte a velocidade
        // do cena/mundo para os eixos locais do carro.
        // O .z representa a frente/trás do veículo
        // ou seja, o eixo Z em si.
        float localSpeed = transform.InverseTransformDirection(rb.linearVelocity).z;

        // O .brakeTorque é responsável pela frenagem/freio.
        wheelFL.brakeTorque = 0;
        wheelFR.brakeTorque = 0;
        wheelRL.brakeTorque = 0;
        wheelRR.brakeTorque = 0;

        // .motorTorque é responsável pela aceleração.
        // Em ambos os casos, removemos, inicialmente, os valores
        // do .braleTorque e .motorTorque.
        wheelFL.motorTorque = 0;
        wheelFR.motorTorque = 0;

        if (verticalInput > 0)
        {
            if (CurrentSpeedKmh < maxSpeed)
            {
                //Aplica Torque/velocidade ás duas rodas dianteiras,
                //
                //Neste projeto, estamos utilizando
                //tração dianteira.
                wheelFL.motorTorque = verticalInput * MotorTorque;
                wheelFR.motorTorque = verticalInput * MotorTorque;
            }
        }

        if (verticalInput < 0)
        {
            // localSpeed > 1f significa que 
            // ainda temos aceleração
            // mesmo pressionando S.
             if (localSpeed > 1f)
            {
                ApplyBrake();
            }
            else
            {
                // verticalInput aqui é negativo,
                // por causa  da condicional acima.
                // Logo, o torque negativo faz as
                // rodas girarem na direção contrária.
                wheelFL.motorTorque = verticalInput * reverseTorque;
                wheelFR.motorTorque = verticalInput * reverseTorque;
            }
        }
    }


    void FixedUpdate()
    {
        CalculateSpeed();
        Handlesteering();
        HandleEngine();
        HandleHandbrake();

    }


    void CalculateSpeed()
    {
        // rb.LinearVelocity = valores em metros por segundo.
        // .magnitude pega esse dado independente da direção
        // ou seja, mesmo que o valor seja negativi=o (ex.: - 10)
        //
        // A Unity, por padrão, trabalha em metros por segundo.
        // por isso, fizemos a conversão.
    
        CurrentSpeedKmh = rb.linearVelocity.magnitude * 3.6f;
    }

    // Método que que atribui ângulo as rodas.
    void Handlesteering()
    {
        //Criamos uma variável chamada steerAngle para 
        //pegar o valor do horizontalInput (eixo X) e 
        //multiplicar por 30 (valor do maxSteerAngle).
        float steerAngle = horizontalInput * maxSteerAngle;

        // atribui para cada coliider o ângulo
        //de inclinação das rodas.
        wheelFL.steerAngle = steerAngle;
        wheelFR.steerAngle = steerAngle;
    }

    void ApplyBrake()
    {
        //Aplicando freio nas quatro rodas,
        //quanto maior o brakeTorque (a nossa variável),
        //mais forte tende a ser
        //a frenage.
        wheelFL.brakeTorque = brakeTorque;
        wheelFR.brakeTorque = brakeTorque;
        wheelRL.brakeTorque = brakeTorque;
        wheelRR.brakeTorque = brakeTorque;
    }

    void  HandleHandbrake()
    {
        if (HandbrakeEngaged)
        {

        wheelRL.brakeTorque = HandbrakeTorque;
        wheelRR.brakeTorque = HandbrakeTorque;
        }
    }

    void UpdateWheelVisuals()
    {
        // Chamar um método de Updatewheels.
        UpdateWheel(wheelFL, meshFL);
        UpdateWheel(wheelFR, meshFR);
        UpdateWheel(wheelRL, meshRL);
        UpdateWheel(wheelRR, meshRR);
    }

    // Aqui, sincronizo roda visual com collider
    void UpdateWheel( 
        // criando 2 variáveis que recebem valores do tipo Wheelcollider
        // e Transform.
        WheelCollider collider, 
        Transform wheelMesh
        )
    {
        // GetWorldPose permite descobrir exatamente 
        // onde está esse collider no mundo físico da minha cena.
        collider.GetWorldPose(
            // "out" significa que a função irá preencher
            // essas variáveis (posição e rortação) para nós.
            out Vector3 positions,
            // O Quaternion é um tipo usado pela Unity para representar rotações.
            out Quaternion rotations
        );

        // Atribuo a posição e rotação das rodas físicas para as do collider.
        wheelMesh.position = positions;
        wheelMesh.rotation = rotations;
    }
}
