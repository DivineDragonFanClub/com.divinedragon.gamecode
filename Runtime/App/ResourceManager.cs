using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace App
{
	public class ResourceManager
	{
		private const int EntryCount = 4096;
		private const int GlobalCount = 1024;
		private static object s_LockObject;
		private static Stack<ResourceHandle> s_GlobalHandles;
		private static Stack<Stack<ResourceHandle>> s_GlobalStacks;
		private static Dictionary<string, Stack<ResourceHandle>> s_Globals { get; }

		private static Stack<LinkedList<AsyncOperationHandle>> s_LinkedStack;
		private static Dictionary<string, AsyncOperationHandle> s_Entries { get; }
		private static Dictionary<string, int> s_Counters { get; }
		private static Queue<AsyncOperationHandle> s_Releases { get; }
		private static Dictionary<string, bool> s_Files { get; }

		private static bool s_IsInitialized;
		public static bool IsInitialized()
		{
			return s_IsInitialized;
		}

		private static void LogException(AsyncOperationHandle op, Exception ex)
		{
		}

		private static bool TryAddFile(string key, bool isScene)
		{
			if (s_Files.ContainsKey(key))
			{
				return false;
			}

			s_Files.Add(key, isScene);
			return true;
		}

		private static void EntryFileTable()
		{
			using (Timer timer = new Timer("EntryFileTable", System.Array.Empty<object>()))
			{
				s_Files.Clear();
				foreach (UnityEngine.AddressableAssets.ResourceLocators.IResourceLocator locator in UnityEngine.AddressableAssets.Addressables.ResourceLocators)
				{
					if (locator is UnityEngine.AddressableAssets.ResourceLocators.ResourceLocationMap map)
					{
						foreach (var pair in map.Locations)
						{
							foreach (UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation location in pair.Value)
							{
								if (!location.ResourceType.IsAbstract)
								{
									TryAddFile(location.PrimaryKey, location.ResourceType == typeof(UnityEngine.ResourceManagement.ResourceProviders.SceneInstance));
								}
							}
						}
					}
				}
			}
		}

		public static void Initialize()
		{
			AsyncOperationHandle<IResourceLocator> handle = default(AsyncOperationHandle<IResourceLocator>);
			if (!s_IsInitialized)
			{
				handle = UnityEngine.AddressableAssets.Addressables.InitializeAsync();
				handle.Completed += delegate
				{
					EntryFileTable();
					UnityEngine.ResourceManagement.ResourceManager.ExceptionHandler = LogException;
					s_IsInitialized = true;
				};
				for (int i = 0; i < 1024; i++)
				{
					s_GlobalHandles.Push(new ResourceHandle());
					s_GlobalStacks.Push(new Stack<ResourceHandle>(4));
				}
			}
		}

		public static void Release()
		{
			s_Entries.Clear();
			s_Globals.Clear();
			s_Files.Clear();
		}

		public static void Add(string path, AsyncOperationHandle handle)
		{
			lock (s_LockObject)
			{
				int count;
				if (s_Counters.TryGetValue(path, out count))
				{
					s_Counters[path] = count + 1;
				}
				else
				{
					s_Counters.Add(path, 1);
					s_Entries.Add(path, handle);
				}
			}
		}

		public static void Remove(string path)
		{
			lock (s_LockObject)
			{
				if (s_Counters.TryGetValue(path, out int count))
				{
					count--;
					if (count == 0)
					{
						s_Counters.Remove(path);
						s_Entries.Remove(path);
					}
					else
					{
						s_Counters[path] = count;
					}
				}
			}
		}

		public static void Release(AsyncOperationHandle handle)
		{
			lock (s_LockObject)
			{
				s_Releases.Enqueue(handle);
			}
		}

		public static void Update()
		{
			lock (s_LockObject)
			{
				if (s_Releases.Count > 0)
				{
					if (Fade.IsFadeOut())
					{
						while (s_Releases.Count > 0)
						{
							UnityEngine.AddressableAssets.Addressables.Release(s_Releases.Dequeue());
						}
					}
					else if (s_Releases.Count < 0x21)
					{
						if (!IsLoading())
						{
							UnityEngine.AddressableAssets.Addressables.Release(s_Releases.Dequeue());
						}
					}
					else
					{
						int count = s_Releases.Count;
						if (count > 0x1f)
						{
							for (int i = 0; i < count >> 5; i++)
							{
								UnityEngine.AddressableAssets.Addressables.Release(s_Releases.Dequeue());
							}
						}
					}
				}
			}
		}

		public static bool IsLoading()
		{
			lock (s_LockObject)
			{
				foreach (var entry in s_Entries.Values)
				{
					if (!entry.IsDone)
					{
						return true;
					}
				}

				foreach (var release in s_Releases)
				{
					if (!release.IsDone)
					{
						return true;
					}
				}

				return false;
			}
		}

		public static bool IsLoading(string path)
		{
			lock (s_LockObject)
			{
				AsyncOperationHandle handle;
				if (s_Entries.TryGetValue(path, out handle) && !handle.IsDone)
				{
					return true;
				}
			}

			return false;
		}

		public static void LoadGlobalAsync<T>(string path, [Optional] Action<T> completed)
			where T : UnityEngine.Object
		{
			Stack<ResourceHandle> stack = null;
			if (!s_Globals.TryGetValue(path, out stack) && s_Globals.Count < GlobalCount)
			{
				stack = s_GlobalStacks.Pop();
				s_Globals.Add(path, stack);
			}

			if (stack != null)
			{
				ResourceHandle handle = s_GlobalHandles.Pop();
				stack.Push(handle);
				handle.LoadAsync<T>(path, completed);
			}
		}

		public static void ReleaseGlobal(string path)
		{
			Stack<ResourceHandle> stack;
			if (s_Globals.TryGetValue(path, out stack))
			{
				ResourceHandle handle = stack.Pop();
				handle.Release();
				s_GlobalHandles.Push(handle);
				if (stack.Count == 0)
				{
					s_Globals.Remove(path);
					s_GlobalStacks.Push(stack);
				}
			}
		}

		public static bool FileExists(string path)
		{
			if (s_IsInitialized)
			{
				if (s_Files.ContainsKey(path))
				{
					return true;
				}
			}

			return false;
		}

		public ResourceManager()
		{
		}

		static ResourceManager()
		{
			s_LockObject = new object ();
			s_GlobalHandles = new Stack<ResourceHandle>(1024);
			s_GlobalStacks = new Stack<Stack<ResourceHandle>>(1024);
			s_Globals = new Dictionary<string, Stack<ResourceHandle>>(1024);
			s_LinkedStack = new Stack<LinkedList<AsyncOperationHandle>>(4096);
			s_Entries = new Dictionary<string, AsyncOperationHandle>(4096);
			s_Counters = new Dictionary<string, int>(4096);
			s_Releases = new Queue<AsyncOperationHandle>(4096);
			s_Files = new Dictionary<string, bool>();
			s_IsInitialized = false;
		}
	}
}
