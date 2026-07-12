using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GalleryItemView : MonoBehaviour
{
    [SerializeField] Image portrait;
    [SerializeField] TMP_Text nameLabel;
    [SerializeField] TMP_Text levelLabel;

    public void Bind(ConceptOwnershipDTO ownership, ConceptSO definition)
    {
        nameLabel.text = definition != null ? definition.Name : ownership.ConceptId.ToString();
        levelLabel.text = $"Lvl. {ownership.Level}";
        SetPortrait(definition);
    }

    public void Bind(GachaPullResultItemDTO result, ConceptSO definition)
    {
        nameLabel.text = definition != null ? definition.Name : result.Name;
        levelLabel.text = $"Rank {result.Rank}";
        SetPortrait(definition);
    }

    void SetPortrait(ConceptSO definition)
    {
        portrait.sprite = definition != null ? definition.Sprite : null;
        portrait.enabled = portrait.sprite != null;
    }
}