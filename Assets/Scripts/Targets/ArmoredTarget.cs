using UnityEngine;

public class ArmoredTarget : Target
{
    [SerializeField] private Renderer armour;
    [SerializeField] private Material brokenMaterial;

    public override string Kind => "Blindée";

    protected override void Awake()
    {
        base.Awake();
        Require.Field(this, armour, nameof(armour));
        Require.Field(this, brokenMaterial, nameof(brokenMaterial));
    }

    protected override void OnHit()
    {
        if (armour != null && brokenMaterial != null)
        {
            armour.sharedMaterial = brokenMaterial;
        }
    }
}
