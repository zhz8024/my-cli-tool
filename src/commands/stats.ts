import { stat } from "node:fs/promises";
import path from "node:path";
import { Command } from "commander";
import {
  formatBytes,
  padEndDisplay,
  walkFiles,
} from "../utils/fs.js";

interface StatsOptions {
  recursive?: boolean;
  top?: string;
}

interface ExtStat {
  count: number;
  bytes: number;
}

export function registerStatsCommand(program: Command): void {
  program
    .command("stats <dir>")
    .description("统计目录中的文件数量、大小及扩展名分布")
    .option("--recursive", "递归统计子目录", false)
    .option("--top <n>", "显示最大的 N 个文件", "5")
    .action(async (dir: string, options: StatsOptions) => {
      const topN = Number.parseInt(options.top ?? "5", 10);

      const extMap = new Map<string, ExtStat>();
      const largest: { path: string; size: number }[] = [];
      let totalFiles = 0;
      let totalBytes = 0;

      for await (const filePath of walkFiles(dir, {
        recursive: options.recursive,
      })) {
        const info = await stat(filePath);
        if (!info.isFile()) continue;

        totalFiles++;
        totalBytes += info.size;

        const ext = path.extname(filePath).toLowerCase() || "(无扩展名)";
        const entry = extMap.get(ext) ?? { count: 0, bytes: 0 };
        entry.count++;
        entry.bytes += info.size;
        extMap.set(ext, entry);

        largest.push({ path: filePath, size: info.size });
      }

      const sortedExts = [...extMap.entries()].sort(
        (a, b) => b[1].bytes - a[1].bytes,
      );
      largest.sort((a, b) => b.size - a.size);

      console.log(`目录：${path.resolve(dir)}`);
      console.log(`文件总数：${totalFiles}`);
      console.log(`总大小：${formatBytes(totalBytes)}`);

      if (sortedExts.length > 0) {
        console.log("\n按扩展名分布：");
        for (const [ext, value] of sortedExts) {
          console.log(
            `  ${padEndDisplay(ext, 14)}` +
              `${String(value.count).padStart(6)} 个  ` +
              `${formatBytes(value.bytes).padStart(10)}`,
          );
        }
      }

      const topFiles = largest.slice(0, Number.isFinite(topN) ? topN : 5);
      if (topFiles.length > 0) {
        console.log(`\n最大的 ${topFiles.length} 个文件：`);
        for (const file of topFiles) {
          console.log(
            `  ${formatBytes(file.size).padStart(10)}  ${path.relative(dir, file.path)}`,
          );
        }
      }
    });
}
