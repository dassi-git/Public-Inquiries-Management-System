import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { finalize } from 'rxjs/operators';
import { AppealsService } from '../services/appeals.service';
import { Appeal } from '../models/appeal.model';

@Component({
  selector: 'app-appeals',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './appeals.component.html',
  styleUrls: ['./appeals.component.css']
})
export class AppealsComponent implements OnInit {
  appeals: Appeal[] = [];
  isLoading = false;
  errorMessage = '';

  constructor(
    private appealsService: AppealsService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadAppeals();
  }

  loadAppeals(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.appealsService.getAllAppeals()
      .pipe(finalize(() => {
        this.isLoading = false;
        this.cdr.detectChanges();
      }))
      .subscribe({
        next: (data) => {
          this.appeals = data;
          this.cdr.detectChanges();
        },
        error: (error) => {
          if (error.status === 0) {
            this.errorMessage = 'לא ניתן להתחבר לשרת';
          } else if (error.status === 404) {
            this.errorMessage = 'הנתיב לא נמצא';
          } else {
            this.errorMessage = `שגיאה: ${error.status}`;
          }
          this.cdr.detectChanges();
        }
      });
  }

  handleAppeal(id: number): void {
    this.appealsService.updateAppealStatus(id).subscribe({
      next: () => {
        const appeal = this.appeals.find(a => a.id === id);
        if (appeal) {
          appeal.status = 'In Treatment';
        }
      },
      error: () => {
        this.errorMessage = 'שגיאה בעדכון הפנייה';
      }
    });
  }
}
