# TypeScript - Inheritance & Polymorphism Practical Assignment

## Objective

This project demonstrates the five inheritance patterns requested in the assignment and method overriding (runtime polymorphism) using TypeScript classes, objects, constructors, properties, methods, interfaces, `extends`, `implements`, and `super()`.

## Project structure

```text
TypeScript-OOP/
├── inheritance/
│   ├── single.ts
│   ├── multilevel.ts
│   ├── hierarchical.ts
│   ├── multiple.ts
│   └── hybrid.ts
├── polymorphism/
│   └── method-overriding.ts
├── package.json
├── tsconfig.json
└── README.md
```

## Requirements

- Node.js
- npm
- TypeScript compiler

Install the TypeScript development dependency:

```bash
npm install
```

## Compile all programs

```bash
npm run build
```

The compiled JavaScript files will be created inside the `dist` folder.

## Execute each program

Run the build command first. Then run any one of these commands:

```bash
npm run single
npm run multilevel
npm run hierarchical
npm run multiple
npm run hybrid
npm run polymorphism
```

You can also run the compiled JavaScript files directly with Node.js. For example:

```bash
node dist/inheritance/single.js
```

## Concepts demonstrated

1. **Single inheritance:** `Student` extends `Person`.
2. **Multilevel inheritance:** `Manager` extends `Employee`, which extends `Person`.
3. **Hierarchical inheritance:** `Car` and `Bike` both extend `Vehicle`.
4. **Multiple inheritance:** `AllInOnePrinter` implements both `Printable` and `Scannable`. TypeScript classes cannot extend multiple classes, so interfaces are used.
5. **Hybrid inheritance:** The `Person` → `Employee` chain branches into `Developer` and `Manager`, combining multilevel and hierarchical inheritance.
6. **Method overriding:** `Dog` and `Cat` override `Animal.sound()`. Calling `sound()` through an `Animal` reference demonstrates runtime polymorphism.

## Note

The assignment brief lists the required inheritance types and concepts but does not provide the class names, properties, or method names in readable text. The examples in this project therefore use clear, beginner-friendly names to demonstrate each required relationship. If the instructor expects the exact labels inside the reference diagram, compare those labels with the examples and rename the sample classes/properties/methods accordingly.
