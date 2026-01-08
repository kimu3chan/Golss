using UnityEngine;
using System.Collections;
using System;
using UnityEditor;

namespace UnityEditor
{
    public class VersatileWheelShaderGUI : ShaderGUI
    {

        MaterialEditor m_materialEditor;
        Material targetMat;

        
        MaterialProperty albedoMap = null;
        MaterialProperty MetallicSmoothness = null;
        MaterialProperty NormapMap = null;

        MaterialProperty MetalColor = null;
        MaterialProperty RubberSmoothnessBoost = null;
        MaterialProperty MetalMetallic = null;
        MaterialProperty MetalSmoothness = null;

        MaterialProperty DustContrast = null;
        MaterialProperty DustAmount = null;
        
        MaterialProperty EmissionColor = null;
        MaterialProperty EmissionMap = null;
        //ColorPickerHDRConfig HDRColorPicker = new ColorPickerHDRConfig(0f, 65536f, 1 / 65536f, 3f);

        private static class Styles
        {
            public static GUIContent albedoMap = new GUIContent("Albedo Map", "Albedo Map");
            public static GUIContent MetallicSmoothness = new GUIContent("Metal/Smooth", "Metallic (R) MetalMask (G) Smoothness(A)");
            public static GUIContent NormapMap = new GUIContent("Normap Map", "Normap Map");

            public static GUIContent MetalColor = new GUIContent("Metal Color", "Metal Color");   
            public static GUIContent RubberSmoothnessBoost = new GUIContent("Rubber Smoothness", "Rubber Smoothness Boost");
            public static GUIContent MetalMetallic = new GUIContent("Metal Metallic", "Metal Metallic");
            public static GUIContent MetalSmoothness = new GUIContent("Metal Smoothness", "Metal Smoothness");
            
            
            public static GUIContent DustContrast = new GUIContent("Dirt Contrast", "dirt Contrast");
            public static GUIContent DustAmount = new GUIContent("Dirt Amount", "dirt Amount");
            
            public static GUIContent EmissionColor = new GUIContent("Emission Color", "Emission Color");
            public static GUIContent EmissionMap = new GUIContent("Emission Map", "Emission Map");
            
            public static GUIContent DirtSection = new GUIContent("Dirt", "Dirt");
            public static GUIContent EmissionSection = new GUIContent("Emission", "Emission");
        }


        public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
        {
            m_materialEditor = materialEditor;
            targetMat = m_materialEditor.target as Material;
            FindProperties(properties);


            m_materialEditor.TexturePropertySingleLine(Styles.albedoMap, albedoMap);
            m_materialEditor.TexturePropertySingleLine(Styles.MetallicSmoothness, MetallicSmoothness);
            m_materialEditor.TexturePropertySingleLine(Styles.NormapMap, NormapMap);
            m_materialEditor.ShaderProperty(RubberSmoothnessBoost, Styles.RubberSmoothnessBoost, 2);
            m_materialEditor.ShaderProperty(MetalColor, Styles.MetalColor, 2);
            m_materialEditor.ShaderProperty(MetalMetallic, Styles.MetalMetallic, 2);
            m_materialEditor.ShaderProperty(MetalSmoothness, Styles.MetalSmoothness, 2);

            EditorGUILayout.Space();
            GUILayout.Label(Styles.DirtSection, EditorStyles.boldLabel);
            m_materialEditor.ShaderProperty(DustAmount, Styles.DustAmount, 2);
            m_materialEditor.ShaderProperty(DustContrast, Styles.DustContrast, 2);

            EditorGUILayout.Space();
            GUILayout.Label(Styles.EmissionSection, EditorStyles.boldLabel);
            DoEmission();
        }

        
        public void FindProperties(MaterialProperty[] properties)
        {
            
            albedoMap = FindProperty("_Diffuse", properties);
            MetallicSmoothness = FindProperty("_MetallicSmoothness", properties);
            NormapMap = FindProperty("_Normal", properties);

            MetalColor = FindProperty("_MetalColor", properties);
            RubberSmoothnessBoost = FindProperty("_RubberSmoothnessBoost", properties);
            MetalMetallic = FindProperty("_MetalMetallic", properties);
            MetalSmoothness = FindProperty("_MetalSmoothness", properties);

            DustContrast = FindProperty("_DustContrast", properties);
            DustAmount = FindProperty("_DustAmount", properties);

            EmissionColor = FindProperty("_EmissionColor", properties);
            EmissionMap = FindProperty("_EmissionMap", properties);    
        }

       

        public void DoEmission()
        {
            m_materialEditor.TexturePropertyWithHDRColor(Styles.EmissionMap, EmissionMap, EmissionColor, false);
            m_materialEditor.LightmapEmissionProperty(2);
        }
    }
}