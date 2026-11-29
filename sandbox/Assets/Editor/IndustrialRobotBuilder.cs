using System.Collections.Generic;
using Unity.Netcode;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Build the same scene network objects for the shipped scene and future regenerations.</summary>
public static class IndustrialRobotBuilder
{
    public static void Install()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity");
        PopulateKiln(GameObject.Find(KilnLayout.RootName).transform);
        PopulateBarrens(GameObject.Find(BarrensLayout.RootName).transform);
        EditorSceneManager.SaveScene(scene);
    }

    public const string PackName = "Robot Pack";

    public static void PopulateKiln(Transform root)
    {
        Build(root, RobotJob.Haul, "Shift Hauler", new Vector3(-8,.05f,5));
        Build(root, RobotJob.Boxer, "Shift Boxer", new Vector3(-14,.05f,11));
        Build(root, RobotJob.Hound, "Load Hound", new Vector3(10,.05f,-9));
    }

    public static void PopulateBarrens(Transform root)
    {
        Build(root, RobotJob.Sort, "Quota Picker", new Vector3(10,.05f,3));
        Build(root, RobotJob.Inspect, "Audit Walker", new Vector3(-8,.05f,-15));
        Build(root, RobotJob.Stack, "Rack Stacker", new Vector3(12,.05f,-22));
        Build(root, RobotJob.Drone, "Pulse Drone", new Vector3(-11,.05f,9));
        var pack = root.Find(PackName);
        if (pack == null)
        {
            pack = new GameObject(PackName).transform;
            pack.SetParent(root, false);
            pack.localPosition = Vector3.zero;
        }
        var boxer = Build(pack, RobotJob.Boxer, "Shift Boxer \u00b7 Rudel", new Vector3(9,.05f,10));
        var hound = Build(pack, RobotJob.Hound, "Load Hound \u00b7 Rudel", new Vector3(11,.05f,9));
        var drone = Build(pack, RobotJob.Drone, "Pulse Drone \u00b7 Rudel", new Vector3(10,.05f,12));
        var gate = pack.GetComponent<RobotGroupGate>();
        if (gate == null) gate = pack.gameObject.AddComponent<RobotGroupGate>();
        gate.singles = new System.Collections.Generic.List<IndustrialRobot>
        {
            root.Find("Shift Boxer")?.GetComponent<IndustrialRobot>(),
            root.Find("Load Hound")?.GetComponent<IndustrialRobot>(),
            root.Find("Pulse Drone")?.GetComponent<IndustrialRobot>(),
        };
        gate.members = new System.Collections.Generic.List<GameObject>
            { boxer.gameObject, hound.gameObject, drone.gameObject };
        // Saved active: NGO only spawns active in-scene objects; RobotGroupGate hides them at runtime.
        foreach (var member in gate.members) member.SetActive(true);
    }

    static IndustrialRobot Build(Transform root, RobotJob job, string name, Vector3 offset)
    {
        var existing = root.Find(name);
        if (existing != null) return existing.GetComponent<IndustrialRobot>();
        var body = new GameObject(name);
        body.tag = "Husk";
        body.transform.SetParent(root,false);
        body.transform.localPosition = offset;
        var hit = body.AddComponent<BoxCollider>();
        hit.size = job == RobotJob.Haul ? new Vector3(1.6f,.9f,2) : job == RobotJob.Hound ? new Vector3(1.2f,.9f,2.2f) : new Vector3(1.3f,1.6f,1.5f);
        hit.center = Vector3.up * hit.size.y/2;
        body.AddComponent<NetworkObject>();
        body.AddComponent<EnemyHealth>().SetTier(18,LootTier.Normal);
        var robot = body.AddComponent<IndustrialRobot>();
        robot.job = job;
        robot.machine = new GameObject("Machine").transform;
        robot.machine.SetParent(body.transform,false);
        body.GetComponent<EnemyHealth>().corpseModel = robot.machine.gameObject;
        var armor = new List<Renderer>();
        var lamps = new List<Renderer>();

        Transform Part(string label, Vector3 position, Vector3 size, bool lit = false, PrimitiveType shape = PrimitiveType.Cube)
        {
            var part = GameObject.CreatePrimitive(shape);
            part.name = label;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(robot.machine,false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            (lit ? lamps : armor).Add(part.GetComponent<Renderer>());
            return part.transform;
        }

        if (job == RobotJob.Haul)
        {
            Part("Tractor",new Vector3(0,.34f,0), new Vector3(1.55f,.54f,1.9f));
            Part("Lidar",new Vector3(0,.7f,.5f),new Vector3(.5f,.12f,.5f),true,PrimitiveType.Cylinder);
            for (int i=0;i<2;i++)
                Part("Freight",new Vector3(0,.45f,-1.4f-i*.95f),new Vector3(1.25f,.85f,.85f));
        }
        else if (job == RobotJob.Inspect)
        {
            Part("Chassis",Vector3.up*.92f,new Vector3(.72f,.53f,1.3f));
            for (int i=0;i<4;i++)
            {
                float side = i%2==0 ? -1 : 1;
                var leg = Part("Leg",new Vector3(side*.46f,.45f,i<2 ? .45f : -.45f),new Vector3(.16f,.86f,.22f));
                leg.localRotation = Quaternion.Euler(14,0,side*15);
            }
            Part("Optic",new Vector3(0,1.28f,.62f),Vector3.one*.46f,true,PrimitiveType.Sphere);
            // A solid inspection cabinet gives both approaches a sight break.
            var cabinet = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cabinet.name = "Inspection cabinet";
            cabinet.transform.SetParent(root,false);
            cabinet.transform.localPosition = offset + new Vector3(2,1,2);
            cabinet.transform.localScale = new Vector3(1.5f,2,1.5f);
        }
        else if (job == RobotJob.Boxer)
        {
            Part("Torso",new Vector3(0,1.15f,0),new Vector3(.9f,1.1f,.55f));
            Part("Head",new Vector3(0,2f,0),Vector3.one*.4f,false,PrimitiveType.Sphere);
            Part("Shoulders",new Vector3(0,1.6f,0),new Vector3(1.7f,.3f,.4f));
            for (int i=0;i<2;i++)
            {
                float side = i==0 ? -1 : 1;
                Part("Leg",new Vector3(side*.25f,.45f,0),new Vector3(.28f,.9f,.32f));
                Part("Glove",new Vector3(side*.95f,1.1f,.2f),Vector3.one*.45f,true,PrimitiveType.Sphere);
            }
        }
        else if (job == RobotJob.Hound)
        {
            Part("Hull",new Vector3(0,.85f,0),new Vector3(1f,.7f,2f));
            Part("Snout",new Vector3(0,1f,1.1f),new Vector3(.5f,.4f,.4f));
            for (int i=0;i<4;i++)
            {
                float x = i%2==0 ? -.4f : .4f, z = i<2 ? .7f : -.7f;
                Part("Leg",new Vector3(x,.42f,z),new Vector3(.22f,.85f,.28f));
                Part("Foot",new Vector3(x,.06f,z),new Vector3(.45f,.12f,.55f));
            }
            Part("Crate left",new Vector3(-.25f,1.45f,-.4f),new Vector3(.45f,.5f,.7f));
            Part("Crate right",new Vector3(.25f,1.45f,.4f),new Vector3(.45f,.5f,.7f));
            Part("Beacon",new Vector3(0,1.35f,-.9f),Vector3.one*.3f,true,PrimitiveType.Sphere);
        }
        else if (job == RobotJob.Drone)
        {
            Part("Ring outer",new Vector3(0,1.6f,0),new Vector3(2.2f,.12f,2.2f),false,PrimitiveType.Cylinder);
            Part("Ring middle",new Vector3(0,1.75f,0),new Vector3(1.5f,.12f,1.5f),false,PrimitiveType.Cylinder);
            Part("Ring inner",new Vector3(0,1.9f,0),new Vector3(.8f,.12f,.8f),false,PrimitiveType.Cylinder);
            Part("Core",new Vector3(0,1.75f,0),Vector3.one*.5f,true,PrimitiveType.Sphere);
        }
        else
        {
            Part("Base",Vector3.up*.28f,new Vector3(1.4f,.55f,1.45f));
            Part("Mast",new Vector3(-.35f,1.24f,0),new Vector3(.35f,2,.45f));
            Part("Boom",new Vector3(.1f,2.15f,0),new Vector3(1.22f,.25f,.32f));
            robot.tool = Part("Gripper",Vector3.up*2,new Vector3(.85f,.24f,.7f),true);
            if (job == RobotJob.Stack)
            {
                robot.cargo = Part("Server rack",Vector3.up*.7f,new Vector3(1.8f,1.4f,1.8f));
                robot.cargo.gameObject.AddComponent<BoxCollider>();
                for (int row = 0; row < 4; row++)
                {
                    var slot = Part("Drive bay", new Vector3(0, .27f + row * .28f, .91f),
                        new Vector3(1.38f, .055f, .035f), true);
                    slot.SetParent(robot.cargo, true);
                }
                robot.cargo.gameObject.SetActive(false);
            }
            else
            {
                var parcel = Part("Request crate", Vector3.up * 1.54f, new Vector3(.9f,.5f,.72f));
                parcel.SetParent(robot.tool,true);
                for (int i=0;i<4;i++)
            {
                var cup = Part("Vacuum cup",new Vector3((i%2-.5f)*.5f,1.83f,(i/2-.5f)*.43f),new Vector3(.26f,.09f,.26f),true,PrimitiveType.Cylinder);
                cup.SetParent(robot.tool,true);
                }
            }
        }
        robot.armor = armor.ToArray();
        robot.lamps = lamps.ToArray();
        return robot;
    }
}
