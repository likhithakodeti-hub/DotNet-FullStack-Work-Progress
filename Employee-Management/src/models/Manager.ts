
import Employee, {
    type EmployeeInput
} from "./Employee.js";

// Manager Class
export class Manager extends Employee {

    teamSize: number;

    constructor(
        data: EmployeeInput,
        teamSize: number
    ) {

        super(data);

        this.teamSize = teamSize;
    }

    displayTeamDetails(): void {

        console.log("Manager Name:", this.name);
        console.log("Team Size:", this.teamSize);
    }
}

// Default Export
export default Manager;
