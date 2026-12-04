import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Employee } from './employee/employee';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, FormsModule, Employee],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('Frontend');
  


  ngOnInit() {
    
  }
}
