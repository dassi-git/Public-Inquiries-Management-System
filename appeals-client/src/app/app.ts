import { Component } from '@angular/core';
import { AppealsComponent } from './components/appeals.component';

@Component({
  selector: 'app-root',
  imports: [AppealsComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  title = 'מערכת ניהול פניות';
}
