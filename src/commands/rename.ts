import { access, rename } from "node:fs/promises";
import path from "node:path";
import { Command } from "commander";
import { normalizeExtensions, walkFiles } from "../utils/fs.js";

interface RenameOptions {
  find: string;
  replace: string;
  ext?: string;
  recursive?: boolean;
  regex?: boolean;
  apply?: boolean;
}

export function registerRenameCommand(program: Command): void {
  program
    .command("rename <dir>")
    .description("批量重命名文件（替换文件名中的文本，默认仅预览）")
    .requiredOption(
      "-f, --find <text>",
      "要查找的文本；配合 --regex 时作为正则表达式",
    )
    .requiredOption("--replace <text>", "替换后的文本")
    .option("-e, --ext <exts>", "仅处理指定扩展名，逗号分隔，如 .txt,.md")
    .option("--recursive", "递归处理子目录", false)
    .option("--regex", "将 --find 作为正则表达式解析", false)
    .option("--apply", "实际执行重命名；不加该参数仅预览", false)
    .action(async (dir: string, options: RenameOptions) => {
      if (!options.find) {
        console.error("错误：--find 不能为空");
        process.exitCode = 1;
        return;
      }

      const extensions = normalizeExtensions(options.ext);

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

      let changed = 0;
      let skipped = 0;
      let errors = 0;

      for await (const filePath of walkFiles(dir, {
        recursive: options.recursive,
        extensions,
      })) {
        const directory = path.dirname(filePath);
        const oldName = path.basename(filePath);

        const newName = pattern
          ? oldName.replace(pattern, options.replace)
          : oldName.split(options.find).join(options.replace);

        if (newName === oldName) {
          skipped++;
          continue;
        }

        const targetPath = path.join(directory, newName);

        // 目标已存在则跳过，避免覆盖
        try {
          await access(targetPath);
          console.warn(`跳过（目标已存在）：${oldName} -> ${newName}`);
          skipped++;
          continue;
        } catch {
          // 目标不存在，可以重命名
        }

        if (options.apply) {
          try {
            await rename(filePath, targetPath);
            console.log(`已重命名：${oldName} -> ${newName}`);
            changed++;
          } catch (error) {
            console.error(`失败：${filePath} - ${(error as Error).message}`);
            errors++;
          }
        } else {
          console.log(`[预览] ${oldName} -> ${newName}`);
          changed++;
        }
      }

      const mode = options.apply ? "执行完成" : "预览完成（加 --apply 实际执行）";
      console.log(
        `\n${mode}：${changed} 个文件${options.apply ? "已重命名" : "待重命名"}，` +
          `${skipped} 个跳过，${errors} 个失败。`,
      );

      if (errors > 0) process.exitCode = 1;
    });
}
