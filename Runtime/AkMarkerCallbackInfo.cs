// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;

public class AkMarkerCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr;

	public string strLabel
	{
		get
{return default(string);}	}

	internal AkMarkerCallbackInfo(IntPtr cPtr, bool cMemoryOwn) : base(AkSoundEnginePINVOKE.CSharp_AkMarkerCallbackInfo_SWIGUpcast(cPtr), cMemoryOwn)
{}
	public override void Dispose()
{}
	public AkMarkerCallbackInfo() : this(AkSoundEnginePINVOKE.CSharp_new_AkMarkerCallbackInfo(), true)
{}}
