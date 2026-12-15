// Repository hygiene checks for LockSys.
//
// This Go program replaces ad-hoc shell one-liners in the
// verification gate. It is invoked by scripts/verify.sh and by the
// check-* targets in the Makefile (make/checks.mk):
//
//	go run scripts/checks/main.go [json|links|artifacts|absolute-paths|all]
package main

import (
	"encoding/json"
	"fmt"
	"os"
	"os/exec"
	"path/filepath"
	"regexp"
	"strings"
)

func main() {
	mode := "all"
	if len(os.Args) > 1 {
		mode = os.Args[1]
	}

	var failures []string
	switch mode {
	case "json":
		failures = checkJSON()
	case "links":
		failures = checkLinks()
	case "artifacts":
		failures = checkArtifacts()
	case "absolute-paths":
		failures = checkAbsolutePaths()
	case "all":
		failures = append(failures, checkJSON()...)
		failures = append(failures, checkLinks()...)
		failures = append(failures, checkArtifacts()...)
		failures = append(failures, checkAbsolutePaths()...)
	default:
		fmt.Fprintf(os.Stderr, "unknown mode %q (want json|links|artifacts|absolute-paths|all)\n", mode)
		os.Exit(2)
	}

	if len(failures) > 0 {
		for _, failure := range failures {
			fmt.Fprintln(os.Stderr, "FAIL:", failure)
		}
		os.Exit(1)
	}
	fmt.Printf("checks %s: PASS\n", mode)
}

var skipDirs = map[string]bool{
	"node_modules": true,
	"dist":         true,
	"obj":          true,
	"bin":          true,
	".git":         true,
}

// checkJSON parses every JSON file under contracts/, apps/office-web/ and
// packages/ (excluding build output) and reports files that do not parse.
func checkJSON() []string {
	var failures []string
	for _, root := range []string{"contracts", "apps/office-web", "packages"} {
		_ = filepath.WalkDir(root, func(path string, entry os.DirEntry, err error) error {
			if err != nil {
				return nil
			}
			if entry.IsDir() && skipDirs[entry.Name()] {
				return filepath.SkipDir
			}
			if entry.IsDir() || !strings.HasSuffix(entry.Name(), ".json") {
				return nil
			}
			if strings.HasPrefix(entry.Name(), "tsconfig") {
				// TypeScript config files are JSONC (comments allowed) and
				// are validated by the Angular/TypeScript toolchain.
				return nil
			}
			data, readErr := os.ReadFile(path)
			if readErr != nil {
				failures = append(failures, fmt.Sprintf("%s: %v", path, readErr))
				return nil
			}
			var value any
			if jsonErr := json.Unmarshal(data, &value); jsonErr != nil {
				failures = append(failures, fmt.Sprintf("%s: invalid JSON: %v", path, jsonErr))
			}
			return nil
		})
	}
	return failures
}

// markdownFiles returns committed Markdown sources: repository root docs,
// docs/** and contracts/**, excluding locally ignored working documents.
func markdownFiles() []string {
	var files []string
	roots := []string{"docs", "contracts"}
	for _, name := range []string{"README.md", "AGENTS.md", "CONTRIBUTING.md"} {
		if _, err := os.Stat(name); err == nil {
			files = append(files, name)
		}
	}
	for _, root := range roots {
		_ = filepath.WalkDir(root, func(path string, entry os.DirEntry, err error) error {
			if err != nil {
				return nil
			}
			if entry.IsDir() && skipDirs[entry.Name()] {
				return filepath.SkipDir
			}
			if entry.IsDir() {
				return nil
			}
			rel := filepath.ToSlash(path)
			if strings.HasPrefix(rel, "docs/superpowers/") {
				return nil
			}
			if strings.HasSuffix(rel, ".md") {
				files = append(files, rel)
			}
			return nil
		})
	}
	return files
}

var linkPattern = regexp.MustCompile(`\[[^\]]*\]\(([^)\s]+)[^)]*\)`)

// checkLinks verifies that every relative Markdown link resolves to an
// existing file or directory. External URLs and in-page anchors are skipped.
func checkLinks() []string {
	var failures []string
	for _, file := range markdownFiles() {
		data, err := os.ReadFile(file)
		if err != nil {
			failures = append(failures, fmt.Sprintf("%s: %v", file, err))
			continue
		}
		for _, match := range linkPattern.FindAllStringSubmatch(string(data), -1) {
			target := match[1]
			if strings.HasPrefix(target, "http://") || strings.HasPrefix(target, "https://") ||
				strings.HasPrefix(target, "#") || strings.HasPrefix(target, "mailto:") {
				continue
			}
			if idx := strings.Index(target, "#"); idx >= 0 {
				target = target[:idx]
			}
			if target == "" {
				continue
			}
			resolved := filepath.Join(filepath.Dir(file), filepath.FromSlash(target))
			if _, statErr := os.Stat(resolved); statErr != nil {
				failures = append(failures, fmt.Sprintf("%s: broken relative link %q", file, match[1]))
			}
		}
	}
	return failures
}

var forbiddenPrefixes = []string{
	"docs/superpowers/",
	".superpowers/",
	".agents/",
	".opencode/",
	".claude/",
	".codex/",
	".cursor/",
	".firecrawl/",
}

// checkArtifacts fails when a locally generated working artifact directory
// has been tracked by git.
func checkArtifacts() []string {
	out, err := exec.Command("git", "ls-files").Output()
	if err != nil {
		return []string{fmt.Sprintf("git ls-files: %v", err)}
	}
	var failures []string
	for _, line := range strings.Split(strings.TrimSpace(string(out)), "\n") {
		for _, prefix := range forbiddenPrefixes {
			if strings.HasPrefix(line, prefix) {
				failures = append(failures, fmt.Sprintf("tracked forbidden artifact path: %s", line))
			}
		}
	}
	return failures
}

// checkAbsolutePaths fails when a committed Markdown file contains a
// workstation-specific absolute home path. Repository-relative paths only.
func checkAbsolutePaths() []string {
	var failures []string
	for _, file := range markdownFiles() {
		data, err := os.ReadFile(file)
		if err != nil {
			continue
		}
		for i, line := range strings.Split(string(data), "\n") {
			if strings.Contains(line, "/home/") {
				failures = append(failures, fmt.Sprintf("%s:%d: absolute workstation path", file, i+1))
			}
		}
	}
	return failures
}
