using UnityEngine;

[CreateAssetMenu(fileName = "Concept", menuName = "CharacterSO/Concept")]
public class ConceptSO : ScriptableObject
{
    public int Id;

    [SerializeField] public Sprite Sprite;
}