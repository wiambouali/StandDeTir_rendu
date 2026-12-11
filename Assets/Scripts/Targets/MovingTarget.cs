using UnityEngine;

public class MovingTarget : Target
{
    [SerializeField] private float distance = 2.5f;
    [SerializeField] private float speed = 2.5f;

    public override string Kind => "Mobile";

    private Vector3 origin;
    private float travelled;

    protected override void Awake()
    {
        base.Awake();
        origin = transform.position;
        travelled = Random.Range(0f, distance * 2f);
    }

    protected override void Tick(float deltaTime)
    {
        travelled += speed * deltaTime;
        float offset = Mathf.PingPong(travelled, distance * 2f) - distance;
        transform.position = origin + transform.right * offset;
    }
}
