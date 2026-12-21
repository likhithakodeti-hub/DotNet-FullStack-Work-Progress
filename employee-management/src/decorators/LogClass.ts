
export function LogClass<T extends Function>(
    constructor: T
): void {
    console.log("Class Decorator Executed");
    console.log("Class Name:", constructor.name);
}
