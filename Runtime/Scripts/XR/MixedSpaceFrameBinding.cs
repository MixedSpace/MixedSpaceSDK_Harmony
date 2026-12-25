#if UNITY_OPENHARMONY && !UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace MixedSpace
{
    /// <summary>Forwards frame events to the native runtime.</summary>
    internal sealed class MixedSpaceFrameBinding
    {
        private const int FrameEvent = 1;
        private const int EndEvent = 2;
        private IntPtr m_Callback;
        private Coroutine m_Loop;
        private bool m_Submitted;
        private bool m_Paused;

        internal void Start(MonoBehaviour owner)
        {
            if (m_Loop != null) return;
            if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES3)
            {
                MixedSpaceLogger.LogError("HarmonyOS rendering requires OpenGL ES 3.");
                return;
            }

            try
            {
                m_Callback = MixedSpaceXrLocNative.GetFrameCallback();
            }
            catch (Exception error) when (error is DllNotFoundException || error is EntryPointNotFoundException)
            {
                MixedSpaceLogger.LogError($"Failed to load the xrloc render callback. {error.Message}");
                return;
            }
            if (m_Callback == IntPtr.Zero)
            {
                MixedSpaceLogger.LogError("The xrloc render callback is unavailable.");
                return;
            }

            m_Loop = owner.StartCoroutine(ProcessFrames());
        }

        private IEnumerator ProcessFrames()
        {
            var endOfFrame = new WaitForEndOfFrame();
            while (true)
            {
                yield return endOfFrame;
                if (m_Paused) continue;
                GL.IssuePluginEvent(m_Callback, FrameEvent);
                m_Submitted = true;
            }
        }

        internal void SetPaused(bool paused)
        {
            m_Paused = paused;
            if (paused) EndFrame();
        }

        internal void Stop(MonoBehaviour owner)
        {
            if (m_Loop == null) return;
            owner.StopCoroutine(m_Loop);
            m_Loop = null;
            EndFrame();
            m_Callback = IntPtr.Zero;
            m_Paused = false;
        }

        private void EndFrame()
        {
            if (!m_Submitted) return;
            GL.IssuePluginEvent(m_Callback, EndEvent);
            m_Submitted = false;
        }
    }
}
#endif
