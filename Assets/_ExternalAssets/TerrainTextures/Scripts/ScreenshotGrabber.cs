#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace dudefuel
{
    public class ScreenshotGrabber
    {
        private static int screenshotCounter = 0; // Counter to track screenshot numbers

        [MenuItem("Tools/Take Screenshot")]
        public static void Grab()
        {
            // Create a unique filename using the counter
            string fileName = $"Screenshot_{screenshotCounter}.png";
            ScreenCapture.CaptureScreenshot(fileName, 1);
        
            // Increment the counter for the next screenshot
            screenshotCounter++;
        }
    }
}
#endif
