using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GalleryItemView : MonoBehaviour
{
    [SerializeField] Image portrait;
    [SerializeField] TMP_Text nameLabel;
    [SerializeField] TMP_Text levelLabel;

    public void Bind(ConceptDTO concept, ConceptSO definition)
    {
        nameLabel.text = concept.Name;
        levelLabel.text = $"Lvl. {concept.Level}";
        portrait.sprite = definition != null ? definition.Sprite : null;
        portrait.enabled = portrait.sprite != null;
    }
}