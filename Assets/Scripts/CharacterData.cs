using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Scriptable Objects/CharacterData")]
public class CharacterData : ScriptableObject
{
  public string characterName;
  public int price;
  public GameObject characterPrefab;
  public Sprite characterIcon;

  public bool isUnlocked;
}