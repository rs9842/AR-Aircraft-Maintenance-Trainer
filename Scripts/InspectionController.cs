using UnityEngine;
using TMPro;

[System.Serializable]

public class InspectionStep
{
    public string title;
    [TextArea] public string instruction;
}
public class InspectionController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TMP_Text titleText;
    public TMP_Text instructionText;
    public TMP_Text counterText;

    public InspectionStep[] steps =
    {
        new InspectionStep { title = "Overall Condition",
            instruction = "Look at the whole wheel and tire assembly. Note anything unusual before checking individual parts."},
        new InspectionStep { title = "Tire Tread",
            instruction = "Check the tread for abnormal wear and flat spots. Walk around the tire so the whole surface is checked."},
        new InspectionStep { title = "Cuts and Damage",
            instruction = "Look for cuts and embedded objects. Mark suspect damage instead of probing it."},
        new InspectionStep { title = "Bulges",
            instruction = "Check the tread, sidewall, and bead for bulges. A bulge suggests separation, and the tire should be removed from service."},
        new InspectionStep { title = "Wheel",
            instruction = "Check the wheel for wear, corrosion, and abnormal play."},
        new InspectionStep { title = "Strut and Support",
            instruction = "Check the strut, support, and attachments for wear, corrosion, misalignment, and abnormal play."},
        new InspectionStep { title = "Final Note",
            instruction = "This is a learning aid. Real inspections must follow the aircraft maintenance manual limits."},


    };

    static readonly string[][] highlighByStep =
     {
        new string [] { },
        new string [] {"Tire"},
        new string [] {"Tire"},
        new string [] {"Tire"},
        new string [] {"Wheel"},
        new string [] {"Strut Piston", "Support"},
        new string [] { },

    };

    public Color highlightColor = new Color(1f, 0.8f, 0.1f);
    private MaterialPropertyBlock block; 

    private int index;

    void Start()
    {
        block = new MaterialPropertyBlock();
        Show(0);
        InvokeRepeating(nameof(ApplyHighlight), 0.5f, 0.5f);
    }

    public void Next()
    {
        if (index < steps.Length - 1) Show(index + 1); 
    }

    public void Previous()
    {
        if (index > 0) Show(index - 1);
    }

    public void ResetSteps() => Show(0);

    void Show(int i)
    {
        if (steps.Length == 0) return;
        index = i;
        titleText.text = steps[i].title;
        instructionText.text = steps[i].instruction;
        counterText.text = $"Step {i + 1} / {steps.Length}";
        ApplyHighlight();
    }

    void ApplyHighlight()
    {
        var parts = FindObjectsByType<SelectablePart>();
        if (parts.Length == 0) return;

        string[] names = index < highlighByStep.Length ? highlighByStep[index] : new string[0];

        foreach (var part in parts)
        {
            bool on = System.Array.IndexOf(names, part.partName) >= 0;
            foreach (var r in part.GetComponentsInChildren<Renderer>())
            {
                if (on)
                {
                    block.Clear();
                    block.SetColor("_BaseColor", highlightColor);
                    block.SetColor("_Color", highlightColor);
                    r.SetPropertyBlock(block);

                }
                else
                {
                    r.SetPropertyBlock(null);
                }

            }
        }
    }





}
