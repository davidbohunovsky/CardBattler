using System;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
// curiously recurring template pattern
{
   public static T Instance { get; private set; }

   protected virtual void Awake()
   {
      if (Instance != null && Instance != this)
      {
         Destroy(gameObject);
         return;
      }

      Instance = this as T;
   }

   private void OnDestroy()
   {
      if (Instance == this)
      {
         Instance = null;
      }
   }
}
