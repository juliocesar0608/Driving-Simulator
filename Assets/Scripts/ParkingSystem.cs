using System.Runtime.CompilerServices;
using UnityEngine;

public class ParkingSystem : MonoBehaviour
{

    [Header("Área da Vaga")]
    [SerializeField] private BoxCollider parkingZone;

    [Header("Pontos/Rodas do Carro")]
    public Transform pointFL;
    public Transform pointFR;
    public Transform pointRL;
    public Transform pointRR;

    [Header("Referência do Carro")]
    public CarController carController;

    [Header("Configurações")]
    // Velocidade máxima para considerar que o carro está parado
    public float maxParkingSpeed = 1f;

    // Impedir que a baliza seja concluída várias vezes.
    public bool parkingCompleted = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // OnTriggerStay = enquanto alguma coisa estiver dentro deste Trigger,
    // continue verificando o que está dentro da função.
    private void OnTriggerStay(Collider other)
    {
        // Procuramos um CarController no objeto que entrou 
        // no Trigger ou em seus pais.
        //
        // other é o collider que entrou no Trigger.
        CarController car =
            other.GetComponentInParent<CarController>();

        if (car == null)
            return;

        if (parkingCompleted)
            return;

        CheckParking();

    }

    private void CheckParking()
    {
        bool frontLeftInside =
            IsPointInsideParkingZone(pointFL.position);
        bool frontRightInside =
            IsPointInsideParkingZone(pointFR.position);
        bool rearLeftInside =
            IsPointInsideParkingZone(pointRL.position);
        bool rearRightInside =
            IsPointInsideParkingZone(pointRR.position);

        bool completelyInside = frontLeftInside &&
                                frontRightInside &&
                                rearLeftInside &&
                                rearRightInside;

        bool carStopped =
            carController.CurrentSpeedKmh < maxParkingSpeed;

        if(completelyInside && carStopped)
        {
            CompleteParking();
        }
    }

    // Método booleano
    private bool IsPointInsideParkingZone(Vector3 worldPoint)
    {
        // Pegamos as coordenadas da posição da minha roda, que estão medidas em
        // relação á cena e convertemos ela para serem medidas em relação á vaga 
        // (parkingZone)
        Vector3 localPoint =
            parkingZone.transform.InverseTransformPoint(worldPoint);

        // esdtamos armazenando o centro do BoxCollider na variável center. 
        Vector3 center = parkingZone.center;

        // .size representa o tamanho total da área.
        // Aqui, dividimos por 2 porque queremos descobrir
        // a distância do centro até cada borda.
        Vector3 halfSize =
            parkingZone.size * 0.5f;

        // Verificamos se o ponto está entre a borda 
        // esquerda e direita da vaga.
        bool insideX = localPoint.x >= center.x - halfSize.x &&
                       localPoint.x <= center.x + halfSize.x;

        // Verificamos se o ponto está entre a borda 
        // da frente e do fundo da vaga.
        bool insideZ =
            localPoint.z >= center.z - halfSize.z &&
            localPoint.z <= center.z + halfSize.z;

        // "Retorne true somente se o ponto estiver dentro vaga
        // no eixo x e também no eixo Z.
        return insideX && insideZ;

        
    }

    private void CompleteParking()
    {
        parkingCompleted = true;
        Debug.Log("baliza Concluída!");
    }
}
