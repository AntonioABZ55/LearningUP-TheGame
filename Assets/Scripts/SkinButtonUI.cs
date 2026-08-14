using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// -----------------------------------------------------------------
// Poner este script en el prefab "SkinButton" (usado ahora para
// mostrar la lista de PERSONAJES en la tienda). Solo muestra el
// nombre y resalta cual esta seleccionado.
// -----------------------------------------------------------------
public class SkinButtonUI : MonoBehaviour
{
    public Button button;
    public TMP_Text nameText;
    [Tooltip("Opcional: borde/fondo que indica cual personaje esta seleccionado ahorita")]
    public GameObject selectedOutline;

    public Action OnClicked;

    private void Awake()
    {
        button.onClick.AddListener(() => OnClicked?.Invoke());
    }

    public void Setup(string displayName, bool selected)
    {
        nameText.text = displayName;

        if (selectedOutline != null)
            selectedOutline.SetActive(selected);
    }
}