using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class dataHero
{
    public Transform Player;
    public Transform Camera;
    public Interaction Interaction;
    public Inventory Inventory;
    public stamina Stamina;
    public MusicalAccompaniment Musical;
    public Transform[] Sheep = new Transform[1];
    public Transform[] CubeNav = new Transform[1];
    public MoveSheep[] MoveSheep = new MoveSheep[1];
    public TimerHairGrowth[] TimerHairGrowth = new TimerHairGrowth[1];
    public VoiceSheep[] VoiceSheep = new VoiceSheep[1];
}
