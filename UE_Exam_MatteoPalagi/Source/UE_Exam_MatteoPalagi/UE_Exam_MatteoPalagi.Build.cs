// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class UE_Exam_MatteoPalagi : ModuleRules
{
	public UE_Exam_MatteoPalagi(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] { "Core", "CoreUObject", "Engine", "InputCore", "EnhancedInput" });
	}
}
