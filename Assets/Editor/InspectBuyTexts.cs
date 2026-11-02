using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
[InitializeOnLoad]
public static class InspectBuyTexts
{
    static InspectBuyTexts() { EditorApplication.delayCall += Inspect; }
    static void Inspect()
    {
        var texts = Resources.FindObjectsOfTypeAll<TMP_Text>().Where(t => t.gameObject.scene.IsValid()).Select(t => t.gameObject.scene.name + " | " + PathOf(t.transform) + " | " + t.text + " | " + t.rectTransform.anchoredPosition + " | " + t.rectTransform.sizeDelta);
        File.WriteAllLines("Temp/BuyTextsReport.txt", texts);
    }
    static string PathOf(Transform t) { return t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name; }
}
