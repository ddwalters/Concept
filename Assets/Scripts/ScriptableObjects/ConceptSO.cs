using UnityEngine;

[CreateAssetMenu(fileName = "Concept", menuName = "CharacterSO/Concept")]
public class ConceptSO : ScriptableObject
{
    public int Id;

    public string Name;

    [SerializeField] public Sprite Sprite;
}