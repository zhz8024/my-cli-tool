import { readFile, writeFile } from "node:fs/promises";
import path from "node:path";
import { Command } from "commander";
import {
  isBinaryFile,
  normalizeExtensions,
  walkFiles,
} from "../utils/fs.js";

const DEFAULT_TEXT_EXTENSIONS = [
  ".txt", ".md", ".json", ".js", ".ts", ".tsx", ".jsx", ".html", ".css",
  ".csv", ".xml", ".yaml", ".yml", ".ini", ".conf", ".log", ".sh", ".py",
  ".java", ".c", ".h", ".cpp", ".hpp", ".go", ".rs", ".vue",
];

interface ReplaceOptions {
  find: string;
  replace: string;
  ext?: string;
  recursive?: boolean;
  regex?: boolean;
  all?: boolean;
  apply?: boolean;
  encoding?: string;
}

export function registerReplaceCommand(program: Command): void {
  program
    .command("replace <dir>")
    .description("批量替换文本文件内容（默认仅预览）")
    .requiredOption(
      "-f, --find <text>",
      "要查找的文本；配合 --regex 时作为正则表达式",
    )
    .requiredOption("--replace <text>", "替换后的文本")
    .option(
      "-e, --ext <exts>",
      "仅处理指定扩展名，逗号分隔；默认覆盖常见文本类型",
    )
    .option("--recursive", "递归处理子目录", false)
    .option("--regex", "将 --find 作为正则表达式解析", false)
    .option("--all", "处理所有文件（二进制文件自动跳过）", false)
    .option("--apply", "实际写入修改；不加该参数仅预览", false)
    .option("--encoding <encoding>", "文件编码，默认 utf8", "utf8")
    .action(async (dir: string, options: ReplaceOptions) => {
      if (!options.find) {
        console.error("错误：--find 不能为空");
        process.exitCode = 1;
        return;
      }

      const extensions = options.all
        ? undefined
        : normalizeExtensions(options.ext) ?? DEFAULT_TEXT_EXTENSIONS;

      let pattern: RegExp | undefined;
      if (options.regex) {
        try {
          pattern = new RegExp(options.find, "g");
        } catch (error) {
          console.error(`无效的正则表达式：${(error as Error).message}`);
          process.exitCode = 1;
          return;
        }
      }

      let changedFiles = 0;
      let totalReplacements = 0;
      let skippedBinary = 0;
      let errors = 0;

      for await (const filePath of walkFiles(dir, {
        recursive: options.recursive,
        extensions,
      })) {
        const relativePath = path.relative(dir, filePath);

        if (options.all && (await isBinaryFile(filePath))) {
          skippedBinary++;
          continue;
        }

        let content: string;
        try {
          content = await readFile(filePath, options.encoding as BufferEncoding);
        } catch (error) {
          console.error(`读取失败：${relativePath} - ${(error as Error).message}`);
          errors++;
          continue;
        }

        let count: number;
        let updated: string;

        if (pattern) {
          const matches = content.match(pattern);
          count = matches ? matches.length : 0;
          updated = count > 0 ? content.replace(pattern, options.replace) : content;
        } else {
          count = content.split(options.find).length - 1;
          updated =
            count > 0
              ? content.split(options.find).join(options.replace)
              : content;
        }

        if (count === 0) continue;

        totalReplacements += count;

        if (options.apply) {
          try {
            await writeFile(
              filePath,
              updated,
              options.encoding as BufferEncoding,
            );
            console.log(`已修改：${relativePath}（${count} 处）`);
            changedFiles++;
          } catch (error) {
            console.error(
              `写入失败：${relativePath} - ${(error as Error).message}`,
            );
            errors++;
          }
        } else {
          console.log(`[预览] ${relativePath}：${count} 处`);
          changedFiles++;
        }
      }

      const mode = options.apply ? "写入完成" : "预览完成（加 --apply 实际写入）";
      console.log(
        `\n${mode}：${changedFiles} 个文件、共 ${totalReplacements} 处替换；` +
          `${skippedBinary} 个二进制文件跳过，${errors} 个失败。`,
      );

      if (errors > 0) process.exitCode = 1;
    });
}
