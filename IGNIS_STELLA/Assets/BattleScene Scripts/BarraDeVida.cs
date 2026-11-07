using UnityEngine;
using UnityEngine.UI;

public class BarraDeVida : MonoBehaviour
{
    public Slider slider;

    public void AlterarVida(float vida) {
        slider.value = vida;
    }

}
