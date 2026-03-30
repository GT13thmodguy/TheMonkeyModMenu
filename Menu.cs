using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using The_Monkey_Mod_Menu.Mods;

namespace The_Monkey_Mod_Menu
{
    public class Menu : MonoBehaviour
    {
        private GameObject menuRoot;
        private Transform leftHand;
        private int pageNumber = 0;
        private const int ButtonsPerPage = 7;
        private bool menuOpen;
        private bool prevLeftSecondary;

        private readonly List<GameObject> spawnedButtons = new List<GameObject>();

        private enum Page
        {
            Main,
            Movement,
            Visual
        }

        private Page currentPage = Page.Main;

        // Layout settings
        private float nextY;
        private const float StartY = 0.12f;
        private const float StepY = 0.045f;

        private void Start()
        {
            StartCoroutine(WaitAndBuild());
        }

        private IEnumerator WaitAndBuild()
        {
            // Wait until Gorilla Tag is actually loaded
            while (GorillaTagger.Instance == null || GorillaTagger.Instance.leftHandTransform == null)
                yield return null;

            leftHand = GorillaTagger.Instance.leftHandTransform;

            BuildMenuRoot();
            SetOpen(false); // Start with menu closed
            RebuildPage();
        }

        private void Update()
        {
            // Safety: If not in a modded room, keep the menu closed
            if (!Plugin.InModdedRoom)
            {
                if (menuOpen) SetOpen(false);
                prevLeftSecondary = false;
                return;
            }

            if (ControllerInputPoller.instance == null) return;

            // Check for Left Secondary (usually 'Y' or 'B' depending on hand)
            bool pressed = ControllerInputPoller.instance.leftControllerSecondaryButton;

            if (pressed && !prevLeftSecondary)
            {
                SetOpen(!menuOpen);
                if (menuOpen) RebuildPage();
            }

            prevLeftSecondary = pressed;

            // Keep the menu attached and facing the right way
            if (menuRoot != null && menuOpen)
            {
                menuRoot.transform.localPosition = new Vector3(0.03f, 0.02f, 0.08f);
                menuRoot.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            }
        }

        private void BuildMenuRoot()
        {
            menuRoot = new GameObject("HandMenuRoot");
            menuRoot.transform.SetParent(leftHand, false);

            // Create the Black Tablet Background
            GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plate.transform.SetParent(menuRoot.transform, false);
            plate.transform.localScale = new Vector3(0.15f, 0.25f, 0.01f); // Tablet size
            plate.transform.localPosition = new Vector3(0f, 0.05f, 0.01f); // Positioned behind buttons
            plate.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
            plate.GetComponent<Renderer>().material.color = Color.black;
            Destroy(plate.GetComponent<BoxCollider>()); // Just visual
        }
        private void RebuildPage()
        {
            ClearButtons();
            BeginLayout();
            CreateTitle3D("THE MONKE MENU");

            // This list will hold all the buttons we WANT to show for a category
            List<Action> buttonList = new List<Action>();

            if (currentPage == Page.Main)
            {
                pageNumber = 0; // Reset page when on Main
                CreateCategoryButton("Movement Mods >", "Browse movement cheats", () => { currentPage = Page.Movement; RebuildPage(); });
                CreateCategoryButton("Visual Mods >", "Browse visual cheats", () => { currentPage = Page.Visual; RebuildPage(); });
                return; // Main page doesn't need paging logic
            }
            else if (currentPage == Page.Movement)
            {
                CreateCategoryButton("< BACK", "Return to main menu", () => { currentPage = Page.Main; RebuildPage(); });

                // MOVEMENT MODS - Make sure to include the "" description!
                CreateToggleButton($"Fly: {(Movement.flyEnabled ? "ON" : "OFF")}", "Makes you fly when you hold A", Movement.flyEnabled, () => { Movement.flyEnabled = !Movement.flyEnabled; RebuildPage(); });
                CreateToggleButton($"Speed: {(Movement.speedBoostEnabled ? "ON" : "OFF")}", "Gives you a speedboost", Movement.speedBoostEnabled, () => { Movement.speedBoostEnabled = !Movement.speedBoostEnabled; RebuildPage(); });
                CreateToggleButton($"Long Arms: {(Movement.LongArmsEnabled ? "ON" : "OFF")}", "Makes your arms longer than usual", Movement.LongArmsEnabled, () => { Movement.LongArmsEnabled = !Movement.LongArmsEnabled; RebuildPage(); });
                CreateToggleButton($"Reset Arms", "Reset your scale to normal", false, () => { Movement.ResetLongarms = true; RebuildPage(); });
                CreateToggleButton($"Super Speed: {(Movement.maxspeedBoostEnabled ? "ON" : "OFF")}", "Makes you go SONIC SPEED!!!", Movement.maxspeedBoostEnabled, () => { Movement.maxspeedBoostEnabled = !Movement.maxspeedBoostEnabled; RebuildPage(); });
                CreateToggleButton($"SuperDUPER Speed: {(Movement.SUPERDUPERSPEEDBOOST ? "ON" : "OFF")}", "Makes you go SONIC SPEED!!!", Movement.SUPERDUPERSPEEDBOOST, () => { Movement.SUPERDUPERSPEEDBOOST = !Movement.SUPERDUPERSPEEDBOOST; RebuildPage(); });
                CreateToggleButton($"Platforms: {(Movement.platsenabled ? "ON" : "OFF")}", "Makes you float with platforms", Movement.platsenabled, () => { Movement.platsenabled = !Movement.platsenabled; RebuildPage(); });
                CreateToggleButton($"Copy Rig: {(Movement.rigCopyEnabled ? "ON" : "OFF")}", "Mirror other players' movements", Movement.rigCopyEnabled, () => { Movement.rigCopyEnabled = !Movement.rigCopyEnabled; RebuildPage(); });
                CreateToggleButton($"NoCilp: {(Movement.NoCilpEnabled ? "ON" : "OFF")}", "Makes you go through objects", Movement.NoCilpEnabled, () => { Movement.NoCilpEnabled = !Movement.NoCilpEnabled; RebuildPage(); });
                CreateToggleButton($"Checkpoint: {(Movement.checkPointSet ? "ON" : "OFF")}", "Makes you teleport with a ball", Movement.checkPointSet, () => { Movement.checkPointSet = !Movement.checkPointSet; RebuildPage(); });
                CreateToggleButton($"Tag Random: {(Movement.TagRandomPlayerEnabled ? "ON" : "OFF")}", "Makes you tag someone random", Movement.TagRandomPlayerEnabled, () => { Movement.TagRandomPlayerEnabled = !Movement.TagRandomPlayerEnabled; RebuildPage(); });
                CreateToggleButton($"No Finger Movement: {(Movement.NFMEnabled ? "ON" : "OFF")}", "Makes you have no finger movement", Movement.NFMEnabled, () => { Movement.NFMEnabled = !Movement.NFMEnabled; RebuildPage(); });
            }
            else if (currentPage == Page.Visual)
            {
                CreateCategoryButton("< BACK", "Return to main menu", () => { currentPage = Page.Main; RebuildPage(); });

                // VISUAL MODS
                CreateToggleButton($"Tracers: {(Visual.tracersEnabled ? "ON" : "OFF")}", "Lines to all players", Visual.tracersEnabled, () => { Visual.tracersEnabled = !Visual.tracersEnabled; RebuildPage(); });
                CreateToggleButton($"Info Gun: {(Visual.InfoGun ? "ON" : "OFF")}", "See player names, fps, and distance", Visual.InfoGun, () => { Visual.InfoGun = !Visual.InfoGun; RebuildPage(); });
                CreateToggleButton($"Skeleton ESP: {(Visual.SkeletonEnabled ? "ON" : "OFF")}", "See bones from player through walls", Visual.SkeletonEnabled, () => { Visual.SkeletonEnabled = !Visual.SkeletonEnabled; RebuildPage(); });
                CreateToggleButton($"Chams: {(Visual.ChamsEnabled ? "ON" : "OFF")}", "Make players glow magenta", Visual.ChamsEnabled, () => { Visual.ChamsEnabled = !Visual.ChamsEnabled; RebuildPage(); });
                
            }
            int startIdx = pageNumber * ButtonsPerPage;
            for (int i = startIdx; i < startIdx + ButtonsPerPage && i < buttonList.Count; i++)
            {
                buttonList[i].Invoke(); // Actually draws the button
            }

            // --- NAVIGATION ARROWS (At the bottom of the tablet) ---
            nextY = -0.15f; // Jump to the bottom area of your black tablet

            // Back Button (Always Cyan text)
            Create3DButton("BACK", Color.cyan, "Return to Main Menu", () => { currentPage = Page.Main; pageNumber = 0; RebuildPage(); });

            // Page Left
            if (pageNumber > 0)
            {
                Create3DButton("<", Color.cyan, "Previous Page", () => { pageNumber--; RebuildPage(); });
            }

            // Page Right
            if ((pageNumber + 1) * ButtonsPerPage < buttonList.Count)
            {
                Create3DButton(">", Color.cyan, "Next Page", () => { pageNumber++; RebuildPage(); });
            }
        }
        
         
        private void BeginLayout() { nextY = StartY; }

        private void ClearButtons()
        {
            foreach (var btn in spawnedButtons) { if (btn != null) Destroy(btn); }
            spawnedButtons.Clear();
        }

        private void CreateTitle3D(string text)
        {
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(menuRoot.transform, false);
            titleObj.transform.localPosition = new Vector3(0f, 0.165f, 0f);

            var tm = titleObj.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 64;
            tm.characterSize = 0.0045f; // <--- Controlled Small Text
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = Color.white;

            spawnedButtons.Add(titleObj);
        }

        // Update this method
        private void CreateCategoryButton(string label, string description, Action onPress)
        {
            Create3DButton(label, new Color(0.15f, 0.15f, 0.15f, 1f), description, onPress);
        }

        // Update this method
        private void CreateToggleButton(string label, string description, bool enabled, Action onPress)
        {
            Color btnColor = enabled ? new Color(0f, 0.5f, 0f, 1f) : new Color(0.5f, 0f, 0f, 1f);
            Create3DButton(label, btnColor, description, onPress);
        }

        // Update the master button creator
        private void Create3DButton(string label, Color color, string description, Action onPress)
        {
            var btnObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            btnObj.transform.SetParent(menuRoot.transform, false);

            // Make buttons wider to fit the tablet
            btnObj.transform.localScale = new Vector3(0.13f, 0.035f, 0.015f);
            btnObj.transform.localPosition = new Vector3(0f, nextY, 0f);

            btnObj.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");

            // If it's a category, make it bright blue like your image
            // Otherwise, use the toggle colors
            btnObj.GetComponent<Renderer>().material.color = (color == new Color(0.15f, 0.15f, 0.15f, 1f)) ? Color.cyan : color;

            Destroy(btnObj.GetComponent<BoxCollider>());

            var textObj = new GameObject("Label");
            textObj.transform.SetParent(btnObj.transform, false);
            textObj.transform.localPosition = new Vector3(0f, 0f, -0.55f);
            var tm = textObj.AddComponent<TextMesh>();
            tm.text = label.ToUpper(); // Caps looks better for this style
            tm.fontSize = 50;
            tm.characterSize = 0.025f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = Color.darkBlue;

            var wb = btnObj.AddComponent<WorldButton>();
            wb.OnPress = onPress;
            wb.tooltipDescription = description;

            spawnedButtons.Add(btnObj);
            nextY -= StepY;
        }

        private void SetOpen(bool open)
        {
            menuOpen = open;
            if (menuRoot != null) menuRoot.SetActive(open);
        }

        private class WorldButton : MonoBehaviour
        {
            public Action OnPress;
            public string tooltipDescription = ""; // Initialize as empty string
            private static float globalCooldown;

            private void Update()
            {
                Transform rHand = GorillaLocomotion.GTPlayer.Instance.GetControllerTransform(false);
                if (rHand == null) return; // Safety check

                float dist = Vector3.Distance(rHand.position, transform.position);

                if (dist < 0.12f)
                {
                    // Use the full namespace path to prevent "Type not found" errors
                    The_Monkey_Mod_Menu.Utils.NotifiLib.SetText(tooltipDescription);
                }
                else if (dist > 0.12f && dist < 0.15f)
                {
                    The_Monkey_Mod_Menu.Utils.NotifiLib.SetText("");
                }

                if (dist < 0.07f && Time.time > globalCooldown)
                {
                    globalCooldown = Time.time + 0.5f;
                    OnPress?.Invoke();
                }
            }
        }
    }
        
    
}
            
        
    
