#!/usr/bin/env node

import { access, copyFile, mkdir, readdir } from "node:fs/promises";
import path from "node:path";
import { fileURLToPath } from "node:url";

const DEFAULT_TEMPLATE = "cleanTemplate";
const scriptDirectory = path.dirname(fileURLToPath(import.meta.url));
const projectRoot = path.resolve(scriptDirectory, "..");
const templatesRoot = path.join(projectRoot, "templates");

function printHelp() {
  console.log(`Usage:
  node bin/create-ai-context.mjs [options]

Options:
  --target <path>       Caminho do repositório alvo. Padrão: diretório atual.
  --template <name>     Nome do template. Padrão: ${DEFAULT_TEMPLATE}.
  --force               Sobrescreve arquivos existentes.
  --dry-run             Mostra o que seria criado sem escrever arquivos.
  --help                 Mostra esta ajuda.`);
}

function readOptionValue(args, index, optionName) {
  const value = args[index + 1];

  if (!value || value.startsWith("--")) {
    throw new Error(`A opção ${optionName} requer um valor.`);
  }

  return value;
}

function parseArguments(args) {
  const options = {
    target: process.cwd(),
    template: DEFAULT_TEMPLATE,
    force: false,
    dryRun: false,
    help: false,
  };

  for (let index = 0; index < args.length; index += 1) {
    const argument = args[index];

    switch (argument) {
      case "--target":
        options.target = readOptionValue(args, index, "--target");
        index += 1;
        break;
      case "--template":
        options.template = readOptionValue(args, index, "--template");
        index += 1;
        break;
      case "--force":
        options.force = true;
        break;
      case "--dry-run":
        options.dryRun = true;
        break;
      case "--help":
        options.help = true;
        break;
      default:
        throw new Error(`Opção desconhecida: ${argument}`);
    }
  }

  options.target = path.resolve(process.cwd(), options.target);
  return options;
}

async function listAvailableTemplates() {
  const entries = await readdir(templatesRoot, { withFileTypes: true });

  return entries
    .filter((entry) => entry.isDirectory())
    .map((entry) => entry.name)
    .sort();
}

async function collectFiles(directory, baseDirectory = directory) {
  const entries = await readdir(directory, { withFileTypes: true });
  const files = [];

  for (const entry of entries.sort((left, right) => left.name.localeCompare(right.name))) {
    const absolutePath = path.join(directory, entry.name);

    if (entry.isDirectory()) {
      files.push(...(await collectFiles(absolutePath, baseDirectory)));
    } else if (entry.isFile()) {
      files.push({
        source: absolutePath,
        relative: path.relative(baseDirectory, absolutePath),
      });
    }
  }

  return files;
}

async function fileExists(filePath) {
  try {
    await access(filePath);
    return true;
  } catch (error) {
    if (error?.code === "ENOENT") {
      return false;
    }

    throw error;
  }
}

function displayPath(relativePath) {
  return relativePath.split(path.sep).join("/");
}

function printSummary(summary, options) {
  console.log("");
  console.log("Summary");
  console.log(`  created: ${summary.created}`);
  console.log(`  overwritten: ${summary.overwritten}`);
  console.log(`  skipped: ${summary.skipped}`);
  console.log(`  template: ${options.template}`);
  console.log(`  target: ${options.target}`);

  if (options.dryRun) {
    console.log("  mode: dry-run");
  }
}

async function applyTemplate(options) {
  const availableTemplates = await listAvailableTemplates();

  if (!availableTemplates.includes(options.template)) {
    const available =
      availableTemplates.length > 0 ? availableTemplates.join(", ") : "(nenhum)";

    throw new Error(
      `Template "${options.template}" não encontrado.\nTemplates disponíveis: ${available}`,
    );
  }

  const templateDirectory = path.join(templatesRoot, options.template);
  const files = await collectFiles(templateDirectory);
  const summary = {
    created: 0,
    overwritten: 0,
    skipped: 0,
  };

  for (const file of files) {
    const destination = path.join(options.target, file.relative);
    const exists = await fileExists(destination);
    let status;

    if (exists && !options.force) {
      status = "skipped";
      summary.skipped += 1;
    } else if (exists) {
      status = "overwritten";
      summary.overwritten += 1;
    } else {
      status = "created";
      summary.created += 1;
    }

    const prefix = options.dryRun ? "[dry-run] " : "";
    console.log(`${prefix}${status}: ${displayPath(file.relative)}`);

    if (!options.dryRun && status !== "skipped") {
      await mkdir(path.dirname(destination), { recursive: true });
      await copyFile(file.source, destination);
    }
  }

  printSummary(summary, options);
}

async function main() {
  try {
    const options = parseArguments(process.argv.slice(2));

    if (options.help) {
      printHelp();
      return;
    }

    await applyTemplate(options);
  } catch (error) {
    console.error(`Error: ${error.message}`);
    console.error("Use --help para ver as opções disponíveis.");
    process.exitCode = 1;
  }
}

await main();
