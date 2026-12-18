// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;

public class AkObjectInfoArray : AkBaseArray<AkObjectInfo>
{
	protected override int StructureSize
	{
		get
{return default;}}

	public AkObjectInfoArray(int count) : base(count)
{}
	protected override AkObjectInfo CreateNewReferenceFromIntPtr(IntPtr address)
{return default;}	protected override void CloneIntoReferenceFromIntPtr(IntPtr address, AkObjectInfo other)
{}}
