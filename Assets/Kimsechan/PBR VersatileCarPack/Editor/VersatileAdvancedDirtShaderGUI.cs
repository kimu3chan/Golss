using UnityEngine;
using System.Collections;
using System;
using UnityEditor;

namespace UnityEditor
{
    public class VersatileAdvancedDirtShaderGUI : ShaderGUI
    {

        MaterialEditor m_materialEditor;
        Material targetMat;

        MaterialProperty albedoColor = null;
        MaterialProperty albedoMap = null;

        MaterialProperty PatternMask = null;
        MaterialProperty PolicePatternMask = null;
        MaterialProperty PatternColor = null;

        MaterialProperty TogglePattern1 = null;
        MaterialProperty TogglePattern2 = null;
        MaterialProperty TogglePattern3 = null;
        MaterialProperty TogglePolicePattern = null;

        public bool bUsePattern1, bUsePattern2, bUsePattern3, bUsePolicePattern = false;

        MaterialProperty MetallicSmoothness = null;
        MaterialProperty SurfaceMasks = null;
        MaterialProperty RustColor = null;
        MaterialProperty RustSmoothness = null;
        MaterialProperty RustNormal = null;

        MaterialProperty Metallic = null;
        MaterialProperty Smoothness = null;
        MaterialProperty FresnelSize = null;
        MaterialProperty FresnelPower = null;

        
        MaterialProperty RustContrast = null;
        MaterialProperty RustAmount = null;

        MaterialProperty DustColor = null;
        MaterialProperty DustContrast = null;
        MaterialProperty DustAmount = null;
        
        MaterialProperty EmissionColor = null;
        MaterialProperty EmissionMap = null;
        //ColorPickerHDRConfig HDRColorPicker = new ColorPickerHDRConfig(0f, 65536f, 1 / 65536f, 3f);

        // scratches
        MaterialProperty DirtMaskMap = null;
        MaterialProperty DirtNormalMap = null;
        MaterialProperty DirtNormalIntensity = null;
        MaterialProperty DetailMask = null;
        MaterialProperty TilingDetail0 = null;
        MaterialProperty TilingDetail1 = null;
        MaterialProperty TilingDetail2 = null;

        MaterialProperty GlobalDirtIntensity = null;
        MaterialProperty GlobalDirtContrast = null;
        MaterialProperty GlobalDirtLevel = null;

        MaterialProperty FrontLeftIntensity = null;
        MaterialProperty FrontRightIntensity = null;
        MaterialProperty LeftIntensity = null;
        MaterialProperty RightIntensity = null;
        MaterialProperty BackLeftIntensity = null;
        MaterialProperty BackRightIntensity = null;

        MaterialProperty BottomLayerColor = null;
        MaterialProperty BottomLayerSmoothness = null;
        MaterialProperty BottomLayerMetallic = null;




        private static class Styles
        {
            public static GUIContent albedoColor = new GUIContent("Paint Color", "Albedo Color");
            public static GUIContent albedoMap = new GUIContent("Albedo Map", "Albedo Map");

            public static GUIContent PatternMask = new GUIContent("Pattern Mask", "Masks : Pattern 1 (R) Pattern 2 (G) Pattern 3 (B)");
            public static GUIContent PolicePatternMask = new GUIContent("Pattern Mask", "Masks : Pattern 1 (R) Pattern 2 (G) Pattern 3 (B)");
            public static GUIContent PatternColor1 = new GUIContent("Pattern Color", "Pattern Color");

            public static GUIContent Pattern1 = new GUIContent("Pattern 1", "Pattern 1");
            public static GUIContent Pattern2 = new GUIContent("Pattern 2", "Pattern 2");
            public static GUIContent Pattern3 = new GUIContent("Pattern 3", "Pattern 3");
            public static GUIContent PolicePattern = new GUIContent("Police Pattern", "Police Pattern");

            public static GUIContent Metallic = new GUIContent("Metallic", "Metallic");
            public static GUIContent Smoothness = new GUIContent("Smoothness", "Smoothness");
            public static GUIContent FresnelSize = new GUIContent("FresnelSize", "FresnelSize");
            public static GUIContent FresnelPower = new GUIContent("FresnelPower", "FresnelPower");

            public static GUIContent MetallicSmoothness = new GUIContent("Metal/Smooth", "Metallic (R) Smoothness (G)");    
            public static GUIContent SurfaceMasks = new GUIContent("BodyMaskRustDust", "BodyMask (R) Rust (G) Dust (B)");
            public static GUIContent RustColor = new GUIContent("Rust Color", "Rust Color");
            public static GUIContent RustSmoothness = new GUIContent("Rust Smoothness", "Rust Smoothness");
            public static GUIContent RustNormal = new GUIContent("Rust Normal", "Rust Normal");

            public static GUIContent RustContrast = new GUIContent("Rust Contrast", "Rust Contrast");
            public static GUIContent RustAmount = new GUIContent("Rust Amount", "Rust Amount");

            public static GUIContent DustColor = new GUIContent("Dirt Color", "Dirt Color");
            public static GUIContent DustContrast = new GUIContent("Dirt Contrast", "dirt Contrast");
            public static GUIContent DustAmount = new GUIContent("Dirt Amount", "dirt Amount");
            
            public static GUIContent EmissionColor = new GUIContent("Emission Color", "Emission Color");
            public static GUIContent EmissionMap = new GUIContent("Emission Map", "Emission Map");

            public static GUIContent RustSection = new GUIContent("Rust", "Rust");
            public static GUIContent DirtSection = new GUIContent("Dirt", "Dirt");
            public static GUIContent EmissionSection = new GUIContent("Emission", "Emission");


            public static GUIContent DirtMaskMap = new GUIContent("DirtMaskMap", "Contains all dirt masks.");
            public static GUIContent DirtNormalMap = new GUIContent("Dirt Normal", "Dirt Normal");
            public static GUIContent DetailMask = new GUIContent("Detail Mask", "Detail Mask (3 channels), applied to the advanced dirt");
            public static GUIContent TilingDetail0 = new GUIContent("Tiling Detail 0", "Tiling of the detail mask's Red channel");
            public static GUIContent TilingDetail1 = new GUIContent("Tiling Detail 1", "Tiling of the detail mask's Green channel");
            public static GUIContent TilingDetail2 = new GUIContent("Tiling Detail 2", "Tiling of the detail mask's Blue channel");

            public static GUIContent BottomLayer = new GUIContent("Dirt Layer", "Dirt Layer");
            public static GUIContent BottomLayerColor = new GUIContent("Dirt Color", "Dirt Color");
            public static GUIContent BottomLayerSmoothness = new GUIContent("Dirt Smoothness", "Dirt Smoothness");
            public static GUIContent BottomLayerMetallic = new GUIContent("Dirt Metallic", "Dirt Metallic");
        }


        public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
        {
            m_materialEditor = materialEditor;
            targetMat = m_materialEditor.target as Material;
            FindProperties(properties);


            DoAlbedo();
            DoMetallicSmoothness();

            DoNormal();

            EditorGUILayout.Space();
            GUILayout.Label(Styles.RustSection, EditorStyles.boldLabel);
            DoRust();

            EditorGUILayout.Space();
            GUILayout.Label(Styles.DirtSection, EditorStyles.boldLabel);
            DoDirt();

            EditorGUILayout.Space();
            GUILayout.Label(Styles.EmissionSection, EditorStyles.boldLabel);
            DoEmission();

            EditorGUILayout.Space();
            DoAdvancedDirt();
        }

        
        public void FindProperties(MaterialProperty[] properties)
        {

            albedoColor = FindProperty("_PaintColor", properties);
            albedoMap = FindProperty("_DiffuseMap", properties);

            PatternMask = FindProperty("_PatternMasks", properties);
            PolicePatternMask = FindProperty("_PolicePatternMask", properties);
            PatternColor = FindProperty("_PatternColor", properties);
            MetallicSmoothness = FindProperty("_MetallicSmoothness", properties);

            SurfaceMasks = FindProperty("_RBodyMask_GRust_Dust", properties);
            RustColor = FindProperty("_RustColor", properties);
            RustSmoothness = FindProperty("_RustSmoothness", properties);

            RustNormal = FindProperty("_RustNormal", properties);


            Metallic = FindProperty("_PaintMetallic", properties);
            Smoothness = FindProperty("_PaintSmoothness", properties);
            FresnelSize = FindProperty("_FresnelScale", properties);
            FresnelPower = FindProperty("_FresnelPower", properties);

            
            EmissionColor = FindProperty("_EmissionColor", properties);
            EmissionMap = FindProperty("_EmissionMap", properties);
            
            RustContrast = FindProperty("_RustContrast", properties);
            RustAmount = FindProperty("_RustAmount", properties);

            DustColor = FindProperty("_DustColor", properties);
            DustContrast = FindProperty("_DustContrast", properties);
            DustAmount = FindProperty("_DustAmount", properties);

            //Dirt
            DirtMaskMap = FindProperty("_DirtMaskMap", properties); 
            DirtNormalMap = FindProperty("_DirtNormalMap", properties);
            DirtNormalIntensity = FindProperty("_DirtNormalIntensity", properties);
            DetailMask = FindProperty("_DetailMask", properties);
            TilingDetail0 = FindProperty("_TilingDetail0", properties);
            TilingDetail1 = FindProperty("_TilingDetail1", properties);
            TilingDetail2 = FindProperty("_TilingDetail2", properties);

            
            GlobalDirtIntensity = FindProperty("_GlobalDirtIntensity", properties);
            GlobalDirtContrast = FindProperty("_GlobalDirtContrast", properties);
            GlobalDirtLevel = FindProperty("_GlobalDirtLevel", properties);

            FrontLeftIntensity = FindProperty("_FrontLeftIntensity", properties);
            FrontRightIntensity = FindProperty("_FrontRightIntensity", properties);
            LeftIntensity = FindProperty("_LeftIntensity", properties);
            RightIntensity = FindProperty("_RightIntensity", properties);
            BackLeftIntensity = FindProperty("_BackLeftIntensity", properties);
            BackRightIntensity = FindProperty("_BackRightIntensity", properties);

            BottomLayerColor = FindProperty("_DirtColor", properties);
            BottomLayerSmoothness = FindProperty("_DirtSmoothness", properties);
            BottomLayerMetallic = FindProperty("_DirtMetallic", properties);

            TogglePattern1 = FindProperty("_Pattern1", properties);
            TogglePattern2 = FindProperty("_Pattern2", properties);
            TogglePattern3 = FindProperty("_Pattern3", properties);
            TogglePolicePattern = FindProperty("_PolicePattern", properties);

        }

        public void DoAlbedo()
        {

            m_materialEditor.ColorProperty(albedoColor, "Paint Color");
            
            m_materialEditor.TexturePropertySingleLine(Styles.albedoMap, albedoMap);
            

            m_materialEditor.TexturePropertySingleLine(Styles.PatternMask, PatternMask);

            bUsePattern1 = EditorGUILayout.ToggleLeft("Pattern1", TogglePattern1.floatValue > 0.7f);
            bUsePattern2 = EditorGUILayout.ToggleLeft(Styles.Pattern2, TogglePattern2.floatValue > 0.7f);
            bUsePattern3 = EditorGUILayout.ToggleLeft(Styles.Pattern3, TogglePattern3.floatValue > 0.7f);
            bUsePolicePattern = EditorGUILayout.ToggleLeft(Styles.PolicePattern, TogglePolicePattern.floatValue > 0.7f);
            if (bUsePattern1)
                TogglePattern1.floatValue = 1;
            else TogglePattern1.floatValue = 0;
            //if (bUsePattern1)
            //    targetMat.EnableKeyword("_PATTERN1_ON");
            //else
            //    targetMat.DisableKeyword("_PATTERN1_ON");
            if (bUsePattern1)
                TogglePattern1.floatValue = 1;
            else TogglePattern1.floatValue = 0;
            //if (bUsePattern1)
            //    targetMat.EnableKeyword("_PATTERN1_ON");
            //else
            //    targetMat.DisableKeyword("_PATTERN1_ON");

            if (bUsePattern2)
                TogglePattern2.floatValue = 1;
            else TogglePattern2.floatValue = 0;

            if (bUsePattern3)
                TogglePattern3.floatValue = 1;
            else TogglePattern3.floatValue = 0;

            if (bUsePolicePattern)
            {
                TogglePolicePattern.floatValue = 1;
                m_materialEditor.TexturePropertySingleLine(Styles.PolicePatternMask, PolicePatternMask);
            }
            else
                TogglePolicePattern.floatValue = 0;

            //if (bUsePattern2)
            //    TogglePattern2.floatValue = 1;
            //else TogglePattern2.floatValue = 0;

            //if (bUsePattern3)
            //    TogglePattern3.floatValue = 1;
            //else TogglePattern3.floatValue = 0;

            //if (bUsePolicePattern)
            //{
            //    TogglePolicePattern.floatValue = 1;
            //    m_materialEditor.TexturePropertySingleLine(Styles.PolicePatternMask, PolicePatternMask);
            //}
            //else
            //    TogglePolicePattern.floatValue = 0;

            if (bUsePattern1 || bUsePattern2 || bUsePattern3 || bUsePolicePattern)
                m_materialEditor.ColorProperty(PatternColor, "Pattern Color");

        }
        public void DoMetallicSmoothness()
        {
            m_materialEditor.TexturePropertySingleLine(Styles.MetallicSmoothness, MetallicSmoothness);
            m_materialEditor.ShaderProperty(Metallic, Styles.Metallic, 2);
            m_materialEditor.ShaderProperty(Smoothness, Styles.Smoothness, 2);            
            m_materialEditor.ShaderProperty(FresnelSize, Styles.FresnelSize, 2);
            m_materialEditor.ShaderProperty(FresnelPower, Styles.FresnelPower, 2);
        }

        public void DoNormal()
        {
            
        }

        public void DoRust()
        {
            m_materialEditor.TexturePropertySingleLine(Styles.SurfaceMasks, SurfaceMasks);
            m_materialEditor.TexturePropertySingleLine(Styles.RustColor, RustColor);
            m_materialEditor.TexturePropertySingleLine(Styles.RustSmoothness, RustSmoothness);
            m_materialEditor.TexturePropertySingleLine(Styles.RustNormal, RustNormal);
            m_materialEditor.ShaderProperty(RustAmount, Styles.RustAmount);
            m_materialEditor.ShaderProperty(RustContrast, Styles.RustContrast);
        }

        public void DoDirt()
        {
            m_materialEditor.ShaderProperty(DustColor, Styles.DustColor);
            m_materialEditor.ShaderProperty(DustAmount, Styles.DustAmount);
            m_materialEditor.ShaderProperty(DustContrast, Styles.DustContrast);
        }

        public void DoEmission()
        {
            m_materialEditor.TexturePropertyWithHDRColor(Styles.EmissionMap, EmissionMap, EmissionColor, false);
            m_materialEditor.LightmapEmissionProperty(2);
        }

        public void DoAdvancedDirt()
        {
            EditorGUILayout.BeginVertical("Box");

            GUILayout.Label("Advanced Dirt", EditorStyles.boldLabel);
            m_materialEditor.TexturePropertySingleLine(Styles.DirtMaskMap, DirtMaskMap);
            m_materialEditor.TexturePropertySingleLine(Styles.DirtNormalMap, DirtNormalMap, DirtNormalIntensity);
            m_materialEditor.ShaderProperty(GlobalDirtIntensity, "Global Dirt Intensity");
            m_materialEditor.ShaderProperty(GlobalDirtContrast, "Global Dirt Contrast");
            m_materialEditor.ShaderProperty(GlobalDirtLevel, "Global Dirt Level");

            m_materialEditor.ShaderProperty(FrontLeftIntensity, "Front Left Intensity");
            m_materialEditor.ShaderProperty(LeftIntensity, "Left Intensity");
            m_materialEditor.ShaderProperty(BackLeftIntensity, "Back Left Intensity");
            m_materialEditor.ShaderProperty(FrontRightIntensity, "Front Right Intensity");
            m_materialEditor.ShaderProperty(RightIntensity, "Right Intensity");
            m_materialEditor.ShaderProperty(BackRightIntensity, "Back Right Intensity");

            GUILayout.Label(Styles.BottomLayer, EditorStyles.boldLabel);
            m_materialEditor.ShaderProperty(BottomLayerColor, Styles.BottomLayerColor);
            m_materialEditor.ShaderProperty(BottomLayerSmoothness, Styles.BottomLayerSmoothness);
            m_materialEditor.ShaderProperty(BottomLayerMetallic, Styles.BottomLayerMetallic);

            m_materialEditor.TexturePropertySingleLine(Styles.DetailMask, DetailMask);
            m_materialEditor.ShaderProperty(TilingDetail0, Styles.TilingDetail0);
            m_materialEditor.ShaderProperty(TilingDetail1, Styles.TilingDetail1);
            m_materialEditor.ShaderProperty(TilingDetail2, Styles.TilingDetail2);
            EditorGUILayout.EndVertical();
        }
    }
}