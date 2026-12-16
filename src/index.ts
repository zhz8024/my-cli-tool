#!/usr/bin/env node
import { Command } from "commander";

const program = new Command();

program
  .name("my-cli-tool")
  .description("A starter CLI tool built with Node.js + TypeScript")
  .version("0.1.0");

program
  .command("hello")
  .description("Print a greeting")
  .option("-n, --name <name>", "name to greet", "world")
  .action((options: { name: string }) => {
    console.log(`Hello, ${options.name}!`);
  });

program.parse();
