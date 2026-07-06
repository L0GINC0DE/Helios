using System;
using TMPro;
using UnityEngine;

public class Combo : MonoBehaviour
{
    public static Combo instance;
    public int combo = 0;
    public int maxCombo = 0;
    public TextMeshProUGUI comboText;

    public int MaxCombo => maxCombo;

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        if (comboText == null) return;
        comboText.text = $"{combo}";
    }

    public void AddCombo()
    {
        combo++;
        if (combo > maxCombo)
            maxCombo = combo;
    }

    public void ResetCombo()
    {
        combo = 0;
    }
}
