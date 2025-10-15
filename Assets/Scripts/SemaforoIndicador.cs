using Unity.VisualScripting;
using UnityEngine;
public class TrafficLight : MonoBehaviour
{
    //Temporisador de cambio de las luces del rojo, amarillo y por último el verde.
    [SerializeField]
    public float timeGreen = 7f;
    public float timeYellow = 2f;
    public float timeRed = 10f;
    
    //Activación y desactivación de las luces en el semáfaro.
    [SerializeField]
    public Renderer lightGreen;
    public Renderer lightYellow;
    public Renderer lightRed;

    //Organización de los materiales en los objetos.
    [SerializeField]
    public Material greenMat;
    public Material yellowMat;
    public Material redMat;
    public Material offMat;

    private float timer = 0f;

    void Start()
    {
        SetLight("Red");
    }

    void Update()
    {
        //Evaluación de condiciones de orden de las indicación de las luces.
        timer += Time.deltaTime;

        if (timer < timeRed)
        {
            SetLight("Red");
        }
        else if (timer < timeRed + timeYellow)
        {
            SetLight("Yellow");
        }
        else if (timer < timeRed + timeYellow + timeGreen)
        {
            SetLight("Green");
        }
        else
        {
            timer = 0f; // reinicia el ciclo
        }
    }

    void SetLight(string color)
    {
        // Luces del semáforo apagadas
        lightRed.material = offMat;
        lightYellow.material = offMat;
        lightGreen.material = offMat;

        // Encender una
        if (color == "Red")
        {
           lightRed.material = redMat;
        }
        else if (color == "Yellow")
        {
           lightYellow.material = yellowMat; 
        }
        else if (color == "Green")
        {
           lightGreen.material = greenMat;
        } 
    }   

}

