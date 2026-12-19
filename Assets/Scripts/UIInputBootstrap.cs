using UnityEngine;
using UnityEngine.InputSystem.UI;

/// <summary>Ajoute le module d'entrée UI (nouveau Input System) avec ses actions par défaut :
/// souris, clavier et manette peuvent naviguer dans le menu pause.</summary>
public class UIInputBootstrap : MonoBehaviour
{
    private void Awake()
    {
        var module = gameObject.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();
    }
}
