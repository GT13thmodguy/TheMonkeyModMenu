using GorillaLocomotion;
using Photon.Pun;
using UnityEngine;

namespace The_Monkey_Mod_Menu.Mods
{
    public class Visual : MonoBehaviour
    {
        // --- STATIC BOOLS (Matched to Menu.cs) ---
        public static bool tracersEnabled = false;
        public static bool InfoGun = false;
        public static bool gripSpheresEnabled = false;
        public static bool SkeletonEnabled = false;
        public static bool ChamsEnabled = false;
        public static bool ForestSphereRain = false;

        // --- PRIVATE VARIABLES ---
        private static VRRig lockedRig = null;
        private static GameObject nameTagObj = null;
        private static TextMesh nameTagText = null;
        private static GameObject infoPointer = null;
        private static float nextRainTime = 0f;

        private void Update()
        {
            if (!Plugin.InModdedRoom) { DisableAndCleanup(); return; }

            // These must run every frame to handle the "Toggling Off" logic
            DrawTracers();
            UpdateInfoGun();
            DrawSkeleton();
            UpdateChams();
            
        }

        // --- 1. CHAMS ---
        public static void UpdateChams()
        {
            foreach (VRRig rig in GameObject.FindObjectsOfType<VRRig>())
            {
                if (rig == null || rig.isMyPlayer) continue;

                if (ChamsEnabled)
                {
                    rig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
                    rig.mainSkin.material.color = Color.magenta;
                }
                else if (rig.mainSkin.material.shader == Shader.Find("GUI/Text Shader"))
                {
                    rig.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
                }
            }
        }

        // --- 2. TRACERS ---
        public static void DrawTracers()
        {
            foreach (VRRig rig in GameObject.FindObjectsOfType<VRRig>())
            {
                if (rig == null || rig.isMyPlayer) continue;

                LineRenderer line = rig.gameObject.GetComponent<LineRenderer>();
                if (line == null)
                {
                    line = rig.gameObject.AddComponent<LineRenderer>();
                    line.material = new Material(Shader.Find("Sprites/Default"));
                    line.startWidth = 0.015f; line.endWidth = 0.015f;
                    line.startColor = Color.cyan; line.endColor = Color.blue;
                }

                line.enabled = tracersEnabled;
                if (tracersEnabled)
                {
                    line.SetPosition(0, GorillaLocomotion.GTPlayer.Instance.GetControllerTransform(false).position);
                    line.SetPosition(1, rig.transform.position);
                }
            }
        }

        // --- 3. INFO GUN ---
        public static void UpdateInfoGun()
        {
            Transform rHand = GorillaLocomotion.GTPlayer.Instance.GetControllerTransform(false);
            LineRenderer lr = rHand.GetComponent<LineRenderer>() ?? rHand.gameObject.AddComponent<LineRenderer>();

            if (!InfoGun)
            {
                lr.enabled = false;
                The_Monkey_Mod_Menu.Utils.NotifiLib.SetText("");
                return;
            }

            lr.enabled = true;
            lr.startWidth = 0.02f; lr.endWidth = 0.02f;
            lr.material.shader = Shader.Find("Sprites/Default");
            lr.startColor = Color.cyan; lr.endColor = Color.cyan;

            RaycastHit hit;
            // Layer 20 is for Players/VRRigs
            if (Physics.Raycast(rHand.position, rHand.forward, out hit, 100f, 1 << 20))
            {
                lr.SetPosition(0, rHand.position);
                lr.SetPosition(1, hit.point);

                // ... inside your Info Gun Raycast hit logic ...
                if (ControllerInputPoller.instance.rightControllerIndexFloat > 0.5f)
                {
                    VRRig targetRig = hit.collider.GetComponentInParent<VRRig>();
                    if (targetRig != null)
                    {
                        // FIX: Find the Text component on the name tag
                        string name = "Unknown";
                        var nameTag = targetRig.GetComponentInChildren<UnityEngine.UI.Text>();

                        if (nameTag != null)
                        {
                            name = nameTag.text; // Found it!
                        }

                        // Calculate Distance and FPS
                        float distance = Vector3.Distance(GorillaLocomotion.GTPlayer.Instance.transform.position, targetRig.transform.position);
                        int targetFPS = Mathf.RoundToInt(1f / Time.unscaledDeltaTime);

                        // Update your Cyan Screen Tooltip
                        The_Monkey_Mod_Menu.Utils.NotifiLib.SetText($"NAME: {name} | FPS: {targetFPS} | DIST: {distance:F1}m");
                    }
                }
            }
        }

        // --- 4. SKELETON ESP ---
        public static void DrawSkeleton()
        {
            foreach (VRRig rig in GameObject.FindObjectsOfType<VRRig>())
            {
                if (rig == null || rig.isMyPlayer) continue;
                DrawBone(rig, rig.headMesh.transform.position, rig.transform.position, 0);
                DrawBone(rig, rig.transform.position, rig.leftHandTransform.position, 1);
                DrawBone(rig, rig.transform.position, rig.rightHandTransform.position, 2);
            }
        }

        private static void DrawBone(VRRig rig, Vector3 start, Vector3 end, int index)
        {
            string name = "BoneLine_" + index;
            Transform t = rig.transform.Find(name);
            LineRenderer lr = (t == null) ? new GameObject(name).AddComponent<LineRenderer>() : t.GetComponent<LineRenderer>();

            if (t == null)
            {
                lr.transform.SetParent(rig.transform);
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.startWidth = 0.02f; lr.endWidth = 0.02f;
                lr.startColor = Color.cyan; lr.endColor = Color.cyan;
            }

            lr.enabled = SkeletonEnabled;
            lr.SetPosition(0, start);
            lr.SetPosition(1, end);
        }


        private void DisableAndCleanup()
        {
            tracersEnabled = InfoGun = SkeletonEnabled = ChamsEnabled = false;
            if (nameTagObj != null) nameTagObj.SetActive(false);
            if (infoPointer != null) infoPointer.SetActive(false);
            UpdateChams();
            DrawTracers();
            DrawSkeleton();
        }
    }
}