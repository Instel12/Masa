
using System.Collections;
using UnityEngine;

namespace Masa.Classes
{
    class CoroutineRunner : MonoBehaviour
    {
        public class Handle
        {
            public Coroutine Coroutine;
            public CoroutineRunner Runner;
        }

        public static Handle Coroutine(IEnumerator coroutine)
        {
            GameObject obj = new GameObject("CoroutineRunner");
            CoroutineRunner runner = obj.AddComponent<CoroutineRunner>();

            Handle handle = new Handle { Runner = runner };

            handle.Coroutine = runner.StartCoroutine(runner.Run(coroutine));

            return handle;
        }

        private IEnumerator Run(IEnumerator coroutine)
        {
            yield return StartCoroutine(coroutine);
            Destroy(gameObject);
        }

        public static void Stop(Handle handle)
        {
            handle.Runner.StopCoroutine(handle.Coroutine);
            Destroy(handle.Runner.gameObject);
        }
    }
}
