using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "ConceptDatabase", menuName = "CharacterSO/ConceptDatabase")]
public class ConceptDatabaseSO : ScriptableObject
{
    [SerializeField] List<ConceptSO> allConcepts;
    Dictionary<int, ConceptSO> _conceptsById;

    public ConceptSO GetById(int id)
    {
        _conceptsById ??= allConcepts.ToDictionary(x => x.Id);
        return _conceptsById.GetValueOrDefault(id);
    }
}