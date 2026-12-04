import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-employee',
  imports: [FormsModule],
  templateUrl: './employee.html',
  styleUrl: './employee.css',
})
export class Employee {
  employeeName : string = "John Doe";
  employeeEmail : string = "";
  hideSaveButton : boolean = false;


  saveButtonClick() {
    console.log("Working...");
  }

  resetEmployeeDetails() {
    this.employeeName = "";
    this.employeeEmail = "";
  }

  updateName(event : Event) {
    const input = event.target as HTMLInputElement;
    this.employeeName = input.value;
  }
}
