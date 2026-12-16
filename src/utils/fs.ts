import { open, readdir } from "node:fs/promises";
import path from "node:path";

export interface WalkOptions {
  recursive?: boolean;
  /** 归一化后的扩展名列表（含点，小写），如 ['.txt', '.md'] */
  extensions?: string[];
}

/** 递归/非递归遍历目录下的文件，返回文件绝对路径 */
export async function* walkFiles(
  dir: string,
  options: WalkOptions = {},
): AsyncGenerator<string> {
  const entries = await readdir(dir, { withFileTypes: true });

  for (const entry of entries) {
    const fullPath = path.join(dir, entry.name);

    if (entry.isDirectory()) {
      if (options.recursive) {
        yield* walkFiles(fullPath, options);
      }
      continue;
    }

    if (!entry.isFile()) continue;

    if (options.extensions && options.extensions.length > 0) {
      const ext = path.extname(entry.name).toLowerCase();
      if (!options.extensions.includes(ext)) continue;
    }

    yield fullPath;
  }
}

/** 将 "txt,.md" 之类的输入归一化为 ['.txt', '.md'] */
export function normalizeExtensions(input?: string): string[] | undefined {
  if (!input) return undefined;

  const list = input
    .split(",")
    .map((item) => item.trim().toLowerCase())
    .filter(Boolean)
    .map((item) => (item.startsWith(".") ? item : `.${item}`));

  return list.length > 0 ? list : undefined;
}

/** 字节数转人类可读格式 */
export function formatBytes(bytes: number): string {
  if (bytes === 0) return "0 B";

  const units = ["B", "KB", "MB", "GB", "TB"];
  const exponent = Math.min(
    units.length - 1,
    Math.floor(Math.log(bytes) / Math.log(1024)),
  );
  const value = bytes / 1024 ** exponent;

  return `${value.toFixed(exponent === 0 ? 0 : 2)} ${units[exponent]}`;
}

/** 通过文件头是否含 NUL 字节判断是否为二进制文件 */
export async function isBinaryFile(filePath: string): Promise<boolean> {
  const handle = await open(filePath, "r");
  try {
    const buffer = Buffer.alloc(8192);
    const { bytesRead } = await handle.read(buffer, 0, buffer.length, 0);
    return buffer.subarray(0, bytesRead).includes(0);
  } finally {
    await handle.close();
  }
}

/** 计算字符串显示宽度（中文/全角字符按 2 计） */
export function displayWidth(text: string): number {
  let width = 0;
  for (const char of text) {
    width += /[一-鿿　-〿＀-￯]/u.test(char) ? 2 : 1;
  }
  return width;
}

/** 按显示宽度在右侧补空格对齐 */
export function padEndDisplay(text: string, targetWidth: number): string {
  const padding = Math.max(0, targetWidth - displayWidth(text));
  return text + " ".repeat(padding);
}
