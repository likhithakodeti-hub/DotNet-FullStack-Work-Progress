import Employee, {} from "./Employee.js";
// Manager Class
export class Manager extends Employee {
    constructor(data, teamSize) {
        super(data);
        this.teamSize = teamSize;
    }
    displayTeamDetails() {
        console.log("Manager Name:", this.name);
        console.log("Team Size:", this.teamSize);
    }
}
// Default Export
export default Manager;
//# sourceMappingURL=Manager.js.map