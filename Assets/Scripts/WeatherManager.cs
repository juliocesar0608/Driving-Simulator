using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class WeatherManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // O SkyBox (céu) na Unity é um tipo de Material, por isso,
    // o tipo que criamos abaixo é do tipo Material.
    [Header("Skyboxes")]
    [SerializeField] private Material daySkybox;
    [SerializeField] private Material nightSkybox;
    void Start()
    {
        StartCoroutine(GetDayNight());
    }

    // Update is called once per frame
    void Update()
    {

    }

    //Criação de uma Coroutine.
    private IEnumerator GetDayNight()
    {

        //Está sendo armazenado na nossa variável url o seguinte:
        // endereço da API + parâmetros (latitude + longitude + is_day atualmente)
        string url =
            "https://api.open-meteo.com/v1/forecast" +
             "?latitude=-23.616362213042827" +
             "&longitude=-46.56666521304533" +
             "&current=is_day";

        // UnityWebRequest é uma classe da Unity para requisições pela internet.
        // Get(url) significa que estamos realizando uma requisição do tipo GET;
        UnityWebRequest request =
        UnityWebRequest.Get(url);

        // Enviamos a requisição para a API
        // yield return porque o jogo continua rodando normalmente 
        yield return request.SendWebRequest();

        // Se requisicão não funcionou, mostre o erro.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Erro ao consultar período do dia: " + request.error);

            // Abaixo, encerramos a coroutine imediatamente.
            yield break;
        }

        

        // A API devolve os dados em JSON (formato),
        // downloadHandler.text contém a resposta
        // da internet como texto. 
        string json =
            request.downloadHandler.text;

        Debug.Log(json);

        // Convertendo JSON para um objeto C#.
        // O objetivo é trabalhar com as respostas mais facilmente.
        DayNightResponse response =
            JsonUtility.FromJson<DayNightResponse>(json);

        // isDay = 1 (Dia)
        // isDay = 0 (Noite)
        int isDay = response.current.is_day;

        ApplyDayNight(isDay);
    }

    private void ApplyDayNight(int isDay)
    {
        if (isDay == 1)
        {
            Debug.Log("Período: Dia");
            RenderSettings.skybox = daySkybox;
        }
        else
        {
            Debug.Log("Período: Noite");
            RenderSettings.skybox = nightSkybox;
        }

        DynamicGI.UpdateEnvironment();
    }
    // System.Serializeble permite que um dado possa ser salvo,
    // transmitido, represantado... assim como o SerializeField.
    [System.Serializable]
    // Abaixo temos a criação de classes e a variável is_day

    public class DayNightResponse // dado armazenado como current
    {
        public CurrentDayNight current; // dado armazenado como is_day
    }

    [System.Serializable]
    public class CurrentDayNight
    {
        // is_day é exatamente igual como está na doc da API, senão, não funciona.
        public int is_day;
    }
}