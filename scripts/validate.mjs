import { existsSync, readFileSync, readdirSync, statSync } from "node:fs";
import path from "node:path";

const root = process.cwd();
const requiredFiles = [
  "package.json",
  "README.md",
  "CHANGELOG.md",
  "LICENSE",
  "SECURITY.md",
  "CONTRIBUTING.md",
  "Runtime/MakePay.Unity.asmdef",
  "Runtime/MakePayBackendClient.cs",
  "Runtime/MakePayCheckout.cs",
  "Runtime/MakePayCheckoutResult.cs",
  "Tests/Runtime/MakePay.Unity.Tests.asmdef",
  "Tests/Runtime/MakePayCheckoutTests.cs",
  "Samples~/CheckoutButton/MakePayCheckoutButton.cs",
  "Documentation~/index.md",
  "docs/ROADMAP.md",
  "docs/REPOSITORY_PROTECTION.md",
  "docs/BACKEND_CONTRACT.md"
];

const forbiddenPatterns = [
  new RegExp("Jo" + "zef\\s+Voj" + "tas", "i"),
  new RegExp("orange" + "btc", "i"),
  new RegExp("vc" + "p_[A-Za-z0-9]+"),
  new RegExp("sb" + "p_[A-Za-z0-9]+"),
  new RegExp("Payments" + "2025", "i"),
  new RegExp("MAKEPAY_" + "SECRET", "i"),
  new RegExp("MAKEPAY_" + "API_KEY", "i"),
  new RegExp("partner[_-]?" + "key", "i")
];

const directApiPatterns = [
  new RegExp("api\\.make" + "pay\\.io", "i"),
  new RegExp("Author" + "ization\"\\s*,", "i"),
  new RegExp("SetRequestHeader\\(\"Author" + "ization\"", "i")
];

function fail(message) {
  console.error(`validate: ${message}`);
  process.exitCode = 1;
}

for (const file of requiredFiles) {
  if (!existsSync(path.join(root, file))) {
    fail(`missing ${file}`);
  }
}

const manifest = JSON.parse(readFileSync(path.join(root, "package.json"), "utf8"));
if (manifest.name !== "io.makepay.unity") {
  fail("package name must be io.makepay.unity");
}
if (!/^\d+\.\d+\.\d+$/.test(manifest.version)) {
  fail("package version must be semver");
}
if (!manifest.unity || !manifest.displayName || !manifest.description) {
  fail("manifest must include unity, displayName, and description");
}
if (!Array.isArray(manifest.samples) || manifest.samples.length === 0 || manifest.samples[0].path !== "Samples~/CheckoutButton") {
  fail("manifest must expose the checkout button sample");
}

const runtimeAsmdef = JSON.parse(readFileSync(path.join(root, "Runtime/MakePay.Unity.asmdef"), "utf8"));
if (runtimeAsmdef.name !== "MakePay.Unity") {
  fail("runtime asmdef must be named MakePay.Unity");
}

const testAsmdef = JSON.parse(readFileSync(path.join(root, "Tests/Runtime/MakePay.Unity.Tests.asmdef"), "utf8"));
if (!Array.isArray(testAsmdef.references) || !testAsmdef.references.includes("MakePay.Unity")) {
  fail("test asmdef must reference MakePay.Unity");
}

function listFiles(directory) {
  const entries = readdirSync(directory);
  const files = [];
  for (const entry of entries) {
    if (entry === ".git" || entry === "node_modules") {
      continue;
    }

    const absolute = path.join(directory, entry);
    const relative = path.relative(root, absolute);
    const stat = statSync(absolute);
    if (stat.isDirectory()) {
      files.push(...listFiles(absolute));
    } else {
      files.push(relative);
    }
  }
  return files;
}

for (const file of listFiles(root)) {
  const body = readFileSync(path.join(root, file), "utf8");
  for (const pattern of forbiddenPatterns) {
    if (pattern.test(body)) {
      fail(`${file} contains forbidden pattern ${pattern}`);
    }
  }

  if (file.startsWith("Runtime/") || file.startsWith("Samples~/")) {
    for (const pattern of directApiPatterns) {
      if (pattern.test(body)) {
        fail(`${file} appears to call MakePay or authenticated APIs directly from Unity`);
      }
    }
  }
}

if (process.exitCode) {
  process.exit();
}

console.log("validate: package metadata and safety checks passed");
