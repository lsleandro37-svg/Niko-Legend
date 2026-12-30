using UnityEngine;
using System.Collections.Generic;

public class NikoPrototype : MonoBehaviour
{
    public float speed = 4f;
    public float hp = 100f;
    CharacterController controller;
    Transform cam;
    float attackCooldown;
    readonly List<Transform> enemies = new List<Transform>();
    Vector2 move;
    bool attacking;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null) controller = gameObject.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = .38f;
        controller.center = new Vector3(0, .9f, 0);

        // Corpo provisório visível do Niko.
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Niko - corpo provisório";
        body.transform.SetParent(transform);
        body.transform.localPosition = new Vector3(0, .9f, 0);
        body.transform.localRotation = Quaternion.identity;
        body.transform.localScale = new Vector3(.55f, .9f, .55f);
        Destroy(body.GetComponent<Collider>());
        body.GetComponent<Renderer>().material.color = new Color(.15f, .35f, .8f);

        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            mainCam = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
        }
        cam = mainCam.transform;
        cam.position = transform.position + new Vector3(0, 5, -7);
        cam.LookAt(transform.position + Vector3.up);
        CreateDungeon();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal") + move.x;
        float z = Input.GetAxisRaw("Vertical") + move.y;
        Vector3 dir = Vector3.ClampMagnitude(new Vector3(x, 0, z), 1);
        if (dir.sqrMagnitude > .01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 12 * Time.deltaTime);
            controller.Move(dir * speed * Time.deltaTime);
        }
        controller.Move(Vector3.down * 9.8f * Time.deltaTime);
        cam.position = Vector3.Lerp(cam.position, transform.position + new Vector3(0, 5, -7), 5 * Time.deltaTime);
        cam.LookAt(transform.position + Vector3.up);

        attackCooldown -= Time.deltaTime;
        if ((attacking || Input.GetKeyDown(KeyCode.Space)) && attackCooldown <= 0)
        {
            attackCooldown = .55f;
            HitEnemy();
        }
        foreach (var e in enemies)
        {
            if (e)
            {
                Vector3 d = transform.position - e.position;
                d.y = 0;
                if (d.magnitude > 1.25f) e.position += d.normalized * 1.25f * Time.deltaTime;
            }
        }
    }

    void HitEnemy()
    {
        foreach (var e in enemies)
        {
            if (e && Vector3.Distance(transform.position, e.position) < 2.4f)
            {
                Destroy(e.gameObject);
                break;
            }
        }
    }

    void CreateDungeon()
    {
        RenderSettings.ambientLight = new Color(.35f, .35f, .42f);
        Make("Piso de pedra", PrimitiveType.Cube, new Vector3(0, -.35f, 0), new Vector3(24, .7f, 24), new Color(.22f, .24f, .28f));
        for (int i = -1; i <= 1; i += 2)
        {
            Make("Parede", PrimitiveType.Cube, new Vector3(i * 12, 2, 0), new Vector3(.8f, 4, 24), new Color(.16f, .17f, .2f));
            Make("Parede", PrimitiveType.Cube, new Vector3(0, 2, i * 12), new Vector3(24, 4, .8f), new Color(.16f, .17f, .2f));
        }
        Make("Tocha", PrimitiveType.Sphere, new Vector3(-4, 2, 5), Vector3.one * .35f, new Color(1, .45f, .08f));
        for (int i = 0; i < 5; i++) SpawnEnemy(i % 2 == 0 ? "Aranha" : "Rato", new Vector3(Random.Range(-7, 7), .45f, Random.Range(2, 8)));
        Light light = new GameObject("Luz da masmorra").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = .65f;
        light.transform.rotation = Quaternion.Euler(45, -30, 0);
    }

    void SpawnEnemy(string n, Vector3 p)
    {
        GameObject e = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        e.name = n;
        e.transform.position = p;
        e.transform.localScale = n == "Aranha" ? new Vector3(1, .45f, 1) : new Vector3(.65f, .7f, .65f);
        e.GetComponent<Renderer>().material.color = n == "Aranha" ? new Color(.15f, .04f, .03f) : new Color(.42f, .38f, .3f);
        enemies.Add(e.transform);
    }

    GameObject Make(string n, PrimitiveType t, Vector3 p, Vector3 s, Color c)
    {
        GameObject o = GameObject.CreatePrimitive(t);
        o.name = n;
        o.transform.position = p;
        o.transform.localScale = s;
        o.GetComponent<Renderer>().material.color = c;
        return o;
    }

    void OnGUI()
    {
        GUIStyle st = new GUIStyle(GUI.skin.button);
        st.fontSize = 26;
        float w = Screen.width, h = Screen.height, b = Mathf.Min(w, h) * .13f;
        GUI.Label(new Rect(18, 15, 300, 50), "NIKO  |  VIDA: " + Mathf.CeilToInt(hp), new GUIStyle(GUI.skin.label) { fontSize = 22, normal = { textColor = Color.white } });
        move = Vector2.zero;
        if (GUI.RepeatButton(new Rect(20, h - b * 2.2f, b, b), "▲", st)) move.y = 1;
        if (GUI.RepeatButton(new Rect(20, h - b * 1.1f, b, b), "▼", st)) move.y = -1;
        if (GUI.RepeatButton(new Rect(20 + b, h - b * 1.1f, b, b), "▶", st)) move.x = 1;
        if (GUI.RepeatButton(new Rect(20 - b, h - b * 1.1f, b, b), "◀", st)) move.x = -1;
        attacking = GUI.RepeatButton(new Rect(w - b * 1.6f, h - b * 1.5f, b * 1.35f, b * 1.1f), "ATACAR", st);
    }
}
