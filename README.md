# my-cli-tool

基于 Node.js + TypeScript + Commander 的命令行工具，内置文件批量处理能力。

## 环境要求

- Node.js >= 18
- npm >= 9

## 快速开始

```bash
# 安装依赖
npm install

# 编译 TypeScript
npm run build

# 运行
npm start -- hello --name Doubao

# 开发模式（监听文件变化自动编译）
npm run dev
```

## 命令一览

### `hello` — 示例命令

```bash
my-cli-tool hello --name Doubao
```

### `rename` — 批量重命名

替换文件名中的文本。**默认仅预览**，加 `--apply` 才真正重命名。

```bash
# 预览：把当前目录下 .txt 文件名中的 old 替换为 new
my-cli-tool rename . -f old --replace new -e .txt

# 确认无误后实际执行
my-cli-tool rename . -f old --replace new -e .txt --apply

# 递归处理子目录
my-cli-tool rename ./docs -f "2025" --replace "2026" --recursive --apply

# 使用正则（例如去掉文件名中的空格）
my-cli-tool rename . -f "\s+" --replace "_" --regex --apply
```

选项：

| 选项 | 说明 |
| --- | --- |
| `-f, --find <text>` | 要查找的文本（`--regex` 时为正则） |
| `--replace <text>` | 替换后的文本 |
| `-e, --ext <exts>` | 限定扩展名，逗号分隔，如 `.txt,.md` |
| `--recursive` | 递归处理子目录 |
| `--regex` | 将查找内容作为正则表达式解析 |
| `--apply` | 实际执行；不加仅预览 |

目标文件已存在时会自动跳过，不会覆盖。

### `replace` — 批量替换文件内容

在文本文件内容中查找并替换。**默认仅预览**，加 `--apply` 才写入。

```bash
# 预览：替换 src 目录下 .ts 文件中的旧字符串
my-cli-tool replace ./src -f "localhost:3000" --replace "api.example.com" -e .ts --recursive

# 实际写入
my-cli-tool replace ./src -f "localhost:3000" --replace "api.example.com" -e .ts --recursive --apply

# 正则替换（例如统一日期格式）
my-cli-tool replace ./data -f "(\d{4})-(\d{2})-(\d{2})" --replace "$3/$2/$1" --regex --apply

# 处理所有文件（二进制文件自动跳过）
my-cli-tool replace . -f "TODO" --replace "DONE" --all --apply
```

默认覆盖常见文本扩展名（`.txt/.md/.json/.js/.ts/.csv/.yaml/.sh/.py` 等）；
指定 `-e` 可覆盖默认列表，`--all` 则处理全部文件。

### `stats` — 目录统计

```bash
# 统计当前目录（不含子目录）
my-cli-tool stats .

# 递归统计，并显示最大的 10 个文件
my-cli-tool stats ./src --recursive --top 10
```

输出文件总数、总大小、按扩展名分布以及最大的 N 个文件。

## 全局安装（可选）

```bash
npm link
my-cli-tool stats .
```

## 项目结构

```
my-cli-tool/
├── src/
│   ├── commands/
│   │   ├── rename.ts      # 批量重命名
│   │   ├── replace.ts     # 批量内容替换
│   │   └── stats.ts        # 目录统计
│   ├── utils/
│   │   └── fs.ts           # 文件遍历、字节格式化等工具
│   └── index.ts            # CLI 入口
├── dist/                   # 编译产物（不入库）
├── package.json
├── tsconfig.json
└── .gitignore
```

## 添加新命令

在 `src/commands/` 下新建模块，导出 `registerXxxCommand(program)`，
然后在 `src/index.ts` 中注册即可。

## 许可证

MIT
