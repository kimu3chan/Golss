using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PlayerValue", order = int.MaxValue)]
public class PlayerAmound : ScriptableObject
{
    public float maxhp;
    public float maxerg;
    public float maxmana;
    public float speed;
    public float runspeed;
    public float ergtime;
}
