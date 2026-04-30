import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-student',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './student.component.html',
  styleUrls: ['./student.component.cs']
})
export class StudentComponent {

  student = {
    name: 'Sarbeswar',
    age: 25,
    course: 'Angular',
    marks: 75
  };

  showAlert() {
    alert('Form Submitted Successfully!');
  }

  isEligible(): boolean {
    return this.student.marks >= 50;
}
}