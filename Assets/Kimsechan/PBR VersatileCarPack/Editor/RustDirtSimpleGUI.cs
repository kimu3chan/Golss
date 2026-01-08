using UnityEngine;
using System.Collections;
using System;
using UnityEditor;

namespace UnityEditor
{
    public class RustDirtSimpleGUI : ShaderGUI
    {

        MaterialEditor m_materialEditor;
        //Material targetMat;
        //static bool bShowL1 = true;
        //static bool bShowL2 = true;

        static bool bUseVertexColors = true;

        MaterialProperty UseVertexColors = null;
        //L1 props
        MaterialProperty albedoColor = null;
        //MaterialProperty albedoMap = null;

        MaterialProperty MetallicRustDirtSmoothness = null;
        MaterialProperty Metallic = null;
        MaterialProperty Smoothness = null;
        MaterialProperty Normal = null;

        MaterialProperty RustMaskWeight = null;
        MaterialProperty RustContrast = null;
        MaterialProperty RustIntensity = null;
        MaterialProperty RustSecondPattern = null;
        MaterialProperty RustMaskTiling = null;
        MaterialProperty RustTiling = null;

        MaterialProperty DirtColor = null;
        MaterialProperty DirtMaskWeight = null;
        MaterialProperty DirtContrast = null;
        MaterialProperty DirtIntensity = null;
        MaterialProperty DirtLevel = null;
        
        MaterialProperty EmissionColor = null;
        MaterialProperty EmissionMap = null;
#pragma warning disable CS0612 // Type or member is obsolete
#pragma warning disable CS0612 // Type or member is obsolete
        ColorPickerHDRConfig HDRColorPicker = new ColorPickerHDRConfig(0f, 65536f, 1 / 65536f, 3f);
#pragma warning restore CS0612 // Type or member is obsolete
#pragma warning restore CS0612 // Type or member is obsolete

        public static bool bRustFolded = true;
        MaterialProperty RustColor = null;
        MaterialProperty RustNormal = null;
        MaterialProperty GrungeMap = null;


        private static class Styles
        {
            public static GUIContent VertexColors = new GUIContent("Use Vertex Colors", "If true, will use the mesh's vertex colors to derive the material masks. Otherwise, Will use the the alpha in layer 1's albedo texture ");
            public static GUIContent SimpleColor = new GUIContent("Use Simple Color");
            public static GUIContent albedoColor = new GUIContent("Albedo Color", "Albedo Color");
            public static GUIContent albedoMap = new GUIContent("Albedo Map", "Albedo Map");
            public static GUIContent MetallicRustDirtSmoothness = new GUIContent("Surface Masks", "Metallic (R) Rust (G) Dirt (B) Smoothness (A)");
            public static GUIContent Metallic = new GUIContent("Metallic", "Metallic");
            public static GUIContent Smoothness = new GUIContent("Smoothness", "Smoothness");
            public static GUIContent Normal = new GUIContent("Normal Map", "Normal Map");

            public static GUIContent RustMaskWeight = new GUIContent("Rust Mask Weight", "Blends between procedural rust and mask rust. If no rust mask is used, mask is assumed to be fully white");
            public static GUIContent RustContrast = new GUIContent("Rust Contrast", "Rust Contrast");
            public static GUIContent RustIntensity = new GUIContent("Rust Intensity", "Rust Intensity");
            public static GUIContent RustSecondPattern = new GUIContent("Rust Second Pattern", "applies a second rust pattern on top");
            public static GUIContent RustMaskTiling = new GUIContent("Rust Mask Tiling", "Rust Mask Tiling");
            public static GUIContent RustTiling = new GUIContent("Rust Tiling", "Rust Tiling");

            public static GUIContent DirtColor = new GUIContent("Dirt Color", "Dirt Color");
            public static GUIContent DirtMaskWeight = new GUIContent("Dirt Mask Weight", "Blends between procedural dirt and mask dirt. If no dirt mask is used, mask is assumed to be fully white");
            public static GUIContent DirtContrast = new GUIContent("Dirt Contrast", "dirt Contrast");
            public static GUIContent DirtIntensity = new GUIContent("Dirt Intensity", "dirt Intensity");
            public static GUIContent DirtLevel = new GUIContent("Dirt Level", "Dirt Level");
            
            public static GUIContent EmissionColor = new GUIContent("Emission Color", "Emission Color");
            public static GUIContent EmissionMap = new GUIContent("Emission Map", "Emission Map");

            public static GUIContent RustSection = new GUIContent("Rust", "Rust"); 
            public static GUIContent DirtSection = new GUIContent("Dirt", "Dirt");
            public static GUIContent EmissionSection = new GUIContent("Emission", "Emission");

            public static GUIContent RustColor = new GUIContent("Rust albedo map", "Rust albedo map");
            public static GUIContent RustNormal = new GUIContent("Rust normal map", "Rust normal map");
            public static GUIContent GrungeMap = new GUIContent("Grunge Map", "Rust (R) Secondary Rust (B)");
        }


        public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
        {
            m_materialEditor = materialEditor;
            //targetMat = m_materialEditor.target as Material;
            FindProperties(properties);
          
            // L1
            {
                DoL1Albedo();
                DoL1MetallicSmoothness();
                DoL1Normal();
                EditorGUILayout.Space();

                GUILayout.Label(Styles.RustSection, EditorStyles.boldLabel);
                DoL1Rust();

                EditorGUILayout.Space();
                GUILayout.Label(Styles.DirtSection, EditorStyles.boldLabel);
                DoL1Dirt();

                EditorGUILayout.Space();
                DoRustProperties();

                EditorGUILayout.Space();
                GUILayout.Label(Styles.EmissionSection, EditorStyles.boldLabel);
                DoL1Emission();

                
            }
            

            
        }


        public  void FindProperties(MaterialProperty[] properties)
        {
            //L1
            albedoColor = FindProperty("_Color", properties);

            MetallicRustDirtSmoothness = FindProperty("_MetallicRustDustSmoothness", properties);
            Metallic = FindProperty("_Metallic", properties);
            Smoothness = FindProperty("_Smoothness", properties);
            Normal = FindProperty("_Normal", properties);
            RustMaskWeight = FindProperty("_RustCustomMaskWeight", properties);
            RustContrast = FindProperty("_RustContrast", properties);
            RustIntensity = FindProperty("_RustIntensity", properties); 
            RustSecondPattern = FindProperty("_RustSecondPattern", properties);
            RustMaskTiling = FindProperty("_RustMaskTiling", properties);
            RustTiling = FindProperty("_RustTiling", properties);

            DirtMaskWeight = FindProperty("_DirtCustomMaskWeight", properties);
            DirtContrast = FindProperty("_DirtContrast", properties);
            DirtIntensity = FindProperty("_DirtIntensity", properties);
            DirtLevel = FindProperty("_DirtLevel", properties);

            DirtColor = FindProperty("_DirtColor", properties);
            
            EmissionColor = FindProperty("_EmissionColor", properties);
            EmissionMap = FindProperty("_EmissionMap", properties);

            RustColor = FindProperty("_RustColor", properties);
            RustNormal = FindProperty("_RustNormal", properties);
            GrungeMap = FindProperty("_GrungeMap", properties);
        }

        /// -----------------------------
        public void DoVertexColorArea()
        {
            bUseVertexColors = EditorGUILayout.ToggleLeft(Styles.VertexColors, UseVertexColors.floatValue > 0.7f);
            if (bUseVertexColors)
                UseVertexColors.floatValue = 1;
            else UseVertexColors.floatValue = 0;


        }
        /// L1 -----------------------------
        public void DoL1Albedo()
        {
            m_materialEditor.ColorProperty(albedoColor, "Color");
            
        }
        public void DoL1MetallicSmoothness()
        {
            //EditorGUI.BeginChangeCheck();
            {
                m_materialEditor.TexturePropertySingleLine(Styles.MetallicRustDirtSmoothness, MetallicRustDirtSmoothness);
                
                    m_materialEditor.ShaderProperty(Metallic, Styles.Metallic, 2);
                m_materialEditor.ShaderProperty(Smoothness, Styles.Smoothness, 2);
            }
            //EditorGUI.EndChangeCheck();
        }

        public void DoL1Normal()
        {
            m_materialEditor.TexturePropertySingleLine(Styles.Normal, Normal);
        }

        public void DoL1Rust()
        {
            m_materialEditor.ShaderProperty(RustIntensity, Styles.RustIntensity);
            m_materialEditor.ShaderProperty(RustContrast, Styles.RustContrast);
            m_materialEditor.ShaderProperty(RustSecondPattern, Styles.RustSecondPattern);
            m_materialEditor.ShaderProperty(RustMaskWeight, Styles.RustMaskWeight);
        }

        public void DoL1Dirt()
        {
            m_materialEditor.ShaderProperty(DirtColor, Styles.DirtColor);
            m_materialEditor.ShaderProperty(DirtIntensity, Styles.DirtIntensity);
            m_materialEditor.ShaderProperty(DirtContrast, Styles.DirtContrast);
            m_materialEditor.ShaderProperty(DirtMaskWeight, Styles.DirtMaskWeight);
            m_materialEditor.ShaderProperty(DirtLevel, Styles.DirtLevel);
        }

        public void DoL1Emission()
        {
#pragma warning disable CS0618 // Type or member is obsolete
            m_materialEditor.TexturePropertyWithHDRColor(Styles.EmissionMap, EmissionMap, EmissionColor, HDRColorPicker, false);
#pragma warning restore CS0618 // Type or member is obsolete
            m_materialEditor.LightmapEmissionProperty(2);
        }

        public void DoRustProperties()
        {
            bRustFolded = EditorGUILayout.Foldout(bRustFolded, "Rust Properties");
            if (bRustFolded)
            {
                EditorGUI.indentLevel++;
                m_materialEditor.ShaderProperty(RustTiling, Styles.RustTiling);
                m_materialEditor.ShaderProperty(RustMaskTiling, Styles.RustMaskTiling);
                m_materialEditor.TexturePropertySingleLine(Styles.RustColor, RustColor);
                m_materialEditor.TexturePropertySingleLine(Styles.RustNormal, RustNormal);
                m_materialEditor.TexturePropertySingleLine(Styles.GrungeMap, GrungeMap);
                EditorGUI.indentLevel--;
            }
        }
    }
}