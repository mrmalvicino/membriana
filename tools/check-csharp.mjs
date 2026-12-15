import { spawnSync } from "node:child_process";

const commands = process.argv.includes("--style") ? [
	["run", "--file", "tools/CodeStyle.cs"],
] : [
	["format", "whitespace", "src/Membriana.sln", "--verify-no-changes", "--no-restore"],
	["format", "style", "src/Membriana.sln", "--verify-no-changes", "--no-restore",
		"--diagnostics", "IDE0008", "IDE0011", "IDE1006"],
	["format", "whitespace", "tools", "--folder", "--verify-no-changes"],
];

for (const args of commands) {
	let result = spawnSync("dotnet", args, { stdio: "inherit" });

	if (result.error?.code === "ENOENT") {
		result = spawnSync("dotnet.exe", args, { stdio: "inherit" });
	}

	if (result.error) {
		throw result.error;
	}

	if (result.status !== 0) {
		process.exit(result.status ?? 1);
	}
}
