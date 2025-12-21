using System;
using ThunderRoad;
using UnityEditor;
using UnityEngine;

namespace NYC.Scripts
{
    public class RenderCubemapWizard : ScriptableWizard
    {
        public Camera camera;
        private void OnWizardUpdate()
        {
            helpString = "Select the camera position to render a Cubemap from.";
            isValid = (camera != null);
        }

        private void OnWizardCreate()
        {
            Cubemap cubeMap = new Cubemap(512, TextureFormat.ARGB32, false);
            camera.RenderToCubemap(cubeMap);
            AssetDatabase.CreateAsset(cubeMap, $"Assets/NYC/Cubemaps/{camera.name}.cubemap");
        }

        [MenuItem("Toolbox/Render Cubemap")]
        static void RenderCubemap()
        {
            DisplayWizard<RenderCubemapWizard>("Render Cubemap", "Render");
        }
    }
}
