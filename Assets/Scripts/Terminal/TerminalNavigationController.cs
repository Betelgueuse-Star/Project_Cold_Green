
using System;
using UnityEngine;

// Controla a navegação entre as abas do terminal.
// Apenas uma aba fica visível por vez.
public class TerminalNavigationController : MonoBehaviour
{
    [Header("Abas")]
    [SerializeField] private TerminalScreen[] screens;

    [Tooltip("Aba aberta na primeira vez que o terminal é usado")]
    [SerializeField] private int defaultScreenIndex;

    [Header("Interface do Terminal")]
    [SerializeField] private GameObject closeButton;
    [SerializeField] private GameObject tabBar;

    private TerminalScreen visibleScreen;
    private int currentScreenIndex;
    private bool isOpen;

    public int CurrentScreenIndex => currentScreenIndex;

    // Disparado ao trocar de aba.
    public event Action<int> OnScreenChanged;

    private void Awake()
    {
        currentScreenIndex = Mathf.Clamp(
            defaultScreenIndex,
            0,
            Mathf.Max(0, screens.Length - 1)
        );

        // Começa com todas as abas fechadas.
        for (int i = 0; i < screens.Length; i++)
        {
            if (screens[i] != null)
                screens[i].gameObject.SetActive(false);
        }

        // Interface começa escondida.
        SetTerminalUI(false);
    }

    // Chamado ao entrar no terminal.
    public void EnterNavigation()
    {
        if (isOpen || screens.Length == 0)
            return;

        isOpen = true;

        SetTerminalUI(true);
        DisplayScreen(currentScreenIndex);
    }

    // Chamado ao sair do terminal.
    public void ExitNavigation()
    {
        if (!isOpen)
            return;

        isOpen = false;

        if (visibleScreen != null)
        {
            visibleScreen.Hide();
            visibleScreen = null;
        }

        SetTerminalUI(false);
    }

    // Controla a visibilidade dos elementos da interface.
    private void SetTerminalUI(bool visible)
    {
        if (closeButton != null)
            closeButton.SetActive(visible);

        if (tabBar != null)
            tabBar.SetActive(visible);
    }

    // Chamado pelos botões da barra de abas.
    public void ShowScreen(int index)
    {
        if (!IsValidIndex(index))
        {
            Debug.LogWarning(
                $"{name}: aba {index} inválida ou não configurada.",
                this
            );
            return;
        }

        // Terminal fechado: guarda a aba para a próxima entrada.
        if (!isOpen)
        {
            currentScreenIndex = index;
            return;
        }

        DisplayScreen(index);
    }

    private void DisplayScreen(int index)
    {
        if (!IsValidIndex(index))
            return;

        TerminalScreen target = screens[index];
        currentScreenIndex = index;

        // Já é a aba visível.
        if (target == visibleScreen)
            return;

        if (visibleScreen != null)
            visibleScreen.Hide();

        visibleScreen = target;
        visibleScreen.Show();

        OnScreenChanged?.Invoke(index);
    }

    private bool IsValidIndex(int index)
    {
        return index >= 0 &&
               index < screens.Length &&
               screens[index] != null;
    }
}
