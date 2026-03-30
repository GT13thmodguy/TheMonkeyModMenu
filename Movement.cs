using GorillaLocomotion;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace The_Monkey_Mod_Menu.Mods
{
    public class Movement : MonoBehaviour
    {
        // --- STATIC BOOLS (Matched to your Menu.cs) ---
        public static bool flyEnabled = false;
        public static bool speedBoostEnabled = false;
        public static bool maxspeedBoostEnabled = false;
        public static bool LongArmsEnabled = false;
        public static bool ResetLongarms = false;
        public static bool platsenabled = false;
        public static bool tagGunEnabled = false;
        public static bool rigCopyEnabled = false;
        public static bool SUPERDUPERSPEEDBOOST = false;

        // --- PRIVATE VARIABLES ---
        private static GameObject rightPlatform = null;
        private static Vector3 originalPos = Vector3.zero;
        private static bool isTagging = false;

        // Rig Copy Variables
        private static VRRig copyTarget = null;
        private static GameObject copyPointer = null;

        private void Update()
        {
            // Safety check: Disable all if not in a modded room
            if (!Plugin.InModdedRoom) { DisableAndResetAll(); return; }

            // Running all logic blocks
            UpdateFly();
            UpdateSpeed();
            UpdateLongArms();
            UpdatePlatforms();
            Noclip();
            UpdateRigCopy();
            Checkpoint();
            TagRandomPlayer();
            NoFingerMovement();
        }

        // --- 1. FLY ---
        public static void UpdateFly()
        {
            if (!flyEnabled) return;
            // Uses Right Primary Button (A/Cross)
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                GorillaLocomotion.GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * 12f * Time.deltaTime;
                GorillaLocomotion.GTPlayer.Instance.GetComponent<Rigidbody>().velocity = Vector3.zero;
            }
        }



        // --- 2. SPEED BOOST (Tiers) ---
        public static void UpdateSpeed()
        {
            if (maxspeedBoostEnabled)
            {
                GorillaLocomotion.GTPlayer.Instance.maxJumpSpeed = 100f;
                GorillaLocomotion.GTPlayer.Instance.jumpMultiplier = 15f;
            }
            else if (speedBoostEnabled)
            {
                GorillaLocomotion.GTPlayer.Instance.maxJumpSpeed = 9.5f;
                GorillaLocomotion.GTPlayer.Instance.jumpMultiplier = 1.45f;
            }
            if (SUPERDUPERSPEEDBOOST)
            {
                GorillaLocomotion.GTPlayer.Instance.maxJumpSpeed = 1000f;
                GorillaLocomotion.GTPlayer.Instance.jumpMultiplier = 100f;
            }
            else
            {
                // Default Gorilla Tag physics
                GorillaLocomotion.GTPlayer.Instance.maxJumpSpeed = 6.5f;
                GorillaLocomotion.GTPlayer.Instance.jumpMultiplier = 1.1f;
            }
        }

        // --- 3. PLATFORMS ---
        // Make sure you have this variable at the top of Movement.cs
        private static GameObject leftPlatform = null;

        public static void UpdatePlatforms()
        {
            // Cleanup: If the mod is toggled off, destroy both platforms
            if (!platsenabled)
            {
                if (rightPlatform != null) Destroy(rightPlatform);
                if (leftPlatform != null) Destroy(leftPlatform);
                return;
            }

            // Get transforms for both hands
            Transform rHand = GorillaLocomotion.GTPlayer.Instance.GetControllerTransform(false);
            Transform lHand = GorillaLocomotion.GTPlayer.Instance.GetControllerTransform(true);

            // --- RIGHT HAND LOGIC ---
            if (ControllerInputPoller.instance.rightControllerGripFloat > 0.5f)
            {
                if (rightPlatform == null)
                {
                    rightPlatform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    rightPlatform.transform.localScale = new Vector3(0.35f, 0.03f, 0.4f);
                    rightPlatform.GetComponent<Renderer>().material.color = new Color(0, 1, 1, 0.5f);
                    // Optional: Destroy collider if you want them to be visual only, 
                    // but keep it if you want to stand on them!
                }
                rightPlatform.transform.position = rHand.position + new Vector3(0, -0.05f, 0);
                rightPlatform.transform.rotation = rHand.rotation;
            }
            else if (rightPlatform != null)
            {
                Destroy(rightPlatform);
            }

            // --- LEFT HAND LOGIC ---
            if (ControllerInputPoller.instance.leftControllerGripFloat > 0.5f)
            {
                if (leftPlatform == null)
                {
                    leftPlatform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    leftPlatform.transform.localScale = new Vector3(0.35f, 0.03f, 0.4f);
                    leftPlatform.GetComponent<Renderer>().material.color = new Color(0, 1, 1, 0.5f);
                }
                leftPlatform.transform.position = lHand.position + new Vector3(0, -0.05f, 0);
                leftPlatform.transform.rotation = lHand.rotation;
            }
            else if (leftPlatform != null)
            {
                Destroy(leftPlatform);
            }
        }

        // --- 4. TAG GUN ---
      

        // --- 5. RIG COPY (Puppet Mod) ---
        public static void UpdateRigCopy()
        {
            Transform rHand = GorillaLocomotion.GTPlayer.Instance.GetControllerTransform(false);
            bool holdingGrip = ControllerInputPoller.instance.rightControllerGripFloat > 0.5f;
            bool pressedTrigger = ControllerInputPoller.instance.rightControllerIndexFloat > 0.5f;

            if (!rigCopyEnabled)
            {
                if (copyPointer != null) copyPointer.SetActive(false);
                copyTarget = null;
                GorillaTagger.Instance.offlineVRRig.enabled = true; // Safety re-enable
                return;
            }

            if (holdingGrip)
            {
                if (copyPointer == null)
                {
                    copyPointer = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    copyPointer.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
                    copyPointer.GetComponent<Renderer>().material.color = Color.green;
                    Destroy(copyPointer.GetComponent<Collider>());
                }
                copyPointer.SetActive(true);
                copyPointer.transform.position = rHand.position + (rHand.forward * 0.15f);

                RaycastHit hit;
                if (Physics.Raycast(rHand.position, rHand.forward, out hit, 100f, 1 << 20))
                {
                    if (pressedTrigger)
                    {
                        VRRig rig = hit.collider.GetComponentInParent<VRRig>();
                        if (rig != null && !rig.isMyPlayer) copyTarget = rig;
                    }
                }
            }
            else if (copyPointer != null) copyPointer.SetActive(false);

            if (copyTarget != null)
            {
                // Mirror their movement
                GorillaTagger.Instance.offlineVRRig.enabled = false;
                GorillaTagger.Instance.offlineVRRig.transform.position = copyTarget.transform.position;
                GorillaTagger.Instance.offlineVRRig.transform.rotation = copyTarget.transform.rotation;

                // Sync bone rotations
                GorillaTagger.Instance.offlineVRRig.head.rigTarget.rotation = copyTarget.head.rigTarget.rotation;
                GorillaTagger.Instance.offlineVRRig.leftHand.rigTarget.rotation = copyTarget.leftHand.rigTarget.rotation;
                GorillaTagger.Instance.offlineVRRig.rightHand.rigTarget.rotation = copyTarget.rightHand.rigTarget.rotation;
            }
            else
            {
                GorillaTagger.Instance.offlineVRRig.enabled = true;
            }
        }

        // --- 6. LONG ARMS ---
        public static void UpdateLongArms()
        {
            if (LongArmsEnabled)
            {
                GorillaLocomotion.GTPlayer.Instance.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            }
            else if (ResetLongarms || GorillaLocomotion.GTPlayer.Instance.transform.localScale != Vector3.one)
            {
                GorillaLocomotion.GTPlayer.Instance.transform.localScale = Vector3.one;
                ResetLongarms = false;
            }
        }

        public static bool NoCilpEnabled = false;
        public static void Noclip()
        {
            if(!NoCilpEnabled)
            return;

            foreach (MeshCollider i in Resources.FindObjectsOfTypeAll<MeshCollider>())
            {
                i.enabled = !ControllerInputPoller.instance.rightControllerTriggerButton;
            }
        }

        public static GameObject checkPoint;
        public static bool checkPointSet = false;
        public static void Checkpoint()
        {
            if (!checkPointSet)
                return;
            if (ControllerInputPoller.instance.rightControllerTriggerButton)
            {
                if (checkPoint == null)
                {
                    checkPoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    Destroy(checkPoint.GetComponent<Collider>());
                }
                else
                {
                    checkPoint.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    checkPoint.transform.position = GorillaTagger.Instance.rightHandTransform.position;

                    checkPoint.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;

                    checkPoint.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
                    checkPoint.GetComponent<Renderer>().material.color = Color.black;
                }
            }
            if (checkPoint != null)
            {
                if (ControllerInputPoller.instance.rightGrab)
                {
                    var plr = GorillaLocomotion.GTPlayer.Instance;
                    plr.TeleportTo(checkPoint.transform.position + new Vector3(0f, 1.2f, 0f), Quaternion.identity, false, true);
                    GorillaTagger.Instance.offlineVRRig.PlayHandTapLocal(114, false, 9999f);
                }
            }
        }

        public static bool TagRandomPlayerEnabled = false;
        public static void TagRandomPlayer()
        {
            if (!TagRandomPlayerEnabled)
                return;
            foreach (Player i in PhotonNetwork.PlayerList)
            {
                VRRig vrRig = GorillaGameManager.instance.FindPlayerVRRig(i);
                if (!vrRig.mainSkin.material.name.Contains("fected"))
                {
                    GorillaLocomotion.GTPlayer.Instance.TeleportTo(vrRig.transform.position, Quaternion.identity, false, true);
                }
            }
        }

        public static bool NFMEnabled = false;
        public static void NoFingerMovement()
        {
            if (!NFMEnabled)
                return;
            ControllerInputPoller.instance.leftControllerGripFloat = 0f;
            ControllerInputPoller.instance.rightControllerGripFloat = 0f;
            ControllerInputPoller.instance.leftControllerIndexFloat = 0f;
            ControllerInputPoller.instance.rightControllerIndexFloat = 0f;
            ControllerInputPoller.instance.leftControllerPrimaryButton = false;
            ControllerInputPoller.instance.rightControllerPrimaryButton = false;
            ControllerInputPoller.instance.leftControllerSecondaryButton = false;
            ControllerInputPoller.instance.rightControllerSecondaryButton = false;
            ControllerInputPoller.instance.leftGrab = false;
            ControllerInputPoller.instance.rightGrab = false;
        }


        private void DisableAndResetAll()
        {
            flyEnabled = speedBoostEnabled = LongArmsEnabled = maxspeedBoostEnabled = platsenabled = rigCopyEnabled = SUPERDUPERSPEEDBOOST = NoCilpEnabled = checkPointSet = TagRandomPlayerEnabled = NFMEnabled = false;
            UpdateSpeed();
            UpdateLongArms();
            if (rightPlatform != null) Destroy(rightPlatform);
            if (copyPointer != null) Destroy(copyPointer);

            LineRenderer lr = GorillaLocomotion.GTPlayer.Instance.GetControllerTransform(false).GetComponent<LineRenderer>();
            if (lr != null) lr.enabled = false;

            GorillaTagger.Instance.offlineVRRig.enabled = true;
        }
    }
}