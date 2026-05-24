using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unigine;

namespace Unigine
{
	namespace Toolkit
	{
		public class Wrapper
		{
			#if NDEBUG
				#if UNIGINE_DOUBLE
					internal const string DllName = "plugins/Unigine/Toolkit/UnigineToolkit_plugin_double_x64";
				#else
					internal const string DllName = "plugins/Unigine/Toolkit/UnigineToolkit_plugin_x64";
				#endif
			#else
				#if UNIGINE_DOUBLE
					internal const string DllName = "plugins/Unigine/Toolkit/UnigineToolkit_plugin_double_x64d";
				#else
					internal const string DllName = "plugins/Unigine/Toolkit/UnigineToolkit_plugin_x64d";
				#endif
			#endif

			internal const CallingConvention DllCall = CallingConvention.Cdecl;

			public class UTF8ReturnMarshaler : ICustomMarshaler
			{
			    public static ICustomMarshaler GetInstance(string _) => new UTF8ReturnMarshaler();
			
			    public object MarshalNativeToManaged(IntPtr pNativeData)
			    {
			        if (pNativeData == IntPtr.Zero) return string.Empty;
			        int len = 0;
			        while (Marshal.ReadByte(pNativeData, len) != 0)
			            len++;
			        byte[] buffer = new byte[len];
			        Marshal.Copy(pNativeData, buffer, 0, len);
			        return System.Text.Encoding.UTF8.GetString(buffer);
			    }
			
			    public IntPtr MarshalManagedToNative(object ManagedObj) => throw new NotImplementedException();
			    public void CleanUpNativeData(IntPtr pNativeData) { }
			    public void CleanUpManagedData(object ManagedObj) { }
			    public int GetNativeDataSize() => -1;
			}
			
			public class UTF8InputMarshaler : ICustomMarshaler
			{
			    public static ICustomMarshaler GetInstance(string _) => new UTF8InputMarshaler();
			
			    public IntPtr MarshalManagedToNative(object ManagedObj)
			    {
			        if (ManagedObj is not string str) return IntPtr.Zero;
			        byte[] utf8 = System.Text.Encoding.UTF8.GetBytes(str + "\0");
			        IntPtr ptr = Marshal.AllocHGlobal(utf8.Length);
			        Marshal.Copy(utf8, 0, ptr, utf8.Length);
			        return ptr;
			    }
			
			    public object MarshalNativeToManaged(IntPtr pNativeData) => throw new NotImplementedException();
			    public void CleanUpNativeData(IntPtr pNativeData) => Marshal.FreeHGlobal(pNativeData);
			    public void CleanUpManagedData(object ManagedObj) { }
			    public int GetNativeDataSize() => -1;
			}

			public class UI_ElementMarshaler : ICustomMarshaler
			{
				private static UI_ElementMarshaler marshaler = new UI_ElementMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Element>(ptr, Wrapper.UI_Element_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Element o = obj as UI.Element; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ElementWidgetMarshaler : ICustomMarshaler
			{
				private static UI_ElementWidgetMarshaler marshaler = new UI_ElementWidgetMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.ElementWidget>(ptr, Wrapper.UI_ElementWidget_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.ElementWidget o = obj as UI.ElementWidget; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ElementFocusableMarshaler : ICustomMarshaler
			{
				private static UI_ElementFocusableMarshaler marshaler = new UI_ElementFocusableMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.ElementFocusable>(ptr, Wrapper.UI_ElementFocusable_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.ElementFocusable o = obj as UI.ElementFocusable; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_CanvasMarshaler : ICustomMarshaler
			{
				private static UI_CanvasMarshaler marshaler = new UI_CanvasMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Canvas>(ptr, Wrapper.UI_Canvas_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Canvas o = obj as UI.Canvas; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ButtonMarshaler : ICustomMarshaler
			{
				private static UI_ButtonMarshaler marshaler = new UI_ButtonMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Button>(ptr, Wrapper.UI_Button_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Button o = obj as UI.Button; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_CheckBoxMarshaler : ICustomMarshaler
			{
				private static UI_CheckBoxMarshaler marshaler = new UI_CheckBoxMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.CheckBox>(ptr, Wrapper.UI_CheckBox_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.CheckBox o = obj as UI.CheckBox; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ClipMaskMarshaler : ICustomMarshaler
			{
				private static UI_ClipMaskMarshaler marshaler = new UI_ClipMaskMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.ClipMask>(ptr, Wrapper.UI_ClipMask_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.ClipMask o = obj as UI.ClipMask; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_DrawSurfaceMarshaler : ICustomMarshaler
			{
				private static UI_DrawSurfaceMarshaler marshaler = new UI_DrawSurfaceMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.DrawSurface>(ptr, Wrapper.UI_DrawSurface_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.DrawSurface o = obj as UI.DrawSurface; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_EditLineMarshaler : ICustomMarshaler
			{
				private static UI_EditLineMarshaler marshaler = new UI_EditLineMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.EditLine>(ptr, Wrapper.UI_EditLine_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.EditLine o = obj as UI.EditLine; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_LabelMarshaler : ICustomMarshaler
			{
				private static UI_LabelMarshaler marshaler = new UI_LabelMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Label>(ptr, Wrapper.UI_Label_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Label o = obj as UI.Label; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ProgressBarMarshaler : ICustomMarshaler
			{
				private static UI_ProgressBarMarshaler marshaler = new UI_ProgressBarMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.ProgressBar>(ptr, Wrapper.UI_ProgressBar_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.ProgressBar o = obj as UI.ProgressBar; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ScrollMarshaler : ICustomMarshaler
			{
				private static UI_ScrollMarshaler marshaler = new UI_ScrollMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Scroll>(ptr, Wrapper.UI_Scroll_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Scroll o = obj as UI.Scroll; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ScrollBoxMarshaler : ICustomMarshaler
			{
				private static UI_ScrollBoxMarshaler marshaler = new UI_ScrollBoxMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.ScrollBox>(ptr, Wrapper.UI_ScrollBox_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.ScrollBox o = obj as UI.ScrollBox; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_SliderMarshaler : ICustomMarshaler
			{
				private static UI_SliderMarshaler marshaler = new UI_SliderMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Slider>(ptr, Wrapper.UI_Slider_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Slider o = obj as UI.Slider; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_SpriteMarshaler : ICustomMarshaler
			{
				private static UI_SpriteMarshaler marshaler = new UI_SpriteMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Sprite>(ptr, Wrapper.UI_Sprite_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Sprite o = obj as UI.Sprite; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_SpriteShaderMarshaler : ICustomMarshaler
			{
				private static UI_SpriteShaderMarshaler marshaler = new UI_SpriteShaderMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.SpriteShader>(ptr, Wrapper.UI_SpriteShader_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.SpriteShader o = obj as UI.SpriteShader; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_TableMarshaler : ICustomMarshaler
			{
				private static UI_TableMarshaler marshaler = new UI_TableMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Table>(ptr, Wrapper.UI_Table_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Table o = obj as UI.Table; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_WindowMarshaler : ICustomMarshaler
			{
				private static UI_WindowMarshaler marshaler = new UI_WindowMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.Window>(ptr, Wrapper.UI_Window_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.Window o = obj as UI.Window; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ButtonShowElementMarshaler : ICustomMarshaler
			{
				private static UI_ButtonShowElementMarshaler marshaler = new UI_ButtonShowElementMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.ButtonShowElement>(ptr, Wrapper.UI_ButtonShowElement_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.ButtonShowElement o = obj as UI.ButtonShowElement; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_RadioButtonGroupMarshaler : ICustomMarshaler
			{
				private static UI_RadioButtonGroupMarshaler marshaler = new UI_RadioButtonGroupMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.RadioButtonGroup>(ptr, Wrapper.UI_RadioButtonGroup_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.RadioButtonGroup o = obj as UI.RadioButtonGroup; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_ToggledButtonMarshaler : ICustomMarshaler
			{
				private static UI_ToggledButtonMarshaler marshaler = new UI_ToggledButtonMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.ToggledButton>(ptr, Wrapper.UI_ToggledButton_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.ToggledButton o = obj as UI.ToggledButton; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class UI_LoadLocalizationMarshaler : ICustomMarshaler
			{
				private static UI_LoadLocalizationMarshaler marshaler = new UI_LoadLocalizationMarshaler();
				public static ICustomMarshaler GetInstance(String cookie) { return marshaler; }
				public int GetNativeDataSize() { return IntPtr.Size; }
				public void CleanUpNativeData(IntPtr ptr) { }
				public void CleanUpManagedData(object obj) { }
				public object MarshalNativeToManaged(IntPtr ptr) { return Wrapper.GetDerivedClass<UI.LoadLocalization>(ptr, Wrapper.UI_LoadLocalization_getClassName(ptr)); }
				public IntPtr MarshalManagedToNative(object obj) { UI.LoadLocalization o = obj as UI.LoadLocalization; return (o != null ? o.GetPtr() : IntPtr.Zero); }
			}

			public class EventConnection
			{
				private EventBase event_base = null;
				private CallbackBase callback = null;
				private bool enabled = true;
			
				public EventConnection(EventBase event_base, CallbackBase callback)
				{
					this.event_base = event_base;
					this.callback = callback;
				}
			
				public void Disconnect()
				{
					if (event_base != null && callback != null)
						event_base.remove(callback.GetHashCode());
			
					Clear();
				}
			
				internal void Clear()
				{
					event_base = null;
					callback = null;
				}
			
				public bool Enabled { get { return enabled; } set { enabled = value; } }
			
				public bool IsValid { get { return callback != null && event_base != null; } }
			}
			
			public class EventConnections
			{
				private List<EventConnection> connections = null;
			
				internal void Add(EventConnection connection)
				{
					if (connection == null)
						throw new ArgumentNullException("EventConnection");
			
					if (connections == null)
						connections = new List<EventConnection>();
			
					connections.Add(connection);
				}
			
				public void DisconnectAll()
				{
					if (connections == null)
						return;
			
					foreach (EventConnection connection in connections)
					{
						connection.Disconnect();
					}
			
					connections.Clear();
					connections = null;
				}
			
				public bool Empty { get { return connections == null || connections.Count == 0; } }
			}
			
			public abstract class CallbackBase
			{
				private EventConnection connection = null;
			
				protected static bool Compare(Delegate d0, Delegate d1)
				{
					if (d0 == null || d1 == null)
						return false;
			
					if (d0 == d1)
						return true;
			
					if (d0.Target != d1.Target)
						return false;
			
					return d0.Method == d1.Method;
				}
			
				protected void Check(Delegate d)
				{
					if (d == null)
						throw new ArgumentNullException("EventDelegate");
				}
			
				public CallbackBase() { }
				public CallbackBase(EventConnection connection) { this.connection = connection; }
			
				public abstract bool IsValid { get; }
				public abstract void Run();
				public abstract void Run<T0>(T0 t0);
				public abstract void Run<T0, T1>(T0 t0, T1 t1);
				public abstract void Run<T0, T1, T2>(T0 t0, T1 t1, T2 t2);
				public abstract void Run<T0, T1, T2, T3>(T0 t0, T1 t1, T2 t2, T3 t3);
				public abstract void Run<T0, T1, T2, T3, T4>(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4);
				public abstract bool Equals(Delegate d);
				public abstract new int GetHashCode();
			
				internal void SetConnection(EventConnection connection)
				{
					this.connection = connection;
				}
			
				internal void Clear()
				{
					if (connection != null)
					{
						connection.Clear();
						connection = null;
					}
				}
			
				internal bool Enabled
				{
					get
					{
						if (connection == null)
							return true;
						return connection.Enabled;
					}
				}
			}
			
			public class Callback : CallbackBase
			{
				private EventDelegate func = null;
			
				public Callback(EventDelegate func) { Check(func); this.func = func; }
			
				public override int GetHashCode() { if (func == null) return 0; return func.GetHashCode(); }
				public override bool Equals(Delegate d) { return Compare(func, d); }
				public override bool IsValid { get { return func != null; } }
			
				public override void Run()
				{
					if (!Enabled)
						return;
			
					func?.Invoke();
				}
				public override void Run<T0>(T0 t0) { if (!Enabled) return; Run(); }
				public override void Run<T0, T1>(T0 t0, T1 t1) { if (!Enabled) return; Run(); }
				public override void Run<T0, T1, T2>(T0 t0, T1 t1, T2 t2) { if (!Enabled) return; Run(); }
				public override void Run<T0, T1, T2, T3>(T0 t0, T1 t1, T2 t2, T3 t3) { if (!Enabled) return; Run(); }
				public override void Run<T0, T1, T2, T3, T4>(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { if (!Enabled) return; Run(); }
			}
			
			public class Callback<A0> : CallbackBase
			{
				private EventDelegate<A0> func = null;
			
				private A0 arg0;
			
				public Callback(EventDelegate<A0> func) { Check(func); this.func = func; }
				public Callback(EventDelegate<A0> func, A0 arg0) { Check(func); this.func = func; this.arg0 = arg0; }
			
				public override int GetHashCode() { if (func == null) return 0; return func.GetHashCode(); }
				public override bool Equals(Delegate d) { return Compare(func, d); }
				public override bool IsValid { get { return func != null; } }
			
				public override void Run() { if (!Enabled) return; func?.Invoke(arg0); }
			
				public override void Run<T0>(T0 t0)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0))
					{
						A0 a0 = (A0)(object)t0;
						func?.Invoke(a0);
					} else
					{
						Run();
					}
				}
			
				public override void Run<T0, T1>(T0 t0, T1 t1) { if (!Enabled) return; Run(t0); }
				public override void Run<T0, T1, T2>(T0 t0, T1 t1, T2 t2) { if (!Enabled) return; Run(t0); }
				public override void Run<T0, T1, T2, T3>(T0 t0, T1 t1, T2 t2, T3 t3) { if (!Enabled) return; Run(t0); }
				public override void Run<T0, T1, T2, T3, T4>(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { if (!Enabled) return; Run(t0); }
			}
			
			public class Callback<A0, A1> : CallbackBase
			{
				private EventDelegate<A0, A1> func = null;
			
				private A0 arg0;
				private A1 arg1;
			
				public Callback(EventDelegate<A0, A1> func) { Check(func); this.func = func; }
				public Callback(EventDelegate<A0, A1> func, A0 arg0) { Check(func); this.func = func; this.arg0 = arg0; }
				public Callback(EventDelegate<A0, A1> func, A0 arg0, A1 arg1) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; }
			
				public override int GetHashCode() { if (func == null) return 0; return func.GetHashCode(); }
				public override bool Equals(Delegate d) { return Compare(func, d); }
				public override bool IsValid { get { return func != null; } }
			
				public override void Run() { if (!Enabled) return; func?.Invoke(arg0, arg1); }
			
				public override void Run<T0>(T0 t0)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0))
					{
						A0 a0 = (A0)(object)t0;
						func?.Invoke(a0, arg1);
					} else
					{
						Run();
					}
				}
			
				public override void Run<T0, T1>(T0 t0, T1 t1)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						func?.Invoke(a0, a1);
					} else
					{
						Run(t0);
					}
				}
			
				public override void Run<T0, T1, T2>(T0 t0, T1 t1, T2 t2) { if (!Enabled) return; Run(t0, t1); }
				public override void Run<T0, T1, T2, T3>(T0 t0, T1 t1, T2 t2, T3 t3) { if (!Enabled) return; Run(t0, t1); }
				public override void Run<T0, T1, T2, T3, T4>(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { if (!Enabled) return; Run(t0, t1); }
			}
			
			public class Callback<A0, A1, A2> : CallbackBase
			{
				private EventDelegate<A0, A1, A2> func = null;
			
				private A0 arg0;
				private A1 arg1;
				private A2 arg2;
			
				public Callback(EventDelegate<A0, A1, A2> func) { Check(func); this.func = func; }
				public Callback(EventDelegate<A0, A1, A2> func, A0 arg0) { Check(func); this.func = func; this.arg0 = arg0; }
				public Callback(EventDelegate<A0, A1, A2> func, A0 arg0, A1 arg1) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; }
				public Callback(EventDelegate<A0, A1, A2> func, A0 arg0, A1 arg1, A2 arg2) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; this.arg2 = arg2; }
			
				public override int GetHashCode() { if (func == null) return 0; return func.GetHashCode(); }
				public override bool Equals(Delegate d) { return Compare(func, d); }
				public override bool IsValid { get { return func != null; } }
			
				public override void Run() { if (!Enabled) return; func?.Invoke(arg0, arg1, arg2); }
			
				public override void Run<T0>(T0 t0)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0))
					{
						A0 a0 = (A0)(object)t0;
						func?.Invoke(a0, arg1, arg2);
					} else
					{
						Run();
					}
				}
			
				public override void Run<T0, T1>(T0 t0, T1 t1)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						func?.Invoke(a0, a1, arg2);
					} else
					{
						Run(t0);
					}
				}
			
				public override void Run<T0, T1, T2>(T0 t0, T1 t1, T2 t2)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1) && typeof(T2) == typeof(A2))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						A2 a2 = (A2)(object)t2;
						func?.Invoke(a0, a1, a2);
					} else
					{
						Run(t0, t1);
					}
				}
			
				public override void Run<T0, T1, T2, T3>(T0 t0, T1 t1, T2 t2, T3 t3) { if (!Enabled) return; Run(t0, t1, t2); }
				public override void Run<T0, T1, T2, T3, T4>(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { if (!Enabled) return; Run(t0, t1, t2); }
			}
			
			public class Callback<A0, A1, A2, A3> : CallbackBase
			{
				private EventDelegate<A0, A1, A2, A3> func = null;
			
				private A0 arg0;
				private A1 arg1;
				private A2 arg2;
				private A3 arg3;
			
				public Callback(EventDelegate<A0, A1, A2, A3> func) { Check(func); this.func = func; }
				public Callback(EventDelegate<A0, A1, A2, A3> func, A0 arg0) { Check(func); this.func = func; this.arg0 = arg0; }
				public Callback(EventDelegate<A0, A1, A2, A3> func, A0 arg0, A1 arg1) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; }
				public Callback(EventDelegate<A0, A1, A2, A3> func, A0 arg0, A1 arg1, A2 arg2) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; this.arg2 = arg2; }
				public Callback(EventDelegate<A0, A1, A2, A3> func, A0 arg0, A1 arg1, A2 arg2, A3 arg3) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; this.arg2 = arg2; this.arg3 = arg3; }
			
				public override int GetHashCode() { if (func == null) return 0; return func.GetHashCode(); }
				public override bool Equals(Delegate d) { return Compare(func, d); }
				public override bool IsValid { get { return func != null; } }
			
				public override void Run() { if (!Enabled) return; func?.Invoke(arg0, arg1, arg2, arg3); }
			
				public override void Run<T0>(T0 t0)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0))
					{
						A0 a0 = (A0)(object)t0;
						func?.Invoke(a0, arg1, arg2, arg3);
					} else
					{
						Run();
					}
				}
			
				public override void Run<T0, T1>(T0 t0, T1 t1)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						func?.Invoke(a0, a1, arg2, arg3);
					} else
					{
						Run(t0);
					}
				}
			
				public override void Run<T0, T1, T2>(T0 t0, T1 t1, T2 t2)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1) && typeof(T2) == typeof(A2))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						A2 a2 = (A2)(object)t2;
						func?.Invoke(a0, a1, a2, arg3);
					} else
					{
						Run(t0, t1);
					}
				}
			
				public override void Run<T0, T1, T2, T3>(T0 t0, T1 t1, T2 t2, T3 t3)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1) && typeof(T2) == typeof(A2) && typeof(T3) == typeof(A3))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						A2 a2 = (A2)(object)t2;
						A3 a3 = (A3)(object)t3;
						func?.Invoke(a0, a1, a2, a3);
					} else
					{
						Run(t0, t1, t2);
					}
				}
			
				public override void Run<T0, T1, T2, T3, T4>(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { if (!Enabled) return; Run(t0, t1, t2, t3); }
			}
			
			public class Callback<A0, A1, A2, A3, A4> : CallbackBase
			{
				private EventDelegate<A0, A1, A2, A3, A4> func = null;
			
				private A0 arg0;
				private A1 arg1;
				private A2 arg2;
				private A3 arg3;
				private A4 arg4;
			
				public Callback(EventDelegate<A0, A1, A2, A3, A4> func) { Check(func); this.func = func; }
				public Callback(EventDelegate<A0, A1, A2, A3, A4> func, A0 arg0) { Check(func); this.func = func; this.arg0 = arg0; }
				public Callback(EventDelegate<A0, A1, A2, A3, A4> func, A0 arg0, A1 arg1) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; }
				public Callback(EventDelegate<A0, A1, A2, A3, A4> func, A0 arg0, A1 arg1, A2 arg2) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; this.arg2 = arg2; }
				public Callback(EventDelegate<A0, A1, A2, A3, A4> func, A0 arg0, A1 arg1, A2 arg2, A3 arg3) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; this.arg2 = arg2; this.arg3 = arg3; }
				public Callback(EventDelegate<A0, A1, A2, A3, A4> func, A0 arg0, A1 arg1, A2 arg2, A3 arg3, A4 arg4) { Check(func); this.func = func; this.arg0 = arg0; this.arg1 = arg1; this.arg2 = arg2; this.arg3 = arg3; this.arg4 = arg4; }
			
				public override int GetHashCode() { if (func == null) return 0; return func.GetHashCode(); }
				public override bool Equals(Delegate d) { return Compare(func, d); }
				public override bool IsValid { get { return func != null; } }
			
				public override void Run() { if (!Enabled) return; func?.Invoke(arg0, arg1, arg2, arg3, arg4); }
			
				public override void Run<T0>(T0 t0)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0))
					{
						A0 a0 = (A0)(object)t0;
						func?.Invoke(a0, arg1, arg2, arg3, arg4);
					} else
					{
						Run();
					}
				}
			
				public override void Run<T0, T1>(T0 t0, T1 t1)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						func?.Invoke(a0, a1, arg2, arg3, arg4);
					} else
					{
						Run(t0);
					}
				}
			
				public override void Run<T0, T1, T2>(T0 t0, T1 t1, T2 t2)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1) && typeof(T2) == typeof(A2))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						A2 a2 = (A2)(object)t2;
						func?.Invoke(a0, a1, a2, arg3, arg4);
					} else
					{
						Run(t0, t1);
					}
				}
			
				public override void Run<T0, T1, T2, T3>(T0 t0, T1 t1, T2 t2, T3 t3)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1) && typeof(T2) == typeof(A2) && typeof(T3) == typeof(A3))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						A2 a2 = (A2)(object)t2;
						A3 a3 = (A3)(object)t3;
						func?.Invoke(a0, a1, a2, a3, arg4);
					} else
					{
						Run(t0, t1, t2);
					}
				}
			
				public override void Run<T0, T1, T2, T3, T4>(T0 t0, T1 t1, T2 t2, T3 t3, T4 t4)
				{
					if (!Enabled)
						return;
			
					if (typeof(T0) == typeof(A0) && typeof(T1) == typeof(A1) && typeof(T2) == typeof(A2) && typeof(T3) == typeof(A3) && typeof(T4) == typeof(A4))
					{
						A0 a0 = (A0)(object)t0;
						A1 a1 = (A1)(object)t1;
						A2 a2 = (A2)(object)t2;
						A3 a3 = (A3)(object)t3;
						A4 a4 = (A4)(object)t4;
						func?.Invoke(a0, a1, a2, a3, a4);
					} else
					{
						Run(t0, t1, t2, t3);
					}
				}
			}
			
			public abstract class EventBase : IDisposable
			{
				protected class Invoke
				{
					public int current;
					public int count;
			
					public void Remove(int index)
					{
						if (index <= current)
							--current;
						if (index <= count)
							--count;
					}
				}
			
				private bool disposed = false;
			
				protected bool is_enabled { get; private set; } = true;
				protected object lock_object = new object();
				protected List<CallbackBase> callbacks = new List<CallbackBase>();
				protected Stack<Invoke> invoke_stack = new Stack<Invoke>();
			
				protected virtual bool isEnabled() { return is_enabled; }
				protected virtual void setEnabled(bool mode) { is_enabled = mode; }
				protected virtual bool isEmpty() { return callbacks.Count == 0; }
			
				protected virtual EventConnection Add(CallbackBase callback)
				{
					if (disposed)
						throw new EventConnectException("Can't connect to the disposed event");
			
					EventConnection connection = new EventConnection(this, callback);
					callback.SetConnection(connection);
			
					lock (lock_object)
					{
						callbacks.Add(callback);
					}
			
					return connection;
				}
			
				protected EventConnection Add(EventConnections connections, CallbackBase callback)
				{
					if (connections == null)
						throw new ArgumentNullException("EventConnections");
			
					if (disposed)
						throw new EventConnectException("Can't connect to the disposed event");
			
					EventConnection connection = Add(callback);
					connections.Add(connection);
					return connection;
				}
			
				public bool Enabled { get { return isEnabled(); } set { setEnabled(value); } }
				public bool Empty { get { return isEmpty(); } }
			
				internal virtual bool remove(int hash)
				{
					lock (lock_object)
					{
						for (int i = 0; i < callbacks.Count; i++)
						{
							if (callbacks[i].GetHashCode() == hash)
							{
								foreach (Invoke invoke in invoke_stack)
								{
									invoke.Remove(i);
								}
								callbacks[i].Clear();
								callbacks.RemoveAt(i);
								return true;
							}
						}
					}
					return false;
				}
			
				public virtual bool Disconnect(Delegate callback)
				{
					lock (lock_object)
					{
						for (int i = 0; i < callbacks.Count; i++)
						{
							if (callbacks[i].Equals(callback))
							{
								foreach (Invoke invoke in invoke_stack)
								{
									invoke.Remove(i);
								}
			
								callbacks[i].Clear();
								callbacks.RemoveAt(i);
								return true;
							}
						}
					}
			
					return false;
				}
			
				public virtual void Dispose()
				{
					if (disposed)
						return;
			
					lock (lock_object)
					{
						if (disposed)
							return;
			
						foreach (CallbackBase callback in callbacks)
						{
							callback.Clear();
						}
			
						callbacks.Clear();
			
						disposed = true;
					}
				}
			}
			
			public abstract class Event : EventBase
			{
				public EventConnection Connect(EventDelegate callback) { return Add(new Callback(callback)); }
				public EventConnection Connect<T0>(EventDelegate<T0> callback, T0 t0) { return Add(new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate callback) { return Add(connections, new Callback(callback)); }
				public EventConnection Connect<T0>(EventConnections connections, EventDelegate<T0> callback, T0 t0) { return Add(connections, new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventConnections connections, EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(connections, new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventConnections connections, EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(connections, new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventConnections connections, EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventConnections connections, EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			}
			
			public class Event<A0> : EventBase
			{
				public EventConnection Connect(EventDelegate callback) { return Add(new Callback(callback)); }
				public EventConnection Connect<T0>(EventDelegate<T0> callback, T0 t0) { return Add(new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0> callback) { return Add(new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventDelegate<A0, T1> callback, T1 t1) { return Add(new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate callback) { return Add(connections, new Callback(callback)); }
				public EventConnection Connect<T0>(EventConnections connections, EventDelegate<T0> callback, T0 t0) { return Add(connections, new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventConnections connections, EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(connections, new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventConnections connections, EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(connections, new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventConnections connections, EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventConnections connections, EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0> callback) { return Add(connections, new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventConnections connections, EventDelegate<A0, T1> callback, T1 t1) { return Add(connections, new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventConnections connections, EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(connections, new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventConnections connections, EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventConnections connections, EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			}
			
			public class Event<A0, A1> : EventBase
			{
				public EventConnection Connect(EventDelegate callback) { return Add(new Callback(callback)); }
				public EventConnection Connect<T0>(EventDelegate<T0> callback, T0 t0) { return Add(new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0> callback) { return Add(new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventDelegate<A0, T1> callback, T1 t1) { return Add(new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1> callback) { return Add(new Callback<A0, A1>(callback)); }
				public EventConnection Connect<T2>(EventDelegate<A0, A1, T2> callback, T2 t2) { return Add(new Callback<A0, A1, T2>(callback, default, default, t2)); }
				public EventConnection Connect<T2, T3>(EventDelegate<A0, A1, T2, T3> callback, T2 t2, T3 t3) { return Add(new Callback<A0, A1, T2, T3>(callback, default, default, t2, t3)); }
				public EventConnection Connect<T2, T3, T4>(EventDelegate<A0, A1, T2, T3, T4> callback, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, A1, T2, T3, T4>(callback, default, default, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate callback) { return Add(connections, new Callback(callback)); }
				public EventConnection Connect<T0>(EventConnections connections, EventDelegate<T0> callback, T0 t0) { return Add(connections, new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventConnections connections, EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(connections, new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventConnections connections, EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(connections, new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventConnections connections, EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventConnections connections, EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0> callback) { return Add(connections, new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventConnections connections, EventDelegate<A0, T1> callback, T1 t1) { return Add(connections, new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventConnections connections, EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(connections, new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventConnections connections, EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventConnections connections, EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1> callback) { return Add(connections, new Callback<A0, A1>(callback)); }
				public EventConnection Connect<T2>(EventConnections connections, EventDelegate<A0, A1, T2> callback, T2 t2) { return Add(connections, new Callback<A0, A1, T2>(callback, default, default, t2)); }
				public EventConnection Connect<T2, T3>(EventConnections connections, EventDelegate<A0, A1, T2, T3> callback, T2 t2, T3 t3) { return Add(connections, new Callback<A0, A1, T2, T3>(callback, default, default, t2, t3)); }
				public EventConnection Connect<T2, T3, T4>(EventConnections connections, EventDelegate<A0, A1, T2, T3, T4> callback, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, A1, T2, T3, T4>(callback, default, default, t2, t3, t4)); }
			}
			
			public class Event<A0, A1, A2> : EventBase
			{
				public EventConnection Connect(EventDelegate callback) { return Add(new Callback(callback)); }
				public EventConnection Connect<T0>(EventDelegate<T0> callback, T0 t0) { return Add(new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0> callback) { return Add(new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventDelegate<A0, T1> callback, T1 t1) { return Add(new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1> callback) { return Add(new Callback<A0, A1>(callback)); }
				public EventConnection Connect<T2>(EventDelegate<A0, A1, T2> callback, T2 t2) { return Add(new Callback<A0, A1, T2>(callback, default, default, t2)); }
				public EventConnection Connect<T2, T3>(EventDelegate<A0, A1, T2, T3> callback, T2 t2, T3 t3) { return Add(new Callback<A0, A1, T2, T3>(callback, default, default, t2, t3)); }
				public EventConnection Connect<T2, T3, T4>(EventDelegate<A0, A1, T2, T3, T4> callback, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, A1, T2, T3, T4>(callback, default, default, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1, A2> callback) { return Add(new Callback<A0, A1, A2>(callback)); }
				public EventConnection Connect<T3>(EventDelegate<A0, A1, A2, T3> callback, T3 t3) { return Add(new Callback<A0, A1, A2, T3>(callback, default, default, default, t3)); }
				public EventConnection Connect<T3, T4>(EventDelegate<A0, A1, A2, T3, T4> callback, T3 t3, T4 t4) { return Add(new Callback<A0, A1, A2, T3, T4>(callback, default, default, default, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate callback) { return Add(connections, new Callback(callback)); }
				public EventConnection Connect<T0>(EventConnections connections, EventDelegate<T0> callback, T0 t0) { return Add(connections, new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventConnections connections, EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(connections, new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventConnections connections, EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(connections, new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventConnections connections, EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventConnections connections, EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0> callback) { return Add(connections, new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventConnections connections, EventDelegate<A0, T1> callback, T1 t1) { return Add(connections, new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventConnections connections, EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(connections, new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventConnections connections, EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventConnections connections, EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1> callback) { return Add(connections, new Callback<A0, A1>(callback)); }
				public EventConnection Connect<T2>(EventConnections connections, EventDelegate<A0, A1, T2> callback, T2 t2) { return Add(connections, new Callback<A0, A1, T2>(callback, default, default, t2)); }
				public EventConnection Connect<T2, T3>(EventConnections connections, EventDelegate<A0, A1, T2, T3> callback, T2 t2, T3 t3) { return Add(connections, new Callback<A0, A1, T2, T3>(callback, default, default, t2, t3)); }
				public EventConnection Connect<T2, T3, T4>(EventConnections connections, EventDelegate<A0, A1, T2, T3, T4> callback, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, A1, T2, T3, T4>(callback, default, default, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1, A2> callback) { return Add(connections, new Callback<A0, A1, A2>(callback)); }
				public EventConnection Connect<T3>(EventConnections connections, EventDelegate<A0, A1, A2, T3> callback, T3 t3) { return Add(connections, new Callback<A0, A1, A2, T3>(callback, default, default, default, t3)); }
				public EventConnection Connect<T3, T4>(EventConnections connections, EventDelegate<A0, A1, A2, T3, T4> callback, T3 t3, T4 t4) { return Add(connections, new Callback<A0, A1, A2, T3, T4>(callback, default, default, default, t3, t4)); }
			}
			
			public class Event<A0, A1, A2, A3> : EventBase
			{
				public EventConnection Connect(EventDelegate callback) { return Add(new Callback(callback)); }
				public EventConnection Connect<T0>(EventDelegate<T0> callback, T0 t0) { return Add(new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0> callback) { return Add(new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventDelegate<A0, T1> callback, T1 t1) { return Add(new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1> callback) { return Add(new Callback<A0, A1>(callback)); }
				public EventConnection Connect<T2>(EventDelegate<A0, A1, T2> callback, T2 t2) { return Add(new Callback<A0, A1, T2>(callback, default, default, t2)); }
				public EventConnection Connect<T2, T3>(EventDelegate<A0, A1, T2, T3> callback, T2 t2, T3 t3) { return Add(new Callback<A0, A1, T2, T3>(callback, default, default, t2, t3)); }
				public EventConnection Connect<T2, T3, T4>(EventDelegate<A0, A1, T2, T3, T4> callback, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, A1, T2, T3, T4>(callback, default, default, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1, A2> callback) { return Add(new Callback<A0, A1, A2>(callback)); }
				public EventConnection Connect<T3>(EventDelegate<A0, A1, A2, T3> callback, T3 t3) { return Add(new Callback<A0, A1, A2, T3>(callback, default, default, default, t3)); }
				public EventConnection Connect<T3, T4>(EventDelegate<A0, A1, A2, T3, T4> callback, T3 t3, T4 t4) { return Add(new Callback<A0, A1, A2, T3, T4>(callback, default, default, default, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1, A2, A3> callback) { return Add(new Callback<A0, A1, A2, A3>(callback)); }
				public EventConnection Connect<T4>(EventDelegate<A0, A1, A2, A3, T4> callback, T4 t4) { return Add(new Callback<A0, A1, A2, A3, T4>(callback, default, default, default, default, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate callback) { return Add(connections, new Callback(callback)); }
				public EventConnection Connect<T0>(EventConnections connections, EventDelegate<T0> callback, T0 t0) { return Add(connections, new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventConnections connections, EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(connections, new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventConnections connections, EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(connections, new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventConnections connections, EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventConnections connections, EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0> callback) { return Add(connections, new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventConnections connections, EventDelegate<A0, T1> callback, T1 t1) { return Add(connections, new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventConnections connections, EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(connections, new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventConnections connections, EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventConnections connections, EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1> callback) { return Add(connections, new Callback<A0, A1>(callback)); }
				public EventConnection Connect<T2>(EventConnections connections, EventDelegate<A0, A1, T2> callback, T2 t2) { return Add(connections, new Callback<A0, A1, T2>(callback, default, default, t2)); }
				public EventConnection Connect<T2, T3>(EventConnections connections, EventDelegate<A0, A1, T2, T3> callback, T2 t2, T3 t3) { return Add(connections, new Callback<A0, A1, T2, T3>(callback, default, default, t2, t3)); }
				public EventConnection Connect<T2, T3, T4>(EventConnections connections, EventDelegate<A0, A1, T2, T3, T4> callback, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, A1, T2, T3, T4>(callback, default, default, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1, A2> callback) { return Add(connections, new Callback<A0, A1, A2>(callback)); }
				public EventConnection Connect<T3>(EventConnections connections, EventDelegate<A0, A1, A2, T3> callback, T3 t3) { return Add(connections, new Callback<A0, A1, A2, T3>(callback, default, default, default, t3)); }
				public EventConnection Connect<T3, T4>(EventConnections connections, EventDelegate<A0, A1, A2, T3, T4> callback, T3 t3, T4 t4) { return Add(connections, new Callback<A0, A1, A2, T3, T4>(callback, default, default, default, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1, A2, A3> callback) { return Add(connections, new Callback<A0, A1, A2, A3>(callback)); }
				public EventConnection Connect<T4>(EventConnections connections, EventDelegate<A0, A1, A2, A3, T4> callback, T4 t4) { return Add(connections, new Callback<A0, A1, A2, A3, T4>(callback, default, default, default, default, t4)); }
			}
			
			public class Event<A0, A1, A2, A3, A4> : EventBase
			{
				public EventConnection Connect(EventDelegate callback) { return Add(new Callback(callback)); }
				public EventConnection Connect<T0>(EventDelegate<T0> callback, T0 t0) { return Add(new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0> callback) { return Add(new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventDelegate<A0, T1> callback, T1 t1) { return Add(new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1> callback) { return Add(new Callback<A0, A1>(callback)); }
				public EventConnection Connect<T2>(EventDelegate<A0, A1, T2> callback, T2 t2) { return Add(new Callback<A0, A1, T2>(callback, default, default, t2)); }
				public EventConnection Connect<T2, T3>(EventDelegate<A0, A1, T2, T3> callback, T2 t2, T3 t3) { return Add(new Callback<A0, A1, T2, T3>(callback, default, default, t2, t3)); }
				public EventConnection Connect<T2, T3, T4>(EventDelegate<A0, A1, T2, T3, T4> callback, T2 t2, T3 t3, T4 t4) { return Add(new Callback<A0, A1, T2, T3, T4>(callback, default, default, t2, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1, A2> callback) { return Add(new Callback<A0, A1, A2>(callback)); }
				public EventConnection Connect<T3>(EventDelegate<A0, A1, A2, T3> callback, T3 t3) { return Add(new Callback<A0, A1, A2, T3>(callback, default, default, default, t3)); }
				public EventConnection Connect<T3, T4>(EventDelegate<A0, A1, A2, T3, T4> callback, T3 t3, T4 t4) { return Add(new Callback<A0, A1, A2, T3, T4>(callback, default, default, default, t3, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1, A2, A3> callback) { return Add(new Callback<A0, A1, A2, A3>(callback)); }
				public EventConnection Connect<T4>(EventDelegate<A0, A1, A2, A3, T4> callback, T4 t4) { return Add(new Callback<A0, A1, A2, A3, T4>(callback, default, default, default, default, t4)); }
			
				public EventConnection Connect(EventDelegate<A0, A1, A2, A3, A4> callback) { return Add(new Callback<A0, A1, A2, A3, A4>(callback)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate callback) { return Add(connections, new Callback(callback)); }
				public EventConnection Connect<T0>(EventConnections connections, EventDelegate<T0> callback, T0 t0) { return Add(connections, new Callback<T0>(callback, t0)); }
				public EventConnection Connect<T0, T1>(EventConnections connections, EventDelegate<T0, T1> callback, T0 t0, T1 t1) { return Add(connections, new Callback<T0, T1>(callback, t0, t1)); }
				public EventConnection Connect<T0, T1, T2>(EventConnections connections, EventDelegate<T0, T1, T2> callback, T0 t0, T1 t1, T2 t2) { return Add(connections, new Callback<T0, T1, T2>(callback, t0, t1, t2)); }
				public EventConnection Connect<T0, T1, T2, T3>(EventConnections connections, EventDelegate<T0, T1, T2, T3> callback, T0 t0, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<T0, T1, T2, T3>(callback, t0, t1, t2, t3)); }
				public EventConnection Connect<T0, T1, T2, T3, T4>(EventConnections connections, EventDelegate<T0, T1, T2, T3, T4> callback, T0 t0, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<T0, T1, T2, T3, T4>(callback, t0, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0> callback) { return Add(connections, new Callback<A0>(callback)); }
				public EventConnection Connect<T1>(EventConnections connections, EventDelegate<A0, T1> callback, T1 t1) { return Add(connections, new Callback<A0, T1>(callback, default, t1)); }
				public EventConnection Connect<T1, T2>(EventConnections connections, EventDelegate<A0, T1, T2> callback, T1 t1, T2 t2) { return Add(connections, new Callback<A0, T1, T2>(callback, default, t1, t2)); }
				public EventConnection Connect<T1, T2, T3>(EventConnections connections, EventDelegate<A0, T1, T2, T3> callback, T1 t1, T2 t2, T3 t3) { return Add(connections, new Callback<A0, T1, T2, T3>(callback, default, t1, t2, t3)); }
				public EventConnection Connect<T1, T2, T3, T4>(EventConnections connections, EventDelegate<A0, T1, T2, T3, T4> callback, T1 t1, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, T1, T2, T3, T4>(callback, default, t1, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1> callback) { return Add(connections, new Callback<A0, A1>(callback)); }
				public EventConnection Connect<T2>(EventConnections connections, EventDelegate<A0, A1, T2> callback, T2 t2) { return Add(connections, new Callback<A0, A1, T2>(callback, default, default, t2)); }
				public EventConnection Connect<T2, T3>(EventConnections connections, EventDelegate<A0, A1, T2, T3> callback, T2 t2, T3 t3) { return Add(connections, new Callback<A0, A1, T2, T3>(callback, default, default, t2, t3)); }
				public EventConnection Connect<T2, T3, T4>(EventConnections connections, EventDelegate<A0, A1, T2, T3, T4> callback, T2 t2, T3 t3, T4 t4) { return Add(connections, new Callback<A0, A1, T2, T3, T4>(callback, default, default, t2, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1, A2> callback) { return Add(connections, new Callback<A0, A1, A2>(callback)); }
				public EventConnection Connect<T3>(EventConnections connections, EventDelegate<A0, A1, A2, T3> callback, T3 t3) { return Add(connections, new Callback<A0, A1, A2, T3>(callback, default, default, default, t3)); }
				public EventConnection Connect<T3, T4>(EventConnections connections, EventDelegate<A0, A1, A2, T3, T4> callback, T3 t3, T4 t4) { return Add(connections, new Callback<A0, A1, A2, T3, T4>(callback, default, default, default, t3, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1, A2, A3> callback) { return Add(connections, new Callback<A0, A1, A2, A3>(callback)); }
				public EventConnection Connect<T4>(EventConnections connections, EventDelegate<A0, A1, A2, A3, T4> callback, T4 t4) { return Add(connections, new Callback<A0, A1, A2, A3, T4>(callback, default, default, default, default, t4)); }
			
				public EventConnection Connect(EventConnections connections, EventDelegate<A0, A1, A2, A3, A4> callback) { return Add(connections, new Callback<A0, A1, A2, A3, A4>(callback)); }
			}
			
			public class EventInvoker : Event
			{
				public void Run()
				{
					if (!is_enabled)
					{
						if (isEnabled())
							setEnabled(true);
						else return;
					}
			
					lock (lock_object)
					{
						if (callbacks.Count == 0)
							return;
			
						Invoke invoke = new Invoke();
						invoke.count = callbacks.Count;
						invoke.current = 0;
						invoke_stack.Push(invoke);
			
						for (; invoke.current < invoke.count; ++invoke.current)
						{
							CallbackBase callback = callbacks[invoke.current];
			
							if (callback.IsValid)
								callback.Run();
						}
			
						invoke_stack.Pop();
					}
				}
			}
			
			public class EventInvoker<A0> : Event<A0>
			{
				public void Run(A0 a0)
				{
					if (!is_enabled)
					{
						if (isEnabled())
							setEnabled(true);
						else return;
					}
			
					lock (lock_object)
					{
						if (callbacks.Count == 0)
							return;
			
						Invoke invoke = new Invoke();
						invoke.count = callbacks.Count;
						invoke.current = 0;
						invoke_stack.Push(invoke);
			
						for (; invoke.current < invoke.count; ++invoke.current)
						{
							CallbackBase callback = callbacks[invoke.current];
			
							if (callback.IsValid)
								callback.Run(a0);
						}
			
						invoke_stack.Pop();
					}
				}
			}
			
			public class EventInvoker<A0, A1> : Event<A0, A1>
			{
				public void Run(A0 a0, A1 a1)
				{
					if (!is_enabled)
					{
						if (isEnabled())
							setEnabled(true);
						else return;
					}
			
					lock (lock_object)
					{
						if (callbacks.Count == 0)
							return;
			
						Invoke invoke = new Invoke();
						invoke.count = callbacks.Count;
						invoke.current = 0;
						invoke_stack.Push(invoke);
			
						for (; invoke.current < invoke.count; ++invoke.current)
						{
							CallbackBase callback = callbacks[invoke.current];
			
							if (callback.IsValid)
								callback.Run(a0, a1);
						}
			
						invoke_stack.Pop();
					}
				}
			}
			
			public class EventInvoker<A0, A1, A2> : Event<A0, A1, A2>
			{
				public void Run(A0 a0, A1 a1, A2 a2)
				{
					if (!is_enabled)
					{
						if (isEnabled())
							setEnabled(true);
						else return;
					}
			
					lock (lock_object)
					{
						if (callbacks.Count == 0)
							return;
			
						Invoke invoke = new Invoke();
						invoke.count = callbacks.Count;
						invoke.current = 0;
						invoke_stack.Push(invoke);
			
						for (; invoke.current < invoke.count; ++invoke.current)
						{
							CallbackBase callback = callbacks[invoke.current];
			
							if (callback.IsValid)
								callback.Run(a0, a1, a2);
						}
			
						invoke_stack.Pop();
					}
				}
			}
			
			public class EventInvoker<A0, A1, A2, A3> : Event<A0, A1, A2, A3>
			{
				public void Run(A0 a0, A1 a1, A2 a2, A3 a3)
				{
					if (!is_enabled)
					{
						if (isEnabled())
							setEnabled(true);
						else return;
					}
			
					lock (lock_object)
					{
						if (callbacks.Count == 0)
							return;
			
						Invoke invoke = new Invoke();
						invoke.count = callbacks.Count;
						invoke.current = 0;
						invoke_stack.Push(invoke);
			
						for (; invoke.current < invoke.count; ++invoke.current)
						{
							CallbackBase callback = callbacks[invoke.current];
			
							if (callback.IsValid)
								callback.Run(a0, a1, a2, a3);
						}
			
						invoke_stack.Pop();
					}
				}
			}
			
			public class EventInvoker<A0, A1, A2, A3, A4> : Event<A0, A1, A2, A3, A4>
			{
				public void Run(A0 a0, A1 a1, A2 a2, A3 a3, A4 a4)
				{
					if (!is_enabled)
					{
						if (isEnabled())
							setEnabled(true);
						else return;
					}
			
					lock (lock_object)
					{
						if (callbacks.Count == 0)
							return;
			
						Invoke invoke = new Invoke();
						invoke.count = callbacks.Count;
						invoke.current = 0;
						invoke_stack.Push(invoke);
			
						for (; invoke.current < invoke.count; ++invoke.current)
						{
							CallbackBase callback = callbacks[invoke.current];
			
							if (callback.IsValid)
								callback.Run(a0, a1, a2, a3, a4);
						}
			
						invoke_stack.Pop();
					}
				}
			}
			
			internal class ToolkitEventHelper
			{
				private Func<IntPtr, bool> is_enabled_func = null;
				private Action<IntPtr, bool> set_enabled_func = null;
				private Func<IntPtr, IntPtr, IntPtr> connect_func = null;
				private Func<IntPtr, IntPtr, bool> disconnect_func = null;
				private Func<IntPtr, bool> empty_func = null;
				private IntPtr ptr = IntPtr.Zero;
				private IntPtr connections_id = IntPtr.Zero;
				private IntPtr delegate_ptr = IntPtr.Zero;
				private GCHandle delegate_handle;
			
				public ToolkitEventHelper(
					IntPtr ptr,
					GCHandle delegate_handle,
					IntPtr delegate_ptr,
					Func<IntPtr ,bool> is_enabled_func,
					Action<IntPtr, bool> set_enabled_func,
					Func<IntPtr, IntPtr, IntPtr> connect_func,
					Func<IntPtr, IntPtr, bool> disconnect_func,
					Func<IntPtr, bool> empty_func)
				{
					this.delegate_handle = delegate_handle;
					this.ptr = ptr;
					this.delegate_ptr = delegate_ptr;
					this.is_enabled_func = is_enabled_func;
					this.set_enabled_func = set_enabled_func;
					this.connect_func = connect_func;
					this.disconnect_func = disconnect_func;
					this.empty_func = empty_func;
				}
			
				public bool IsEnabled()
				{
					if (is_enabled_func == null)
						return true;
					return is_enabled_func(ptr);
				}
			
				public void SetEnabled(bool mode)
				{
					if (set_enabled_func == null)
						return;
					set_enabled_func(ptr, mode);
				}
			
				public bool Empty()
				{
					if (empty_func == null)
						return true;
					return empty_func(ptr);
				}
			
				public void Clear()
				{
					is_enabled_func = null;
					set_enabled_func = null;
					connect_func = null;
					disconnect_func = null;
					empty_func = null;
					connections_id = IntPtr.Zero;
					ptr = IntPtr.Zero;
					delegate_ptr = IntPtr.Zero;
					if (delegate_handle.IsAllocated)
						delegate_handle.Free();
				}
			
				public void Connect()
				{
					if (IsConnected || connect_func == null)
						return;
					connections_id = connect_func(ptr, delegate_ptr);
					if (connections_id == IntPtr.Zero)
						throw new EventCreateException("Can't connect to engine event");
				}
			
				public void Disconnect()
				{
					if (!IsConnected || disconnect_func == null)
						return;
					if (!disconnect_func(ptr, connections_id))
						throw new EventDisconnectException("Can't disconnect from engine event");
					connections_id = IntPtr.Zero;
				}
			
				public bool IsConnected { get { return connections_id != IntPtr.Zero; } }
			}
			
			internal class ToolkitEvent : EventInvoker
			{
				private ToolkitEventHelper helper = null;
				public bool IsInit { get { return helper != null; } }
				public void Init(ToolkitEventHelper helper) { this.helper = helper; }
			
				internal override bool remove(int hash)
				{
					if (helper == null)
						return base.remove(hash);
			
					bool result = base.remove(hash);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			
				protected override EventConnection Add(CallbackBase callback)
				{
					if (helper == null)
						return base.Add(callback);
					if (base.isEmpty())
						helper.Connect();
					return base.Add(callback);
				}
			
				protected override bool isEmpty()
				{
					if (helper == null)
						return base.isEmpty();
					return base.isEmpty() || helper.Empty();
				}
			
				protected override bool isEnabled()
				{
					if (helper == null)
						return base.isEnabled();
					return helper.IsEnabled();
				}
			
				protected override void setEnabled(bool mode)
				{
					base.setEnabled(mode);
					helper?.SetEnabled(mode);
				}
			
				public override void Dispose()
				{
					if (helper != null)
					{
						helper.Clear();
						helper = null;
					}
					base.Dispose();
					GC.SuppressFinalize(this);
				}
			
				public override bool Disconnect(Delegate callback)
				{
					if (helper == null)
						return base.Disconnect(callback);
					bool result = base.Disconnect(callback);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			}
			
			internal class ToolkitEvent<A0> : EventInvoker<A0>
			{
				private ToolkitEventHelper helper = null;
				public bool IsInit { get { return helper != null; } }
				public void Init(ToolkitEventHelper helper) { this.helper = helper; }
			
				internal override bool remove(int hash)
				{
					if (helper == null)
						return base.remove(hash);
			
					bool result = base.remove(hash);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			
				protected override EventConnection Add(CallbackBase callback)
				{
					if (helper == null)
						return base.Add(callback);
					if (base.isEmpty())
						helper.Connect();
					return base.Add(callback);
				}
			
				protected override bool isEmpty()
				{
					if (helper == null)
						return base.isEmpty();
					return base.isEmpty() || helper.Empty();
				}
			
				protected override bool isEnabled()
				{
					if (helper == null)
						return base.isEnabled();
					return helper.IsEnabled();
				}
			
				protected override void setEnabled(bool mode)
				{
					base.setEnabled(mode);
					helper?.SetEnabled(mode);
				}
			
				public override void Dispose()
				{
					if (helper != null)
					{
						helper.Clear();
						helper = null;
					}
					base.Dispose();
					GC.SuppressFinalize(this);
				}
			
				public override bool Disconnect(Delegate callback)
				{
					if (helper == null)
						return base.Disconnect(callback);
					bool result = base.Disconnect(callback);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			}
			
			internal class ToolkitEvent<A0, A1> : EventInvoker<A0, A1>
			{
				private ToolkitEventHelper helper = null;
				public bool IsInit { get { return helper != null; } }
				public void Init(ToolkitEventHelper helper) { this.helper = helper; }
			
				internal override bool remove(int hash)
				{
					if (helper == null)
						return base.remove(hash);
			
					bool result = base.remove(hash);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			
				protected override EventConnection Add(CallbackBase callback)
				{
					if (helper == null)
						return base.Add(callback);
					if (base.isEmpty())
						helper.Connect();
					return base.Add(callback);
				}
			
				protected override bool isEmpty()
				{
					if (helper == null)
						return base.isEmpty();
					return base.isEmpty() || helper.Empty();
				}
			
				protected override bool isEnabled()
				{
					if (helper == null)
						return base.isEnabled();
					return helper.IsEnabled();
				}
			
				protected override void setEnabled(bool mode)
				{
					base.setEnabled(mode);
					helper?.SetEnabled(mode);
				}
			
				public override void Dispose()
				{
					if (helper != null)
					{
						helper.Clear();
						helper = null;
					}
					base.Dispose();
					GC.SuppressFinalize(this);
				}
			
				public override bool Disconnect(Delegate callback)
				{
					if (helper == null)
						return base.Disconnect(callback);
					bool result = base.Disconnect(callback);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			}
			
			internal class ToolkitEvent<A0, A1, A2> : EventInvoker<A0, A1, A2>
			{
				private ToolkitEventHelper helper = null;
				public bool IsInit { get { return helper != null; } }
				public void Init(ToolkitEventHelper helper) { this.helper = helper; }
			
				internal override bool remove(int hash)
				{
					if (helper == null)
						return base.remove(hash);
			
					bool result = base.remove(hash);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			
				protected override EventConnection Add(CallbackBase callback)
				{
					if (helper == null)
						return base.Add(callback);
					if (base.isEmpty())
						helper.Connect();
					return base.Add(callback);
				}
			
				protected override bool isEmpty()
				{
					if (helper == null)
						return base.isEmpty();
					return base.isEmpty() || helper.Empty();
				}
			
				protected override bool isEnabled()
				{
					if (helper == null)
						return base.isEnabled();
					return helper.IsEnabled();
				}
			
				protected override void setEnabled(bool mode)
				{
					base.setEnabled(mode);
					helper?.SetEnabled(mode);
				}
			
				public override void Dispose()
				{
					if (helper != null)
					{
						helper.Clear();
						helper = null;
					}
					base.Dispose();
					GC.SuppressFinalize(this);
				}
			
				public override bool Disconnect(Delegate callback)
				{
					if (helper == null)
						return base.Disconnect(callback);
					bool result = base.Disconnect(callback);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			}
			
			internal class ToolkitEvent<A0, A1, A2, A3> : EventInvoker<A0, A1, A2, A3>
			{
				private ToolkitEventHelper helper = null;
				public bool IsInit { get { return helper != null; } }
				public void Init(ToolkitEventHelper helper) { this.helper = helper; }
			
				internal override bool remove(int hash)
				{
					if (helper == null)
						return base.remove(hash);
			
					bool result = base.remove(hash);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			
				protected override EventConnection Add(CallbackBase callback)
				{
					if (helper == null)
						return base.Add(callback);
					if (base.isEmpty())
						helper.Connect();
					return base.Add(callback);
				}
			
				protected override bool isEmpty()
				{
					if (helper == null)
						return base.isEmpty();
					return base.isEmpty() || helper.Empty();
				}
			
				protected override bool isEnabled()
				{
					if (helper == null)
						return base.isEnabled();
					return helper.IsEnabled();
				}
			
				protected override void setEnabled(bool mode)
				{
					base.setEnabled(mode);
					helper?.SetEnabled(mode);
				}
			
				public override void Dispose()
				{
					if (helper != null)
					{
						helper.Clear();
						helper = null;
					}
					base.Dispose();
					GC.SuppressFinalize(this);
				}
			
				public override bool Disconnect(Delegate callback)
				{
					if (helper == null)
						return base.Disconnect(callback);
					bool result = base.Disconnect(callback);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			}
			
			internal class ToolkitEvent<A0, A1, A2, A3, A4> : EventInvoker<A0, A1, A2, A3, A4>
			{
				private ToolkitEventHelper helper = null;
				public bool IsInit { get { return helper != null; } }
				public void Init(ToolkitEventHelper helper) { this.helper = helper; }
			
				internal override bool remove(int hash)
				{
					if (helper == null)
						return base.remove(hash);
			
					bool result = base.remove(hash);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			
				protected override EventConnection Add(CallbackBase callback)
				{
					if (helper == null)
						return base.Add(callback);
					if (base.isEmpty())
						helper.Connect();
					return base.Add(callback);
				}
			
				protected override bool isEmpty()
				{
					if (helper == null)
						return base.isEmpty();
					return base.isEmpty() || helper.Empty();
				}
			
				protected override bool isEnabled()
				{
					if (helper == null)
						return base.isEnabled();
					return helper.IsEnabled();
				}
			
				protected override void setEnabled(bool mode)
				{
					base.setEnabled(mode);
					helper?.SetEnabled(mode);
				}
			
				public override void Dispose()
				{
					if (helper != null)
					{
						helper.Clear();
						helper = null;
					}
					base.Dispose();
					GC.SuppressFinalize(this);
				}
			
				public override bool Disconnect(Delegate callback)
				{
					if (helper == null)
						return base.Disconnect(callback);
					bool result = base.Disconnect(callback);
					if (base.isEmpty())
						helper.Disconnect();
					return result;
				}
			}
			
			internal static class ToolkitData
			{
				private class ObjectData
				{
					private GCHandle handle;
					private Dictionary<int, object> data = new Dictionary<int, object>();
			
					private void OnComponentDestroy(IntPtr ptr)
					{
						RemoveData(ptr);
			
						foreach (KeyValuePair<int, object> p in data)
						{
							(p.Value as IDisposable).Dispose();
						}
			
						data.Clear();
						handle.Free();
					}
			
					public bool Init(IntPtr ptr, Action<IntPtr, IntPtr> subscribe_to_destroy_func)
					{
						ComponentDestroyDelegate d = OnComponentDestroy;
						handle = GCHandle.Alloc(d);
						subscribe_to_destroy_func(ptr, Marshal.GetFunctionPointerForDelegate(d));
						return true;
					}
			
					public T Get<T>(int id) where T : IDisposable, new()
					{
						if (data.TryGetValue(id, out object object_data))
							return (T)object_data;
						T result = new T();
						data.Add(id, result);
						return result;
					}
				}
			
				private static object lock_object = new object();
				private static readonly Dictionary<IntPtr, ObjectData> data = new Dictionary<IntPtr, ObjectData>();
			
				private static void RemoveData(IntPtr ptr)
				{
					lock (lock_object)
					{
						data.Remove(ptr);
					}
				}
			
				public static T GetData<T>(IntPtr id, int data_id, Action<IntPtr, IntPtr> destroy_func) where T : class, IDisposable, new()
				{
					lock (lock_object)
					{
						if (id == IntPtr.Zero)
							return null;
			
						ObjectData object_data = null;
			
						if (data.TryGetValue(id, out object_data))
							return object_data.Get<T>(data_id);
			
						object_data = new ObjectData();
						if (!object_data.Init(id, destroy_func))
							return null;
			
						data.Add(id, object_data);
						return object_data.Get<T>(data_id);
					}
				}
			}
			
			internal delegate void ComponentDestroyDelegate(IntPtr ptr);

			private static readonly Dictionary<string, Func<IntPtr, object>> _typeConstructors = new()
			{
				{ "Element", ptr => new Unigine.Toolkit.UI.Element(ptr) },
				{ "ElementWidget", ptr => new Unigine.Toolkit.UI.ElementWidget(ptr) },
				{ "ElementFocusable", ptr => new Unigine.Toolkit.UI.ElementFocusable(ptr) },
				{ "Canvas", ptr => new Unigine.Toolkit.UI.Canvas(ptr) },
				{ "Button", ptr => new Unigine.Toolkit.UI.Button(ptr) },
				{ "CheckBox", ptr => new Unigine.Toolkit.UI.CheckBox(ptr) },
				{ "ClipMask", ptr => new Unigine.Toolkit.UI.ClipMask(ptr) },
				{ "DrawSurface", ptr => new Unigine.Toolkit.UI.DrawSurface(ptr) },
				{ "EditLine", ptr => new Unigine.Toolkit.UI.EditLine(ptr) },
				{ "Label", ptr => new Unigine.Toolkit.UI.Label(ptr) },
				{ "ProgressBar", ptr => new Unigine.Toolkit.UI.ProgressBar(ptr) },
				{ "Scroll", ptr => new Unigine.Toolkit.UI.Scroll(ptr) },
				{ "ScrollBox", ptr => new Unigine.Toolkit.UI.ScrollBox(ptr) },
				{ "Slider", ptr => new Unigine.Toolkit.UI.Slider(ptr) },
				{ "Sprite", ptr => new Unigine.Toolkit.UI.Sprite(ptr) },
				{ "SpriteShader", ptr => new Unigine.Toolkit.UI.SpriteShader(ptr) },
				{ "Table", ptr => new Unigine.Toolkit.UI.Table(ptr) },
				{ "Window", ptr => new Unigine.Toolkit.UI.Window(ptr) },
				{ "ButtonShowElement", ptr => new Unigine.Toolkit.UI.ButtonShowElement(ptr) },
				{ "RadioButtonGroup", ptr => new Unigine.Toolkit.UI.RadioButtonGroup(ptr) },
				{ "ToggledButton", ptr => new Unigine.Toolkit.UI.ToggledButton(ptr) },
				{ "LoadLocalization", ptr => new Unigine.Toolkit.UI.LoadLocalization(ptr) },
			};

			public static T GetDerivedClass<T>(IntPtr ptr, string class_name) where T : class
			{
			    if (_typeConstructors.TryGetValue(class_name, out var ctor))
			        return (T)ctor(ptr);
			    return null;
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Element_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_ElementWidget_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_ElementFocusable_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Canvas_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Button_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_CheckBox_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_ClipMask_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_DrawSurface_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_EditLine_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Label_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_ProgressBar_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Scroll_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_ScrollBox_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Slider_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Sprite_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_SpriteShader_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Table_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_Window_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_ButtonShowElement_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_RadioButtonGroup_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_ToggledButton_getClassName(IntPtr instance);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8ReturnMarshaler))] internal static extern string UI_LoadLocalization_getClassName(IntPtr instance);
		}

		public static class CppComponentSystem
		{
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Element(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_ElementWidget(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_ElementFocusable(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Canvas(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Button(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_CheckBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_ClipMask(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_DrawSurface(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_EditLine(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Label(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_ProgressBar(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Scroll(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_ScrollBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Slider(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Sprite(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_SpriteShader(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Table(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_Window(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_ButtonShowElement(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_RadioButtonGroup(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_ToggledButton(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr AddComponent_UI_LoadLocalization(IntPtr self);
			private static readonly Dictionary<Type, Func<Node, object>> addComponentConstructors = new()
			{
				{ typeof(UI.Element), node => { IntPtr p = AddComponent_UI_Element(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; } },
				{ typeof(UI.ElementWidget), node => { IntPtr p = AddComponent_UI_ElementWidget(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementWidget>(p, Wrapper.UI_ElementWidget_getClassName(p)); else return null; } },
				{ typeof(UI.ElementFocusable), node => { IntPtr p = AddComponent_UI_ElementFocusable(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementFocusable>(p, Wrapper.UI_ElementFocusable_getClassName(p)); else return null; } },
				{ typeof(UI.Canvas), node => { IntPtr p = AddComponent_UI_Canvas(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Canvas>(p, Wrapper.UI_Canvas_getClassName(p)); else return null; } },
				{ typeof(UI.Button), node => { IntPtr p = AddComponent_UI_Button(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Button>(p, Wrapper.UI_Button_getClassName(p)); else return null; } },
				{ typeof(UI.CheckBox), node => { IntPtr p = AddComponent_UI_CheckBox(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.CheckBox>(p, Wrapper.UI_CheckBox_getClassName(p)); else return null; } },
				{ typeof(UI.ClipMask), node => { IntPtr p = AddComponent_UI_ClipMask(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ClipMask>(p, Wrapper.UI_ClipMask_getClassName(p)); else return null; } },
				{ typeof(UI.DrawSurface), node => { IntPtr p = AddComponent_UI_DrawSurface(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.DrawSurface>(p, Wrapper.UI_DrawSurface_getClassName(p)); else return null; } },
				{ typeof(UI.EditLine), node => { IntPtr p = AddComponent_UI_EditLine(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.EditLine>(p, Wrapper.UI_EditLine_getClassName(p)); else return null; } },
				{ typeof(UI.Label), node => { IntPtr p = AddComponent_UI_Label(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Label>(p, Wrapper.UI_Label_getClassName(p)); else return null; } },
				{ typeof(UI.ProgressBar), node => { IntPtr p = AddComponent_UI_ProgressBar(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ProgressBar>(p, Wrapper.UI_ProgressBar_getClassName(p)); else return null; } },
				{ typeof(UI.Scroll), node => { IntPtr p = AddComponent_UI_Scroll(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Scroll>(p, Wrapper.UI_Scroll_getClassName(p)); else return null; } },
				{ typeof(UI.ScrollBox), node => { IntPtr p = AddComponent_UI_ScrollBox(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ScrollBox>(p, Wrapper.UI_ScrollBox_getClassName(p)); else return null; } },
				{ typeof(UI.Slider), node => { IntPtr p = AddComponent_UI_Slider(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Slider>(p, Wrapper.UI_Slider_getClassName(p)); else return null; } },
				{ typeof(UI.Sprite), node => { IntPtr p = AddComponent_UI_Sprite(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Sprite>(p, Wrapper.UI_Sprite_getClassName(p)); else return null; } },
				{ typeof(UI.SpriteShader), node => { IntPtr p = AddComponent_UI_SpriteShader(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.SpriteShader>(p, Wrapper.UI_SpriteShader_getClassName(p)); else return null; } },
				{ typeof(UI.Table), node => { IntPtr p = AddComponent_UI_Table(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Table>(p, Wrapper.UI_Table_getClassName(p)); else return null; } },
				{ typeof(UI.Window), node => { IntPtr p = AddComponent_UI_Window(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Window>(p, Wrapper.UI_Window_getClassName(p)); else return null; } },
				{ typeof(UI.ButtonShowElement), node => { IntPtr p = AddComponent_UI_ButtonShowElement(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ButtonShowElement>(p, Wrapper.UI_ButtonShowElement_getClassName(p)); else return null; } },
				{ typeof(UI.RadioButtonGroup), node => { IntPtr p = AddComponent_UI_RadioButtonGroup(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.RadioButtonGroup>(p, Wrapper.UI_RadioButtonGroup_getClassName(p)); else return null; } },
				{ typeof(UI.ToggledButton), node => { IntPtr p = AddComponent_UI_ToggledButton(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ToggledButton>(p, Wrapper.UI_ToggledButton_getClassName(p)); else return null; } },
				{ typeof(UI.LoadLocalization), node => { IntPtr p = AddComponent_UI_LoadLocalization(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.LoadLocalization>(p, Wrapper.UI_LoadLocalization_getClassName(p)); else return null; } },
			};
			public static T AddComponent<T>(Node node) where T : class
			{
				if (addComponentConstructors.TryGetValue(typeof(T), out var ctor))
					return (T)ctor(node);
				throw new NotSupportedException($"Type {typeof(T)} not supported.");
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Element(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_ElementWidget(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_ElementFocusable(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Canvas(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Button(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_CheckBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_ClipMask(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_DrawSurface(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_EditLine(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Label(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_ProgressBar(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Scroll(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_ScrollBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Slider(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Sprite(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_SpriteShader(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Table(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_Window(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_ButtonShowElement(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_RadioButtonGroup(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_ToggledButton(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponent_UI_LoadLocalization(IntPtr self);
			private static readonly Dictionary<Type, Func<Node, object>> getComponentConstructors = new()
			{
				{ typeof(UI.Element), node => { IntPtr p = GetComponent_UI_Element(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; } },
				{ typeof(UI.ElementWidget), node => { IntPtr p = GetComponent_UI_ElementWidget(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementWidget>(p, Wrapper.UI_ElementWidget_getClassName(p)); else return null; } },
				{ typeof(UI.ElementFocusable), node => { IntPtr p = GetComponent_UI_ElementFocusable(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementFocusable>(p, Wrapper.UI_ElementFocusable_getClassName(p)); else return null; } },
				{ typeof(UI.Canvas), node => { IntPtr p = GetComponent_UI_Canvas(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Canvas>(p, Wrapper.UI_Canvas_getClassName(p)); else return null; } },
				{ typeof(UI.Button), node => { IntPtr p = GetComponent_UI_Button(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Button>(p, Wrapper.UI_Button_getClassName(p)); else return null; } },
				{ typeof(UI.CheckBox), node => { IntPtr p = GetComponent_UI_CheckBox(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.CheckBox>(p, Wrapper.UI_CheckBox_getClassName(p)); else return null; } },
				{ typeof(UI.ClipMask), node => { IntPtr p = GetComponent_UI_ClipMask(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ClipMask>(p, Wrapper.UI_ClipMask_getClassName(p)); else return null; } },
				{ typeof(UI.DrawSurface), node => { IntPtr p = GetComponent_UI_DrawSurface(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.DrawSurface>(p, Wrapper.UI_DrawSurface_getClassName(p)); else return null; } },
				{ typeof(UI.EditLine), node => { IntPtr p = GetComponent_UI_EditLine(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.EditLine>(p, Wrapper.UI_EditLine_getClassName(p)); else return null; } },
				{ typeof(UI.Label), node => { IntPtr p = GetComponent_UI_Label(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Label>(p, Wrapper.UI_Label_getClassName(p)); else return null; } },
				{ typeof(UI.ProgressBar), node => { IntPtr p = GetComponent_UI_ProgressBar(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ProgressBar>(p, Wrapper.UI_ProgressBar_getClassName(p)); else return null; } },
				{ typeof(UI.Scroll), node => { IntPtr p = GetComponent_UI_Scroll(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Scroll>(p, Wrapper.UI_Scroll_getClassName(p)); else return null; } },
				{ typeof(UI.ScrollBox), node => { IntPtr p = GetComponent_UI_ScrollBox(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ScrollBox>(p, Wrapper.UI_ScrollBox_getClassName(p)); else return null; } },
				{ typeof(UI.Slider), node => { IntPtr p = GetComponent_UI_Slider(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Slider>(p, Wrapper.UI_Slider_getClassName(p)); else return null; } },
				{ typeof(UI.Sprite), node => { IntPtr p = GetComponent_UI_Sprite(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Sprite>(p, Wrapper.UI_Sprite_getClassName(p)); else return null; } },
				{ typeof(UI.SpriteShader), node => { IntPtr p = GetComponent_UI_SpriteShader(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.SpriteShader>(p, Wrapper.UI_SpriteShader_getClassName(p)); else return null; } },
				{ typeof(UI.Table), node => { IntPtr p = GetComponent_UI_Table(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Table>(p, Wrapper.UI_Table_getClassName(p)); else return null; } },
				{ typeof(UI.Window), node => { IntPtr p = GetComponent_UI_Window(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Window>(p, Wrapper.UI_Window_getClassName(p)); else return null; } },
				{ typeof(UI.ButtonShowElement), node => { IntPtr p = GetComponent_UI_ButtonShowElement(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ButtonShowElement>(p, Wrapper.UI_ButtonShowElement_getClassName(p)); else return null; } },
				{ typeof(UI.RadioButtonGroup), node => { IntPtr p = GetComponent_UI_RadioButtonGroup(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.RadioButtonGroup>(p, Wrapper.UI_RadioButtonGroup_getClassName(p)); else return null; } },
				{ typeof(UI.ToggledButton), node => { IntPtr p = GetComponent_UI_ToggledButton(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ToggledButton>(p, Wrapper.UI_ToggledButton_getClassName(p)); else return null; } },
				{ typeof(UI.LoadLocalization), node => { IntPtr p = GetComponent_UI_LoadLocalization(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.LoadLocalization>(p, Wrapper.UI_LoadLocalization_getClassName(p)); else return null; } },
			};
			public static T GetComponent<T>(Node node) where T : class
			{
				if (getComponentConstructors.TryGetValue(typeof(T), out var ctor))
					return (T)ctor(node);
				throw new NotSupportedException($"Type {typeof(T)} not supported.");
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Element(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_ElementWidget(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_ElementFocusable(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Canvas(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Button(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_CheckBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_ClipMask(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_DrawSurface(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_EditLine(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Label(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_ProgressBar(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Scroll(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_ScrollBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Slider(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Sprite(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_SpriteShader(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Table(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_Window(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_ButtonShowElement(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_RadioButtonGroup(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_ToggledButton(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInParent_UI_LoadLocalization(IntPtr self);
			private static readonly Dictionary<Type, Func<Node, object>> getComponentInParentConstructors = new()
			{
				{ typeof(UI.Element), node => { IntPtr p = GetComponentInParent_UI_Element(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; } },
				{ typeof(UI.ElementWidget), node => { IntPtr p = GetComponentInParent_UI_ElementWidget(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementWidget>(p, Wrapper.UI_ElementWidget_getClassName(p)); else return null; } },
				{ typeof(UI.ElementFocusable), node => { IntPtr p = GetComponentInParent_UI_ElementFocusable(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementFocusable>(p, Wrapper.UI_ElementFocusable_getClassName(p)); else return null; } },
				{ typeof(UI.Canvas), node => { IntPtr p = GetComponentInParent_UI_Canvas(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Canvas>(p, Wrapper.UI_Canvas_getClassName(p)); else return null; } },
				{ typeof(UI.Button), node => { IntPtr p = GetComponentInParent_UI_Button(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Button>(p, Wrapper.UI_Button_getClassName(p)); else return null; } },
				{ typeof(UI.CheckBox), node => { IntPtr p = GetComponentInParent_UI_CheckBox(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.CheckBox>(p, Wrapper.UI_CheckBox_getClassName(p)); else return null; } },
				{ typeof(UI.ClipMask), node => { IntPtr p = GetComponentInParent_UI_ClipMask(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ClipMask>(p, Wrapper.UI_ClipMask_getClassName(p)); else return null; } },
				{ typeof(UI.DrawSurface), node => { IntPtr p = GetComponentInParent_UI_DrawSurface(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.DrawSurface>(p, Wrapper.UI_DrawSurface_getClassName(p)); else return null; } },
				{ typeof(UI.EditLine), node => { IntPtr p = GetComponentInParent_UI_EditLine(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.EditLine>(p, Wrapper.UI_EditLine_getClassName(p)); else return null; } },
				{ typeof(UI.Label), node => { IntPtr p = GetComponentInParent_UI_Label(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Label>(p, Wrapper.UI_Label_getClassName(p)); else return null; } },
				{ typeof(UI.ProgressBar), node => { IntPtr p = GetComponentInParent_UI_ProgressBar(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ProgressBar>(p, Wrapper.UI_ProgressBar_getClassName(p)); else return null; } },
				{ typeof(UI.Scroll), node => { IntPtr p = GetComponentInParent_UI_Scroll(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Scroll>(p, Wrapper.UI_Scroll_getClassName(p)); else return null; } },
				{ typeof(UI.ScrollBox), node => { IntPtr p = GetComponentInParent_UI_ScrollBox(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ScrollBox>(p, Wrapper.UI_ScrollBox_getClassName(p)); else return null; } },
				{ typeof(UI.Slider), node => { IntPtr p = GetComponentInParent_UI_Slider(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Slider>(p, Wrapper.UI_Slider_getClassName(p)); else return null; } },
				{ typeof(UI.Sprite), node => { IntPtr p = GetComponentInParent_UI_Sprite(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Sprite>(p, Wrapper.UI_Sprite_getClassName(p)); else return null; } },
				{ typeof(UI.SpriteShader), node => { IntPtr p = GetComponentInParent_UI_SpriteShader(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.SpriteShader>(p, Wrapper.UI_SpriteShader_getClassName(p)); else return null; } },
				{ typeof(UI.Table), node => { IntPtr p = GetComponentInParent_UI_Table(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Table>(p, Wrapper.UI_Table_getClassName(p)); else return null; } },
				{ typeof(UI.Window), node => { IntPtr p = GetComponentInParent_UI_Window(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Window>(p, Wrapper.UI_Window_getClassName(p)); else return null; } },
				{ typeof(UI.ButtonShowElement), node => { IntPtr p = GetComponentInParent_UI_ButtonShowElement(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ButtonShowElement>(p, Wrapper.UI_ButtonShowElement_getClassName(p)); else return null; } },
				{ typeof(UI.RadioButtonGroup), node => { IntPtr p = GetComponentInParent_UI_RadioButtonGroup(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.RadioButtonGroup>(p, Wrapper.UI_RadioButtonGroup_getClassName(p)); else return null; } },
				{ typeof(UI.ToggledButton), node => { IntPtr p = GetComponentInParent_UI_ToggledButton(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ToggledButton>(p, Wrapper.UI_ToggledButton_getClassName(p)); else return null; } },
				{ typeof(UI.LoadLocalization), node => { IntPtr p = GetComponentInParent_UI_LoadLocalization(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.LoadLocalization>(p, Wrapper.UI_LoadLocalization_getClassName(p)); else return null; } },
			};
			public static T GetComponentInParent<T>(Node node) where T : class
			{
				if (getComponentInParentConstructors.TryGetValue(typeof(T), out var ctor))
					return (T)ctor(node);
				throw new NotSupportedException($"Type {typeof(T)} not supported.");
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Element(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_ElementWidget(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_ElementFocusable(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Canvas(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Button(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_CheckBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_ClipMask(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_DrawSurface(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_EditLine(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Label(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_ProgressBar(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Scroll(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_ScrollBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Slider(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Sprite(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_SpriteShader(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Table(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_Window(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_ButtonShowElement(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_RadioButtonGroup(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_ToggledButton(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInChildren_UI_LoadLocalization(IntPtr self);
			private static readonly Dictionary<Type, Func<Node, object>> getComponentInChildrenConstructors = new()
			{
				{ typeof(UI.Element), node => { IntPtr p = GetComponentInChildren_UI_Element(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; } },
				{ typeof(UI.ElementWidget), node => { IntPtr p = GetComponentInChildren_UI_ElementWidget(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementWidget>(p, Wrapper.UI_ElementWidget_getClassName(p)); else return null; } },
				{ typeof(UI.ElementFocusable), node => { IntPtr p = GetComponentInChildren_UI_ElementFocusable(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementFocusable>(p, Wrapper.UI_ElementFocusable_getClassName(p)); else return null; } },
				{ typeof(UI.Canvas), node => { IntPtr p = GetComponentInChildren_UI_Canvas(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Canvas>(p, Wrapper.UI_Canvas_getClassName(p)); else return null; } },
				{ typeof(UI.Button), node => { IntPtr p = GetComponentInChildren_UI_Button(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Button>(p, Wrapper.UI_Button_getClassName(p)); else return null; } },
				{ typeof(UI.CheckBox), node => { IntPtr p = GetComponentInChildren_UI_CheckBox(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.CheckBox>(p, Wrapper.UI_CheckBox_getClassName(p)); else return null; } },
				{ typeof(UI.ClipMask), node => { IntPtr p = GetComponentInChildren_UI_ClipMask(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ClipMask>(p, Wrapper.UI_ClipMask_getClassName(p)); else return null; } },
				{ typeof(UI.DrawSurface), node => { IntPtr p = GetComponentInChildren_UI_DrawSurface(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.DrawSurface>(p, Wrapper.UI_DrawSurface_getClassName(p)); else return null; } },
				{ typeof(UI.EditLine), node => { IntPtr p = GetComponentInChildren_UI_EditLine(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.EditLine>(p, Wrapper.UI_EditLine_getClassName(p)); else return null; } },
				{ typeof(UI.Label), node => { IntPtr p = GetComponentInChildren_UI_Label(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Label>(p, Wrapper.UI_Label_getClassName(p)); else return null; } },
				{ typeof(UI.ProgressBar), node => { IntPtr p = GetComponentInChildren_UI_ProgressBar(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ProgressBar>(p, Wrapper.UI_ProgressBar_getClassName(p)); else return null; } },
				{ typeof(UI.Scroll), node => { IntPtr p = GetComponentInChildren_UI_Scroll(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Scroll>(p, Wrapper.UI_Scroll_getClassName(p)); else return null; } },
				{ typeof(UI.ScrollBox), node => { IntPtr p = GetComponentInChildren_UI_ScrollBox(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ScrollBox>(p, Wrapper.UI_ScrollBox_getClassName(p)); else return null; } },
				{ typeof(UI.Slider), node => { IntPtr p = GetComponentInChildren_UI_Slider(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Slider>(p, Wrapper.UI_Slider_getClassName(p)); else return null; } },
				{ typeof(UI.Sprite), node => { IntPtr p = GetComponentInChildren_UI_Sprite(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Sprite>(p, Wrapper.UI_Sprite_getClassName(p)); else return null; } },
				{ typeof(UI.SpriteShader), node => { IntPtr p = GetComponentInChildren_UI_SpriteShader(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.SpriteShader>(p, Wrapper.UI_SpriteShader_getClassName(p)); else return null; } },
				{ typeof(UI.Table), node => { IntPtr p = GetComponentInChildren_UI_Table(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Table>(p, Wrapper.UI_Table_getClassName(p)); else return null; } },
				{ typeof(UI.Window), node => { IntPtr p = GetComponentInChildren_UI_Window(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Window>(p, Wrapper.UI_Window_getClassName(p)); else return null; } },
				{ typeof(UI.ButtonShowElement), node => { IntPtr p = GetComponentInChildren_UI_ButtonShowElement(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ButtonShowElement>(p, Wrapper.UI_ButtonShowElement_getClassName(p)); else return null; } },
				{ typeof(UI.RadioButtonGroup), node => { IntPtr p = GetComponentInChildren_UI_RadioButtonGroup(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.RadioButtonGroup>(p, Wrapper.UI_RadioButtonGroup_getClassName(p)); else return null; } },
				{ typeof(UI.ToggledButton), node => { IntPtr p = GetComponentInChildren_UI_ToggledButton(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ToggledButton>(p, Wrapper.UI_ToggledButton_getClassName(p)); else return null; } },
				{ typeof(UI.LoadLocalization), node => { IntPtr p = GetComponentInChildren_UI_LoadLocalization(node.GetPtr()); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.LoadLocalization>(p, Wrapper.UI_LoadLocalization_getClassName(p)); else return null; } },
			};
			public static T GetComponentInChildren<T>(Node node) where T : class
			{
				if (getComponentInChildrenConstructors.TryGetValue(typeof(T), out var ctor))
					return (T)ctor(node);
				throw new NotSupportedException($"Type {typeof(T)} not supported.");
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Element();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_ElementWidget();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_ElementFocusable();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Canvas();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Button();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_CheckBox();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_ClipMask();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_DrawSurface();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_EditLine();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Label();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_ProgressBar();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Scroll();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_ScrollBox();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Slider();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Sprite();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_SpriteShader();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Table();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_Window();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_ButtonShowElement();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_RadioButtonGroup();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_ToggledButton();
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr GetComponentInWorld_UI_LoadLocalization();
			private static readonly Dictionary<Type, Func<object>> getComponentInWorldConstructors = new()
			{
				{ typeof(UI.Element), () => { IntPtr p = GetComponentInWorld_UI_Element(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; } },
				{ typeof(UI.ElementWidget), () => { IntPtr p = GetComponentInWorld_UI_ElementWidget(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementWidget>(p, Wrapper.UI_ElementWidget_getClassName(p)); else return null; } },
				{ typeof(UI.ElementFocusable), () => { IntPtr p = GetComponentInWorld_UI_ElementFocusable(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementFocusable>(p, Wrapper.UI_ElementFocusable_getClassName(p)); else return null; } },
				{ typeof(UI.Canvas), () => { IntPtr p = GetComponentInWorld_UI_Canvas(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Canvas>(p, Wrapper.UI_Canvas_getClassName(p)); else return null; } },
				{ typeof(UI.Button), () => { IntPtr p = GetComponentInWorld_UI_Button(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Button>(p, Wrapper.UI_Button_getClassName(p)); else return null; } },
				{ typeof(UI.CheckBox), () => { IntPtr p = GetComponentInWorld_UI_CheckBox(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.CheckBox>(p, Wrapper.UI_CheckBox_getClassName(p)); else return null; } },
				{ typeof(UI.ClipMask), () => { IntPtr p = GetComponentInWorld_UI_ClipMask(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ClipMask>(p, Wrapper.UI_ClipMask_getClassName(p)); else return null; } },
				{ typeof(UI.DrawSurface), () => { IntPtr p = GetComponentInWorld_UI_DrawSurface(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.DrawSurface>(p, Wrapper.UI_DrawSurface_getClassName(p)); else return null; } },
				{ typeof(UI.EditLine), () => { IntPtr p = GetComponentInWorld_UI_EditLine(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.EditLine>(p, Wrapper.UI_EditLine_getClassName(p)); else return null; } },
				{ typeof(UI.Label), () => { IntPtr p = GetComponentInWorld_UI_Label(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Label>(p, Wrapper.UI_Label_getClassName(p)); else return null; } },
				{ typeof(UI.ProgressBar), () => { IntPtr p = GetComponentInWorld_UI_ProgressBar(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ProgressBar>(p, Wrapper.UI_ProgressBar_getClassName(p)); else return null; } },
				{ typeof(UI.Scroll), () => { IntPtr p = GetComponentInWorld_UI_Scroll(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Scroll>(p, Wrapper.UI_Scroll_getClassName(p)); else return null; } },
				{ typeof(UI.ScrollBox), () => { IntPtr p = GetComponentInWorld_UI_ScrollBox(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ScrollBox>(p, Wrapper.UI_ScrollBox_getClassName(p)); else return null; } },
				{ typeof(UI.Slider), () => { IntPtr p = GetComponentInWorld_UI_Slider(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Slider>(p, Wrapper.UI_Slider_getClassName(p)); else return null; } },
				{ typeof(UI.Sprite), () => { IntPtr p = GetComponentInWorld_UI_Sprite(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Sprite>(p, Wrapper.UI_Sprite_getClassName(p)); else return null; } },
				{ typeof(UI.SpriteShader), () => { IntPtr p = GetComponentInWorld_UI_SpriteShader(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.SpriteShader>(p, Wrapper.UI_SpriteShader_getClassName(p)); else return null; } },
				{ typeof(UI.Table), () => { IntPtr p = GetComponentInWorld_UI_Table(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Table>(p, Wrapper.UI_Table_getClassName(p)); else return null; } },
				{ typeof(UI.Window), () => { IntPtr p = GetComponentInWorld_UI_Window(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Window>(p, Wrapper.UI_Window_getClassName(p)); else return null; } },
				{ typeof(UI.ButtonShowElement), () => { IntPtr p = GetComponentInWorld_UI_ButtonShowElement(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ButtonShowElement>(p, Wrapper.UI_ButtonShowElement_getClassName(p)); else return null; } },
				{ typeof(UI.RadioButtonGroup), () => { IntPtr p = GetComponentInWorld_UI_RadioButtonGroup(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.RadioButtonGroup>(p, Wrapper.UI_RadioButtonGroup_getClassName(p)); else return null; } },
				{ typeof(UI.ToggledButton), () => { IntPtr p = GetComponentInWorld_UI_ToggledButton(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ToggledButton>(p, Wrapper.UI_ToggledButton_getClassName(p)); else return null; } },
				{ typeof(UI.LoadLocalization), () => { IntPtr p = GetComponentInWorld_UI_LoadLocalization(); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.LoadLocalization>(p, Wrapper.UI_LoadLocalization_getClassName(p)); else return null; } },
			};
			public static T GetComponentInWorld<T>() where T : class
			{
				if (getComponentInWorldConstructors.TryGetValue(typeof(T), out var ctor))
					return (T)ctor();
				throw new NotSupportedException($"Type {typeof(T)} not supported.");
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Element(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_ElementWidget(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_ElementFocusable(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Canvas(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Button(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_CheckBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_ClipMask(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_DrawSurface(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_EditLine(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Label(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_ProgressBar(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Scroll(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_ScrollBox(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Slider(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Sprite(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_SpriteShader(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Table(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_Window(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_ButtonShowElement(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_RadioButtonGroup(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_ToggledButton(IntPtr self);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void RemoveComponent_UI_LoadLocalization(IntPtr self);
			private static readonly Dictionary<Type, Action<Node>> removeComponentFunc = new()
			{
				{ typeof(UI.Element), node => RemoveComponent_UI_Element(node.GetPtr()) },
				{ typeof(UI.ElementWidget), node => RemoveComponent_UI_ElementWidget(node.GetPtr()) },
				{ typeof(UI.ElementFocusable), node => RemoveComponent_UI_ElementFocusable(node.GetPtr()) },
				{ typeof(UI.Canvas), node => RemoveComponent_UI_Canvas(node.GetPtr()) },
				{ typeof(UI.Button), node => RemoveComponent_UI_Button(node.GetPtr()) },
				{ typeof(UI.CheckBox), node => RemoveComponent_UI_CheckBox(node.GetPtr()) },
				{ typeof(UI.ClipMask), node => RemoveComponent_UI_ClipMask(node.GetPtr()) },
				{ typeof(UI.DrawSurface), node => RemoveComponent_UI_DrawSurface(node.GetPtr()) },
				{ typeof(UI.EditLine), node => RemoveComponent_UI_EditLine(node.GetPtr()) },
				{ typeof(UI.Label), node => RemoveComponent_UI_Label(node.GetPtr()) },
				{ typeof(UI.ProgressBar), node => RemoveComponent_UI_ProgressBar(node.GetPtr()) },
				{ typeof(UI.Scroll), node => RemoveComponent_UI_Scroll(node.GetPtr()) },
				{ typeof(UI.ScrollBox), node => RemoveComponent_UI_ScrollBox(node.GetPtr()) },
				{ typeof(UI.Slider), node => RemoveComponent_UI_Slider(node.GetPtr()) },
				{ typeof(UI.Sprite), node => RemoveComponent_UI_Sprite(node.GetPtr()) },
				{ typeof(UI.SpriteShader), node => RemoveComponent_UI_SpriteShader(node.GetPtr()) },
				{ typeof(UI.Table), node => RemoveComponent_UI_Table(node.GetPtr()) },
				{ typeof(UI.Window), node => RemoveComponent_UI_Window(node.GetPtr()) },
				{ typeof(UI.ButtonShowElement), node => RemoveComponent_UI_ButtonShowElement(node.GetPtr()) },
				{ typeof(UI.RadioButtonGroup), node => RemoveComponent_UI_RadioButtonGroup(node.GetPtr()) },
				{ typeof(UI.ToggledButton), node => RemoveComponent_UI_ToggledButton(node.GetPtr()) },
				{ typeof(UI.LoadLocalization), node => RemoveComponent_UI_LoadLocalization(node.GetPtr()) },
			};
			public static void RemoveComponent<T>(Node node) where T : class
			{
				if (removeComponentFunc.TryGetValue(typeof(T), out var func))
				{
					func(node);
					return;
				}
				throw new NotSupportedException($"Type {typeof(T)} not supported.");
			}
		}

		public static class RuntimeEditor {

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void _RuntimeEditor_setHotkeyEnabled(Unigine.Input.KEY hotkey);
			public static void SetHotkeyEnabled(Unigine.Input.KEY hotkey) => _RuntimeEditor_setHotkeyEnabled(hotkey);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern Unigine.Input.KEY _RuntimeEditor_getHotkeyEnabled();
			public static Unigine.Input.KEY GetHotkeyEnabled() { return _RuntimeEditor_getHotkeyEnabled(); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void _RuntimeEditor_setEnabled([MarshalAs(UnmanagedType.U1)] bool enable);
			public static void SetEnabled(bool enable) => _RuntimeEditor_setEnabled(enable);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool _RuntimeEditor_isEnabled();
			public static bool IsEnabled() { return _RuntimeEditor_isEnabled(); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool _RuntimeEditor_isMouseAvailable();
			public static bool IsMouseAvailable() { return _RuntimeEditor_isMouseAvailable(); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool _RuntimeEditor_isKeyboardAvailable();
			public static bool IsKeyboardAvailable() { return _RuntimeEditor_isKeyboardAvailable(); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void _RuntimeEditor_clearNodeSelection();
			public static void ClearNodeSelection() => _RuntimeEditor_clearNodeSelection();

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void _RuntimeEditor_selectNode([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.NodeMarshaler))] Node node);
			public static void SelectNode(Node node) => _RuntimeEditor_selectNode(node);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool _RuntimeEditor_isSelectedNode();
			public static bool IsSelectedNode() { return _RuntimeEditor_isSelectedNode(); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.NodeMarshaler))] private static extern Node _RuntimeEditor_getSelectedNode();
			public static Node GetSelectedNode() { return _RuntimeEditor_getSelectedNode(); }
		}
		public static class UIDesigner {

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void _UIDesigner_setHotkeyEnabled(Unigine.Input.KEY hotkey);
			public static void SetHotkeyEnabled(Unigine.Input.KEY hotkey) => _UIDesigner_setHotkeyEnabled(hotkey);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern Unigine.Input.KEY _UIDesigner_getHotkeyEnabled();
			public static Unigine.Input.KEY GetHotkeyEnabled() { return _UIDesigner_getHotkeyEnabled(); }
		}
		namespace UI {
		public class Element {
			protected IntPtr nativePtr;
			public Element(IntPtr ptr) => nativePtr = ptr;
			public IntPtr GetPtr() { return nativePtr; }

			public static bool operator ==(Element left, Element right)
			{
				if (ReferenceEquals(left, null))
				{
					if (ReferenceEquals(right, null))
						return true; // null == null - true
					return false; // only left side is null
				}
				return left.Equals(right);
			}
			public static bool operator !=(Element left, Element right) { return !(left == right); }
			public static implicit operator bool(Element obj) { return !ReferenceEquals(obj, null) && obj.nativePtr != 0; }
			public bool Equals(Element other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			public override bool Equals(object obj) { return this.Equals(obj as Element); }
			public override int GetHashCode() { return nativePtr.GetHashCode(); }
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Element_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_initializeElement(IntPtr instance);
			public void InitializeElement() => UI_Element_initializeElement(nativePtr);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_isElementInitialized(IntPtr instance);
			public bool IsElementInitialized() { return UI_Element_isElementInitialized(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setName(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string name);
			public void SetName(string name) => UI_Element_setName(nativePtr, name);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Element_getName(IntPtr instance);
			public string GetName() { return UI_Element_getName(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.NodeMarshaler))] private static extern Node UI_Element_getNode(IntPtr instance);
			public Node GetNode() { return UI_Element_getNode(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setParent(IntPtr instance, IntPtr element);
			public void SetParent(UI.Element element) => UI_Element_setParent(nativePtr, element.GetPtr());

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern IntPtr UI_Element_getParent(IntPtr instance);
			public UI.Element GetParent() { IntPtr p = UI_Element_getParent(nativePtr); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_addChild(IntPtr instance, IntPtr element);
			public void AddChild(UI.Element element) => UI_Element_addChild(nativePtr, element.GetPtr());

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_removeChild(IntPtr instance, IntPtr element);
			public void RemoveChild(UI.Element element) => UI_Element_removeChild(nativePtr, element.GetPtr());

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Element_getNumChildren(IntPtr instance);
			public int GetNumChildren() { return UI_Element_getNumChildren(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern IntPtr UI_Element_getChild(IntPtr instance, int num);
			public UI.Element GetChild(int num) { IntPtr p = UI_Element_getChild(nativePtr, num); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setChildIndex(IntPtr instance, IntPtr element, int index);
			public void SetChildIndex(UI.Element element, int index) => UI_Element_setChildIndex(nativePtr, element.GetPtr(), index);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Element_getChildIndex(IntPtr instance, IntPtr element);
			public int GetChildIndex(UI.Element element) { return UI_Element_getChildIndex(nativePtr, element.GetPtr()); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern IntPtr UI_Element_findChild(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string name, [MarshalAs(UnmanagedType.U1)] bool recursive);
			public UI.Element FindChild(string name, bool recursive = true) { IntPtr p = UI_Element_findChild(nativePtr, name, recursive); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setOrderOffset(IntPtr instance, int offset);
			public void SetOrderOffset(int offset) => UI_Element_setOrderOffset(nativePtr, offset);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Element_getOrderOffset(IntPtr instance);
			public int GetOrderOffset() { return UI_Element_getOrderOffset(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Element_getOrder(IntPtr instance);
			public int GetOrder() { return UI_Element_getOrder(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setWorldPosition(IntPtr instance, float left, float top, float right, float bottom);
			public void SetWorldPosition(float left, float top, float right, float bottom) => UI_Element_setWorldPosition(nativePtr, left, top, right, bottom);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setWorldPosition_2(IntPtr instance, in vec2 left_top_pos, in vec2 right_bottom_pos);
			public void SetWorldPosition(in vec2 left_top_pos, in vec2 right_bottom_pos) => UI_Element_setWorldPosition_2(nativePtr, left_top_pos, right_bottom_pos);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setWorldPosition_3(IntPtr instance, in vec4 pos);
			public void SetWorldPosition(in vec4 pos) => UI_Element_setWorldPosition_3(nativePtr, pos);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_getWorldPosition(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool round_position, out vec4 out_ret);
			public vec4 GetWorldPosition(bool round_position = true) { vec4 out_ret; UI_Element_getWorldPosition(nativePtr, round_position, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPositionLeftTop(IntPtr instance, in vec2 pos);
			public void SetPositionLeftTop(in vec2 pos) => UI_Element_setPositionLeftTop(nativePtr, pos);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPositionLeftTop_2(IntPtr instance, float x, float y);
			public void SetPositionLeftTop(float x, float y) => UI_Element_setPositionLeftTop_2(nativePtr, x, y);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_getPositionLeftTop(IntPtr instance, out vec2 out_ret);
			public vec2 GetPositionLeftTop() { vec2 out_ret; UI_Element_getPositionLeftTop(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setSize(IntPtr instance, float width, float height);
			public void SetSize(float width, float height) => UI_Element_setSize(nativePtr, width, height);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setSize_2(IntPtr instance, float size);
			public void SetSize(float size) => UI_Element_setSize_2(nativePtr, size);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setSize_3(IntPtr instance, in vec2 size);
			public void SetSize(in vec2 size) => UI_Element_setSize_3(nativePtr, size);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_getSize(IntPtr instance, out vec2 out_ret);
			public vec2 GetSize() { vec2 out_ret; UI_Element_getSize(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_getNormalizedBoundMin(IntPtr instance, out vec2 out_ret);
			public vec2 GetNormalizedBoundMin() { vec2 out_ret; UI_Element_getNormalizedBoundMin(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_getNormalizedBoundMax(IntPtr instance, out vec2 out_ret);
			public vec2 GetNormalizedBoundMax() { vec2 out_ret; UI_Element_getNormalizedBoundMax(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPivot(IntPtr instance, float x, float y);
			public void SetPivot(float x, float y) => UI_Element_setPivot(nativePtr, x, y);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPivotX(IntPtr instance, float x);
			public void SetPivotX(float x) => UI_Element_setPivotX(nativePtr, x);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPivotY(IntPtr instance, float y);
			public void SetPivotY(float y) => UI_Element_setPivotY(nativePtr, y);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPivot_2(IntPtr instance, in vec2 in_pivot);
			public void SetPivot(in vec2 in_pivot) => UI_Element_setPivot_2(nativePtr, in_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_getPivot(IntPtr instance, out vec2 out_ret);
			public vec2 GetPivot() { vec2 out_ret; UI_Element_getPivot(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getPivotX(IntPtr instance);
			public float GetPivotX() { return UI_Element_getPivotX(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getPivotY(IntPtr instance);
			public float GetPivotY() { return UI_Element_getPivotY(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchor(IntPtr instance, float x_min, float y_min, float x_max, float y_max);
			public void SetAnchor(float x_min, float y_min, float x_max, float y_max) => UI_Element_setAnchor(nativePtr, x_min, y_min, x_max, y_max);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchor_2(IntPtr instance, in vec4 in_anchor);
			public void SetAnchor(in vec4 in_anchor) => UI_Element_setAnchor_2(nativePtr, in_anchor);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_getAnchor(IntPtr instance, out vec4 out_ret);
			public vec4 GetAnchor() { vec4 out_ret; UI_Element_getAnchor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_isFixedWidth(IntPtr instance);
			public bool IsFixedWidth() { return UI_Element_isFixedWidth(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_isFixedHeight(IntPtr instance);
			public bool IsFixedHeight() { return UI_Element_isFixedHeight(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorLeftTop(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorLeftTop(bool change_pivot = true) => UI_Element_setAnchorLeftTop(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorLeftMiddle(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorLeftMiddle(bool change_pivot = true) => UI_Element_setAnchorLeftMiddle(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorLeftBottom(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorLeftBottom(bool change_pivot = true) => UI_Element_setAnchorLeftBottom(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorCenterTop(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorCenterTop(bool change_pivot = true) => UI_Element_setAnchorCenterTop(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorCenterMiddle(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorCenterMiddle(bool change_pivot = true) => UI_Element_setAnchorCenterMiddle(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorCenterBottom(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorCenterBottom(bool change_pivot = true) => UI_Element_setAnchorCenterBottom(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorRightTop(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorRightTop(bool change_pivot = true) => UI_Element_setAnchorRightTop(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorRightMiddle(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorRightMiddle(bool change_pivot = true) => UI_Element_setAnchorRightMiddle(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorRightBottom(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot);
			public void SetAnchorRightBottom(bool change_pivot = true) => UI_Element_setAnchorRightBottom(nativePtr, change_pivot);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPosition(IntPtr instance, in vec2 position);
			public void SetPosition(in vec2 position) => UI_Element_setPosition(nativePtr, position);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPosition_2(IntPtr instance, float x, float y);
			public void SetPosition(float x, float y) => UI_Element_setPosition_2(nativePtr, x, y);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPositionX(IntPtr instance, float x);
			public void SetPositionX(float x) => UI_Element_setPositionX(nativePtr, x);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setPositionY(IntPtr instance, float y);
			public void SetPositionY(float y) => UI_Element_setPositionY(nativePtr, y);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_getPosition(IntPtr instance, out vec2 out_ret);
			public vec2 GetPosition() { vec2 out_ret; UI_Element_getPosition(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getPositionX(IntPtr instance);
			public float GetPositionX() { return UI_Element_getPositionX(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getPositionY(IntPtr instance);
			public float GetPositionY() { return UI_Element_getPositionY(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setWidth(IntPtr instance, float width);
			public void SetWidth(float width) => UI_Element_setWidth(nativePtr, width);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setHeight(IntPtr instance, float height);
			public void SetHeight(float height) => UI_Element_setHeight(nativePtr, height);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getWidth(IntPtr instance);
			public float GetWidth() { return UI_Element_getWidth(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getHeight(IntPtr instance);
			public float GetHeight() { return UI_Element_getHeight(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorExpand(IntPtr instance);
			public void SetAnchorExpand() => UI_Element_setAnchorExpand(nativePtr);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorStretchHTop(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot_y);
			public void SetAnchorStretchHTop(bool change_pivot_y = true) => UI_Element_setAnchorStretchHTop(nativePtr, change_pivot_y);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorStretchHMiddle(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot_y);
			public void SetAnchorStretchHMiddle(bool change_pivot_y = true) => UI_Element_setAnchorStretchHMiddle(nativePtr, change_pivot_y);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorStretchHBottom(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot_y);
			public void SetAnchorStretchHBottom(bool change_pivot_y = true) => UI_Element_setAnchorStretchHBottom(nativePtr, change_pivot_y);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorStretchVLeft(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot_x);
			public void SetAnchorStretchVLeft(bool change_pivot_x = true) => UI_Element_setAnchorStretchVLeft(nativePtr, change_pivot_x);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorStretchVCenter(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot_x);
			public void SetAnchorStretchVCenter(bool change_pivot_x = true) => UI_Element_setAnchorStretchVCenter(nativePtr, change_pivot_x);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setAnchorStretchVRight(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool change_pivot_x);
			public void SetAnchorStretchVRight(bool change_pivot_x = true) => UI_Element_setAnchorStretchVRight(nativePtr, change_pivot_x);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setLeftOffset(IntPtr instance, float offset);
			public void SetLeftOffset(float offset) => UI_Element_setLeftOffset(nativePtr, offset);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setRightOffset(IntPtr instance, float offset);
			public void SetRightOffset(float offset) => UI_Element_setRightOffset(nativePtr, offset);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setTopOffset(IntPtr instance, float offset);
			public void SetTopOffset(float offset) => UI_Element_setTopOffset(nativePtr, offset);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setBottomOffset(IntPtr instance, float offset);
			public void SetBottomOffset(float offset) => UI_Element_setBottomOffset(nativePtr, offset);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getLeftOffset(IntPtr instance);
			public float GetLeftOffset() { return UI_Element_getLeftOffset(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getRightOffset(IntPtr instance);
			public float GetRightOffset() { return UI_Element_getRightOffset(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getTopOffset(IntPtr instance);
			public float GetTopOffset() { return UI_Element_getTopOffset(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Element_getBottomOffset(IntPtr instance);
			public float GetBottomOffset() { return UI_Element_getBottomOffset(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Element_setInteractable(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool enabled);
			public void SetInteractable(bool enabled) => UI_Element_setInteractable(nativePtr, enabled);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_isInteractable(IntPtr instance);
			public bool IsInteractable() { return UI_Element_isInteractable(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_isHover(IntPtr instance, int screen_x, int screen_y);
			public bool IsHover(int screen_x, int screen_y) { return UI_Element_isHover(nativePtr, screen_x, screen_y); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_isHover_2(IntPtr instance, int screen_x0, int screen_y0, int screen_x1, int screen_y1);
			public bool IsHover(int screen_x0, int screen_y0, int screen_x1, int screen_y1) { return UI_Element_isHover_2(nativePtr, screen_x0, screen_y0, screen_x1, screen_y1); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Element_getEventArrangeConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventArrangeDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventArrangeIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Element_getEventArrangeSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventArrangeEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Element_getEventArrangeDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ElementMarshaler))] UI.Element v0);
			private static readonly int UI_Element_getEventArrange_id = "UI_Element_getEventArrange_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Element> event_getEventArrange = null;
			public Wrapper.Event<UI.Element> EventArrange
			{
				get
				{
					if (event_getEventArrange == null)
					{
						event_getEventArrange = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Element>>(nativePtr, UI_Element_getEventArrange_id, UI_Element_setDestroyCallback);
						if (event_getEventArrange == null)
							throw new EventCreateException("Can't create UI.Element.EventArrange event");
					}
			
					if (!event_getEventArrange.IsInit)
					{
						UI_Element_getEventArrangeDelegate d = event_getEventArrange.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventArrange.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Element_getEventArrangeIsEnabled,
							UI_Element_getEventArrangeSetEnabled,
							UI_Element_getEventArrangeConnect,
							UI_Element_getEventArrangeDisconnect,
							UI_Element_getEventArrangeEmpty
						));
					}
			
					return event_getEventArrange;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Element_getEventMouseHoverEnterConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseHoverEnterDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseHoverEnterIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Element_getEventMouseHoverEnterSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseHoverEnterEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Element_getEventMouseHoverEnterDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ElementMarshaler))] UI.Element v0);
			private static readonly int UI_Element_getEventMouseHoverEnter_id = "UI_Element_getEventMouseHoverEnter_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Element> event_getEventMouseHoverEnter = null;
			public Wrapper.Event<UI.Element> EventMouseHoverEnter
			{
				get
				{
					if (event_getEventMouseHoverEnter == null)
					{
						event_getEventMouseHoverEnter = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Element>>(nativePtr, UI_Element_getEventMouseHoverEnter_id, UI_Element_setDestroyCallback);
						if (event_getEventMouseHoverEnter == null)
							throw new EventCreateException("Can't create UI.Element.EventMouseHoverEnter event");
					}
			
					if (!event_getEventMouseHoverEnter.IsInit)
					{
						UI_Element_getEventMouseHoverEnterDelegate d = event_getEventMouseHoverEnter.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventMouseHoverEnter.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Element_getEventMouseHoverEnterIsEnabled,
							UI_Element_getEventMouseHoverEnterSetEnabled,
							UI_Element_getEventMouseHoverEnterConnect,
							UI_Element_getEventMouseHoverEnterDisconnect,
							UI_Element_getEventMouseHoverEnterEmpty
						));
					}
			
					return event_getEventMouseHoverEnter;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Element_getEventMouseHoverExitConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseHoverExitDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseHoverExitIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Element_getEventMouseHoverExitSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseHoverExitEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Element_getEventMouseHoverExitDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ElementMarshaler))] UI.Element v0);
			private static readonly int UI_Element_getEventMouseHoverExit_id = "UI_Element_getEventMouseHoverExit_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Element> event_getEventMouseHoverExit = null;
			public Wrapper.Event<UI.Element> EventMouseHoverExit
			{
				get
				{
					if (event_getEventMouseHoverExit == null)
					{
						event_getEventMouseHoverExit = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Element>>(nativePtr, UI_Element_getEventMouseHoverExit_id, UI_Element_setDestroyCallback);
						if (event_getEventMouseHoverExit == null)
							throw new EventCreateException("Can't create UI.Element.EventMouseHoverExit event");
					}
			
					if (!event_getEventMouseHoverExit.IsInit)
					{
						UI_Element_getEventMouseHoverExitDelegate d = event_getEventMouseHoverExit.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventMouseHoverExit.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Element_getEventMouseHoverExitIsEnabled,
							UI_Element_getEventMouseHoverExitSetEnabled,
							UI_Element_getEventMouseHoverExitConnect,
							UI_Element_getEventMouseHoverExitDisconnect,
							UI_Element_getEventMouseHoverExitEmpty
						));
					}
			
					return event_getEventMouseHoverExit;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Element_getEventMouseClickEnterConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseClickEnterDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseClickEnterIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Element_getEventMouseClickEnterSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseClickEnterEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Element_getEventMouseClickEnterDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ElementMarshaler))] UI.Element v0);
			private static readonly int UI_Element_getEventMouseClickEnter_id = "UI_Element_getEventMouseClickEnter_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Element> event_getEventMouseClickEnter = null;
			public Wrapper.Event<UI.Element> EventMouseClickEnter
			{
				get
				{
					if (event_getEventMouseClickEnter == null)
					{
						event_getEventMouseClickEnter = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Element>>(nativePtr, UI_Element_getEventMouseClickEnter_id, UI_Element_setDestroyCallback);
						if (event_getEventMouseClickEnter == null)
							throw new EventCreateException("Can't create UI.Element.EventMouseClickEnter event");
					}
			
					if (!event_getEventMouseClickEnter.IsInit)
					{
						UI_Element_getEventMouseClickEnterDelegate d = event_getEventMouseClickEnter.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventMouseClickEnter.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Element_getEventMouseClickEnterIsEnabled,
							UI_Element_getEventMouseClickEnterSetEnabled,
							UI_Element_getEventMouseClickEnterConnect,
							UI_Element_getEventMouseClickEnterDisconnect,
							UI_Element_getEventMouseClickEnterEmpty
						));
					}
			
					return event_getEventMouseClickEnter;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Element_getEventMouseClickExitConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseClickExitDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseClickExitIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Element_getEventMouseClickExitSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventMouseClickExitEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Element_getEventMouseClickExitDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ElementMarshaler))] UI.Element v0);
			private static readonly int UI_Element_getEventMouseClickExit_id = "UI_Element_getEventMouseClickExit_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Element> event_getEventMouseClickExit = null;
			public Wrapper.Event<UI.Element> EventMouseClickExit
			{
				get
				{
					if (event_getEventMouseClickExit == null)
					{
						event_getEventMouseClickExit = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Element>>(nativePtr, UI_Element_getEventMouseClickExit_id, UI_Element_setDestroyCallback);
						if (event_getEventMouseClickExit == null)
							throw new EventCreateException("Can't create UI.Element.EventMouseClickExit event");
					}
			
					if (!event_getEventMouseClickExit.IsInit)
					{
						UI_Element_getEventMouseClickExitDelegate d = event_getEventMouseClickExit.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventMouseClickExit.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Element_getEventMouseClickExitIsEnabled,
							UI_Element_getEventMouseClickExitSetEnabled,
							UI_Element_getEventMouseClickExitConnect,
							UI_Element_getEventMouseClickExitDisconnect,
							UI_Element_getEventMouseClickExitEmpty
						));
					}
			
					return event_getEventMouseClickExit;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Element_getEventDestroyConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventDestroyDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventDestroyIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Element_getEventDestroySetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Element_getEventDestroyEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Element_getEventDestroyDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ElementMarshaler))] UI.Element v0);
			private static readonly int UI_Element_getEventDestroy_id = "UI_Element_getEventDestroy_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Element> event_getEventDestroy = null;
			public Wrapper.Event<UI.Element> EventDestroy
			{
				get
				{
					if (event_getEventDestroy == null)
					{
						event_getEventDestroy = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Element>>(nativePtr, UI_Element_getEventDestroy_id, UI_Element_setDestroyCallback);
						if (event_getEventDestroy == null)
							throw new EventCreateException("Can't create UI.Element.EventDestroy event");
					}
			
					if (!event_getEventDestroy.IsInit)
					{
						UI_Element_getEventDestroyDelegate d = event_getEventDestroy.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventDestroy.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Element_getEventDestroyIsEnabled,
							UI_Element_getEventDestroySetEnabled,
							UI_Element_getEventDestroyConnect,
							UI_Element_getEventDestroyDisconnect,
							UI_Element_getEventDestroyEmpty
						));
					}
			
					return event_getEventDestroy;
				}
			}
		}
		}
		namespace UI {
		public class ElementWidget : Element {
			public ElementWidget(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(ElementWidget other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_ElementWidget_setDestroyCallback(IntPtr instance, IntPtr func);
		}
		}
		namespace UI {
		public class ElementFocusable : ElementWidget {
			public ElementFocusable(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(ElementFocusable other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}

			public enum State {
				Normal,
				Hover,
				Press,
				Focus,
				Inactive,
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_ElementFocusable_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ElementFocusable_isNavigationHorizontallyEnabled(IntPtr instance);
			public bool IsNavigationHorizontallyEnabled() { return UI_ElementFocusable_isNavigationHorizontallyEnabled(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ElementFocusable_isNavigationVerticallyEnabled(IntPtr instance);
			public bool IsNavigationVerticallyEnabled() { return UI_ElementFocusable_isNavigationVerticallyEnabled(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_ElementFocusable_getState(IntPtr instance);
			public State GetState() { return (ElementFocusable.State)UI_ElementFocusable_getState(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_ElementFocusable_getStateTransitionTime(IntPtr instance);
			public float GetStateTransitionTime() { return UI_ElementFocusable_getStateTransitionTime(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ElementFocusable_setActive(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool enabled);
			public void SetActive(bool enabled) => UI_ElementFocusable_setActive(nativePtr, enabled);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ElementFocusable_isActive(IntPtr instance);
			public bool IsActive() { return UI_ElementFocusable_isActive(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ElementFocusable_setFocusable(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool value);
			public void SetFocusable(bool value) => UI_ElementFocusable_setFocusable(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ElementFocusable_isFocusable(IntPtr instance);
			public bool IsFocusable() { return UI_ElementFocusable_isFocusable(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ElementFocusable_setFocus(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool focused);
			public void SetFocus(bool focused) => UI_ElementFocusable_setFocus(nativePtr, focused);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ElementFocusable_isFocus(IntPtr instance);
			public bool IsFocus() { return UI_ElementFocusable_isFocus(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ElementFocusable_click(IntPtr instance);
			public void Click() => UI_ElementFocusable_click(nativePtr);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_ElementFocusable_getEventStateChangedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ElementFocusable_getEventStateChangedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ElementFocusable_getEventStateChangedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_ElementFocusable_getEventStateChangedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ElementFocusable_getEventStateChangedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_ElementFocusable_getEventStateChangedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ElementFocusableMarshaler))] UI.ElementFocusable v0);
			private static readonly int UI_ElementFocusable_getEventStateChanged_id = "UI_ElementFocusable_getEventStateChanged_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.ElementFocusable> event_getEventStateChanged = null;
			public Wrapper.Event<UI.ElementFocusable> EventStateChanged
			{
				get
				{
					if (event_getEventStateChanged == null)
					{
						event_getEventStateChanged = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.ElementFocusable>>(nativePtr, UI_ElementFocusable_getEventStateChanged_id, UI_ElementFocusable_setDestroyCallback);
						if (event_getEventStateChanged == null)
							throw new EventCreateException("Can't create UI.ElementFocusable.EventStateChanged event");
					}
			
					if (!event_getEventStateChanged.IsInit)
					{
						UI_ElementFocusable_getEventStateChangedDelegate d = event_getEventStateChanged.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventStateChanged.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_ElementFocusable_getEventStateChangedIsEnabled,
							UI_ElementFocusable_getEventStateChangedSetEnabled,
							UI_ElementFocusable_getEventStateChangedConnect,
							UI_ElementFocusable_getEventStateChangedDisconnect,
							UI_ElementFocusable_getEventStateChangedEmpty
						));
					}
			
					return event_getEventStateChanged;
				}
			}
		}
		}
		namespace UI {
		public class Canvas : Element {
			public Canvas(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(Canvas other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Canvas_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_needToRearrange(IntPtr instance);
			public void NeedToRearrange() => UI_Canvas_needToRearrange(nativePtr);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_updateManual(IntPtr instance, float ifps);
			public void UpdateManual(float ifps) => UI_Canvas_updateManual(nativePtr, ifps);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_updateManual_2(IntPtr instance, in vec2 mouse_pos, int mouse_button, int mouse_scroll, in ivec2 navigation_dir, [MarshalAs(UnmanagedType.U1)] bool navigation_enter, float ifps);
			public void UpdateManual(in vec2 mouse_pos, int mouse_button, int mouse_scroll, in ivec2 navigation_dir, bool navigation_enter, float ifps) => UI_Canvas_updateManual_2(nativePtr, mouse_pos, mouse_button, mouse_scroll, navigation_dir, navigation_enter, ifps);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] private static extern Texture UI_Canvas_render(IntPtr instance, int width, int height, in vec4 bg_color);
			public Texture Render(int width, int height, in vec4 bg_color) { return UI_Canvas_render(nativePtr, width, height, bg_color); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] private static extern Texture UI_Canvas_render_2(IntPtr instance, int width, int height, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture bg_texture);
			public Texture Render(int width, int height, Texture bg_texture) { return UI_Canvas_render_2(nativePtr, width, height, bg_texture); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] private static extern Texture UI_Canvas_render_3(IntPtr instance, int width, int height, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.PlayerMarshaler))] Player bg_camera, in vec4 bg_fade_color);
			public Texture Render(int width, int height, Player bg_camera, in vec4 bg_fade_color) { return UI_Canvas_render_3(nativePtr, width, height, bg_camera, bg_fade_color); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] private static extern Texture UI_Canvas_getRenderTexture(IntPtr instance);
			public Texture GetRenderTexture() { return UI_Canvas_getRenderTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.GuiMarshaler))] private static extern Gui UI_Canvas_getGui(IntPtr instance);
			public Gui GetGui() { return UI_Canvas_getGui(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getScreenWidth(IntPtr instance);
			public int GetScreenWidth() { return UI_Canvas_getScreenWidth(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getScreenHeight(IntPtr instance);
			public int GetScreenHeight() { return UI_Canvas_getScreenHeight(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_getScreenSize(IntPtr instance, out ivec2 out_ret);
			public ivec2 GetScreenSize() { ivec2 out_ret; UI_Canvas_getScreenSize(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Canvas_getCanvasWidth(IntPtr instance);
			public float GetCanvasWidth() { return UI_Canvas_getCanvasWidth(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Canvas_getCanvasHeight(IntPtr instance);
			public float GetCanvasHeight() { return UI_Canvas_getCanvasHeight(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Canvas_getCanvasReferenceWidth(IntPtr instance);
			public float GetCanvasReferenceWidth() { return UI_Canvas_getCanvasReferenceWidth(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Canvas_getCanvasReferenceHeight(IntPtr instance);
			public float GetCanvasReferenceHeight() { return UI_Canvas_getCanvasReferenceHeight(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Canvas_getCanvasPixelSize(IntPtr instance);
			public float GetCanvasPixelSize() { return UI_Canvas_getCanvasPixelSize(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Canvas_getCanvasFontHeight(IntPtr instance, int size);
			public float GetCanvasFontHeight(int size) { return UI_Canvas_getCanvasFontHeight(nativePtr, size); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Canvas_getScreenFontHeight(IntPtr instance, int size);
			public float GetScreenFontHeight(int size) { return UI_Canvas_getScreenFontHeight(nativePtr, size); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getFontSize(IntPtr instance, float canvas_height);
			public int GetFontSize(float canvas_height) { return UI_Canvas_getFontSize(nativePtr, canvas_height); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getFontSize_2(IntPtr instance, int screen_height);
			public int GetFontSize(int screen_height) { return UI_Canvas_getFontSize_2(nativePtr, screen_height); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_convertCanvasToScreen(IntPtr instance, float canvas_position);
			public int ConvertCanvasToScreen(float canvas_position) { return UI_Canvas_convertCanvasToScreen(nativePtr, canvas_position); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_convertCanvasToScreen_2(IntPtr instance, in vec2 canvas_position, out ivec2 out_ret);
			public ivec2 ConvertCanvasToScreen(in vec2 canvas_position) { ivec2 out_ret; UI_Canvas_convertCanvasToScreen_2(nativePtr, canvas_position, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Canvas_convertScreenToCanvas(IntPtr instance, int screen_position);
			public float ConvertScreenToCanvas(int screen_position) { return UI_Canvas_convertScreenToCanvas(nativePtr, screen_position); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_convertScreenToCanvas_2(IntPtr instance, in ivec2 screen_position, out vec2 out_ret);
			public vec2 ConvertScreenToCanvas(in ivec2 screen_position) { vec2 out_ret; UI_Canvas_convertScreenToCanvas_2(nativePtr, screen_position, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getRenderPositionX(IntPtr instance);
			public int GetRenderPositionX() { return UI_Canvas_getRenderPositionX(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getRenderPositionY(IntPtr instance);
			public int GetRenderPositionY() { return UI_Canvas_getRenderPositionY(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getRenderWidth(IntPtr instance);
			public int GetRenderWidth() { return UI_Canvas_getRenderWidth(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getRenderHeight(IntPtr instance);
			public int GetRenderHeight() { return UI_Canvas_getRenderHeight(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_getRenderSize(IntPtr instance, out ivec2 out_ret);
			public ivec2 GetRenderSize() { ivec2 out_ret; UI_Canvas_getRenderSize(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_getMouseCanvasPosition(IntPtr instance, out vec2 out_ret);
			public vec2 GetMouseCanvasPosition() { vec2 out_ret; UI_Canvas_getMouseCanvasPosition(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_getMouseScreenPosition(IntPtr instance, out ivec2 out_ret);
			public ivec2 GetMouseScreenPosition() { ivec2 out_ret; UI_Canvas_getMouseScreenPosition(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonLeftDown(IntPtr instance);
			public bool IsMouseButtonLeftDown() { return UI_Canvas_isMouseButtonLeftDown(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonMiddleDown(IntPtr instance);
			public bool IsMouseButtonMiddleDown() { return UI_Canvas_isMouseButtonMiddleDown(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonRightDown(IntPtr instance);
			public bool IsMouseButtonRightDown() { return UI_Canvas_isMouseButtonRightDown(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonLeftPressed(IntPtr instance);
			public bool IsMouseButtonLeftPressed() { return UI_Canvas_isMouseButtonLeftPressed(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonMiddlePressed(IntPtr instance);
			public bool IsMouseButtonMiddlePressed() { return UI_Canvas_isMouseButtonMiddlePressed(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonRightPressed(IntPtr instance);
			public bool IsMouseButtonRightPressed() { return UI_Canvas_isMouseButtonRightPressed(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonLeftUp(IntPtr instance);
			public bool IsMouseButtonLeftUp() { return UI_Canvas_isMouseButtonLeftUp(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonMiddleUp(IntPtr instance);
			public bool IsMouseButtonMiddleUp() { return UI_Canvas_isMouseButtonMiddleUp(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseButtonRightUp(IntPtr instance);
			public bool IsMouseButtonRightUp() { return UI_Canvas_isMouseButtonRightUp(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isMouseDragging(IntPtr instance);
			public bool IsMouseDragging() { return UI_Canvas_isMouseDragging(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Canvas_getMouseScroll(IntPtr instance);
			public int GetMouseScroll() { return UI_Canvas_getMouseScroll(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Canvas_getNavigationDir(IntPtr instance, out ivec2 out_ret);
			public ivec2 GetNavigationDir() { ivec2 out_ret; UI_Canvas_getNavigationDir(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_isNavigationEnter(IntPtr instance);
			public bool IsNavigationEnter() { return UI_Canvas_isNavigationEnter(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern IntPtr UI_Canvas_getHoveredElement(IntPtr instance);
			public UI.Element GetHoveredElement() { IntPtr p = UI_Canvas_getHoveredElement(nativePtr); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern IntPtr UI_Canvas_getElement(IntPtr instance, int screen_x, int screen_y);
			public UI.Element GetElement(int screen_x, int screen_y) { IntPtr p = UI_Canvas_getElement(nativePtr, screen_x, screen_y); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern IntPtr UI_Canvas_getElement_2(IntPtr instance, in vec2 canvas_pos);
			public UI.Element GetElement(in vec2 canvas_pos) { IntPtr p = UI_Canvas_getElement_2(nativePtr, canvas_pos); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.Element>(p, Wrapper.UI_Element_getClassName(p)); else return null; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern IntPtr UI_Canvas_getFocus(IntPtr instance);
			public UI.ElementFocusable GetFocus() { IntPtr p = UI_Canvas_getFocus(nativePtr); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.ElementFocusable>(p, Wrapper.UI_ElementFocusable_getClassName(p)); else return null; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Canvas_getResizeEventConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_getResizeEventDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_getResizeEventIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Canvas_getResizeEventSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_getResizeEventEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Canvas_getResizeEventDelegate(int v0, int v1);
			private static readonly int UI_Canvas_getResizeEvent_id = "UI_Canvas_getResizeEvent_id".GetHashCode();
			private Wrapper.ToolkitEvent<int, int> event_getResizeEvent = null;
			public Wrapper.Event<int, int> ResizeEvent
			{
				get
				{
					if (event_getResizeEvent == null)
					{
						event_getResizeEvent = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<int, int>>(nativePtr, UI_Canvas_getResizeEvent_id, UI_Canvas_setDestroyCallback);
						if (event_getResizeEvent == null)
							throw new EventCreateException("Can't create UI.Canvas.ResizeEvent event");
					}
			
					if (!event_getResizeEvent.IsInit)
					{
						UI_Canvas_getResizeEventDelegate d = event_getResizeEvent.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getResizeEvent.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Canvas_getResizeEventIsEnabled,
							UI_Canvas_getResizeEventSetEnabled,
							UI_Canvas_getResizeEventConnect,
							UI_Canvas_getResizeEventDisconnect,
							UI_Canvas_getResizeEventEmpty
						));
					}
			
					return event_getResizeEvent;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Canvas_getBeforeRenderGuiEventConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_getBeforeRenderGuiEventDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_getBeforeRenderGuiEventIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Canvas_getBeforeRenderGuiEventSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Canvas_getBeforeRenderGuiEventEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Canvas_getBeforeRenderGuiEventDelegate();
			private static readonly int UI_Canvas_getBeforeRenderGuiEvent_id = "UI_Canvas_getBeforeRenderGuiEvent_id".GetHashCode();
			private Wrapper.ToolkitEvent event_getBeforeRenderGuiEvent = null;
			public Wrapper.Event BeforeRenderGuiEvent
			{
				get
				{
					if (event_getBeforeRenderGuiEvent == null)
					{
						event_getBeforeRenderGuiEvent = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent>(nativePtr, UI_Canvas_getBeforeRenderGuiEvent_id, UI_Canvas_setDestroyCallback);
						if (event_getBeforeRenderGuiEvent == null)
							throw new EventCreateException("Can't create UI.Canvas.BeforeRenderGuiEvent event");
					}
			
					if (!event_getBeforeRenderGuiEvent.IsInit)
					{
						UI_Canvas_getBeforeRenderGuiEventDelegate d = event_getBeforeRenderGuiEvent.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getBeforeRenderGuiEvent.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Canvas_getBeforeRenderGuiEventIsEnabled,
							UI_Canvas_getBeforeRenderGuiEventSetEnabled,
							UI_Canvas_getBeforeRenderGuiEventConnect,
							UI_Canvas_getBeforeRenderGuiEventDisconnect,
							UI_Canvas_getBeforeRenderGuiEventEmpty
						));
					}
			
					return event_getBeforeRenderGuiEvent;
				}
			}
		}
		}
		namespace UI {
		public class Button : ElementFocusable {
			public Button(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(Button other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}

			public enum HORIZONTAL_ALIGN {
				LEFT,
				CENTER,
				RIGHT,
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Button_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setText(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string text);
			public void SetText(string text) => UI_Button_setText(nativePtr, text);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Button_getText(IntPtr instance);
			public string GetText() { return UI_Button_getText(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setFontPercent(IntPtr instance, float value);
			public void SetFontPercent(float value) => UI_Button_setFontPercent(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Button_getFontPercent(IntPtr instance);
			public float GetFontPercent() { return UI_Button_getFontPercent(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setFontColor(IntPtr instance, in vec4 color);
			public void SetFontColor(in vec4 color) => UI_Button_setFontColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_getFontColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetFontColor() { vec4 out_ret; UI_Button_getFontColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setHorizontalAlign(IntPtr instance, int align);
			public void SetHorizontalAlign(Button.HORIZONTAL_ALIGN align) => UI_Button_setHorizontalAlign(nativePtr, (int)align);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Button_getHorizontalAlign(IntPtr instance);
			public HORIZONTAL_ALIGN GetHorizontalAlign() { return (Button.HORIZONTAL_ALIGN)UI_Button_getHorizontalAlign(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setFontOffset(IntPtr instance, in vec2 offset);
			public void SetFontOffset(in vec2 offset) => UI_Button_setFontOffset(nativePtr, offset);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_getFontOffset(IntPtr instance, out vec2 out_ret);
			public vec2 GetFontOffset() { vec2 out_ret; UI_Button_getFontOffset(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setFontOutline(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool outline);
			public void SetFontOutline(bool outline) => UI_Button_setFontOutline(nativePtr, outline);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Button_isFontOutline(IntPtr instance);
			public bool IsFontOutline() { return UI_Button_isFontOutline(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setFont(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string font_file);
			public void SetFont(string font_file) => UI_Button_setFont(nativePtr, font_file);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Button_getFont(IntPtr instance);
			public string GetFont() { return UI_Button_getFont(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setBackgroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetBackgroundMaterial(Material material) => UI_Button_setBackgroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_Button_getBackgroundMaterial(IntPtr instance);
			public Material GetBackgroundMaterial() { return UI_Button_getBackgroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setBackgroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetBackgroundTexture(string texture_path) => UI_Button_setBackgroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setBackgroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetBackgroundTexture(Texture texture) => UI_Button_setBackgroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Button_getBackgroundTexture(IntPtr instance);
			public string GetBackgroundTexture() { return UI_Button_getBackgroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setBackgroundUV(IntPtr instance, in vec4 uv);
			public void SetBackgroundUV(in vec4 uv) => UI_Button_setBackgroundUV(nativePtr, uv);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setBackgroundUV_2(IntPtr instance, float u0, float v0, float u1, float v1);
			public void SetBackgroundUV(float u0, float v0, float u1, float v1) => UI_Button_setBackgroundUV_2(nativePtr, u0, v0, u1, v1);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_getBackgroundUV(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundUV() { vec4 out_ret; UI_Button_getBackgroundUV(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_setBackgroundColor(IntPtr instance, in vec4 color);
			public void SetBackgroundColor(in vec4 color) => UI_Button_setBackgroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Button_getBackgroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundColor() { vec4 out_ret; UI_Button_getBackgroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Button_getEventButtonClickedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Button_getEventButtonClickedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Button_getEventButtonClickedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Button_getEventButtonClickedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Button_getEventButtonClickedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Button_getEventButtonClickedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ButtonMarshaler))] UI.Button v0);
			private static readonly int UI_Button_getEventButtonClicked_id = "UI_Button_getEventButtonClicked_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Button> event_getEventButtonClicked = null;
			public Wrapper.Event<UI.Button> EventButtonClicked
			{
				get
				{
					if (event_getEventButtonClicked == null)
					{
						event_getEventButtonClicked = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Button>>(nativePtr, UI_Button_getEventButtonClicked_id, UI_Button_setDestroyCallback);
						if (event_getEventButtonClicked == null)
							throw new EventCreateException("Can't create UI.Button.EventButtonClicked event");
					}
			
					if (!event_getEventButtonClicked.IsInit)
					{
						UI_Button_getEventButtonClickedDelegate d = event_getEventButtonClicked.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventButtonClicked.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Button_getEventButtonClickedIsEnabled,
							UI_Button_getEventButtonClickedSetEnabled,
							UI_Button_getEventButtonClickedConnect,
							UI_Button_getEventButtonClickedDisconnect,
							UI_Button_getEventButtonClickedEmpty
						));
					}
			
					return event_getEventButtonClicked;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_Button_getWidgetSpriteShader(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShader() { return UI_Button_getWidgetSpriteShader(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetLabelMarshaler))] private static extern WidgetLabel UI_Button_getWidgetLabel(IntPtr instance);
			public WidgetLabel GetWidgetLabel() { return UI_Button_getWidgetLabel(nativePtr); }
		}
		}
		namespace UI {
		public class CheckBox : ElementFocusable {
			public CheckBox(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(CheckBox other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_CheckBox_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setChecked(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool value);
			public void SetChecked(bool value) => UI_CheckBox_setChecked(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_CheckBox_isChecked(IntPtr instance);
			public bool IsChecked() { return UI_CheckBox_isChecked(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setText(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string text);
			public void SetText(string text) => UI_CheckBox_setText(nativePtr, text);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_CheckBox_getText(IntPtr instance);
			public string GetText() { return UI_CheckBox_getText(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setFontPercent(IntPtr instance, float value);
			public void SetFontPercent(float value) => UI_CheckBox_setFontPercent(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_CheckBox_getFontPercent(IntPtr instance);
			public float GetFontPercent() { return UI_CheckBox_getFontPercent(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setFontOffset(IntPtr instance, in vec2 offset);
			public void SetFontOffset(in vec2 offset) => UI_CheckBox_setFontOffset(nativePtr, offset);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_getFontOffset(IntPtr instance, out vec2 out_ret);
			public vec2 GetFontOffset() { vec2 out_ret; UI_CheckBox_getFontOffset(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setFontColor(IntPtr instance, in vec4 color);
			public void SetFontColor(in vec4 color) => UI_CheckBox_setFontColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_getFontColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetFontColor() { vec4 out_ret; UI_CheckBox_getFontColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setFontOutline(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool outline);
			public void SetFontOutline(bool outline) => UI_CheckBox_setFontOutline(nativePtr, outline);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_CheckBox_isFontOutline(IntPtr instance);
			public bool IsFontOutline() { return UI_CheckBox_isFontOutline(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setFont(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string font_file);
			public void SetFont(string font_file) => UI_CheckBox_setFont(nativePtr, font_file);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_CheckBox_getFont(IntPtr instance);
			public string GetFont() { return UI_CheckBox_getFont(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setBackgroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetBackgroundMaterial(Material material) => UI_CheckBox_setBackgroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_CheckBox_getBackgroundMaterial(IntPtr instance);
			public Material GetBackgroundMaterial() { return UI_CheckBox_getBackgroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setBackgroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetBackgroundTexture(string texture_path) => UI_CheckBox_setBackgroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setBackgroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetBackgroundTexture(Texture texture) => UI_CheckBox_setBackgroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_CheckBox_getBackgroundTexture(IntPtr instance);
			public string GetBackgroundTexture() { return UI_CheckBox_getBackgroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setBackgroundUV(IntPtr instance, in vec4 uv);
			public void SetBackgroundUV(in vec4 uv) => UI_CheckBox_setBackgroundUV(nativePtr, uv);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setBackgroundUV_2(IntPtr instance, float u0, float v0, float u1, float v1);
			public void SetBackgroundUV(float u0, float v0, float u1, float v1) => UI_CheckBox_setBackgroundUV_2(nativePtr, u0, v0, u1, v1);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_getBackgroundUV(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundUV() { vec4 out_ret; UI_CheckBox_getBackgroundUV(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setBackgroundColor(IntPtr instance, in vec4 color);
			public void SetBackgroundColor(in vec4 color) => UI_CheckBox_setBackgroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_getBackgroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundColor() { vec4 out_ret; UI_CheckBox_getBackgroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setCheckmarkTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetCheckmarkTexture(string texture_path) => UI_CheckBox_setCheckmarkTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setCheckmarkTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetCheckmarkTexture(Texture texture) => UI_CheckBox_setCheckmarkTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_CheckBox_getCheckmarkTexture(IntPtr instance);
			public string GetCheckmarkTexture() { return UI_CheckBox_getCheckmarkTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_CheckBox_setCheckmarkPercent(IntPtr instance, float value);
			public void SetCheckmarkPercent(float value) => UI_CheckBox_setCheckmarkPercent(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_CheckBox_getCheckmarkPercent(IntPtr instance);
			public float GetCheckmarkPercent() { return UI_CheckBox_getCheckmarkPercent(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_CheckBox_getEventCheckBoxChangedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_CheckBox_getEventCheckBoxChangedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_CheckBox_getEventCheckBoxChangedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_CheckBox_getEventCheckBoxChangedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_CheckBox_getEventCheckBoxChangedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_CheckBox_getEventCheckBoxChangedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_CheckBoxMarshaler))] UI.CheckBox v0);
			private static readonly int UI_CheckBox_getEventCheckBoxChanged_id = "UI_CheckBox_getEventCheckBoxChanged_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.CheckBox> event_getEventCheckBoxChanged = null;
			public Wrapper.Event<UI.CheckBox> EventCheckBoxChanged
			{
				get
				{
					if (event_getEventCheckBoxChanged == null)
					{
						event_getEventCheckBoxChanged = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.CheckBox>>(nativePtr, UI_CheckBox_getEventCheckBoxChanged_id, UI_CheckBox_setDestroyCallback);
						if (event_getEventCheckBoxChanged == null)
							throw new EventCreateException("Can't create UI.CheckBox.EventCheckBoxChanged event");
					}
			
					if (!event_getEventCheckBoxChanged.IsInit)
					{
						UI_CheckBox_getEventCheckBoxChangedDelegate d = event_getEventCheckBoxChanged.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventCheckBoxChanged.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_CheckBox_getEventCheckBoxChangedIsEnabled,
							UI_CheckBox_getEventCheckBoxChangedSetEnabled,
							UI_CheckBox_getEventCheckBoxChangedConnect,
							UI_CheckBox_getEventCheckBoxChangedDisconnect,
							UI_CheckBox_getEventCheckBoxChangedEmpty
						));
					}
			
					return event_getEventCheckBoxChanged;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_CheckBox_getWidgetSpriteShader(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShader() { return UI_CheckBox_getWidgetSpriteShader(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetLabelMarshaler))] private static extern WidgetLabel UI_CheckBox_getWidgetLabel(IntPtr instance);
			public WidgetLabel GetWidgetLabel() { return UI_CheckBox_getWidgetLabel(nativePtr); }
		}
		}
		namespace UI {
		public class ClipMask : ElementWidget {
			public ClipMask(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(ClipMask other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_ClipMask_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ClipMask_setMaskMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetMaskMaterial(Material material) => UI_ClipMask_setMaskMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_ClipMask_getMaskMaterial(IntPtr instance);
			public Material GetMaskMaterial() { return UI_ClipMask_getMaskMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ClipMask_setMaskTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string mask_texture_file);
			public void SetMaskTexture(string mask_texture_file) => UI_ClipMask_setMaskTexture(nativePtr, mask_texture_file);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ClipMask_setMaskTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetMaskTexture(Texture texture) => UI_ClipMask_setMaskTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_ClipMask_getMaskTexture(IntPtr instance);
			public string GetMaskTexture() { return UI_ClipMask_getMaskTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ClipMask_setMaskUV(IntPtr instance, in vec4 uv);
			public void SetMaskUV(in vec4 uv) => UI_ClipMask_setMaskUV(nativePtr, uv);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ClipMask_setMaskUV_2(IntPtr instance, float u0, float v0, float u1, float v1);
			public void SetMaskUV(float u0, float v0, float u1, float v1) => UI_ClipMask_setMaskUV_2(nativePtr, u0, v0, u1, v1);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ClipMask_getMaskUV(IntPtr instance, out vec4 out_ret);
			public vec4 GetMaskUV() { vec4 out_ret; UI_ClipMask_getMaskUV(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ClipMask_setMaskColor(IntPtr instance, in vec4 color);
			public void SetMaskColor(in vec4 color) => UI_ClipMask_setMaskColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ClipMask_getMaskColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetMaskColor() { vec4 out_ret; UI_ClipMask_getMaskColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_ClipMask_getWidgetMask(IntPtr instance);
			public WidgetSpriteShader GetWidgetMask() { return UI_ClipMask_getWidgetMask(nativePtr); }
		}
		}
		namespace UI {
		public class DrawSurface : ElementWidget {
			public DrawSurface(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(DrawSurface other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_DrawSurface_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetCanvasMarshaler))] private static extern WidgetCanvas UI_DrawSurface_getWidgetCanvas(IntPtr instance);
			public WidgetCanvas GetWidgetCanvas() { return UI_DrawSurface_getWidgetCanvas(nativePtr); }
		}
		}
		namespace UI {
		public class EditLine : ElementFocusable {
			public EditLine(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(EditLine other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_EditLine_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setText(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string text);
			public void SetText(string text) => UI_EditLine_setText(nativePtr, text);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_EditLine_getText(IntPtr instance);
			public string GetText() { return UI_EditLine_getText(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setFontPercent(IntPtr instance, float value);
			public void SetFontPercent(float value) => UI_EditLine_setFontPercent(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_EditLine_getFontPercent(IntPtr instance);
			public float GetFontPercent() { return UI_EditLine_getFontPercent(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setFontColor(IntPtr instance, in vec4 color);
			public void SetFontColor(in vec4 color) => UI_EditLine_setFontColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_getFontColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetFontColor() { vec4 out_ret; UI_EditLine_getFontColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setFontOutline(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool outline);
			public void SetFontOutline(bool outline) => UI_EditLine_setFontOutline(nativePtr, outline);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_EditLine_isFontOutline(IntPtr instance);
			public bool IsFontOutline() { return UI_EditLine_isFontOutline(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setFont(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string font_file);
			public void SetFont(string font_file) => UI_EditLine_setFont(nativePtr, font_file);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_EditLine_getFont(IntPtr instance);
			public string GetFont() { return UI_EditLine_getFont(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setBackgroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetBackgroundMaterial(Material material) => UI_EditLine_setBackgroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_EditLine_getBackgroundMaterial(IntPtr instance);
			public Material GetBackgroundMaterial() { return UI_EditLine_getBackgroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setBackgroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetBackgroundTexture(string texture_path) => UI_EditLine_setBackgroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setBackgroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetBackgroundTexture(Texture texture) => UI_EditLine_setBackgroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_EditLine_getBackgroundTexture(IntPtr instance);
			public string GetBackgroundTexture() { return UI_EditLine_getBackgroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setBackgroundUV(IntPtr instance, in vec4 uv);
			public void SetBackgroundUV(in vec4 uv) => UI_EditLine_setBackgroundUV(nativePtr, uv);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setBackgroundUV_2(IntPtr instance, float u0, float v0, float u1, float v1);
			public void SetBackgroundUV(float u0, float v0, float u1, float v1) => UI_EditLine_setBackgroundUV_2(nativePtr, u0, v0, u1, v1);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_getBackgroundUV(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundUV() { vec4 out_ret; UI_EditLine_getBackgroundUV(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_setBackgroundColor(IntPtr instance, in vec4 color);
			public void SetBackgroundColor(in vec4 color) => UI_EditLine_setBackgroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_EditLine_getBackgroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundColor() { vec4 out_ret; UI_EditLine_getBackgroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_EditLine_getEventEditLineClickedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_EditLine_getEventEditLineClickedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_EditLine_getEventEditLineClickedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_EditLine_getEventEditLineClickedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_EditLine_getEventEditLineClickedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_EditLine_getEventEditLineClickedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_EditLineMarshaler))] UI.EditLine v0);
			private static readonly int UI_EditLine_getEventEditLineClicked_id = "UI_EditLine_getEventEditLineClicked_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.EditLine> event_getEventEditLineClicked = null;
			public Wrapper.Event<UI.EditLine> EventEditLineClicked
			{
				get
				{
					if (event_getEventEditLineClicked == null)
					{
						event_getEventEditLineClicked = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.EditLine>>(nativePtr, UI_EditLine_getEventEditLineClicked_id, UI_EditLine_setDestroyCallback);
						if (event_getEventEditLineClicked == null)
							throw new EventCreateException("Can't create UI.EditLine.EventEditLineClicked event");
					}
			
					if (!event_getEventEditLineClicked.IsInit)
					{
						UI_EditLine_getEventEditLineClickedDelegate d = event_getEventEditLineClicked.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventEditLineClicked.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_EditLine_getEventEditLineClickedIsEnabled,
							UI_EditLine_getEventEditLineClickedSetEnabled,
							UI_EditLine_getEventEditLineClickedConnect,
							UI_EditLine_getEventEditLineClickedDisconnect,
							UI_EditLine_getEventEditLineClickedEmpty
						));
					}
			
					return event_getEventEditLineClicked;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_EditLine_getWidgetSpriteShader(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShader() { return UI_EditLine_getWidgetSpriteShader(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetEditLineMarshaler))] private static extern WidgetEditLine UI_EditLine_getWidgetEditLine(IntPtr instance);
			public WidgetEditLine GetWidgetEditLine() { return UI_EditLine_getWidgetEditLine(nativePtr); }
		}
		}
		namespace UI {
		public class Label : ElementWidget {
			public Label(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(Label other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}

			public enum HORIZONTAL_ALIGN {
				LEFT,
				CENTER,
				RIGHT,
			}

			public enum VERTICAL_ALIGN {
				TOP,
				MIDDLE,
				BOTTOM,
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Label_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setText(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string text);
			public void SetText(string text) => UI_Label_setText(nativePtr, text);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Label_getText(IntPtr instance);
			public string GetText() { return UI_Label_getText(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setFontHeight(IntPtr instance, float height);
			public void SetFontHeight(float height) => UI_Label_setFontHeight(nativePtr, height);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Label_getFontHeight(IntPtr instance);
			public float GetFontHeight() { return UI_Label_getFontHeight(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setFontColor(IntPtr instance, in vec4 color);
			public void SetFontColor(in vec4 color) => UI_Label_setFontColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_getFontColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetFontColor() { vec4 out_ret; UI_Label_getFontColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setHorizontalAlign(IntPtr instance, int align);
			public void SetHorizontalAlign(Label.HORIZONTAL_ALIGN align) => UI_Label_setHorizontalAlign(nativePtr, (int)align);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Label_getHorizontalAlign(IntPtr instance);
			public HORIZONTAL_ALIGN GetHorizontalAlign() { return (Label.HORIZONTAL_ALIGN)UI_Label_getHorizontalAlign(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setVerticalAlign(IntPtr instance, int align);
			public void SetVerticalAlign(Label.VERTICAL_ALIGN align) => UI_Label_setVerticalAlign(nativePtr, (int)align);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Label_getVerticalAlign(IntPtr instance);
			public VERTICAL_ALIGN GetVerticalAlign() { return (Label.VERTICAL_ALIGN)UI_Label_getVerticalAlign(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setTextAlign(IntPtr instance, int h, int v);
			public void SetTextAlign(Label.HORIZONTAL_ALIGN h, Label.VERTICAL_ALIGN v) => UI_Label_setTextAlign(nativePtr, (int)h, (int)v);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setFontHSpacing(IntPtr instance, float spacing);
			public void SetFontHSpacing(float spacing) => UI_Label_setFontHSpacing(nativePtr, spacing);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Label_getFontHSpacing(IntPtr instance);
			public float GetFontHSpacing() { return UI_Label_getFontHSpacing(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setFontVSpacing(IntPtr instance, float spacing);
			public void SetFontVSpacing(float spacing) => UI_Label_setFontVSpacing(nativePtr, spacing);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Label_getFontVSpacing(IntPtr instance);
			public float GetFontVSpacing() { return UI_Label_getFontVSpacing(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setWordWrap(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool wrap);
			public void SetWordWrap(bool wrap) => UI_Label_setWordWrap(nativePtr, wrap);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Label_isWordWrap(IntPtr instance);
			public bool IsWordWrap() { return UI_Label_isWordWrap(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setFontRich(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool rich);
			public void SetFontRich(bool rich) => UI_Label_setFontRich(nativePtr, rich);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Label_isFontRich(IntPtr instance);
			public bool IsFontRich() { return UI_Label_isFontRich(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setFontOutline(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool outline);
			public void SetFontOutline(bool outline) => UI_Label_setFontOutline(nativePtr, outline);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Label_isFontOutline(IntPtr instance);
			public bool IsFontOutline() { return UI_Label_isFontOutline(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_setFont(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string font_file);
			public void SetFont(string font_file) => UI_Label_setFont(nativePtr, font_file);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Label_getFont(IntPtr instance);
			public string GetFont() { return UI_Label_getFont(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_getTextRenderSize(IntPtr instance, out ivec2 out_ret);
			public ivec2 GetTextRenderSize() { ivec2 out_ret; UI_Label_getTextRenderSize(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_getTextRenderSize_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string text, out ivec2 out_ret);
			public ivec2 GetTextRenderSize(string text) { ivec2 out_ret; UI_Label_getTextRenderSize_2(nativePtr, text, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_getTextCanvasSize(IntPtr instance, out vec2 out_ret);
			public vec2 GetTextCanvasSize() { vec2 out_ret; UI_Label_getTextCanvasSize(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_getTextCanvasSize_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string text, out vec2 out_ret);
			public vec2 GetTextCanvasSize(string text) { vec2 out_ret; UI_Label_getTextCanvasSize_2(nativePtr, text, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_resizeByText(IntPtr instance);
			public void ResizeByText() => UI_Label_resizeByText(nativePtr);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Label_resizeByText_2(IntPtr instance, float min_width, float max_width);
			public void ResizeByText(float min_width, float max_width) => UI_Label_resizeByText_2(nativePtr, min_width, max_width);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetLabelMarshaler))] private static extern WidgetLabel UI_Label_getWidgetLabel(IntPtr instance);
			public WidgetLabel GetWidgetLabel() { return UI_Label_getWidgetLabel(nativePtr); }
		}
		}
		namespace UI {
		public class ProgressBar : ElementWidget {
			public ProgressBar(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(ProgressBar other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_ProgressBar_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setBackgroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetBackgroundMaterial(Material material) => UI_ProgressBar_setBackgroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_ProgressBar_getBackgroundMaterial(IntPtr instance);
			public Material GetBackgroundMaterial() { return UI_ProgressBar_getBackgroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setBackgroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetBackgroundTexture(string texture_path) => UI_ProgressBar_setBackgroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setBackgroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetBackgroundTexture(Texture texture) => UI_ProgressBar_setBackgroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_ProgressBar_getBackgroundTexture(IntPtr instance);
			public string GetBackgroundTexture() { return UI_ProgressBar_getBackgroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setBackgroundColor(IntPtr instance, in vec4 color);
			public void SetBackgroundColor(in vec4 color) => UI_ProgressBar_setBackgroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_getBackgroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundColor() { vec4 out_ret; UI_ProgressBar_getBackgroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setForegroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetForegroundMaterial(Material material) => UI_ProgressBar_setForegroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_ProgressBar_getForegroundMaterial(IntPtr instance);
			public Material GetForegroundMaterial() { return UI_ProgressBar_getForegroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setForegroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetForegroundTexture(string texture_path) => UI_ProgressBar_setForegroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setForegroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetForegroundTexture(Texture texture) => UI_ProgressBar_setForegroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_ProgressBar_getForegroundTexture(IntPtr instance);
			public string GetForegroundTexture() { return UI_ProgressBar_getForegroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setForegroundColor(IntPtr instance, in vec4 color);
			public void SetForegroundColor(in vec4 color) => UI_ProgressBar_setForegroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_getForegroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetForegroundColor() { vec4 out_ret; UI_ProgressBar_getForegroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ProgressBar_setValue(IntPtr instance, float value);
			public void SetValue(float value) => UI_ProgressBar_setValue(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_ProgressBar_getValue(IntPtr instance);
			public float GetValue() { return UI_ProgressBar_getValue(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_ProgressBar_getEventProgressBarChangedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ProgressBar_getEventProgressBarChangedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ProgressBar_getEventProgressBarChangedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_ProgressBar_getEventProgressBarChangedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ProgressBar_getEventProgressBarChangedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_ProgressBar_getEventProgressBarChangedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ProgressBarMarshaler))] UI.ProgressBar v0);
			private static readonly int UI_ProgressBar_getEventProgressBarChanged_id = "UI_ProgressBar_getEventProgressBarChanged_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.ProgressBar> event_getEventProgressBarChanged = null;
			public Wrapper.Event<UI.ProgressBar> EventProgressBarChanged
			{
				get
				{
					if (event_getEventProgressBarChanged == null)
					{
						event_getEventProgressBarChanged = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.ProgressBar>>(nativePtr, UI_ProgressBar_getEventProgressBarChanged_id, UI_ProgressBar_setDestroyCallback);
						if (event_getEventProgressBarChanged == null)
							throw new EventCreateException("Can't create UI.ProgressBar.EventProgressBarChanged event");
					}
			
					if (!event_getEventProgressBarChanged.IsInit)
					{
						UI_ProgressBar_getEventProgressBarChangedDelegate d = event_getEventProgressBarChanged.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventProgressBarChanged.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_ProgressBar_getEventProgressBarChangedIsEnabled,
							UI_ProgressBar_getEventProgressBarChangedSetEnabled,
							UI_ProgressBar_getEventProgressBarChangedConnect,
							UI_ProgressBar_getEventProgressBarChangedDisconnect,
							UI_ProgressBar_getEventProgressBarChangedEmpty
						));
					}
			
					return event_getEventProgressBarChanged;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_ProgressBar_getWidgetSpriteShaderBackground(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShaderBackground() { return UI_ProgressBar_getWidgetSpriteShaderBackground(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_ProgressBar_getWidgetSpriteShaderForeground(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShaderForeground() { return UI_ProgressBar_getWidgetSpriteShaderForeground(nativePtr); }
		}
		}
		namespace UI {
		public class Scroll : ElementFocusable {
			public Scroll(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(Scroll other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}

			public enum DIRECTION {
				LEFT_TO_RIGHT,
				RIGHT_TO_LEFT,
				TOP_TO_BOTTOM,
				BOTTOM_TO_TOP,
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Scroll_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setBackgroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetBackgroundMaterial(Material material) => UI_Scroll_setBackgroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_Scroll_getBackgroundMaterial(IntPtr instance);
			public Material GetBackgroundMaterial() { return UI_Scroll_getBackgroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setBackgroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetBackgroundTexture(string texture_path) => UI_Scroll_setBackgroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setBackgroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetBackgroundTexture(Texture texture) => UI_Scroll_setBackgroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Scroll_getBackgroundTexture(IntPtr instance);
			public string GetBackgroundTexture() { return UI_Scroll_getBackgroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setBackgroundColor(IntPtr instance, in vec4 color);
			public void SetBackgroundColor(in vec4 color) => UI_Scroll_setBackgroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_getBackgroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundColor() { vec4 out_ret; UI_Scroll_getBackgroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setHandleMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetHandleMaterial(Material material) => UI_Scroll_setHandleMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_Scroll_getHandleMaterial(IntPtr instance);
			public Material GetHandleMaterial() { return UI_Scroll_getHandleMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setHandleTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetHandleTexture(string texture_path) => UI_Scroll_setHandleTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setHandleTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetHandleTexture(Texture texture) => UI_Scroll_setHandleTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Scroll_getHandleTexture(IntPtr instance);
			public string GetHandleTexture() { return UI_Scroll_getHandleTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setHandleColor(IntPtr instance, in vec4 color);
			public void SetHandleColor(in vec4 color) => UI_Scroll_setHandleColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_getHandleColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetHandleColor() { vec4 out_ret; UI_Scroll_getHandleColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setDirection(IntPtr instance, int direction);
			public void SetDirection(Scroll.DIRECTION direction) => UI_Scroll_setDirection(nativePtr, (int)direction);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Scroll_getDirection(IntPtr instance);
			public DIRECTION GetDirection() { return (Scroll.DIRECTION)UI_Scroll_getDirection(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setValue(IntPtr instance, float value);
			public void SetValue(float value) => UI_Scroll_setValue(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Scroll_getValue(IntPtr instance);
			public float GetValue() { return UI_Scroll_getValue(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setScrollSize(IntPtr instance, float value);
			public void SetScrollSize(float value) => UI_Scroll_setScrollSize(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Scroll_getScrollSize(IntPtr instance);
			public float GetScrollSize() { return UI_Scroll_getScrollSize(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Scroll_setNumberOfSteps(IntPtr instance, int steps);
			public void SetNumberOfSteps(int steps) => UI_Scroll_setNumberOfSteps(nativePtr, steps);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Scroll_getNumberOfSteps(IntPtr instance);
			public int GetNumberOfSteps() { return UI_Scroll_getNumberOfSteps(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Scroll_getEventScrollChangedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Scroll_getEventScrollChangedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Scroll_getEventScrollChangedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Scroll_getEventScrollChangedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Scroll_getEventScrollChangedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Scroll_getEventScrollChangedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ScrollMarshaler))] UI.Scroll v0);
			private static readonly int UI_Scroll_getEventScrollChanged_id = "UI_Scroll_getEventScrollChanged_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Scroll> event_getEventScrollChanged = null;
			public Wrapper.Event<UI.Scroll> EventScrollChanged
			{
				get
				{
					if (event_getEventScrollChanged == null)
					{
						event_getEventScrollChanged = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Scroll>>(nativePtr, UI_Scroll_getEventScrollChanged_id, UI_Scroll_setDestroyCallback);
						if (event_getEventScrollChanged == null)
							throw new EventCreateException("Can't create UI.Scroll.EventScrollChanged event");
					}
			
					if (!event_getEventScrollChanged.IsInit)
					{
						UI_Scroll_getEventScrollChangedDelegate d = event_getEventScrollChanged.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventScrollChanged.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Scroll_getEventScrollChangedIsEnabled,
							UI_Scroll_getEventScrollChangedSetEnabled,
							UI_Scroll_getEventScrollChangedConnect,
							UI_Scroll_getEventScrollChangedDisconnect,
							UI_Scroll_getEventScrollChangedEmpty
						));
					}
			
					return event_getEventScrollChanged;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_Scroll_getWidgetSpriteShaderBackground(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShaderBackground() { return UI_Scroll_getWidgetSpriteShaderBackground(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_Scroll_getWidgetSpriteShaderHandle(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShaderHandle() { return UI_Scroll_getWidgetSpriteShaderHandle(nativePtr); }
		}
		}
		namespace UI {
		public class ScrollBox : ElementWidget {
			public ScrollBox(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(ScrollBox other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}

			public enum SCROLL_MODE {
				NONE,
				AUTO_HIDE,
				ALWAYS_VISIBLE,
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_ScrollBox_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_setHorizontalScrollMode(IntPtr instance, int mode);
			public void SetHorizontalScrollMode(ScrollBox.SCROLL_MODE mode) => UI_ScrollBox_setHorizontalScrollMode(nativePtr, (int)mode);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_ScrollBox_getHorizontalScrollMode(IntPtr instance);
			public SCROLL_MODE GetHorizontalScrollMode() { return (ScrollBox.SCROLL_MODE)UI_ScrollBox_getHorizontalScrollMode(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_setVerticalScrollMode(IntPtr instance, int mode);
			public void SetVerticalScrollMode(ScrollBox.SCROLL_MODE mode) => UI_ScrollBox_setVerticalScrollMode(nativePtr, (int)mode);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_ScrollBox_getVerticalScrollMode(IntPtr instance);
			public SCROLL_MODE GetVerticalScrollMode() { return (ScrollBox.SCROLL_MODE)UI_ScrollBox_getVerticalScrollMode(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_setBackgroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetBackgroundMaterial(Material material) => UI_ScrollBox_setBackgroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_ScrollBox_getBackgroundMaterial(IntPtr instance);
			public Material GetBackgroundMaterial() { return UI_ScrollBox_getBackgroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_setBackgroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetBackgroundTexture(string texture_path) => UI_ScrollBox_setBackgroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_setBackgroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetBackgroundTexture(Texture texture) => UI_ScrollBox_setBackgroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_ScrollBox_getBackgroundTexture(IntPtr instance);
			public string GetBackgroundTexture() { return UI_ScrollBox_getBackgroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_setBackgroundUV(IntPtr instance, in vec4 uv);
			public void SetBackgroundUV(in vec4 uv) => UI_ScrollBox_setBackgroundUV(nativePtr, uv);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_setBackgroundUV_2(IntPtr instance, float u0, float v0, float u1, float v1);
			public void SetBackgroundUV(float u0, float v0, float u1, float v1) => UI_ScrollBox_setBackgroundUV_2(nativePtr, u0, v0, u1, v1);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_getBackgroundUV(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundUV() { vec4 out_ret; UI_ScrollBox_getBackgroundUV(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_setBackgroundColor(IntPtr instance, in vec4 color);
			public void SetBackgroundColor(in vec4 color) => UI_ScrollBox_setBackgroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ScrollBox_getBackgroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundColor() { vec4 out_ret; UI_ScrollBox_getBackgroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_ScrollBox_getWidgetBackground(IntPtr instance);
			public WidgetSpriteShader GetWidgetBackground() { return UI_ScrollBox_getWidgetBackground(nativePtr); }
		}
		}
		namespace UI {
		public class Slider : ElementFocusable {
			public Slider(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(Slider other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}

			public enum DIRECTION {
				LEFT_TO_RIGHT,
				RIGHT_TO_LEFT,
				TOP_TO_BOTTOM,
				BOTTOM_TO_TOP,
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Slider_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setBackgroundHeight(IntPtr instance, float percent);
			public void SetBackgroundHeight(float percent) => UI_Slider_setBackgroundHeight(nativePtr, percent);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Slider_getBackgroundHeight(IntPtr instance);
			public float GetBackgroundHeight() { return UI_Slider_getBackgroundHeight(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setBackgroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetBackgroundMaterial(Material material) => UI_Slider_setBackgroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_Slider_getBackgroundMaterial(IntPtr instance);
			public Material GetBackgroundMaterial() { return UI_Slider_getBackgroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setBackgroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetBackgroundTexture(string texture_path) => UI_Slider_setBackgroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setBackgroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetBackgroundTexture(Texture texture) => UI_Slider_setBackgroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Slider_getBackgroundTexture(IntPtr instance);
			public string GetBackgroundTexture() { return UI_Slider_getBackgroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setBackgroundColor(IntPtr instance, in vec4 color);
			public void SetBackgroundColor(in vec4 color) => UI_Slider_setBackgroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_getBackgroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundColor() { vec4 out_ret; UI_Slider_getBackgroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setForegroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetForegroundMaterial(Material material) => UI_Slider_setForegroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_Slider_getForegroundMaterial(IntPtr instance);
			public Material GetForegroundMaterial() { return UI_Slider_getForegroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setForegroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetForegroundTexture(string texture_path) => UI_Slider_setForegroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setForegroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetForegroundTexture(Texture texture) => UI_Slider_setForegroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Slider_getForegroundTexture(IntPtr instance);
			public string GetForegroundTexture() { return UI_Slider_getForegroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setForegroundColor(IntPtr instance, in vec4 color);
			public void SetForegroundColor(in vec4 color) => UI_Slider_setForegroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_getForegroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetForegroundColor() { vec4 out_ret; UI_Slider_getForegroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setHandleWidth(IntPtr instance, float percent);
			public void SetHandleWidth(float percent) => UI_Slider_setHandleWidth(nativePtr, percent);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Slider_getHandleWidth(IntPtr instance);
			public float GetHandleWidth() { return UI_Slider_getHandleWidth(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setHandleMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetHandleMaterial(Material material) => UI_Slider_setHandleMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_Slider_getHandleMaterial(IntPtr instance);
			public Material GetHandleMaterial() { return UI_Slider_getHandleMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setHandleTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetHandleTexture(string texture_path) => UI_Slider_setHandleTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setHandleTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetHandleTexture(Texture texture) => UI_Slider_setHandleTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Slider_getHandleTexture(IntPtr instance);
			public string GetHandleTexture() { return UI_Slider_getHandleTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setHandleColor(IntPtr instance, in vec4 color);
			public void SetHandleColor(in vec4 color) => UI_Slider_setHandleColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_getHandleColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetHandleColor() { vec4 out_ret; UI_Slider_getHandleColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setDirection(IntPtr instance, int direction);
			public void SetDirection(Slider.DIRECTION direction) => UI_Slider_setDirection(nativePtr, (int)direction);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Slider_getDirection(IntPtr instance);
			public DIRECTION GetDirection() { return (Slider.DIRECTION)UI_Slider_getDirection(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setMinValue(IntPtr instance, float value);
			public void SetMinValue(float value) => UI_Slider_setMinValue(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Slider_getMinValue(IntPtr instance);
			public float GetMinValue() { return UI_Slider_getMinValue(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setMaxValue(IntPtr instance, float value);
			public void SetMaxValue(float value) => UI_Slider_setMaxValue(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Slider_getMaxValue(IntPtr instance);
			public float GetMaxValue() { return UI_Slider_getMaxValue(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setWholeNumbers(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool enabled);
			public void SetWholeNumbers(bool enabled) => UI_Slider_setWholeNumbers(nativePtr, enabled);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Slider_isWholeNumbers(IntPtr instance);
			public bool IsWholeNumbers() { return UI_Slider_isWholeNumbers(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Slider_setValue(IntPtr instance, float value);
			public void SetValue(float value) => UI_Slider_setValue(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Slider_getValue(IntPtr instance);
			public float GetValue() { return UI_Slider_getValue(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_Slider_getEventSliderChangedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Slider_getEventSliderChangedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Slider_getEventSliderChangedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_Slider_getEventSliderChangedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Slider_getEventSliderChangedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_Slider_getEventSliderChangedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_SliderMarshaler))] UI.Slider v0);
			private static readonly int UI_Slider_getEventSliderChanged_id = "UI_Slider_getEventSliderChanged_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.Slider> event_getEventSliderChanged = null;
			public Wrapper.Event<UI.Slider> EventSliderChanged
			{
				get
				{
					if (event_getEventSliderChanged == null)
					{
						event_getEventSliderChanged = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.Slider>>(nativePtr, UI_Slider_getEventSliderChanged_id, UI_Slider_setDestroyCallback);
						if (event_getEventSliderChanged == null)
							throw new EventCreateException("Can't create UI.Slider.EventSliderChanged event");
					}
			
					if (!event_getEventSliderChanged.IsInit)
					{
						UI_Slider_getEventSliderChangedDelegate d = event_getEventSliderChanged.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventSliderChanged.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_Slider_getEventSliderChangedIsEnabled,
							UI_Slider_getEventSliderChangedSetEnabled,
							UI_Slider_getEventSliderChangedConnect,
							UI_Slider_getEventSliderChangedDisconnect,
							UI_Slider_getEventSliderChangedEmpty
						));
					}
			
					return event_getEventSliderChanged;
				}
			}

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_Slider_getWidgetSpriteShaderBackground(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShaderBackground() { return UI_Slider_getWidgetSpriteShaderBackground(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_Slider_getWidgetSpriteShaderForeground(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShaderForeground() { return UI_Slider_getWidgetSpriteShaderForeground(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_Slider_getWidgetSpriteShaderHandle(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShaderHandle() { return UI_Slider_getWidgetSpriteShaderHandle(nativePtr); }
		}
		}
		namespace UI {
		public class Sprite : ElementWidget {
			public Sprite(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(Sprite other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Sprite_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_setTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetTexture(string texture_path) => UI_Sprite_setTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_setTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetTexture(Texture texture) => UI_Sprite_setTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Sprite_getTexture(IntPtr instance);
			public string GetTexture() { return UI_Sprite_getTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_setUV(IntPtr instance, in vec4 uv);
			public void SetUV(in vec4 uv) => UI_Sprite_setUV(nativePtr, uv);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_setUV_2(IntPtr instance, float u0, float v0, float u1, float v1);
			public void SetUV(float u0, float v0, float u1, float v1) => UI_Sprite_setUV_2(nativePtr, u0, v0, u1, v1);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_getUV(IntPtr instance, out vec4 out_ret);
			public vec4 GetUV() { vec4 out_ret; UI_Sprite_getUV(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_setColor(IntPtr instance, in vec4 color);
			public void SetColor(in vec4 color) => UI_Sprite_setColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_getColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetColor() { vec4 out_ret; UI_Sprite_getColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_setFixedRatio(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool in_fixed_ratio);
			public void SetFixedRatio(bool in_fixed_ratio) => UI_Sprite_setFixedRatio(nativePtr, in_fixed_ratio);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Sprite_isFixedRatio(IntPtr instance);
			public bool IsFixedRatio() { return UI_Sprite_isFixedRatio(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Sprite_setRotation(IntPtr instance, float angle_deg);
			public void SetRotation(float angle_deg) => UI_Sprite_setRotation(nativePtr, angle_deg);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Sprite_getRotation(IntPtr instance);
			public float GetRotation() { return UI_Sprite_getRotation(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteMarshaler))] private static extern WidgetSprite UI_Sprite_getWidgetSprite(IntPtr instance);
			public WidgetSprite GetWidgetSprite() { return UI_Sprite_getWidgetSprite(nativePtr); }
		}
		}
		namespace UI {
		public class SpriteShader : ElementWidget {
			public SpriteShader(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(SpriteShader other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_SpriteShader_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_setMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetMaterial(Material material) => UI_SpriteShader_setMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_SpriteShader_getMaterial(IntPtr instance);
			public Material GetMaterial() { return UI_SpriteShader_getMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_setTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetTexture(string texture_path) => UI_SpriteShader_setTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_setTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetTexture(Texture texture) => UI_SpriteShader_setTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_SpriteShader_getTexture(IntPtr instance);
			public string GetTexture() { return UI_SpriteShader_getTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_setUV(IntPtr instance, in vec4 uv);
			public void SetUV(in vec4 uv) => UI_SpriteShader_setUV(nativePtr, uv);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_setUV_2(IntPtr instance, float u0, float v0, float u1, float v1);
			public void SetUV(float u0, float v0, float u1, float v1) => UI_SpriteShader_setUV_2(nativePtr, u0, v0, u1, v1);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_getUV(IntPtr instance, out vec4 out_ret);
			public vec4 GetUV() { vec4 out_ret; UI_SpriteShader_getUV(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_setColor(IntPtr instance, in vec4 color);
			public void SetColor(in vec4 color) => UI_SpriteShader_setColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_getColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetColor() { vec4 out_ret; UI_SpriteShader_getColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_setFixedRatio(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool in_fixed_ratio);
			public void SetFixedRatio(bool in_fixed_ratio) => UI_SpriteShader_setFixedRatio(nativePtr, in_fixed_ratio);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_SpriteShader_isFixedRatio(IntPtr instance);
			public bool IsFixedRatio() { return UI_SpriteShader_isFixedRatio(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_SpriteShader_setRotation(IntPtr instance, float angle_deg);
			public void SetRotation(float angle_deg) => UI_SpriteShader_setRotation(nativePtr, angle_deg);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_SpriteShader_getRotation(IntPtr instance);
			public float GetRotation() { return UI_SpriteShader_getRotation(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_SpriteShader_getWidgetSpriteShader(IntPtr instance);
			public WidgetSpriteShader GetWidgetSpriteShader() { return UI_SpriteShader_getWidgetSpriteShader(nativePtr); }
		}
		}
		namespace UI {
		public class Table : Element {
			public Table(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(Table other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Table_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Table_setMaxColumns(IntPtr instance, int value);
			public void SetMaxColumns(int value) => UI_Table_setMaxColumns(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Table_getMaxColumns(IntPtr instance);
			public int GetMaxColumns() { return UI_Table_getMaxColumns(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Table_setMinCellSize(IntPtr instance, in vec2 min_size);
			public void SetMinCellSize(in vec2 min_size) => UI_Table_setMinCellSize(nativePtr, min_size);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Table_getMinCellSize(IntPtr instance, out vec2 out_ret);
			public vec2 GetMinCellSize() { vec2 out_ret; UI_Table_getMinCellSize(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Table_setMaxCellSize(IntPtr instance, in vec2 max_size);
			public void SetMaxCellSize(in vec2 max_size) => UI_Table_setMaxCellSize(nativePtr, max_size);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Table_getMaxCellSize(IntPtr instance, out vec2 out_ret);
			public vec2 GetMaxCellSize() { vec2 out_ret; UI_Table_getMaxCellSize(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Table_setSpacing(IntPtr instance, float value);
			public void SetSpacing(float value) => UI_Table_setSpacing(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern float UI_Table_getSpacing(IntPtr instance);
			public float GetSpacing() { return UI_Table_getSpacing(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Table_useScreenSpacing(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool value);
			public void UseScreenSpacing(bool value) => UI_Table_useScreenSpacing(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Table_isScreenSpacing(IntPtr instance);
			public bool IsScreenSpacing() { return UI_Table_isScreenSpacing(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Table_getNumColumns(IntPtr instance);
			public int GetNumColumns() { return UI_Table_getNumColumns(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_Table_getNumRows(IntPtr instance);
			public int GetNumRows() { return UI_Table_getNumRows(nativePtr); }
		}
		}
		namespace UI {
		public class Window : ElementWidget {
			public Window(IntPtr ptr) : base(ptr) => nativePtr = ptr;

			public bool Equals(Window other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_Window_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_setMoveable(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool value);
			public void SetMoveable(bool value) => UI_Window_setMoveable(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Window_isMoveable(IntPtr instance);
			public bool IsMoveable() { return UI_Window_isMoveable(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_setSizeable(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool value);
			public void SetSizeable(bool value) => UI_Window_setSizeable(nativePtr, value);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_Window_isSizeable(IntPtr instance);
			public bool IsSizeable() { return UI_Window_isSizeable(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_setBackgroundMaterial(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] Material material);
			public void SetBackgroundMaterial(Material material) => UI_Window_setBackgroundMaterial(nativePtr, material);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.MaterialMarshaler))] private static extern Material UI_Window_getBackgroundMaterial(IntPtr instance);
			public Material GetBackgroundMaterial() { return UI_Window_getBackgroundMaterial(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_setBackgroundTexture(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string texture_path);
			public void SetBackgroundTexture(string texture_path) => UI_Window_setBackgroundTexture(nativePtr, texture_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_setBackgroundTexture_2(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.TextureMarshaler))] Texture texture);
			public void SetBackgroundTexture(Texture texture) => UI_Window_setBackgroundTexture_2(nativePtr, texture);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_Window_getBackgroundTexture(IntPtr instance);
			public string GetBackgroundTexture() { return UI_Window_getBackgroundTexture(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_setBackgroundUV(IntPtr instance, in vec4 uv);
			public void SetBackgroundUV(in vec4 uv) => UI_Window_setBackgroundUV(nativePtr, uv);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_setBackgroundUV_2(IntPtr instance, float u0, float v0, float u1, float v1);
			public void SetBackgroundUV(float u0, float v0, float u1, float v1) => UI_Window_setBackgroundUV_2(nativePtr, u0, v0, u1, v1);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_getBackgroundUV(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundUV() { vec4 out_ret; UI_Window_getBackgroundUV(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_setBackgroundColor(IntPtr instance, in vec4 color);
			public void SetBackgroundColor(in vec4 color) => UI_Window_setBackgroundColor(nativePtr, color);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_Window_getBackgroundColor(IntPtr instance, out vec4 out_ret);
			public vec4 GetBackgroundColor() { vec4 out_ret; UI_Window_getBackgroundColor(nativePtr, out out_ret); return out_ret; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Wrapper.WidgetSpriteShaderMarshaler))] private static extern WidgetSpriteShader UI_Window_getWidgetBackground(IntPtr instance);
			public WidgetSpriteShader GetWidgetBackground() { return UI_Window_getWidgetBackground(nativePtr); }
		}
		}
		namespace UI {
		public class ButtonShowElement {
			protected IntPtr nativePtr;
			public ButtonShowElement(IntPtr ptr) => nativePtr = ptr;
			public IntPtr GetPtr() { return nativePtr; }

			public static bool operator ==(ButtonShowElement left, ButtonShowElement right)
			{
				if (ReferenceEquals(left, null))
				{
					if (ReferenceEquals(right, null))
						return true; // null == null - true
					return false; // only left side is null
				}
				return left.Equals(right);
			}
			public static bool operator !=(ButtonShowElement left, ButtonShowElement right) { return !(left == right); }
			public static implicit operator bool(ButtonShowElement obj) { return !ReferenceEquals(obj, null) && obj.nativePtr != 0; }
			public bool Equals(ButtonShowElement other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			public override bool Equals(object obj) { return this.Equals(obj as ButtonShowElement); }
			public override int GetHashCode() { return nativePtr.GetHashCode(); }
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_ButtonShowElement_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ButtonShowElement_setShow(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool value, [MarshalAs(UnmanagedType.U1)] bool instant);
			public void SetShow(bool value, bool instant = false) => UI_ButtonShowElement_setShow(nativePtr, value, instant);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ButtonShowElement_isShow(IntPtr instance);
			public bool IsShow() { return UI_ButtonShowElement_isShow(nativePtr); }
		}
		}
		namespace UI {
		public class RadioButtonGroup {
			protected IntPtr nativePtr;
			public RadioButtonGroup(IntPtr ptr) => nativePtr = ptr;
			public IntPtr GetPtr() { return nativePtr; }

			public static bool operator ==(RadioButtonGroup left, RadioButtonGroup right)
			{
				if (ReferenceEquals(left, null))
				{
					if (ReferenceEquals(right, null))
						return true; // null == null - true
					return false; // only left side is null
				}
				return left.Equals(right);
			}
			public static bool operator !=(RadioButtonGroup left, RadioButtonGroup right) { return !(left == right); }
			public static implicit operator bool(RadioButtonGroup obj) { return !ReferenceEquals(obj, null) && obj.nativePtr != 0; }
			public bool Equals(RadioButtonGroup other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			public override bool Equals(object obj) { return this.Equals(obj as RadioButtonGroup); }
			public override int GetHashCode() { return nativePtr.GetHashCode(); }
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_RadioButtonGroup_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_RadioButtonGroup_selectCheckBox(IntPtr instance, IntPtr checkbox);
			public bool SelectCheckBox(UI.CheckBox checkbox) { return UI_RadioButtonGroup_selectCheckBox(nativePtr, checkbox.GetPtr()); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_RadioButtonGroup_selectCheckBox_2(IntPtr instance, int index);
			public bool SelectCheckBox(int index) { return UI_RadioButtonGroup_selectCheckBox_2(nativePtr, index); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_RadioButtonGroup_getSelectedCheckBoxIndex(IntPtr instance);
			public int GetSelectedCheckBoxIndex() { return UI_RadioButtonGroup_getSelectedCheckBoxIndex(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern IntPtr UI_RadioButtonGroup_getSelectedCheckBox(IntPtr instance);
			public UI.CheckBox GetSelectedCheckBox() { IntPtr p = UI_RadioButtonGroup_getSelectedCheckBox(nativePtr); if (p != IntPtr.Zero) return Wrapper.GetDerivedClass<UI.CheckBox>(p, Wrapper.UI_CheckBox_getClassName(p)); else return null; }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_RadioButtonGroup_getEventChangedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_RadioButtonGroup_getEventChangedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_RadioButtonGroup_getEventChangedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_RadioButtonGroup_getEventChangedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_RadioButtonGroup_getEventChangedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_RadioButtonGroup_getEventChangedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_RadioButtonGroupMarshaler))] UI.RadioButtonGroup v0);
			private static readonly int UI_RadioButtonGroup_getEventChanged_id = "UI_RadioButtonGroup_getEventChanged_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.RadioButtonGroup> event_getEventChanged = null;
			public Wrapper.Event<UI.RadioButtonGroup> EventChanged
			{
				get
				{
					if (event_getEventChanged == null)
					{
						event_getEventChanged = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.RadioButtonGroup>>(nativePtr, UI_RadioButtonGroup_getEventChanged_id, UI_RadioButtonGroup_setDestroyCallback);
						if (event_getEventChanged == null)
							throw new EventCreateException("Can't create UI.RadioButtonGroup.EventChanged event");
					}
			
					if (!event_getEventChanged.IsInit)
					{
						UI_RadioButtonGroup_getEventChangedDelegate d = event_getEventChanged.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventChanged.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_RadioButtonGroup_getEventChangedIsEnabled,
							UI_RadioButtonGroup_getEventChangedSetEnabled,
							UI_RadioButtonGroup_getEventChangedConnect,
							UI_RadioButtonGroup_getEventChangedDisconnect,
							UI_RadioButtonGroup_getEventChangedEmpty
						));
					}
			
					return event_getEventChanged;
				}
			}
		}
		}
		namespace UI {
		public class ToggledButton {
			protected IntPtr nativePtr;
			public ToggledButton(IntPtr ptr) => nativePtr = ptr;
			public IntPtr GetPtr() { return nativePtr; }

			public static bool operator ==(ToggledButton left, ToggledButton right)
			{
				if (ReferenceEquals(left, null))
				{
					if (ReferenceEquals(right, null))
						return true; // null == null - true
					return false; // only left side is null
				}
				return left.Equals(right);
			}
			public static bool operator !=(ToggledButton left, ToggledButton right) { return !(left == right); }
			public static implicit operator bool(ToggledButton obj) { return !ReferenceEquals(obj, null) && obj.nativePtr != 0; }
			public bool Equals(ToggledButton other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			public override bool Equals(object obj) { return this.Equals(obj as ToggledButton); }
			public override int GetHashCode() { return nativePtr.GetHashCode(); }
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_ToggledButton_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_ToggledButton_setToggled(IntPtr instance, [MarshalAs(UnmanagedType.U1)] bool toggled);
			public void SetToggled(bool toggled) => UI_ToggledButton_setToggled(nativePtr, toggled);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ToggledButton_isToggled(IntPtr instance);
			public bool IsToggled() { return UI_ToggledButton_isToggled(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_ToggledButton_getEventChangedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ToggledButton_getEventChangedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ToggledButton_getEventChangedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_ToggledButton_getEventChangedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_ToggledButton_getEventChangedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_ToggledButton_getEventChangedDelegate([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Wrapper.UI_ToggledButtonMarshaler))] UI.ToggledButton v0);
			private static readonly int UI_ToggledButton_getEventChanged_id = "UI_ToggledButton_getEventChanged_id".GetHashCode();
			private Wrapper.ToolkitEvent<UI.ToggledButton> event_getEventChanged = null;
			public Wrapper.Event<UI.ToggledButton> EventChanged
			{
				get
				{
					if (event_getEventChanged == null)
					{
						event_getEventChanged = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent<UI.ToggledButton>>(nativePtr, UI_ToggledButton_getEventChanged_id, UI_ToggledButton_setDestroyCallback);
						if (event_getEventChanged == null)
							throw new EventCreateException("Can't create UI.ToggledButton.EventChanged event");
					}
			
					if (!event_getEventChanged.IsInit)
					{
						UI_ToggledButton_getEventChangedDelegate d = event_getEventChanged.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventChanged.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_ToggledButton_getEventChangedIsEnabled,
							UI_ToggledButton_getEventChangedSetEnabled,
							UI_ToggledButton_getEventChangedConnect,
							UI_ToggledButton_getEventChangedDisconnect,
							UI_ToggledButton_getEventChangedEmpty
						));
					}
			
					return event_getEventChanged;
				}
			}
		}
		}
		namespace UI {
		public class LoadLocalization {
			protected IntPtr nativePtr;
			public LoadLocalization(IntPtr ptr) => nativePtr = ptr;
			public IntPtr GetPtr() { return nativePtr; }

			public static bool operator ==(LoadLocalization left, LoadLocalization right)
			{
				if (ReferenceEquals(left, null))
				{
					if (ReferenceEquals(right, null))
						return true; // null == null - true
					return false; // only left side is null
				}
				return left.Equals(right);
			}
			public static bool operator !=(LoadLocalization left, LoadLocalization right) { return !(left == right); }
			public static implicit operator bool(LoadLocalization obj) { return !ReferenceEquals(obj, null) && obj.nativePtr != 0; }
			public bool Equals(LoadLocalization other)
			{
				if (ReferenceEquals(other, null)) return false;
				return (nativePtr == other.nativePtr);
			}
			public override bool Equals(object obj) { return this.Equals(obj as LoadLocalization); }
			public override int GetHashCode() { return nativePtr.GetHashCode(); }
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] static extern void UI_LoadLocalization_setDestroyCallback(IntPtr instance, IntPtr func);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_LoadLocalization_clear(IntPtr instance);
			public void Clear() => UI_LoadLocalization_clear(nativePtr);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_LoadLocalization_appendDirectory(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string directory_path);
			public void AppendDirectory(string directory_path) => UI_LoadLocalization_appendDirectory(nativePtr, directory_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_LoadLocalization_appendFile(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string file_path);
			public void AppendFile(string file_path) => UI_LoadLocalization_appendFile(nativePtr, file_path);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern int UI_LoadLocalization_getNumLanguages(IntPtr instance);
			public int GetNumLanguages() { return UI_LoadLocalization_getNumLanguages(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_LoadLocalization_getLanguage(IntPtr instance, int index);
			public string GetLanguage(int index) { return UI_LoadLocalization_getLanguage(nativePtr, index); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			private static extern void UI_LoadLocalization_setLanguage(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string name);
			public void SetLanguage(string name) => UI_LoadLocalization_setLanguage(nativePtr, name);

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_LoadLocalization_getLanguage_2(IntPtr instance);
			public string GetLanguage() { return UI_LoadLocalization_getLanguage_2(nativePtr); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)]
			[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8ReturnMarshaler))] private static extern string UI_LoadLocalization_get(IntPtr instance, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(Unigine.Toolkit.Wrapper.UTF8InputMarshaler))] string key);
			public string Get(string key) { return UI_LoadLocalization_get(nativePtr, key); }

			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern IntPtr UI_LoadLocalization_getEventLanguageChangedConnect(IntPtr ptr, IntPtr func);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_LoadLocalization_getEventLanguageChangedDisconnect(IntPtr ptr, IntPtr connection_id);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_LoadLocalization_getEventLanguageChangedIsEnabled(IntPtr ptr);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] private static extern void UI_LoadLocalization_getEventLanguageChangedSetEnabled(IntPtr ptr, bool mode);
			[DllImport(Wrapper.DllName, CallingConvention = Wrapper.DllCall)] [return: MarshalAs(UnmanagedType.U1)] private static extern bool UI_LoadLocalization_getEventLanguageChangedEmpty(IntPtr ptr);
			[UnmanagedFunctionPointer(Wrapper.DllCall)] private delegate void UI_LoadLocalization_getEventLanguageChangedDelegate();
			private static readonly int UI_LoadLocalization_getEventLanguageChanged_id = "UI_LoadLocalization_getEventLanguageChanged_id".GetHashCode();
			private Wrapper.ToolkitEvent event_getEventLanguageChanged = null;
			public Wrapper.Event EventLanguageChanged
			{
				get
				{
					if (event_getEventLanguageChanged == null)
					{
						event_getEventLanguageChanged = Wrapper.ToolkitData.GetData<Wrapper.ToolkitEvent>(nativePtr, UI_LoadLocalization_getEventLanguageChanged_id, UI_LoadLocalization_setDestroyCallback);
						if (event_getEventLanguageChanged == null)
							throw new EventCreateException("Can't create UI.LoadLocalization.EventLanguageChanged event");
					}
			
					if (!event_getEventLanguageChanged.IsInit)
					{
						UI_LoadLocalization_getEventLanguageChangedDelegate d = event_getEventLanguageChanged.Run;
						GCHandle handle = GCHandle.Alloc(d);
						event_getEventLanguageChanged.Init(new Wrapper.ToolkitEventHelper(
							nativePtr,
							handle,
							Marshal.GetFunctionPointerForDelegate(d),
							UI_LoadLocalization_getEventLanguageChangedIsEnabled,
							UI_LoadLocalization_getEventLanguageChangedSetEnabled,
							UI_LoadLocalization_getEventLanguageChangedConnect,
							UI_LoadLocalization_getEventLanguageChangedDisconnect,
							UI_LoadLocalization_getEventLanguageChangedEmpty
						));
					}
			
					return event_getEventLanguageChanged;
				}
			}
		}
		}
	}
}