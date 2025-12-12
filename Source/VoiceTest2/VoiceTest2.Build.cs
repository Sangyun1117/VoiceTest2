// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class VoiceTest2 : ModuleRules
{
	public VoiceTest2(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"VoiceTest2",
			"VoiceTest2/Variant_Platforming",
			"VoiceTest2/Variant_Platforming/Animation",
			"VoiceTest2/Variant_Combat",
			"VoiceTest2/Variant_Combat/AI",
			"VoiceTest2/Variant_Combat/Animation",
			"VoiceTest2/Variant_Combat/Gameplay",
			"VoiceTest2/Variant_Combat/Interfaces",
			"VoiceTest2/Variant_Combat/UI",
			"VoiceTest2/Variant_SideScrolling",
			"VoiceTest2/Variant_SideScrolling/AI",
			"VoiceTest2/Variant_SideScrolling/Gameplay",
			"VoiceTest2/Variant_SideScrolling/Interfaces",
			"VoiceTest2/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
