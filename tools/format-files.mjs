import { execFileSync } from "node:child_process";
import { readFileSync, writeFileSync } from "node:fs";
import { extname } from "node:path";
import { applyEdits, format } from "jsonc-parser";
import ts from "typescript";
import { getCSSLanguageService } from "vscode-css-languageservice";
import { TextDocument } from "vscode-languageserver-textdocument";

const write = process.argv.includes("--write");

const files = execFileSync("git", [
	"ls-files", "-z", "--cached", "--others", "--exclude-standard",
], { encoding: "utf8" }).split("\0").filter(Boolean);

const options = {
	insertSpaces: false,
	tabSize: 4,
	newLineCharacter: "\n",
	...ts.getDefaultFormatCodeSettings("\n"),
	convertTabsToSpaces: false,
	indentSize: 4,
	semicolons: "insert",
};

const languageService = ts.createLanguageService({
	getCompilationSettings: () => ({ allowJs: true }),
	getScriptFileNames: () => files.filter((path) =>
		[".js", ".mjs"].includes(extname(path)) && !path.includes("/lib/")),
	getScriptVersion: () => "0",
	getScriptSnapshot: (path) => ts.ScriptSnapshot.fromString(readFileSync(path, "utf8")),
	getCurrentDirectory: () => process.cwd(),
	getDefaultLibFileName: ts.getDefaultLibFilePath,
	fileExists: ts.sys.fileExists,
	readFile: ts.sys.readFile,
	readDirectory: ts.sys.readDirectory,
});

let failures = 0;

const attributes = execFileSync("git", ["check-attr", "--stdin", "-z", "eol"], {
	input: files.join("\0") + "\0",
	encoding: "utf8",
}).split("\0");

const lineEndings = new Map();

for (let index = 0; index < attributes.length - 2; index += 3) {
	lineEndings.set(attributes[index], attributes[index + 2] === "crlf" ? "\r\n" : "\n");
}

for (const path of new Set(files)) {
	if (path.startsWith(".opencode") || path.startsWith("src/Mvc/wwwroot/lib/") ||
		path === "package-lock.json") {
		continue;
	}

	const extension = extname(path);

	if (![".js", ".mjs", ".css", ".json", ".jsonc", ".cs", ".cshtml", ".csproj",
		".sln", ".md", ".yml", ".yaml", ".editorconfig", ".gitattributes"].includes(extension) &&
		![".editorconfig", ".gitattributes", ".gitignore", ".gitmodules"].includes(path)) {
		continue;
	}

	const original = readFileSync(path, "utf8");
	let formatted = original;

	if (extension === ".css") {
		const document = TextDocument.create(`file:///${path}`, "css", 0, original);

		const edits = getCSSLanguageService().format(document, undefined, {
			insertSpaces: false,
			tabSize: 4,
			newlineBetweenSelectors: true,
			newlineBetweenRules: true,
			spaceAroundSelectorSeparator: false,
		});

		formatted = TextDocument.applyEdits(document, edits);
	} else if (extension === ".json" || extension === ".jsonc") {
		formatted = applyEdits(original, format(original, undefined, {
			insertSpaces: true,
			tabSize: 2,
			eol: "\n",
		}));
	} else if (extension === ".js" || extension === ".mjs") {
		const edits = languageService.getFormattingEditsForDocument(path, options);

		for (const edit of edits.sort((first, second) => second.span.start - first.span.start)) {
			formatted = formatted.slice(0, edit.span.start) + edit.newText +
				formatted.slice(edit.span.start + edit.span.length);
		}
	}

	formatted = formatted.replace(/\r\n/g, "\n");

	if (extension !== ".md") {
		formatted = formatted.replace(/[\t ]+$/gm, "");
	}

	formatted = formatted.replace(/\n*$/, "\n").replace(/\n/g, lineEndings.get(path));

	if (formatted !== original) {
		if (write) {
			writeFileSync(path, formatted, "utf8");
		} else {
			console.error(`${path}: formato pendiente`);
			failures++;
		}
	}
}

process.exitCode = failures === 0 ? 0 : 1;
